using UnityEngine;

public static class HiveUI
{
    private static Texture2D normal,hover,active;
    private static readonly Color Gold=new Color(.97f,.81f,.50f);
    private static Texture2D Solid(Color c){Texture2D t=new Texture2D(1,1);t.SetPixel(0,0,c);t.Apply();return t;}
    public static Matrix4x4 Begin()
    {
        Matrix4x4 old=GUI.matrix;GUI.matrix=Matrix4x4.identity;
        float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);
        float x=(Screen.width-1280*scale)*.5f,y=(Screen.height-720*scale)*.5f;
        Color previous=GUI.color;GUI.color=Color.black;
        if(x>0){GUI.DrawTexture(new Rect(0,0,x,Screen.height),Texture2D.whiteTexture);GUI.DrawTexture(new Rect(Screen.width-x,0,x,Screen.height),Texture2D.whiteTexture);}
        if(y>0){GUI.DrawTexture(new Rect(0,0,Screen.width,y),Texture2D.whiteTexture);GUI.DrawTexture(new Rect(0,Screen.height-y,Screen.width,y),Texture2D.whiteTexture);}
        GUI.color=previous;GUI.matrix=Matrix4x4.TRS(new Vector3(x,y,0),Quaternion.identity,new Vector3(scale,scale,1));return old;
    }
    public static void End(Matrix4x4 old){GUI.matrix=old;}
    public static void Fill(Rect rect,Color color){Color previous=GUI.color;GUI.color=color;GUI.DrawTexture(rect,Texture2D.whiteTexture);GUI.color=previous;}
    public static void Panel(Rect r)
    {Fill(r,new Color(.51f,.37f,.18f,.95f));Fill(new Rect(r.x+2,r.y+2,r.width-4,r.height-4),new Color(.095f,.075f,.10f,.96f));}
    public static void Overlay()=>Fill(new Rect(0,0,1280,720),new Color(.025f,.02f,.035f,.88f));
    public static void Label(Rect rect,string text,int size,bool center=false)
    {
        GUIStyle style=new GUIStyle(GUI.skin.label){fontSize=size,alignment=center?TextAnchor.MiddleCenter:TextAnchor.MiddleLeft,fontStyle=FontStyle.Bold};
        style.normal.textColor=Gold;GUI.Label(rect,text,style);
    }
    public static bool Button(Rect rect,string text)
    {
        if(normal==null){normal=Solid(new Color(.22f,.16f,.12f));hover=Solid(new Color(.37f,.27f,.15f));active=Solid(new Color(.52f,.37f,.16f));}
        Fill(rect,new Color(.63f,.46f,.23f));Rect inner=new Rect(rect.x+1,rect.y+1,rect.width-2,rect.height-2);
        GUIStyle style=new GUIStyle(GUI.skin.button){fontSize=17,fontStyle=FontStyle.Bold,alignment=TextAnchor.MiddleCenter};
        style.normal.background=normal;style.hover.background=hover;style.active.background=active;style.focused.background=normal;
        style.normal.textColor=style.hover.textColor=style.active.textColor=style.focused.textColor=Gold;
        return GUI.Button(inner,text,style);
    }
    public static void Bar(Rect rect,float value,Color color)
    {Fill(rect,new Color(.35f,.27f,.17f));Fill(new Rect(rect.x+2,rect.y+2,rect.width-4,rect.height-4),new Color(.10f,.08f,.11f));Fill(new Rect(rect.x+2,rect.y+2,(rect.width-4)*Mathf.Clamp01(value),rect.height-4),color);}
    public static void Volume(Rect rect)
    {
        float volume=HiveClass.Volume;Label(new Rect(rect.x,rect.y,rect.width,26),$"MASTER VOLUME  {Mathf.RoundToInt(volume*100)}%",16,true);
        float next=GUI.HorizontalSlider(new Rect(rect.x+10,rect.y+34,rect.width-20,20),volume,0,1);
        if(!Mathf.Approximately(next,volume)){HiveClass.SetVolume(next);PlayerPrefs.Save();}
    }
}
