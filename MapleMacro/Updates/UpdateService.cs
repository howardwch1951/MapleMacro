using System;
using System.Threading;
using System.Threading.Tasks;
using Velopack;
using Velopack.Sources;

namespace MapleMacro
{
    internal sealed class UpdateService
    {
        internal const string RepositoryUrl = "https://github.com/howardwch1951/MapleStoryTools";
        internal static UpdateService Instance { get; } = new UpdateService();

        private readonly UpdateManager manager = new UpdateManager(new GithubSource(RepositoryUrl, null, false));

        private UpdateService() { }

        internal bool IsInstalled => manager.IsInstalled;
        internal bool IsPortable => manager.IsPortable;
        internal string CurrentVersion => manager.CurrentVersion?.ToString() ??
            typeof(UpdateService).Assembly.GetName().Version?.ToString() ?? "0.0.0";

        internal Task<UpdateInfo> CheckAsync() => manager.CheckForUpdatesAsync();

        internal Task DownloadAsync(UpdateInfo update, Action<int> progress, CancellationToken cancellation) =>
            manager.DownloadUpdatesAsync(update, progress, cancellation);

        internal void ApplyAndRestart(UpdateInfo update) => manager.ApplyUpdatesAndRestart(update.TargetFullRelease);
    }
}
