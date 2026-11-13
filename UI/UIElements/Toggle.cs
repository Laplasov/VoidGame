using Void.Engine.Graphics;
using Void.Engine.Systems;

namespace VoidGame.UI.UIElements;

public class Toggle : UIElement<Toggle>
{
    public Toggle(UIElement back, UIElement front)
    {
        Size = new Vect2(1f, 1f);
        Hoverable = false;

        Back = back;
        Front = front;

        if (Back.Size == Vect2.Zero)
            Back.Size = new Vect2(1f, 1f);
        if (Front.Size == Vect2.Zero)
            Front.Size = new Vect2(1f, 1f);

        Front.Visible = false;

        AddChild(Back);
        AddChild(Front);
    }

    public UIElement Back { get; }
    public UIElement Front { get; }
    public bool IsOn { get; private set; }

    public Toggle SetOn(bool on = true)
    {
        IsOn = on;
        Front.Visible = on;
        return this;
    }

    public void Flip() => SetOn(!IsOn);

    public override void UpdateLayout(Rect2 parentContent)
    {
        Bounds = new Rect2(
            parentContent.X + Position.X * parentContent.Width,
            parentContent.Y + Position.Y * parentContent.Height,
            Size.X * parentContent.Width,
            Size.Y * parentContent.Height
        );
        Content = Bounds;

        Back.UpdateLayout(Content);
        Front.UpdateLayout(Content);
    }
}
