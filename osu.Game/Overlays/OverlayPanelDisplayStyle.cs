// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Localisation;
using osu.Game.Resources.Localisation.Web;

namespace osu.Game.Overlays
{
    public enum OverlayPanelDisplayStyle
    {
        [LocalisableDescription(typeof(UsersStrings), nameof(UsersStrings.ViewModeCard))]
        Card,

        [LocalisableDescription(typeof(UsersStrings), nameof(UsersStrings.ViewModeList))]
        List,

        [LocalisableDescription(typeof(UsersStrings), nameof(UsersStrings.ViewModeBrick))]
        Brick,
    }
}
