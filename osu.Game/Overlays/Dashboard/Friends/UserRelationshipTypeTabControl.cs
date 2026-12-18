// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Graphics.Sprites;
using osu.Framework.Localisation;
using osu.Game.Resources.Localisation.Web;

namespace osu.Game.Overlays.Dashboard.Friends
{
    public partial class UserRelationshipTypeTabControl : OverlayViewModeTabControl<UserRelationshipType>
    {
        protected override LocalisableString Title => UsersStrings.RelationshipTitle;

        protected override ViewModeTabControl CreateControl() => new RelationshipTypeTabControl();

        private partial class RelationshipTypeTabControl : ViewModeTabControl
        {
            public RelationshipTypeTabControl()
            {
                AddTabItem(new ViewModeTabItem(UserRelationshipType.All));
                AddTabItem(new ViewModeTabItem(UserRelationshipType.Mutual, FontAwesome.Solid.UserFriends));
                AddTabItem(new ViewModeTabItem(UserRelationshipType.NonMutual, FontAwesome.Solid.User));
            }
        }
    }

    public enum UserRelationshipType
    {
        [LocalisableDescription(typeof(UsersStrings), nameof(UsersStrings.RelationshipAll))]
        All,

        [LocalisableDescription(typeof(UsersStrings), nameof(UsersStrings.RelationshipMutual))]
        Mutual,

        [LocalisableDescription(typeof(UsersStrings), nameof(UsersStrings.RelationshipNonMutual))]
        NonMutual,
    }
}
