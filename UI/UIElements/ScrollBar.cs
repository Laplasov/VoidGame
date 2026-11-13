using Void.Engine.Systems;

namespace VoidGame.UI.UIElements;

public class ScrollBar : Box
{
    public Box Thumb { get; set; } = new Box();
    public float VisibleRatio { get; set; } = 0.2f;
    public StackDirection Direction { get; set; } = StackDirection.Vertical;
    public float MinThumbRatio { get; set; } = 0.1f;
    public bool IsDragging { get; private set; }

    private float _grab;

    public float Value { get; private set; }

    public void SetValue(float value) => Value = Math.Clamp(value, 0f, 1f);

    public void SetScrollState(float maxScroll, float currentOffset) =>
        SetValue(maxScroll > 0 ? currentOffset / maxScroll : 0f);

    public ScrollBar()
    {
        AddChild(Thumb);
        Fill = Color.Black;
    }

    public override void UpdateLayout(Rect2 parentContent)
    {
        base.UpdateLayout(parentContent);

        bool horizontal = Direction == StackDirection.Horizontal;

        float trackLength = horizontal ? Bounds.Width : Bounds.Height;
        float thumbLength = trackLength * VisibleRatio;

        if (thumbLength > trackLength)
            thumbLength = trackLength;
        if (thumbLength < trackLength * MinThumbRatio)
            thumbLength = trackLength * MinThumbRatio;

        float maxTravel = trackLength - thumbLength;

        float thumbStart = maxTravel * Value;

        Thumb.SetBounds(
            horizontal
                ? new Rect2(Bounds.X + thumbStart, Bounds.Y, thumbLength, Bounds.Height)
                : new Rect2(Bounds.X, Bounds.Y + thumbStart, Bounds.Width, thumbLength)
        );
        Thumb.SetContent(Thumb.Bounds);
    }

    public override UIElement TargetUpdate(TargetPack mouse)
    {
        if (!mouse.IsMouseDown)
            IsDragging = false;

        bool horizontal = Direction == StackDirection.Horizontal;
        Vect2 pos = mouse.ScaledPosition;

        if (!IsDragging && mouse.IsMouseDown && mouse.IsInside(Thumb.Bounds))
        {
            IsDragging = true;
            _grab = horizontal ? pos.X - Thumb.Bounds.X : pos.Y - Thumb.Bounds.Y;
        }

        if (IsDragging)
        {
            float trackStart = horizontal ? Bounds.X : Bounds.Y;
            float trackLength = horizontal ? Bounds.Width : Bounds.Height;
            float thumbLength = horizontal ? Thumb.Bounds.Width : Thumb.Bounds.Height;
            float maxTravel = trackLength - thumbLength;

            // The thumb's start follows the mouse, keeping the grab point under the cursor
            float thumbStart = (horizontal ? pos.X : pos.Y) - _grab - trackStart;
            SetValue(maxTravel > 0 ? thumbStart / maxTravel : 0f);
        }

        return base.TargetUpdate(mouse);
    }
}
