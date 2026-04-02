using MediaBrowser.Controller.LiveTv;
using Xunit;

namespace Jellyfin.LiveTv.Tests.Guide;

/// <summary>
/// Tests for ChannelGroup mapping between ChannelInfo and LiveTvChannel.
/// </summary>
public class ChannelGroupMappingTests
{
    [Fact]
    public void ChannelInfo_ChannelGroup_CanBeSet()
    {
        // Arrange
        const string group = "Sports";

        // Act
        var channelInfo = new ChannelInfo
        {
            Id = "ch1",
            Name = "ESPN",
            ChannelGroup = group
        };

        // Assert
        Assert.Equal(group, channelInfo.ChannelGroup);
    }

    [Fact]
    public void LiveTvChannel_ChannelGroup_CanBeSet()
    {
        // Arrange
        const string group = "News";

        // Act
        var channel = new LiveTvChannel
        {
            ChannelGroup = group
        };

        // Assert
        Assert.Equal(group, channel.ChannelGroup);
    }

    [Fact]
    public void ChannelInfo_ChannelGroup_DefaultsToNull()
    {
        // Arrange + Act
        var channelInfo = new ChannelInfo
        {
            Id = "ch1",
            Name = "TestChannel"
        };

        // Assert
        Assert.Null(channelInfo.ChannelGroup);
    }

    [Fact]
    public void LiveTvChannel_ChannelGroup_DefaultsToNull()
    {
        // Arrange + Act
        var channel = new LiveTvChannel();

        // Assert
        Assert.Null(channel.ChannelGroup);
    }

    [Theory]
    [InlineData("Sports", "Movies", true)]
    [InlineData("Sports", "Sports", false)]
    [InlineData(null, "Sports", true)]
    [InlineData("Sports", null, true)]
    [InlineData(null, null, false)]
    public void ChannelGroup_ChangeDetection_ReturnsExpected(string? incomingGroup, string? existingGroup, bool expectsChange)
    {
        // This simulates the change detection logic in GuideManager.GetChannel()
        var changed = !string.Equals(incomingGroup, existingGroup, System.StringComparison.Ordinal);
        Assert.Equal(expectsChange, changed);
    }
}
