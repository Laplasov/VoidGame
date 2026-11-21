using System.Collections;
using System.Diagnostics;
using Void.Engine;
using Void.Engine.Assets;
using Void.Engine.Assets.Loaders;
using Void.Engine.Assets.Loaders.Fonts;
using Void.Engine.Coroutines.Routines.Time;
using Void.Engine.Graphics;
using Void.Engine.Inputs.InputActions;
using Void.Engine.Inputs.Keyboards;
using Void.Engine.Inputs.Mouses;
using Void.Engine.Systems;
using VoidGame.Shaders;
using VoidGame.UI.UIElements;

namespace VoidGame.UI;

public class View : ViewBase
{
    private Panel _panel;
    private Panel _childPanel;

    private Panel _scrollTest;
    private ScrollView _scroller;

    private UiFill RedBoy;

    private GradientStep _sky = new GradientStep(Color.DarkGray, new Vect2(0, 1));

    private static Label CreateText() =>
        new Label(Label.Lorem)
            .SetAlign(TextAlignment.TopLeft)
            .SetWrap(TextWrapMode.Word)
            .SetScale(2.5f)
            .SetSnap(false)
            .SetPadding(2f)
            .SetClip(false);

    private Label _text = CreateText();
    private Label _scrollText = CreateText();

    private Bar _bar;

    public View()
    {
        RedBoy = Color.Red.ToFill().Add(_sky);

        var toggle = new Toggle(new Box(), new Box().SetFill(Color.Green));
        toggle.Flip();
        //
        _bar = new Bar(StackDirection.Horizontal)
            .SetMode(BarMode.Clip)
            .Add(new Box().SetFill(RedBoy), 0.3f)
            .Add(new Box().SetFill(Color.Black))
            .SetReversed();

        var volume = new ScrollBar { Direction = StackDirection.Horizontal, VisibleRatio = 0.1f };

        var grid = new Grid(rows: 6, columns: 6)
            .SetGap(2f)
            .SetPadding(3f)
            .Add(new Panel().AddChild(_text), row: 0, column: 0, rowSpan: 2, columnSpan: 2) // takes 4 cells
            .Add(new Panel(), row: 0, column: 2, columnSpan: 3)
            .Add(new Panel(), row: 1, column: 2, rowSpan: 2, columnSpan: 4)
            .Add(toggle, row: 3, column: 0, rowSpan: 1, columnSpan: 1)
            .Add(_bar, row: 3, column: 1, rowSpan: 1, columnSpan: 3)
            .Add(volume, row: 4, column: 1, rowSpan: 1, columnSpan: 3);

        _panel = new Panel()
            .SetSize(new Vect2(0.5f, 0.5f))
            .SetDock(Anchor.BottomCenter)
            .SetFills(Color.Blue, Color.Black, Color.Cyan, RedBoy);
        //_childPanel = new Panel().SetSize(new Vect2(0.5f, 0.5f)).SetDock(Anchor.MiddleCenter);

        //_panel.AddChild(_childPanel);
        _panel.AddChild(grid);

        _scroller = new ScrollView();

        _scrollTest = new Panel().SetSize(new Vect2(0.5f, 0.5f)).SetDock(Anchor.TopCenter);

        _scrollTest.AddChild(_scroller);

        _scroller.ScrollSpace = new Vect2(300f, 300f);
        var panelFoScroll = new Panel()
            .SetSize(new Vect2(1f, 1f))
            .SetFills(Color.Blue, Color.Black, Color.Cyan, RedBoy);
        _scroller.SetBars(vertical: true, horizontal: true);
        _scroller.AddChild(_scrollText);

        _panel.Index = new FocusIndex(FocusIndex.DefaultGroup, 1);
        _scrollTest.Index = new FocusIndex(FocusIndex.DefaultGroup, 2);
        
        _panel.Clickable = true;
        _scrollTest.Clickable = true;

        var imageBird = AssetManager.Instance.Load<Texture>("bird.png");
        var icon = Color.White.ToFill().SetImage(image: imageBird, mode: ScaleMode.Fit);

        //icon.Image.ImageSource = new Rect2(0, 0, 32f, 32f);
        icon.Image.FrameGrid = new Vect2(3, 4);
        icon.Image.EndFrame = icon.Image.FrameGrid;

        IconList.Add(icon.Image);

        var slot = new Box()
            .SetFill(icon)
            .SetImageSize(imageBird, scale: 0.3f)
            .SetSquareWidth(0.1f);
        slot.SetHoverable(true);
        slot.Clickable = true;
        slot.Markable = true;

        var menu = new UiStack(StackDirection.Vertical)
            .SetItemSize(0.1f)
            .SetGap(0f)
            .SetAlign(StackAlign.Center)
            .Add(new Panel().AddChild(new Label("New game")))
            .Add(new Panel().AddChild(new Label("Load")))
            .Add(new Panel().AddChild(new Label("Quit")), size: 0.3f);

        menu.Size = new Vect2(0.2f, 1f);
        menu.Hoverable = true;

        RootElement.AddChild(menu);
        RootElement.AddChild(_panel);
        RootElement.AddChild(_scrollTest);
        RootElement.AddChild(slot);
    }

    protected override void UpdateExtension(FrameTime frameTime)
    {
        var actions = InputAction.GetState();
        if (actions.IsJustPressed("Up"))
            FocusNext(1);
        if (actions.IsJustPressed("Down"))
            FocusNext(-1);
            
            
        _bar.SetValue(0, LimitDelta);
        
        Click(ClickTarget.Hovered, Target.IsMouseDown);
        Click(ClickTarget.Focused, actions.IsPressed("Space"));
    }
    
    protected override void Announce(UIElement element, TargetEnum state) 
    {
        Console.WriteLine($"[UI Event] {element.GetType().Name}{element.Index.Value} -> {state}");
        if(state == TargetEnum.Up)
            ToggleMarker(element);
    }
}
