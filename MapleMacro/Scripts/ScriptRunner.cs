using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace MapleMacro
{
    internal sealed class ScriptRunner
    {
        private readonly Action<ScriptCommand, ScriptCommand> reportCommand;
        private readonly Action<DateTime> reportNextRun;
        private readonly Action<DateTime> reportWait;
        private readonly Func<ScriptCommand, CancellationToken, Task> executeInput;

        internal ScriptRunner(Action<ScriptCommand, ScriptCommand> reportCommand,
            Action<DateTime> reportNextRun, Action<DateTime> reportWait, Func<ScriptCommand, CancellationToken, Task> executeInput)
        {
            this.reportCommand = reportCommand;
            this.reportNextRun = reportNextRun;
            this.reportWait = reportWait;
            this.executeInput = executeInput;
        }

        internal async Task RunAsync(ScriptCommand[] commands, TimeSpan interval, bool singleRun,
            TimeSpan? duration, Func<CancellationToken, Task> prepareCycle, CancellationToken cancellation)
        {
            if (commands.Length == 0)
                return;

            var elapsed = Stopwatch.StartNew();
            TimeSpan lastMessagePumpYield = TimeSpan.Zero;
            TimeSpan deadline = duration ?? TimeSpan.MaxValue;
            reportCommand(null, commands[0]);
            while (elapsed.Elapsed < deadline)
            {
                cancellation.ThrowIfCancellationRequested();
                await prepareCycle(cancellation);

                for (int index = 0; index < commands.Length; index++)
                {
                    cancellation.ThrowIfCancellationRequested();
                    if (elapsed.Elapsed >= deadline)
                        return;

                    ScriptCommand current = commands[index];
                    ScriptCommand next = index + 1 < commands.Length ? commands[index + 1] :
                        singleRun ? null : commands[0];
                    reportCommand(current, next);

                    if (current.Type.Contains("其他") && current.Function.Contains("等待"))
                    {
                        TimeSpan wait = TimeSpan.FromSeconds(Convert.ToDouble(current.Command));
                        reportWait(DateTime.Now + wait);
                        try { await WaitAsync(wait, deadline - elapsed.Elapsed, cancellation); }
                        finally { reportWait(DateTime.MinValue); }
                    }
                    else
                    {
                        await executeInput(current, cancellation);
                        await Task.Yield();
                    }
                }

                cancellation.ThrowIfCancellationRequested();
                if (singleRun || elapsed.Elapsed >= deadline)
                    return;

                if (interval == TimeSpan.Zero)
                {
                    // 零間隔通常直接進入下一輪，密集連跑時定期讓訊息迴圈處理停止事件。
                    if (elapsed.Elapsed - lastMessagePumpYield >= TimeSpan.FromMilliseconds(16))
                    {
                        await Task.Delay(1, cancellation);
                        lastMessagePumpYield = elapsed.Elapsed;
                    }
                    continue;
                }

                reportCommand(null, commands[0]);
                reportNextRun(DateTime.Now + interval);
                try { await WaitAsync(interval, deadline - elapsed.Elapsed, cancellation); }
                finally { reportNextRun(DateTime.MinValue); }
            }
        }

        private static async Task WaitAsync(TimeSpan requested, TimeSpan remaining, CancellationToken cancellation)
        {
            var delay = remaining < requested ? remaining : requested;
            if (delay <= TimeSpan.Zero)
                return;

            var elapsed = Stopwatch.StartNew();
            while (elapsed.Elapsed < delay)
            {
                double milliseconds = (delay - elapsed.Elapsed).TotalMilliseconds;
                await Task.Delay((int)Math.Max(1, Math.Min(int.MaxValue, Math.Ceiling(milliseconds))), cancellation);
            }
        }
    }
}

