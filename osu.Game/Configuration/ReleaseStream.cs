// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Localisation;
using osu.Game.Localisation;

namespace osu.Game.Configuration
{
    public enum ReleaseStream
    {
        Lazer,

        [LocalisableDescription(typeof(ReleaseStreamStringsHelper), nameof(ReleaseStreamStringsHelper.Tachyon))]
        Tachyon
    }

    // Workaround for the inability to pass arguments to `LocalisableDescription`.
    // Should be removed if such a feature is added at all.
    static file class ReleaseStreamStringsHelper
    {
        public static LocalisableString Tachyon => GeneralSettingsStrings.UnstableReleaseStream(nameof(ReleaseStream.Tachyon));
    }
}
