using UnityEngine;
namespace Aquarius.Prototype
{
    // Shared lightweight IMGUI presentation for narrative and non-blocking spirit hints.
    public sealed class AdventureDialoguePresentation
    {
        GUIStyle bodyStyle,speakerStyle,controlsStyle;
        string cachedLine,speaker,body;
        readonly GUIContent bodyContent=new GUIContent();
        static readonly Color Fill=new Color(.025f,.035f,.05f,.83f);
        public static Rect ControlsRect(Vector2 screen)
        {
            float margin=Mathf.Clamp(screen.x*.025f,12,32),width=Mathf.Min(244,screen.x*.4f);
            return new Rect(screen.x-margin-width,(screen.y-64)*.5f,width,64);
        }
        public static Rect DialogueRect(Vector2 screen,float height)
        {
            float margin=Mathf.Clamp(screen.x*.025f,12,32),width=Mathf.Min(840,screen.x-margin*2);
            return new Rect((screen.x-width)*.5f,screen.y-margin-height,width,height);
        }
        void Styles(int requestedFont)
        {
            if(bodyStyle==null)
            {
                bodyStyle=new GUIStyle(GUI.skin.label){wordWrap=true,alignment=TextAnchor.UpperLeft,richText=false,normal={textColor=new Color(.96f,.97f,1)}};
                speakerStyle=new GUIStyle(bodyStyle){fontStyle=FontStyle.Bold,normal={textColor=new Color(.48f,.8f,.95f)}};
                controlsStyle=new GUIStyle(bodyStyle){alignment=TextAnchor.MiddleLeft,wordWrap=false};
            }
            bodyStyle.fontSize=Mathf.Clamp(Mathf.RoundToInt(requestedFont*Mathf.Min(1,Screen.height/720f)),14,requestedFont);
            speakerStyle.fontSize=Mathf.Max(12,bodyStyle.fontSize-3);controlsStyle.fontSize=Mathf.Clamp(bodyStyle.fontSize-4,12,18);
        }
        public void Draw(string line,bool blocking,int requestedFont=24,string continueLabel=null)
        {
            if(string.IsNullOrEmpty(line))return;Styles(requestedFont);
            if(line!=cachedLine)
            {
                cachedLine=line;int separator=line.IndexOf(':');speaker=separator>0?line.Substring(0,separator):null;
                body=separator>0?line.Substring(separator+1).TrimStart():line;bodyContent.text=body;
            }
            var screen=new Vector2(Screen.width,Screen.height);float padding=Mathf.Clamp(screen.y*.027f,12,24);
            Rect box=DialogueRect(screen,100);float innerWidth=box.width-padding*2;
            float nameHeight=string.IsNullOrEmpty(speaker)?0:speakerStyle.lineHeight+7;
            float height=bodyStyle.CalcHeight(bodyContent,innerWidth)+nameHeight+padding*2;
            // Fit short displays below the centered controls; no text/control overlap.
            float available=screen.y-Mathf.Clamp(screen.x*.025f,12,32)-ControlsRect(screen).yMax-8;
            while(height>available&&bodyStyle.fontSize>12)
            {bodyStyle.fontSize--;speakerStyle.fontSize=Mathf.Max(11,bodyStyle.fontSize-3);nameHeight=string.IsNullOrEmpty(speaker)?0:speakerStyle.lineHeight+7;height=bodyStyle.CalcHeight(bodyContent,innerWidth)+nameHeight+padding*2;}
            box=DialogueRect(screen,height);Background(box,Fill);
            if(nameHeight>0)GUI.Label(new Rect(box.x+padding,box.y+padding,innerWidth,nameHeight),speaker,speakerStyle);
            GUI.Label(new Rect(box.x+padding,box.y+padding+nameHeight,innerWidth,height-nameHeight-padding*2+2),body,bodyStyle);
            if(blocking)DrawControls(requestedFont,continueLabel);
        }
        public void DrawControls(int requestedFont=24,string continueLabel=null)
        {
            Styles(requestedFont);Rect box=ControlsRect(new Vector2(Screen.width,Screen.height));Background(box,new Color(.025f,.035f,.05f,.65f));
            GUI.Label(new Rect(box.x+10,box.y+5,box.width-20,box.height-10),(continueLabel??"[SPACE] Continue")+"\n[ENTER] Skip",controlsStyle);
        }
        static void Background(Rect box,Color color)
        {var previous=GUI.color;GUI.color=color;GUI.DrawTexture(box,Texture2D.whiteTexture);GUI.color=previous;}
    }
}
