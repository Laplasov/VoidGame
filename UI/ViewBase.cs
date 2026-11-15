using Void.Engine;
using Void.Engine.Graphics;
using Void.Engine.Inputs.Mouses;
using Void.Engine.Systems;
using VoidGame.Shaders;
using VoidGame.UI.UIElements;

namespace VoidGame.UI;

public enum TargetEnum
{
    MouseDown,
    MouseUp,
    Focused,
    Unfocused,
    Hovered,
    Unhovered,
}

public class ViewBase
{
    protected TargetBox HoverBoxElement = new TargetBox().SetFill(Color.Yellow).SetOutlineSize(2f);
    protected TargetBox FocusBoxElement = new TargetBox().SetFill(Color.Green).SetOutlineSize(2f);
    protected TargetBox ClickBoxElement = new TargetBox().SetFill(Color.Red).SetOutlineSize(2f);

    protected bool IsHoverBoxActive = true;
    protected bool IsFocusBoxActive = true;
    protected bool IsClickBoxActive = true;

    protected UIElement HoveredElement { get; private set; }
    protected UIElement FocusedElement { get; private set; }
    protected UIElement PressedElement { get; private set; }

    protected Root RootElement = new Root();

    protected float LimitDelta = 0f;
    protected float Delta = 0f;

    protected int CurrentFocusIndex = 0;
    protected int CurrentRootFocusIndex = 0;

    protected List<UiIcon> IconList = new List<UiIcon>();

    protected ViewBase() { }

    public virtual void OnEnter() { }

    protected virtual void DeltaUpdate(FrameTime frameTime)
    {
        LimitDelta += frameTime.DeltaTime * 1.0f;
        if (LimitDelta >= 1f)
            LimitDelta = 0f;
        Delta += frameTime.DeltaTime * 1.0f;
    }

    private void Swap(UIElement old, UIElement next, TargetEnum leave, TargetEnum enter)
    {
        if (old != null)
            Announce(old, leave);
        if (next != null)
            Announce(next, enter);
    }

    protected virtual void Announce(UIElement element, TargetEnum state) { }

    public virtual void OnUpdate(FrameTime frameTime)
    {
        DeltaUpdate(frameTime);
        MouseState state = Mouse.GetState();
        TargetPack mouse = new TargetPack(Mouse.GetState());
        var viewport = GameSettings.Instance.Viewport;
        var window = GameSettings.Instance.Window;
        var rootRect = new Rect2(0, 0, viewport.X, viewport.Y);

        RootElement.UpdateLayout(rootRect);

        // Manage hover on elements
        var hoverElement = RootElement.TargetUpdate(mouse);
        if (HoveredElement != hoverElement)
        {
            var old = HoveredElement;
            HoveredElement = hoverElement;
            HoverBoxElement.Target = hoverElement;
            Swap(old, hoverElement, TargetEnum.Unhovered, TargetEnum.Hovered);
        }

        if (CurrentFocusIndex < CurrentRootFocusIndex)
        {
            CurrentFocusIndex = RootElement.MaxIndex();
            if (CurrentFocusIndex < CurrentRootFocusIndex)
                CurrentFocusIndex = CurrentRootFocusIndex;
        }

        var focusedElement = RootElement.FindByIndex(CurrentFocusIndex);
        if (FocusedElement != focusedElement)
        {
            var old = FocusedElement;
            FocusedElement = focusedElement;
            FocusBoxElement.Target = focusedElement;
            Swap(old, focusedElement, TargetEnum.Unfocused, TargetEnum.Focused);
        }
        if (FocusedElement == null)
            CurrentFocusIndex = CurrentRootFocusIndex;

        if ((mouse.IsMouseDown || mouse.IsRightMouseDown) && PressedElement == null)
        {
            var newPressed = RootElement.HitTest(mouse.ScaledPosition);
            if (PressedElement != newPressed)
            {
                var old = PressedElement;
                PressedElement = newPressed;
                ClickBoxElement.Target = PressedElement;
                Swap(old, newPressed, TargetEnum.MouseUp, TargetEnum.MouseDown);
            }
        }
        if (!mouse.IsMouseDown && !mouse.IsRightMouseDown && PressedElement != null)
        {
            var old = PressedElement;
            PressedElement = null;
            ClickBoxElement.Target = PressedElement;
            Swap(old, null, TargetEnum.MouseUp, TargetEnum.MouseDown);
        }

        foreach (UiIcon icon in IconList)
            icon.Update(frameTime);

        UpdateExtension(frameTime);
    }

    protected virtual void UpdateExtension(FrameTime frameTime) { }

    public virtual void OnDraw(SpriteBatcher batcher, FrameTime frameTime)
    {
        RootElement.OnDraw(batcher, frameTime);
        if (IsHoverBoxActive && HoveredElement != null)
            HoverBoxElement.OnDraw(batcher, frameTime);
        if (IsFocusBoxActive && FocusedElement != null)
            FocusBoxElement.OnDraw(batcher, frameTime);
        if (IsClickBoxActive && PressedElement != null)
            ClickBoxElement.OnDraw(batcher, frameTime);
    }
}
