using Void.Engine.Graphics;
using Void.Engine.Systems;

namespace VoidGame.UI.UIElements;

public enum StackDirection
{
    Vertical,
    Horizontal,
}

public enum StackAlign
{
    Start,
    Center,
    End,
}

public class UiStack : UIElement<UiStack>
{
    // Only items with their own size are stored here. Everything else uses ItemSize.
    private readonly Dictionary<UIElement, float> _sizes = [];

    public UiStack(StackDirection direction = StackDirection.Vertical)
    {
        Direction = direction;
        Size = new Vect2(1f, 1f);
    }

    public override bool Hoverable { get; set; } = false;

    public StackDirection Direction { get; }

    /// <summary>Where the group sits when the items don't fill the whole stack.</summary>
    public StackAlign Align { get; set; } = StackAlign.Start;

    /// <summary>Length of one item as a fraction of the stack's Content (0.2 = 20%). Height if vertical, width if horizontal.</summary>
    public float ItemSize { get; set; } = 0.2f;

    public float Gap { get; set; }

    public Vect4 Padding { get; set; }

    /// <summary>Round the starting position to whole pixels. Keeps pixel art crisp.</summary>
    public bool SnapToPixels { get; set; } = true;

    public UiStack SetItemSize(float size)
    {
        ItemSize = size;
        return this;
    }

    public UiStack SetGap(float gap)
    {
        Gap = gap;
        return this;
    }

    public UiStack SetAlign(StackAlign align)
    {
        Align = align;
        return this;
    }

    public UiStack SetPadding(float padding)
    {
        Padding = new Vect4(padding, padding, padding, padding);
        return this;
    }

    public UiStack SetPadding(float x, float y, float z, float w)
    {
        Padding = new Vect4(x, y, z, w);
        return this;
    }

    // ---- Adding / removing ----

    /// <summary>Add an item at the end. size > 0 gives this item its own length instead of ItemSize.</summary>
    public UiStack Add(UIElement child, float size = 0f)
    {
        // The item fills its slot. Zero would make it invisible.
        if (child.Size == Vect2.Zero)
            child.Size = new Vect2(1f, 1f);

        if (size > 0f)
            _sizes[child] = size;

        base.AddChild(child); // sets Parent and adds to Children
        return this;
    }

    /// <summary>Same as Add(child), so the generic AddChild keeps working.</summary>
    public new UiStack AddChild(UIElement child) => Add(child);

    public bool Remove(UIElement child)
    {
        _sizes.Remove(child);
        return Children.Remove(child);
    }

    private float SizeOf(UIElement child) => _sizes.GetValueOrDefault(child, ItemSize);

    private float LengthOf(UIElement child, float main)
    {
        float length = SizeOf(child) * main;
        return SnapToPixels ? MathF.Round(length) : length;
    }

    private float TotalLength(float main)
    {
        float total = 0f;
        foreach (var child in Children)
            total += LengthOf(child, main);

        return total + Gap * Math.Max(0, Children.Count - 1);
    }

    public override void UpdateLayout(Rect2 parentContent)
    {
        Bounds = new Rect2(
            parentContent.X + Position.X * parentContent.Width,
            parentContent.Y + Position.Y * parentContent.Height,
            Size.X * parentContent.Width,
            Size.Y * parentContent.Height
        );
        Content = new Rect2(
            Bounds.X + Padding.X,
            Bounds.Y + Padding.Y,
            Bounds.Width - Padding.X - Padding.Z,
            Bounds.Height - Padding.Y - Padding.W
        );

        bool vertical = Direction == StackDirection.Vertical;
        float main = vertical ? Content.Height : Content.Width;
        float free = main - TotalLength(main);

        // Where the first item starts, measured from the start of the Content
        float cursor = Align switch
        {
            StackAlign.Center => free / 2f,
            StackAlign.End => free,
            _ => 0f,
        };
        cursor = MathF.Max(0f, cursor); // too many items: start at the beginning, overflow at the end
        if (SnapToPixels)
            cursor = MathF.Round(cursor);

        foreach (var child in Children)
        {
            float size = LengthOf(child, main);

            child.UpdateLayout(
                vertical
                    ? new Rect2(Content.X, Content.Y + cursor, Content.Width, size)
                    : new Rect2(Content.X + cursor, Content.Y, size, Content.Height)
            );

            cursor += size + Gap;
        }
    }
}
