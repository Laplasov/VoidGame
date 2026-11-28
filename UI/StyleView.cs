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
using VoidGame.UI.Style;

namespace VoidGame.UI;

public class StyleView : ViewBase
{
    StylePanel normalStyle;
    Panel panel;
    public StyleView()
    {
        normalStyle = new StylePanel 
        { 
            Size = new Vect2(0.5f, 0.5f),
            Anchor = Anchor.BottomCenter,
            Fills = new PanelFills 
            { 
                ShadowColor = Color.Blue,
                BorderColor = Color.Black, 
                PaddingColor = Color.Cyan,
                ContentColor = Color.Green  
            },
            
            Prop = new PanelProportions 
            { 
                BorderWidth = 1f,
                PaddingWidth = 2f,
                ShadowSize = 0f,
                ShadowOffset = new(2, 2),
                RoundedCorners = new(0f, 0f, 0f, 0f),
            }
        };

    // 2. Create the StyleSet, using 'with' to copy and modify for Hovered!
        var panelStyles = new StyleSet<Panel>
        {
            Normal = normalStyle,
            Hovered = normalStyle with 
            { 
                Anchor = Anchor.BottomLeft,
                Fills = new PanelFills 
                { 
                ShadowColor = Color.White,
                BorderColor = Color.White, 
                PaddingColor = Color.White,
                ContentColor = Color.White
                }
            },
            Pressed = normalStyle with 
            { 
                Anchor = Anchor.BottomLeft,
                Fills = new PanelFills 
                { 
                ShadowColor = Color.Green,
                BorderColor = Color.Green, 
                PaddingColor = Color.Green,
                ContentColor = Color.Green 
                }
            },
            Focused = normalStyle with 
            { 
                Anchor = Anchor.BottomRight,
                Fills = new PanelFills 
                { 
                ShadowColor = Color.Coral,
                BorderColor = Color.Coral, 
                PaddingColor = Color.Coral,
                ContentColor = Color.Coral 
                }
            },
        };
        
    panel = new Panel()
        .SetFills(Color.Blue, Color.Black, Color.Cyan, Color.Green).SetIndex(1); 

    panel.Styles = panelStyles; // Assign the style set!
    panel.Clickable = true;
    
    RootElement.AddChild(panel);
        
    }
     protected override void UpdateExtension(FrameTime frameTime)
    {
        var actions = InputAction.GetState();
        Click(ClickTarget.Hovered, Target.IsMouseDown);
        Click(ClickTarget.Focused, actions.IsPressed("Space"));

        if (actions.IsJustPressed("Up"))
            FocusNext(1);
        if (actions.IsJustPressed("Down"))
            FocusNext(-1);
    }
    

}