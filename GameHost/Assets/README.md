# THE VEIL runtime assets

The host now has explicit asset contracts for music, SFX and localized character voice. Place production `.ogg` assets at the paths declared in `GameHost/Audio/DefaultAudioManifest.cs`.

The repository intentionally does not fabricate character voice recordings. Missing production recordings are therefore an asset-delivery task, not silently treated as completed audio.
