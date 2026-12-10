// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Allocation;
using osu.Framework.Audio;
using osu.Framework.Audio.Sample;
using osu.Framework.Extensions;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Cursor;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Graphics.UserInterface;
using osu.Framework.Input.Events;
using osu.Framework.Localisation;
using osu.Game.Graphics.UserInterface;
using osu.Game.Resources.Localisation.Web;
using osuTK;
using osuTK.Graphics;

namespace osu.Game.Overlays
{
    public partial class OverlayRelationshipTypeControl : OsuTabControl<RelationshipType>
    {
        protected override bool AddEnumEntriesAutomatically => false;

        public OverlayRelationshipTypeControl()
        {
            AutoSizeAxes = Axes.Both;

            AddTabItem(new RelationshipTypeTabItem(RelationshipType.All)
            {
                Icon = FontAwesome.Solid.ReplyAll
            });
            AddTabItem(new RelationshipTypeTabItem(RelationshipType.Mutual)
            {
                Icon = FontAwesome.Solid.UserFriends
            });
            AddTabItem(new RelationshipTypeTabItem(RelationshipType.NonMutual)
            {
                Icon = FontAwesome.Solid.User
            });
        }

        protected override TabFillFlowContainer CreateTabFlow() => new TabFillFlowContainer
        {
            AutoSizeAxes = Axes.Both,
            Direction = FillDirection.Horizontal
        };

        private partial class RelationshipTypeTabItem : TabItem<RelationshipType>, IHasTooltip
        {
            public IconUsage Icon
            {
                set => icon.Icon = value;
            }

            [Resolved]
            private OverlayColourProvider colourProvider { get; set; } = null!;

            public LocalisableString TooltipText => Value.GetLocalisableDescription();

            private readonly SpriteIcon icon;

            private Sample selectSample = null!;

            public RelationshipTypeTabItem(RelationshipType value)
                : base(value)
            {
                Size = new Vector2(11);
                AddRange(new Drawable[]
                {
                    icon = new SpriteIcon
                    {
                        Anchor = Anchor.Centre,
                        Origin = Anchor.Centre,
                        RelativeSizeAxes = Axes.Both,
                        FillMode = FillMode.Fit
                    },
                    new HoverSounds(HoverSampleSet.TabSelect)
                });
            }

            [BackgroundDependencyLoader]
            private void load(AudioManager audio)
            {
                selectSample = audio.Samples.Get(@"UI/tabselect-select");
            }

            protected override void OnActivated() => updateState();

            protected override void OnDeactivated() => updateState();

            protected override void OnActivatedByUser() => selectSample.Play();

            protected override bool OnHover(HoverEvent e)
            {
                updateState();
                return base.OnHover(e);
            }

            protected override void OnHoverLost(HoverLostEvent e)
            {
                updateState();
                base.OnHoverLost(e);
            }

            private void updateState() => icon.Colour = Active.Value || IsHovered ? colourProvider.Light1 : Color4.White;
        }
    }

    public enum RelationshipType
    {
        [LocalisableDescription(typeof(UsersStrings), nameof(UsersStrings.RelationshipAll))]
        All,

        [LocalisableDescription(typeof(UsersStrings), nameof(UsersStrings.RelationshipMutual))]
        Mutual,

        [LocalisableDescription(typeof(UsersStrings), nameof(UsersStrings.RelationshipNonMutual))]
        NonMutual,
    }
}
