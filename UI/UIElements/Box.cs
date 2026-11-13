using Void.Engine;
using Void.Engine.Assets.Loaders;
using Void.Engine.Graphics;
using Void.Engine.Systems;
using VoidGame.Shaders;

namespace VoidGame.UI.UIElements;

public class Box : UIElement<Box>
{
    public UiFill Fill { get; set; } = Color.White;

    public override bool Hoverable { get; set; } = false;

    public Box SetFill(UiFill fill)
    {
        Fill = fill;
        return this;
    }

    public void SetBounds(Rect2 bounds) => Bounds = bounds;

    public void SetContent(Rect2 content) => Content = content;

    public Box SetImageSize(Texture image, float scale = 1f)
    {
        var viewport = GameSettings.Instance.Viewport;
        Size = new Vect2(
            (image.Bounds.Width * scale) / viewport.X,
            (image.Bounds.Height * scale) / viewport.Y
        );

        return this;
    }

    public Box SetSquareWidth(float widthFraction)
    {
        var viewport = GameSettings.Instance.Viewport;
        float heightFraction = widthFraction * (viewport.X / viewport.Y);

        Size = new Vect2(widthFraction, heightFraction);
        return this;
    }

    public override void UpdateLayout(Rect2 parentContent)
    {
        float w = Size.X * parentContent.Width;
        float h = Size.Y * parentContent.Height;
        float x = parentContent.X + Position.X * parentContent.Width;
        float y = parentContent.Y + Position.Y * parentContent.Height;

        Bounds = new Rect2(x, y, w, h);
        Content = Bounds; // A simple box has no padding/border

        foreach (var child in Children)
            child.UpdateLayout(Content);
    }

    protected override void Draw(SpriteBatcher batcher, FrameTime frameTime)
    {
        FillRect(batcher, Bounds, Fill);
    }

    protected static void FillRect(SpriteBatcher batcher, Rect2 rect, UiFill fill)
    {
        if (rect.Width <= 0 || rect.Height <= 0)
            return;

        var shader = FillPrograms.For(fill);

        batcher.SetShader(shader);
        shader.SetUniform("uCutRect", new Vect4(0, 0, 0, 0));
        shader.SetUniform("uCutRadii", new Vect4(0, 0, 0, 0));
        shader.SetUniform("uRect", new Vect4(rect.X, rect.Y, rect.Width, rect.Height));
        shader.SetUniform("uCornerRadii", fill.RoundedCorners ?? new Vect4(0, 0, 0, 0));

        FillPrograms.Apply(fill, shader);

        batcher.DrawBypassAtlas(fill.Image.GetTexture, rect, fill.Image.GetSource, fill.Color);

        batcher.Flush();
        batcher.ClearShader();
    }
}
