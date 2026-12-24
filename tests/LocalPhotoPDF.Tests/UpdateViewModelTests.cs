using System.IO;
using System.Security.Cryptography;
using LocalPhotoPDF.Core;
using LocalPhotoPDF.ViewModels;

namespace LocalPhotoPDF.Tests;

public sealed class UpdateViewModelTests
{
    [Fact]
    public async Task DoubleClickingInstall_StartsOneInstaller()
    {
        using var directory = new TestDirectory();
        var started = 0;
        var viewModel = await ReadyToInstallAsync(directory, () => false, () => Interlocked.Increment(ref started));

        // The button hashes the download again before it runs it, which leaves room for a second click.
        viewModel.UpdateCommand.Execute(null);
        if (viewModel.UpdateCommand.CanExecute(null))
        {
            viewModel.UpdateCommand.Execute(null);
        }

        await MainViewModelTestWait.UntilAsync(() => Volatile.Read(ref started) > 0);
        await Task.Delay(300, TestContext.Current.CancellationToken);
        Assert.Equal(1, Volatile.Read(ref started));
    }

    [Fact]
    public async Task Install_IsRefusedWhileAPdfIsBeingMade()
    {
        using var directory = new TestDirectory();
        var started = 0;
        var busy = true;
        var viewModel = await ReadyToInstallAsync(directory, () => busy, () => Interlocked.Increment(ref started));

        viewModel.UpdateCommand.Execute(null);
        await Task.Delay(300, TestContext.Current.CancellationToken);
        Assert.Equal(0, Volatile.Read(ref started));

        // The verified download is kept, so the next press installs it.
        busy = false;
        viewModel.UpdateCommand.Execute(null);
        await MainViewModelTestWait.UntilAsync(() => Volatile.Read(ref started) == 1);
    }

    private static async Task<UpdateViewModel> ReadyToInstallAsync(
        TestDirectory directory,
        Func<bool> isAppBusy,
        Action onStart)
    {
        // Large enough that hashing it takes longer than a double click's second press.
        var path = directory.File("setup.exe");
        var contents = new byte[32 * 1024 * 1024];
        await File.WriteAllBytesAsync(path, contents, TestContext.Current.CancellationToken);
        var installer = new VerifiedInstaller(path, Convert.ToHexString(SHA256.HashData(contents)).ToLowerInvariant());

        var viewModel = new UpdateViewModel(
            () => new ReadyUpdateService(installer),
            isAppBusy: isAppBusy,
            startInstaller: _ => onStart());
        viewModel.UpdateCommand.Execute(null);
        await MainViewModelTestWait.UntilAsync(() =>
            viewModel.UpdateCommand.CanExecute(null)
            && viewModel.UpdateButtonText.Contains("Install", StringComparison.Ordinal));
        return viewModel;
    }

    private sealed class ReadyUpdateService(VerifiedInstaller installer) : IUpdateService
    {
        public Task<UpdateCheckResult> CheckAsync(ReleaseVersion currentVersion, CancellationToken cancellationToken = default)
        {
            var address = new Uri("https://github.com/");
            return Task.FromResult(new UpdateCheckResult(
                UpdateCheckOutcome.UpdateAvailable,
                new AvailableUpdate(new ReleaseVersion(9, 0, 0), address, "setup.exe", 1, address, address)));
        }

        public Task<VerifiedInstaller> DownloadVerifiedInstallerAsync(
            AvailableUpdate update,
            IProgress<double>? progress = null,
            CancellationToken cancellationToken = default) => Task.FromResult(installer);
    }
}
