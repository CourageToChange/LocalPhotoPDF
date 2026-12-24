using System.ComponentModel;
using System.IO;
using System.Windows.Media.Imaging;
using LocalPhotoPDF.Core;

namespace LocalPhotoPDF.Tests;

/// <summary>
/// Failures that used to leave the import or the build as an exception nobody caught, which closed
/// the app and lost the whole list. All were found by feeding deliberately damaged made-up images.
/// </summary>
public sealed class DamagedPhotoTests
{
    [Fact]
    public async Task ImportAsync_SkipsAPhotoDamagedPastItsHeader_AndKeepsTheRest()
    {
        using var directory = new TestDirectory();
        var damaged = DamagedJpeg(directory, "damaged.jpg");
        var good = TestImages.Png(directory, "good.png", 40, 30);

        // Guard the premise: the decoder opens this file. The damage only shows when pixels are read.
        using (var stream = File.OpenRead(damaged))
        {
            Assert.Single(BitmapDecoder
                .Create(stream, BitmapCreateOptions.PreservePixelFormat, BitmapCacheOption.None)
                .Frames);
        }

        var result = await new WicImageImportService().ImportAsync(
            [damaged, good],
            TestContext.Current.CancellationToken);

        Assert.Equal("good.png", Assert.Single(result.Images).DisplayName);
        Assert.Contains("could not decode", Assert.Single(result.Failures).Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task GenerateAsync_ReportsAPhotoDamagedAfterImport_AsInvalidData()
    {
        using var directory = new TestDirectory();
        var damaged = DamagedJpeg(directory, "damaged.jpg");
        var request = new PdfBuildRequest([new PhotoSource(damaged)], directory.File("out.pdf"));

        // InvalidDataException is what the view model knows how to show instead of closing.
        await Assert.ThrowsAsync<InvalidDataException>(() =>
            new PdfGenerationService().GenerateAsync(
                request,
                cancellationToken: TestContext.Current.CancellationToken));
        Assert.Single(Directory.GetFiles(directory.Path));
    }

    [Fact]
    public async Task AWindowsLaunchFailure_BecomesANotice_NotACrash()
    {
        // Process.Start raises Win32Exception when no app is set to open a PDF.
        var generator = new ControlledPdfGenerationService();
        using var fixture = new MainViewModelFixture(generator);
        await fixture.AddPhotosAsync("first.png");

        var generation = fixture.ViewModel.GeneratePdfAsync(fixture.Directory.File("out.pdf"));
        await generator.Started.Task;
        generator.Fail(new Win32Exception(1155));
        await generation;

        Assert.True(fixture.ViewModel.HasNotice);
        Assert.False(fixture.ViewModel.IsBusy);
    }

    [Fact]
    public async Task AMissingPhoto_IsNamedInTheNotice()
    {
        var generator = new ControlledPdfGenerationService();
        using var fixture = new MainViewModelFixture(generator);
        await fixture.AddPhotosAsync("first.png", "second.png");

        var generation = fixture.ViewModel.GeneratePdfAsync(fixture.Directory.File("out.pdf"));
        await generator.Started.Task;
        generator.Fail(new FileNotFoundException("missing", fixture.Directory.File("second.png")));
        await generation;

        Assert.StartsWith("second.png ", fixture.ViewModel.NoticeMessage, StringComparison.Ordinal);
    }

    /// <summary>A JPEG whose header is fine and whose scan names a table that does not exist.</summary>
    private static string DamagedJpeg(TestDirectory directory, string name)
    {
        var path = TestImages.Jpeg(directory, name, 400, 300);
        var bytes = File.ReadAllBytes(path);
        var scan = bytes.AsSpan().IndexOf([(byte)0xFF, (byte)0xDA]);
        Assert.True(scan > 0);
        bytes[scan + 10] = 0x1F;
        File.WriteAllBytes(path, bytes);
        return path;
    }
}
