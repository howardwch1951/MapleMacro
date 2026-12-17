using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using Velopack;
using Velopack.Locators;
using Velopack.Sources;

namespace MapleMacro
{
    internal sealed class UpdateService
    {
        internal const string RepositoryUrl = "https://github.com/howardwch1951/MapleMacro";
        private static readonly TimeSpan CheckTimeout = TimeSpan.FromSeconds(10);
        internal static UpdateService Instance { get; } = new UpdateService();

        private readonly PackageManager latestRelease;
        private readonly PackageManager releaseHistory;
        // 套件必須由查到它的來源下載。
        private PackageManager downloadManager;

        internal UpdateService(IVelopackLocator locator = null, UpdateDownloader downloader = null)
        {
            downloader ??= new UpdateDownloader();
            latestRelease = new PackageManager(
                new SimpleWebSource(RepositoryUrl + "/releases/latest/download", downloader), locator);
            releaseHistory = new PackageManager(new GithubSource(RepositoryUrl, null, false, downloader), locator);
            downloadManager = latestRelease;
        }

        internal bool IsInstalled => latestRelease.IsInstalled;
        internal bool IsPortable => latestRelease.IsPortable;
        internal string CurrentVersion => latestRelease.CurrentVersion?.ToString() ??
            typeof(UpdateService).Assembly.GetName().Version?.ToString() ?? "0.0.0";

        /// <summary>
        /// 先只查最新版。確定有新版且能使用差異更新時，才讀取各版本的差異檔資訊。
        /// </summary>
        internal async Task<UpdateInfo> CheckAsync(CancellationToken cancellation)
        {
            var latest = await latestRelease.CheckForUpdatesAsync().WaitAsync(CheckTimeout, cancellation);
            downloadManager = latestRelease;
            if (latest == null || latest.DeltasToTarget.Length == 0)
                return latest;

            try
            {
                var update = await releaseHistory.CheckForUpdatesAsync().WaitAsync(CheckTimeout, cancellation);
                if (update != null)
                {
                    downloadManager = releaseHistory;
                    return update;
                }
            }
            catch (Exception ex) when (!cancellation.IsCancellationRequested)
            {
                System.Diagnostics.Trace.TraceWarning(ex.Message);
            }

            // 最新版的資訊可能缺少中間版本的差異檔，因此改為下載完整檔。
            return new UpdateInfo(latest.TargetFullRelease, false);
        }

        internal bool UsesDelta(UpdateInfo update) => downloadManager.UsesDelta(update);

        internal long DownloadSize(UpdateInfo update) => UsesDelta(update)
            ? update.DeltasToTarget.Sum(delta => delta.Size)
            : update.TargetFullRelease.Size;

        internal Task DownloadAsync(UpdateInfo update, Action<int> progress, CancellationToken cancellation) =>
            downloadManager.DownloadUpdatesAsync(update, progress, cancellation);

        internal void ApplyAndRestart(UpdateInfo update) => downloadManager.ApplyUpdatesAndRestart(update.TargetFullRelease);

        internal static string DescribeError(Exception error)
        {
            for (var current = error; current != null; current = current.InnerException)
            {
                if (current is HttpRequestException { StatusCode: { } status })
                    return $"GitHub 目前無法提供更新（HTTP {(int)status}），請稍後再試一次。";
                if (current is HttpRequestException or HttpIOException or SocketException or TimeoutException or
                    OperationCanceledException)
                    return "無法連線到 GitHub，請確認網路後再試一次。";
            }
            return error.Message;
        }

        private sealed class PackageManager : UpdateManager
        {
            internal PackageManager(IUpdateSource source, IVelopackLocator locator) : base(source, null, locator) { }

            internal bool UsesDelta(UpdateInfo update) =>
                update.BaseRelease?.FileName != null && update.DeltasToTarget.Length > 0 &&
                update.DeltasToTarget.Length <= MaximumDeltasBeforeFallback &&
                update.DeltasToTarget.Sum(delta => delta.Size) <= update.TargetFullRelease.Size;

            // Velopack 在下載失敗時也會清除套件。保留目前版本的套件，下次才能繼續使用差異更新。
            protected override void CleanPackagesExcept(string assetToKeep)
            {
                if (assetToKeep == null || File.Exists(assetToKeep))
                    base.CleanPackagesExcept(assetToKeep);
            }
        }
    }

    /// <summary>
    /// 連線或資料傳輸停止回應時中止下載。只要仍持續收到資料，就不限制總下載時間。
    /// </summary>
    internal class UpdateDownloader : HttpClientFileDownloader
    {
        internal TimeSpan StallTimeout { get; init; } = TimeSpan.FromSeconds(30);

        protected override HttpClient CreateHttpClient(IDictionary<string, string> headers, double timeout)
        {
            var client = base.CreateHttpClient(headers, timeout);
            // 下載檔案時，這個時限只計算到收到回應標頭為止。
            client.Timeout = StallTimeout;
            return client;
        }

        // GitHub 不需要 Velopack 以小寫網址重試的機制，失敗時直接回報。
        protected override Task<T> TryDownloadThenLowercase<T>(Func<string, Task<T>> downloadFunc, string url) =>
            downloadFunc(url);

        protected override async Task DownloadToStreamInternal(HttpClient client, string requestUri, Stream destination,
            Action<int> progress = null, CancellationToken cancelToken = default)
        {
            using var response = await client.GetAsync(requestUri, HttpCompletionOption.ResponseHeadersRead, cancelToken)
                .ConfigureAwait(false);
            response.EnsureSuccessStatusCode();
            long? length = response.Content.Headers.ContentLength;
            using var source = await response.Content.ReadAsStreamAsync(cancelToken).ConfigureAwait(false);
            using var stall = CancellationTokenSource.CreateLinkedTokenSource(cancelToken);

            var buffer = new byte[81920];
            long received = 0;
            int reported = 0;
            while (true)
            {
                int count;
                stall.CancelAfter(StallTimeout);
                try
                {
                    count = await source.ReadAsync(buffer, stall.Token).ConfigureAwait(false);
                }
                catch (OperationCanceledException ex) when (!cancelToken.IsCancellationRequested)
                {
                    throw new TimeoutException("下載更新時連線沒有回應。", ex);
                }
                if (count == 0)
                    break;

                await destination.WriteAsync(buffer.AsMemory(0, count), cancelToken).ConfigureAwait(false);
                received += count;
                int percent = length > 0 ? (int)(received * 100 / length.Value) : 0;
                if (percent > reported)
                    progress?.Invoke(reported = percent);
            }

            if (reported < 100)
                progress?.Invoke(100);
        }
    }
}
