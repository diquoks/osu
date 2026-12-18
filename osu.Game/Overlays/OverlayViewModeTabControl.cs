// Copyright (c) ppy Pty Ltd <contact@ppy.sh>. Licensed under the MIT Licence.
// See the LICENCE file in the repository root for full licence text.

using osu.Framework.Allocation;
using osu.Framework.Audio;
using osu.Framework.Audio.Sample;
using osu.Framework.Bindables;
using osu.Framework.Extensions;
using osu.Framework.Graphics;
using osu.Framework.Graphics.Containers;
using osu.Framework.Graphics.Cursor;
using osu.Framework.Graphics.Sprites;
using osu.Framework.Graphics.UserInterface;
using osu.Framework.Input.Events;
using osu.Framework.Localisation;
using osu.Game.Graphics;
using osu.Game.Graphics.Sprites;
using osu.Game.Graphics.UserInterface;
using osuTK;
using osuTK.Graphics;

namespace osu.Game.Overlays
{
    public partial class OverlayViewModeTabControl<T> : CompositeDrawable, IHasCurrentValue<T>
    {
        private readonly BindableWithCurrent<T> current = new BindableWithCurrent<T>();

        public Bindable<T> Current
        {
            get => current.Current;
            set => current.Current = value;
        }

        [BackgroundDependencyLoader]
        private void load()
        {
            AutoSizeAxes = Axes.Both;

            AddInternal(new FillFlowContainer
            {
                AutoSizeAxes = Axes.Both,
                Direction = FillDirection.Horizontal,
                Spacing = new Vector2(20, 0),
                Children = new Drawable[]
                {
                    new OsuSpriteText
                    {
                        Alpha = LocalisableString.IsNullOrEmpty(Title) ? 0 : 1,
                        Anchor = Anchor.CentreLeft,
                        Origin = Anchor.CentreLeft,
                        Font = OsuFont.GetFont(size: 14, weight: FontWeight.Regular),
                        Text = Title,
                    },
                    CreateControl().With(c =>
                    {
                        c.Anchor = Anchor.CentreLeft;
                        c.Origin = Anchor.CentreLeft;
                        c.Current = current;
                    })
                }
            });
        }

        protected virtual LocalisableString Title => string.Empty;

        protected virtual ViewModeTabControl CreateControl() => new ViewModeTabControl();

        protected partial class ViewModeTabControl : OsuTabControl<T>
        {
            public ViewModeTabControl()
            {
                AutoSizeAxes = Axes.Both;
            }

            protected override Dropdown<T>? CreateDropdown() => null;

            protected override TabItem<T> CreateTabItem(T value) => new ViewModeTabItem(value);

            protected override bool AddEnumEntriesAutomatically => false;

            protected override TabFillFlowContainer CreateTabFlow() => new TabFillFlowContainer
            {
                AutoSizeAxes = Axes.Both,
                Direction = FillDirection.Horizontal
            };
        }

        protected partial class ViewModeTabItem : TabItem<T>, IHasTooltip
        {
            [Resolved]
            private OverlayColourProvider colourProvider { get; set; } = null!;

            private readonly Drawable sprite;

            private Sample selectSample = null!;

            public LocalisableString TooltipText => Value.GetLocalisableDescription();

            public ViewModeTabItem(T value, IconUsage? icon = null)
                : base(value)
            {
                Anchor = Anchor.Centre;
                Origin = Anchor.Centre;
                AutoSizeAxes = Axes.Both;

                if (icon != null)
                {
                    sprite = new SpriteIcon
                    {
                        Icon = icon.Value,
                        Size = new Vector2(11),
                        FillMode = FillMode.Fit,
                    };
                }
                else
                {
                    sprite = new OsuSpriteText
                    {
                        Text = Value.GetLocalisableDescription(),
                        Font = OsuFont.GetFont(size: 14, weight: FontWeight.Regular),
                    };
                }

                AddRange(new[]
                {
                    sprite.With(s =>
                    {
                        s.Anchor = Anchor.Centre;
                        s.Origin = Anchor.Centre;
                    }),
                    new HoverSounds(HoverSampleSet.TabSelect)
                });
            }

            [BackgroundDependencyLoader]
            private void load(AudioManager audio)
            {
                selectSample = audio.Samples.Get(@"UI/tabselect-select");
            }

            private void updateState() => sprite.Colour = Active.Value || IsHovered ? colourProvider.Light1 : Color4.White;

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
        }
    }
}
