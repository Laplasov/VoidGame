using Void.Engine.Systems;
using VoidGame.UI.UIElements;
using VoidGame.Shaders;
using Void.Engine.Assets.Loaders.Fonts;
using Void.Engine.Graphics;

namespace VoidGame.UI.Style;

public abstract record class StyleBase<TElement> where TElement : UIElement
{
    public required Vect2 Size;
    public Vect2 Position;
    public Anchor? Anchor = null;

    public virtual void SetValues(TElement element)
    {
        if(Anchor.HasValue)
            element.SetDock(Anchor.Value);
        else
            element.Position = Position;
        element.Size = Size;
    }
}

public record class StylePanel : StyleBase<Panel>
{
    public PanelFills Fills;
    public PanelProportions Prop;

    public override void SetValues(Panel element)
    {
        base.SetValues(element);
        element.Fills = Fills;
        element.Prop = Prop;
    }
}

public record class StyleBox : StyleBase<Box>
{
    public UiFill Fill;

    public override void SetValues(Box element)
    {
        base.SetValues(element);
        element.Fill = Fill;
    }
}

public record class StyleBar : StyleBase<Bar>
{
    public BarMode Mode;
    public bool Reversed;
    public bool SnapToPixels;

    public override void SetValues(Bar element)
    {
        base.SetValues(element);
        element.Mode = Mode;
        element.Reversed = Reversed;
        element.SnapToPixels = SnapToPixels;
    }
}

public record class StyleGrid : StyleBase<Grid>
{
    public float Gap;
    public bool SnapToPixels;
    public Vect4 Padding;

    public override void SetValues(Grid element)
    {
        base.SetValues(element);
        element.Gap = Gap;
        element.SnapToPixels = SnapToPixels;
        element.Padding = Padding;
    }
}

public record class StyleUiStack : StyleBase<UiStack>
{
    public StackAlign Align;
    public float ItemSize;
    public float Gap;
    public Vect4 Padding;
    public bool SnapToPixels;

    public override void SetValues(UiStack element)
    {
        base.SetValues(element);
        element.Align = Align;
        element.ItemSize = ItemSize;
        element.Gap = Gap;
        element.Padding = Padding;
        element.SnapToPixels = SnapToPixels;
    }
}

public record class StyleLabel : StyleBase<Label>
{
    public string Text;
    public Font Font;
    public Color Color;
    public TextAlignment Align;
    public TextWrapMode Wrap;
    public LabelSizing Sizing;
    public float Scale;
    public float RelativeSize;
    public float ScaleOffset;
    public bool SnapScale;
    public float MaxScale;
    public float MinScale;
    public bool Clip;
    public Vect4 Padding;

    public override void SetValues(Label element)
    {
        base.SetValues(element);
        element.Text = Text;
        element.Font = Font;
        element.Color = Color;
        element.Align = Align;
        element.Wrap = Wrap;
        element.Sizing = Sizing;
        element.Scale = Scale;
        element.RelativeSize = RelativeSize;
        element.ScaleOffset = ScaleOffset;
        element.SnapScale = SnapScale;
        element.MaxScale = MaxScale;
        element.MinScale = MinScale;
        element.Clip = Clip;
        element.Padding = Padding;
    }
}

public record class StyleScrollBar : StyleBase<ScrollBar>
{
    public UiFill Fill;
    public UiFill ThumbFill;
    public float VisibleRatio;
    public StackDirection Direction;
    public float MinThumbRatio;

    public override void SetValues(ScrollBar element)
    {
        base.SetValues(element);
        element.Fill = Fill;
        element.Thumb.Fill = ThumbFill;
        element.VisibleRatio = VisibleRatio;
        element.Direction = Direction;
        element.MinThumbRatio = MinThumbRatio;
    }
}

public record class StyleScrollView : StyleBase<ScrollView>
{
    public UiFill BarFill;
    public UiFill ThumbFill;
    public Vect2 ScrollSpace;
    public bool AutoHeight;
    public bool ShowVerticalBar;
    public bool ShowHorizontalBar;
    public float BarThickness;

    public override void SetValues(ScrollView element)
    {
        base.SetValues(element);
        element.SetBarFill(BarFill);
        element.SetThumbFill(ThumbFill);
        element.ScrollSpace = ScrollSpace;
        element.AutoHeight = AutoHeight;
        element.ShowVerticalBar = ShowVerticalBar;
        element.ShowHorizontalBar = ShowHorizontalBar;
        element.BarThickness = BarThickness;
    }
}