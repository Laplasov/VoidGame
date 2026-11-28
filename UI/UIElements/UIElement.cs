using Void.Engine.Graphics;
using Void.Engine.Systems;
using VoidGame.UI.Style;

namespace VoidGame.UI.UIElements;

public enum Anchor
{
    TopLeft,
    TopCenter,
    TopRight,
    MiddleLeft,
    MiddleCenter,
    MiddleRight,
    BottomLeft,
    BottomCenter,
    BottomRight,
}

public abstract class UIElement
{
    public UIElement Parent { get; private set; }

    private readonly ClipStack _ownClips = new();
    protected ClipStack Clips => Parent?.Clips ?? _ownClips;
    
    public abstract void ApplyState(UiState state);
    
    public virtual void SetStyleFlag(UiState flag, bool on) { }

    public virtual float MeasureHeight(float parentWidth) => -1f;
    
    public Vect2 Position { get; set; } = Vect2.Zero;
    public Vect2 Size { get; set; } = Vect2.Zero;
    public Rect2 Content { get; protected set; }
    public Rect2 Bounds { get; protected set; }

    public virtual bool Clickable { get; set; } = false;
    public virtual bool Hoverable { get; set; } = true;
    public virtual bool Visible { get; set; } = true;
    public virtual bool Disabled { get; set; } = false;
    public virtual bool Markable { get; set; } = false;
    
    public virtual bool IsMarked => MarkerBox != null;
    public TargetBox MarkerBox = null;
    private bool _isMarkBoxActive;
    
    public Rect2? HoverLock { get; set; }
    public Rect2 ActiveHitRect => HoverLock ?? Bounds;
    
    protected List<UIElement> Children = new List<UIElement>();
    public FocusIndex Index { get; set; } = FocusIndex.None;
    
    public virtual void RefreshAllStyles()
    {
        foreach (var child in Children)
            child.RefreshAllStyles();
    }
    
    public void SetDock(Anchor anchor)
    {
        float x = anchor switch
        {
            Anchor.TopLeft or Anchor.MiddleLeft or Anchor.BottomLeft => 0f,
            Anchor.TopCenter or Anchor.MiddleCenter or Anchor.BottomCenter => 0.5f - Size.X / 2f,
            Anchor.TopRight or Anchor.MiddleRight or Anchor.BottomRight => 1f - Size.X,
            _ => 0f,
        };

        float y = anchor switch
        {
            Anchor.TopLeft or Anchor.TopCenter or Anchor.TopRight => 0f,
            Anchor.MiddleLeft or Anchor.MiddleCenter or Anchor.MiddleRight => 0.5f - Size.Y / 2f,
            Anchor.BottomLeft or Anchor.BottomCenter or Anchor.BottomRight => 1f - Size.Y,
            _ => 0f,
        };

        Position = new Vect2(x, y);
    }
    
    public void Mark(TargetBox marker)
    {
        if (!Markable && _isMarkBoxActive) return;
        marker.SetTarget(this);
        MarkerBox = marker;
    }
    
    public void Unmark() 
    {
        if (!Markable && _isMarkBoxActive) return;
        MarkerBox = null;
    }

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
            if (Markable && IsMarked && _isMarkBoxActive)
                MarkerBox.OnDraw(batcher, frameTime);
        }
    }

    public virtual void ChildrenDraw(SpriteBatcher batcher, FrameTime frameTime)
    {
        foreach (var child in Children)
        {
            child.OnDraw(batcher, frameTime);
        }
    }

    public virtual UIElement TargetUpdate(TargetPack pack)
    {
        _isMarkBoxActive = pack.IsMarkerBoxActive;
        bool isInside = pack.IsInside(ActiveHitRect);
        if (!isInside || !Visible || Disabled)
            return null;

        // Check children in REVERSE order (last added = drawn on top).
        // The first child that returns a hit is the topmost visual element.
        for (int i = Children.Count - 1; i >= 0; i--)
        {
            var hit = Children[i].TargetUpdate(pack);
            if (hit != null)
                return hit; // A child was hit! Return it immediately.
        }

        return isInside && Hoverable ? this : null;
    }

    public UIElement FindByIndex(string group, int index)
    {
        if (index < 0 || !Visible || Disabled)
            return null;

        if (Index.Group == group && Index.Value == index)
            return this;

        foreach (var child in Children)
        {
            var found = child.FindByIndex(group, index);
            if (found != null)
                return found;
        }
        return null;
    }

    public int MaxIndex(string group)
    {
        if (!Visible || Disabled)
            return -1;

        int max = Index.Group == group ? Index.Value : -1;
        foreach (var child in Children)
            max = Math.Max(max, child.MaxIndex(group));
        return max;
    }

    public virtual UIElement HitTest(Vect2 mousePos)
    {
        if (!Visible || Disabled)
            return null;

        bool isInside =
            mousePos.X >= ActiveHitRect.X
            && mousePos.X <= ActiveHitRect.X + ActiveHitRect.Width
            && mousePos.Y >= ActiveHitRect.Y
            && mousePos.Y <= ActiveHitRect.Y + ActiveHitRect.Height;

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
    private StyleSet<T> _styles;

    public StyleSet<T> Styles
    {
        get => _styles;
        init
        {
            _styles = value;
            value?.Refresh((T)this); 
        }
    }
    
    public override void RefreshAllStyles()
    {
        Styles?.Refresh((T)this);
        base.RefreshAllStyles();
    }

    public override void ApplyState(UiState state) => Styles?.SetState((T)this, state);
    public override void SetStyleFlag(UiState flag, bool on) => Styles?.SetFlag((T)this, flag, on);
    
    new public T SetDock(Anchor anchor)
    {
        base.SetDock(anchor);
        return (T)this;
    }
    
    public T SetPosition(Vect2 position)
    {
        Position = position; 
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

    public T SetIndex(int value) => SetIndex(FocusIndex.DefaultGroup, value);

    public T SetIndex(string group, int value)
    {
        Index = new FocusIndex(group, value);
        return (T)this;
    }

}
