using System;
using System.IO;
using Emby.Server.Implementations.Library;
using MediaBrowser.Controller;
using MediaBrowser.Controller.Configuration;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.IO;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace Jellyfin.Server.Implementations.Tests.Library;

public class PathManagerTests
{
    private static readonly string _root = Path.Combine(Path.GetTempPath(), "jellyfin-path-manager-tests");

    private static readonly string _mediaFolder = Path.Combine(_root, "media", "Movie (2020)");

    private static readonly string _savedWithMediaTrickplay = Path.Combine(_mediaFolder, "Movie (2020).trickplay");

    [Fact]
    public void GetExtractedDataPaths_ExcludingSavedWithMedia_LeavesMediaFolderAlone()
    {
        var paths = CreatePathManager().GetExtractedDataPaths(CreateVideo(), false);

        Assert.DoesNotContain(_savedWithMediaTrickplay, paths);
        Assert.All(paths, p => Assert.False(p.StartsWith(_mediaFolder, StringComparison.Ordinal), p));
    }

    [Fact]
    public void GetExtractedDataPaths_IncludingSavedWithMedia_ReturnsMediaFolderTrickplay()
    {
        var paths = CreatePathManager().GetExtractedDataPaths(CreateVideo(), true);

        Assert.Contains(_savedWithMediaTrickplay, paths);
    }

    [Fact]
    public void GetExtractedDataPaths_WithoutFlag_KeepsPreviousBehaviour()
    {
        var pathManager = CreatePathManager();
        var video = CreateVideo();

        Assert.Equal(pathManager.GetExtractedDataPaths(video, true), pathManager.GetExtractedDataPaths(video));
    }

    [Fact]
    public void GetExtractedDataPaths_ItemWithoutPath_ReturnsNoSavedWithMediaPath()
    {
        var video = CreateVideo();
        video.Path = null;

        var paths = CreatePathManager().GetExtractedDataPaths(video, true);

        Assert.DoesNotContain(paths, p => p.EndsWith(".trickplay", StringComparison.Ordinal));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DefaultImplementation_MatchesPathManager(bool includeSavedWithMedia)
    {
        // An implementation written against the old interface only provides the single argument
        // overload; the default for the new one must still honour the flag.
        var pathManager = CreatePathManager();
        var video = CreateVideo();
        var legacy = new Mock<IPathManager> { CallBase = true };
        legacy.Setup(m => m.GetExtractedDataPaths(It.IsAny<BaseItem>())).Returns<BaseItem>(i => pathManager.GetExtractedDataPaths(i));
        legacy.Setup(m => m.GetTrickplayDirectory(It.IsAny<BaseItem>(), It.IsAny<bool>())).Returns<BaseItem, bool>((i, s) => pathManager.GetTrickplayDirectory(i, s));

        Assert.Equal(
            pathManager.GetExtractedDataPaths(video, includeSavedWithMedia),
            legacy.Object.GetExtractedDataPaths(video, includeSavedWithMedia));
    }

    private static PathManager CreatePathManager()
    {
        var appPaths = new Mock<IServerApplicationPaths>();
        appPaths.SetupGet(p => p.DataPath).Returns(Path.Combine(_root, "data"));
        appPaths.SetupGet(p => p.TrickplayPath).Returns(Path.Combine(_root, "data", "trickplay"));

        var config = new Mock<IServerConfigurationManager>();
        config.SetupGet(c => c.ApplicationPaths).Returns(appPaths.Object);

        return new PathManager(NullLogger<PathManager>.Instance, config.Object, appPaths.Object);
    }

    private static TestVideo CreateVideo()
        => new()
        {
            Id = Guid.NewGuid(),
            Path = Path.Combine(_mediaFolder, "Movie (2020).mkv")
        };

    private sealed class TestVideo : Video
    {
        public override string GetInternalMetadataPath()
            => System.IO.Path.Combine(_root, "metadata", Id.ToString("N", System.Globalization.CultureInfo.InvariantCulture));
    }
}
