using Void.Engine.Graphics;
using Void.Engine.Systems;

namespace VoidGame.UI.UIElements;

public enum BarMode
{
    /// <summary>The element is laid out in its own slot and resized with it.</summary>
    Stretch,

    /// <summary>The element is laid out over the whole bar and only its slot is visible.</summary>
    Clip,
}

public class Bar : UIElement<Bar>
{
    private sealed class Layer
    {
        public UIElement Element;
        public float Value;
        public BarMode? Mode; // null = use the bar's mode
        public Rect2 Slot; // set during layout
    }

    private readonly List<Layer> _layers = [];

    public Bar(StackDirection direction = StackDirection.Horizontal)
    {
        Direction = direction;
        Size = new Vect2(1f, 1f);
        Hoverable = false;
    }

    public StackDirection Direction { get; set; }

    /// <summary>Mode for layers that don't set their own.</summary>
    public BarMode Mode { get; set; } = BarMode.Stretch;

    /// <summary>Start from the right (horizontal) or the bottom (vertical) instead of the left or top.</summary>
    public bool Reversed { get; set; }

    /// <summary>Round slot edges to whole pixels. Edges are rounded, not sizes, so layers never leave gaps.</summary>
    public bool SnapToPixels { get; set; } = true;

    public Bar SetMode(BarMode mode)
    {
        Mode = mode;
        return this;
    }

    public Bar SetReversed(bool reversed = true)
    {
        Reversed = reversed;
        return this;
    }

    /// <summary>
    /// Add a layer after the previous ones. value is the fraction of the bar it takes (0.5 = half).
    /// The last layer takes what is left, so its value is ignored.
    /// </summary>
    public Bar Add(UIElement element, float value = 0f, BarMode? mode = null)
    {
        if (element.Size == Vect2.Zero)
            element.Size = new Vect2(1f, 1f);

        _layers.Add(
            new Layer
            {
                Element = element,
                Value = value,
                Mode = mode,
            }
        );
        base.AddChild(element); // sets Parent
        return this;
    }

    public new Bar AddChild(UIElement element) => Add(element);

    public Bar SetValue(int index, float value)
    {
        _layers[index].Value = value;
        return this;
    }

    public float GetValue(int index) => _layers[index].Value;

    public override void UpdateLayout(Rect2 parentContent)
    {
        Bounds = new Rect2(
            parentContent.X + Position.X * parentContent.Width,
            parentContent.Y + Position.Y * parentContent.Height,
            Size.X * parentContent.Width,
            Size.Y * parentContent.Height
        );
        Content = Bounds;

        bool horizontal = Direction == StackDirection.Horizontal;
        float length = horizontal ? Content.Width : Content.Height;

        float used = 0f; // fraction of the bar already given out
        for (int i = 0; i < _layers.Count; i++)
        {
            var layer = _layers[i];
            bool last = i == _layers.Count - 1;

            // A layer can't take more than what is left. The last one takes all of it.
            float end = last ? 1f : used + MathF.Min(Math.Clamp(layer.Value, 0f, 1f), 1f - used);
            float from = Edge(used, length);
            float to = Edge(end, length);
            used = end;

            // Position along the bar. Reversed counts from the far end.
            float start = Reversed ? length - to : from;
            layer.Slot = horizontal
                ? new Rect2(Content.X + start, Content.Y, to - from, Content.Height)
                : new Rect2(Content.X, Content.Y + start, Content.Width, to - from);

            bool clip = (layer.Mode ?? Mode) == BarMode.Clip;
            layer.Element.UpdateLayout(clip ? Content : layer.Slot);
        }
    }

    private float Edge(float fraction, float length)
    {
        float edge = fraction * length;
        return SnapToPixels ? MathF.Round(edge) : edge;
    }

    public override void ChildrenDraw(SpriteBatcher batcher, FrameTime frameTime)
    {
        foreach (var layer in _layers)
        {
            if (layer.Slot.Width <= 0 || layer.Slot.Height <= 0)
                continue; // empty slot, nothing to show

            if ((layer.Mode ?? Mode) == BarMode.Clip)
            {
                Clips.Push(batcher, layer.Slot);
                layer.Element.OnDraw(batcher, frameTime);
                Clips.Pop(batcher);
            }
            else
            {
                layer.Element.OnDraw(batcher, frameTime);
            }
        }
    }
}
