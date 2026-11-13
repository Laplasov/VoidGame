using Void.Engine.Graphics;
using Void.Engine.Systems;
using VoidGame.Shaders;

namespace VoidGame.UI.UIElements;

public class ScrollView : UIElement<ScrollView>
{
    public ScrollView()
    {
        Size = new Vect2(1f, 1f);
        VerticalTool = new ScrollBar { Direction = StackDirection.Vertical };
        HorizontalTool = new ScrollBar { Direction = StackDirection.Horizontal };
    }

    public ScrollBar VerticalTool { get; set; }

    public Vect2 Offset { get; set; }

    public void ScrollTo(Vect2 offset) => Offset = offset;

    public void ScrollBy(Vect2 delta) => ScrollTo(Offset + delta);

    public void SetThumbFill(UiFill fill)
    {
        VerticalTool.Thumb.Fill = fill;
        HorizontalTool.Thumb.Fill = fill;
    }

    public void SetBarFill(UiFill fill)
    {
        VerticalTool.Fill = fill;
        HorizontalTool.Fill = fill;
    }

    public override bool Hoverable { get; set; } = false;

    public Vect2 ScrollSpace { get; set; }
    public bool AutoHeight { get; set; }

    public ScrollView SetAutoHeight(bool auto = true)
    {
        AutoHeight = auto;
        return this;
    }

    public ScrollBar HorizontalTool { get; set; }
    public bool ShowVerticalBar { get; set; } = false;
    public bool ShowHorizontalBar { get; set; } = false;

    public float BarThickness { get; set; } = 0.05f;

    public ScrollView SetBars(bool vertical = true, bool horizontal = false)
    {
        ShowVerticalBar = vertical;
        ShowHorizontalBar = horizontal;
        return this;
    }

    public override UIElement TargetUpdate(TargetPack mouse)
    {
        if (!Visible || Disabled)
            return null;
        bool isInside = mouse.IsInside(Bounds);

        var barHitV = ShowVerticalBar ? VerticalTool.TargetUpdate(mouse) : null;
        var barHitH = ShowHorizontalBar ? HorizontalTool.TargetUpdate(mouse) : null;

        if (VerticalTool.IsDragging)
        {
            float maxY = MathF.Max(0f, ScrollSpace.Y - Content.Height);
            ScrollTo(new Vect2(Offset.X, VerticalTool.Value * maxY));
        }
        if (HorizontalTool.IsDragging)
        {
            float maxX = MathF.Max(0f, ScrollSpace.X - Content.Width);
            ScrollTo(new Vect2(HorizontalTool.Value * maxX, Offset.Y));
        }

        if (!Content.Contains(mouse.ScaledPosition))
            return isInside && Hoverable ? this : null;

        // The bar is drawn on top of the content, so it gets the first chance
        return barHitV ?? barHitH ?? base.TargetUpdate(mouse);
    }

    public override void UpdateLayout(Rect2 parentContent)
    {
        Bounds = new Rect2(
            parentContent.X + Position.X * parentContent.Width,
            parentContent.Y + Position.Y * parentContent.Height,
            Size.X * parentContent.Width,
            Size.Y * parentContent.Height
        );

        Content = new Rect2(Bounds.X, Bounds.Y, Bounds.Width, Bounds.Height);

        if (AutoHeight)
        {
            float spaceX = ScrollSpace.X > 0 ? ScrollSpace.X : Content.Width;
            float maxH = 0f;
            foreach (var child in Children)
            {
                if (child == VerticalTool)
                    continue;
                float h = child.MeasureHeight(spaceX);
                if (h > maxH)
                    maxH = h;
            }
            ScrollSpace = new Vect2(spaceX, maxH);
        }

        float maxX = MathF.Max(0f, ScrollSpace.X - Content.Width);
        float maxY = MathF.Max(0f, ScrollSpace.Y - Content.Height);

        // Clamp the single source of truth
        Offset = new Vect2(
            MathF.Min(MathF.Max(0f, Offset.X), maxX),
            MathF.Min(MathF.Max(0f, Offset.Y), maxY)
        );

        float vThick = BarThickness;
        float hThick = Content.Height > 0 ? BarThickness * Content.Width / Content.Height : 0f;
        float vLength = ShowHorizontalBar ? 1f - hThick : 1f;
        float hLength = ShowVerticalBar ? 1f - vThick : 1f;

        VerticalTool.SetScrollState(maxY, Offset.Y);
        VerticalTool.VisibleRatio = ScrollSpace.Y > 0 ? Content.Height / ScrollSpace.Y : 1f;
        VerticalTool.SetSize(new Vect2(vThick, vLength)).SetPosition(new Vect2(1f - vThick, 0f));
        VerticalTool.UpdateLayout(Content);

        HorizontalTool.SetScrollState(maxX, Offset.X);
        HorizontalTool.VisibleRatio = ScrollSpace.X > 0 ? Content.Width / ScrollSpace.X : 1f;
        HorizontalTool.SetSize(new Vect2(hLength, hThick)).SetPosition(new Vect2(0f, 1f - hThick));
        HorizontalTool.UpdateLayout(Content);

        // Layout children
        var scrollSpace = new Rect2(
            Content.X - Offset.X,
            Content.Y - Offset.Y,
            ScrollSpace.X,
            ScrollSpace.Y
        );

        foreach (var child in Children)
        {
            if (child == VerticalTool)
                continue;
            child.UpdateLayout(scrollSpace);
        }
    }

    public override void ChildrenDraw(SpriteBatcher batcher, FrameTime frameTime)
    {
        Clips.Push(batcher, Content);
        foreach (var child in Children)
        {
            if (child == VerticalTool)
                continue;
            child.OnDraw(batcher, frameTime);
        }
        Clips.Pop(batcher);

        if (ShowVerticalBar)
            VerticalTool.OnDraw(batcher, frameTime);
        if (ShowHorizontalBar)
            HorizontalTool.OnDraw(batcher, frameTime);
    }
}
