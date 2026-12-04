using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using ClipboardData = System.Runtime.InteropServices.ComTypes.IDataObject;

namespace MapleMacro
{
    internal static class ClipboardTextInput
    {
        private const int ClipboardBusy = unchecked((int)0x800401D0);
        private const int RetryCount = 5;
        private const int RetryDelayMilliseconds = 40;
        private const int PasteDelayMilliseconds = 100;

        internal static async Task PasteAsync(string text, Action paste, Action<Exception> reportRestoreFailure,
            CancellationToken cancellation)
        {
            cancellation.ThrowIfCancellationRequested();
            if (Application.OleRequired() != ApartmentState.STA)
                throw new InvalidOperationException("文字輸入需在介面執行緒操作剪貼簿。");

            var temporary = new DataObject(DataFormats.UnicodeText, text);
            ClipboardData previous = null;
            string stage = "讀取原有剪貼簿內容";
            try
            {
                await RetryAsync(() =>
                {
                    // 每次寫入重試前重新備份，保留其他程式在等待期間複製的內容。
                    stage = "讀取原有剪貼簿內容";
                    int status = OleGetClipboard(out previous);
                    if (status != 0)
                        return status;

                    stage = "寫入待貼上的文字";
                    return OleSetClipboard(temporary);
                }, cancellation);

                cancellation.ThrowIfCancellationRequested();
                if (OleIsCurrentClipboard(temporary) != 0)
                    throw new InvalidOperationException("待貼上的文字已被新的剪貼簿內容取代。");

                stage = "送出貼上按鍵";
                paste();
                await Task.Delay(PasteDelayMilliseconds, cancellation);
            }
            catch (ExternalException ex)
            {
                string detail = ex.ErrorCode == ClipboardBusy ? "剪貼簿仍被其他程式占用。" : $"Windows 錯誤 0x{ex.ErrorCode:X8}。";
                throw new InvalidOperationException($"文字輸入失敗，無法{stage}。{detail}", ex);
            }
            finally
            {
                try
                {
                    // 只有目前仍是本次暫存資料時才還原，包括播放取消的情況。
                    bool restored = false;
                    await RetryAsync(() =>
                    {
                        if (OleIsCurrentClipboard(temporary) != 0)
                            return 0;

                        int status = OleSetClipboard(previous);
                        restored = status == 0;
                        return status;
                    }, CancellationToken.None);
                    if (restored && previous != null)
                        await RetryAsync(() => OleIsCurrentClipboard(previous) == 0 ? OleFlushClipboard() : 0,
                            CancellationToken.None);
                }
                catch (ExternalException ex)
                {
                    reportRestoreFailure(ex);
                }
            }
        }

        private static async Task RetryAsync(Func<int> operation, CancellationToken cancellation)
        {
            for (int attempt = 0; ; attempt++)
            {
                cancellation.ThrowIfCancellationRequested();
                int status = operation();
                if (status == 0)
                    return;
                if (status != ClipboardBusy || attempt == RetryCount)
                    throw new ExternalException("Windows 剪貼簿操作失敗。", status);

                await Task.Delay(RetryDelayMilliseconds, cancellation);
            }
        }

        [DllImport("ole32.dll")]
        private static extern int OleGetClipboard(out ClipboardData data);

        [DllImport("ole32.dll")]
        private static extern int OleSetClipboard(ClipboardData data);

        [DllImport("ole32.dll")]
        private static extern int OleIsCurrentClipboard(ClipboardData data);

        [DllImport("ole32.dll")]
        private static extern int OleFlushClipboard();
    }
}
