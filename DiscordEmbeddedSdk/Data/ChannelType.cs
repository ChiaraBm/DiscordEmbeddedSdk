namespace DiscordEmbeddedSdk.Data;

/// <summary>
/// Represents the type of a Discord channel.
/// </summary>
public enum ChannelType
{
    /// <summary>A channel type not recognized by this SDK version.</summary>
    Unhandled = -1,

    /// <summary>A text channel within a guild.</summary>
    GuildText = 0,

    /// <summary>A direct message channel between two users.</summary>
    Dm = 1,

    /// <summary>A voice channel within a guild.</summary>
    GuildVoice = 2,

    /// <summary>A direct message channel between multiple users.</summary>
    GroupDm = 3,

    /// <summary>An organizational category containing up to 50 channels.</summary>
    GuildCategory = 4,

    /// <summary>A channel that users can follow and cross-post into their own guild.</summary>
    GuildAnnouncement = 5,

    /// <summary>A channel in which game developers can sell their game on Discord.</summary>
    GuildStore = 6,

    /// <summary>A temporary sub-channel within a guild announcement channel.</summary>
    AnnouncementThread = 10,

    /// <summary>A temporary sub-channel within a guild text channel.</summary>
    PublicThread = 11,

    /// <summary>A temporary sub-channel within a guild text channel that is only viewable by those invited and those with the Manage Threads permission.</summary>
    PrivateThread = 12,

    /// <summary>A voice channel for hosting events with an audience.</summary>
    GuildStageVoice = 13,

    /// <summary>A channel in a Student Hub containing a directory of other servers.</summary>
    GuildDirectory = 14,

    /// <summary>A channel that can only contain threads.</summary>
    GuildForum = 15
}