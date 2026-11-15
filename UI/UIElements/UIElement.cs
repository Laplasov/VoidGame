using Void.Engine.Graphics;
using Void.Engine.Systems;

namespace VoidGame.UI.UIElements;

public abstract class UIElement
{
    public UIElement Parent { get; private set; }

    private readonly ClipStack _ownClips = new();
    protected ClipStack Clips => Parent?.Clips ?? _ownClips;

    public virtual float MeasureHeight(float parentWidth) => -1f;

    public Vect2 Position { get; set; } = Vect2.Zero;
    public Vect2 Size { get; set; } = Vect2.Zero;
    public Rect2 Content { get; protected set; }
    public Rect2 Bounds { get; protected set; }

    public virtual bool Clickable { get; set; } = false;
    public virtual bool Hoverable { get; set; } = true;
    public virtual bool Visible { get; set; } = true;
    public virtual bool Disabled { get; set; } = false;

    protected List<UIElement> Children = new List<UIElement>();

    public int Index { get; set; } = -1;

    public void AddChild(UIElement child)
    {
        child.Parent = this;
        Children.Add(child);
    }

    public abstract void UpdateLayout(Rect2 parentContent);

    protected virtual void Draw(SpriteBatcher batcher, FrameTime frameTime) { }

    public void OnDraw(SpriteBatcher batcher, FrameTime frameTime)
    {
        if (Visible)
        {
            Draw(batcher, frameTime);
            ChildrenDraw(batcher, frameTime);
        }
    }

    public virtual void ChildrenDraw(SpriteBatcher batcher, FrameTime frameTime)
    {
        foreach (var child in Children)
        {
            child.OnDraw(batcher, frameTime);
        }
    }

    public virtual UIElement TargetUpdate(TargetPack mouse)
    {
        bool isInside = mouse.IsInside(Bounds);
        if (!isInside || !Visible || Disabled)
            return null;

        // Check children in REVERSE order (last added = drawn on top).
        // The first child that returns a hit is the topmost visual element.
        for (int i = Children.Count - 1; i >= 0; i--)
        {
            var hit = Children[i].TargetUpdate(mouse);
            if (hit != null)
                return hit; // A child was hit! Return it immediately.
        }

        return isInside && Hoverable ? this : null;
    }

    public UIElement FindByIndex(int index)
    {
        if (index < 0)
            return null;
        if (Index == index)
            return this;

        foreach (var child in Children)
        {
            var found = child.FindByIndex(index);
            if (found != null)
                return found;
        }
        return null;
    }

    public int MaxIndex()
    {
        int max = Index;
        foreach (var child in Children)
            max = Math.Max(max, child.MaxIndex());
        return max;
    }

    public virtual UIElement HitTest(Vect2 mousePos)
    {
        if (!Visible || Disabled)
            return null;

        bool isInside =
            mousePos.X >= Bounds.X
            && mousePos.X <= Bounds.X + Bounds.Width
            && mousePos.Y >= Bounds.Y
            && mousePos.Y <= Bounds.Y + Bounds.Height;

        if (!isInside)
            return null;

        // Check children in REVERSE order (topmost first)
        for (int i = Children.Count - 1; i >= 0; i--)
        {
            var hit = Children[i].HitTest(mousePos);
            if (hit != null)
                return hit;
        }

        return Clickable ? this : null;
    }

    protected Vect2 CheckPercentage(Vect2 percentage)
    {
        if (percentage.X > 1.0f)
            percentage.X = 1.0f;
        if (percentage.Y > 1.0f)
            percentage.Y = 1.0f;
        if (percentage.X < 0.0f)
            percentage.X = 0.0f;
        if (percentage.Y < 0.0f)
            percentage.Y = 0.0f;
        return percentage;
    }
}

public abstract class UIElement<T> : UIElement
    where T : UIElement<T>
{
    public T SetPosition(Vect2 position)
    {
        Position = position; //CheckPercentage(position);
        return (T)this;
    }

    public T SetSize(Vect2 percentage)
    {
        Size = CheckPercentage(percentage);
        return (T)this;
    }

    public new T AddChild(UIElement child)
    {
        base.AddChild(child);
        return (T)this;
    }

    public T SetHoverable(bool hoverable = true)
    {
        Hoverable = hoverable;
        return (T)this;
    }
}
