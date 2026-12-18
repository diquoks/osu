// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Graphics.Sprites;

namespace osu.Game.Overlays.Dashboard.Friends
{
    public partial class UserPanelDisplayStyleTabControl : OverlayViewModeTabControl<OverlayPanelDisplayStyle>
    {
        private readonly bool supportsBrickMode;

        public UserPanelDisplayStyleTabControl(bool supportsBrickMode)
        {
            this.supportsBrickMode = supportsBrickMode;
        }

        protected override ViewModeTabControl CreateControl() => new PanelDisplayStyleTabControl(supportsBrickMode);

        private partial class PanelDisplayStyleTabControl : ViewModeTabControl
        {
            public PanelDisplayStyleTabControl(bool supportsBrickMode)
            {
                AddTabItem(new ViewModeTabItem(OverlayPanelDisplayStyle.Card, FontAwesome.Solid.Square));
                AddTabItem(new ViewModeTabItem(OverlayPanelDisplayStyle.List, FontAwesome.Solid.Bars));

                if (supportsBrickMode)
                    AddTabItem(new ViewModeTabItem(OverlayPanelDisplayStyle.Brick, FontAwesome.Solid.Th));
            }
        }
    }
}
