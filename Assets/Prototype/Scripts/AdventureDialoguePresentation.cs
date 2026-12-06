using System.Collections.Generic;
using UnityEngine;
namespace Aquarius.Prototype
{
    // Shared lightweight IMGUI presentation for narrative and non-blocking spirit hints.
    public sealed class AdventureDialoguePresentation
    {
        GUIStyle bodyStyle,speakerStyle,controlsStyle,choiceStyle;
        GUIContent[] choiceContents;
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
        public void DrawChoices(IReadOnlyList<string> options,int selected,int requestedFont=24)
        {
            if(options==null||options.Count==0)return;
            Styles(requestedFont);
            if(choiceStyle==null)choiceStyle=new GUIStyle(bodyStyle){alignment=TextAnchor.MiddleLeft};
            if(choiceContents==null||choiceContents.Length!=options.Count)
            {
                choiceContents=new GUIContent[options.Count];
                for(int i=0;i<options.Count;i++)choiceContents[i]=new GUIContent();
            }
            for(int i=0;i<options.Count;i++)choiceContents[i].text=options[i];
            var screen=new Vector2(Screen.width,Screen.height);
            float padding=Mathf.Clamp(screen.y*.027f,12,24),gap=8;
            var box=DialogueRect(screen,0);float textWidth=box.width-padding*2-40;
            float available=screen.y-Mathf.Clamp(screen.x*.025f,12,32)-ControlsRect(screen).yMax-20;
            choiceStyle.fontSize=bodyStyle.fontSize;
            float Height()
            {
                float total=padding*2+gap*(options.Count-1);
                foreach(var content in choiceContents)total+=choiceStyle.CalcHeight(content,textWidth)+20;
                return total;
            }
            float height=Height();
            while(height>available&&choiceStyle.fontSize>12){choiceStyle.fontSize--;height=Height();}
            box=DialogueRect(screen,height);Background(box,Fill);
            float y=box.y+padding;
            for(int i=0;i<options.Count;i++)
            {
                float rowHeight=choiceStyle.CalcHeight(choiceContents[i],textWidth)+20;
                var row=new Rect(box.x+padding,y,box.width-padding*2,rowHeight);
                bool active=i==selected;
                Background(row,active?new Color(.12f,.4f,.52f,.95f):new Color(.07f,.11f,.15f,.8f));
                if(active)Background(new Rect(row.x,row.y,3,row.height),new Color(.48f,.8f,.95f));
                GUI.Label(new Rect(row.x+10,row.y+3,24,row.height-6),active?">":"",speakerStyle);
                GUI.Label(new Rect(row.x+30,row.y+10,textWidth,rowHeight-20),choiceContents[i],choiceStyle);
                y+=rowHeight+gap;
            }
            DrawControls(requestedFont,"[SCROLL / W/S] Select\n[LMB / SPACE] Confirm");
        }
        public void DrawControls(int requestedFont=24,string continueLabel=null)
        {
            Styles(requestedFont);Rect box=ControlsRect(new Vector2(Screen.width,Screen.height));if(continueLabel!=null&&continueLabel.Contains("\n")){box.y-=12;box.height+=24;}Background(box,new Color(.025f,.035f,.05f,.65f));
            string content=continueLabel??"[SPACE] Continue";if(!content.Contains("[ENTER]"))content+="\n[ENTER] Skip";
            if(continueLabel!=null&&continueLabel.Contains("hold 1s"))controlsStyle.fontSize=Mathf.Min(14,controlsStyle.fontSize);
            GUI.Label(new Rect(box.x+10,box.y+5,box.width-20,box.height-10),content,controlsStyle);
        }
        static void Background(Rect box,Color color)
        {var previous=GUI.color;GUI.color=color;GUI.DrawTexture(box,Texture2D.whiteTexture);GUI.color=previous;}
    }
}
