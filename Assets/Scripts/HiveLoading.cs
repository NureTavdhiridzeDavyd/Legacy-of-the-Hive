using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class HiveLoading : MonoBehaviour
{
    private static bool skipMenu;
    private bool loading;
    private int page;
    private float progress;
    private void Start()
    {
        Time.timeScale=1;HiveClass.LoadPrefs();HiveArena.FitCamera();HiveAudio.StartMusic(gameObject);
        if(skipMenu){skipMenu=false;Begin();}
    }
    public static void Restart(){Time.timeScale=1;skipMenu=true;SceneManager.LoadScene("Loading");}
    private void Begin(){if(loading)return;HiveClass.SaveHero();loading=true;StartCoroutine(Load());}
    private IEnumerator Load()
    {
        yield return null;AsyncOperation operation=SceneManager.LoadSceneAsync("MainGame");
        if(operation==null){loading=false;yield break;}
        operation.allowSceneActivation=false;float start=Time.realtimeSinceStartup;
        while(operation.progress<.9f||Time.realtimeSinceStartup-start<.8f){progress=Mathf.Clamp01(operation.progress/.9f);yield return null;}
        progress=1;yield return null;operation.allowSceneActivation=true;
    }
    private void Update()
    {
        HiveArena.FitCamera();if(loading)return;
        if(Input.GetKeyDown(KeyCode.Escape)){page=page>=4?0:Mathf.Max(0,page-1);return;}
        if(Input.GetKeyDown(KeyCode.Return)&&page<4){if(page==3)Begin();else if(page==1){HiveClass.Endless=false;page=2;}else page++;}
    }
    private void OnGUI()
    {
        Matrix4x4 old=HiveUI.Begin();Sprite bg=HiveClass.SpriteFor(HiveClass.MapArt[loading?HiveClass.Map:0]);
        if(bg!=null)GUI.DrawTexture(new Rect(0,0,1280,720),bg.texture,ScaleMode.StretchToFill);HiveUI.Fill(new Rect(0,0,1280,720),new Color(.025f,.02f,.035f,.65f));
        HiveUI.Label(new Rect(0,58,1280,72),"LEGACY OF THE HIVE",50,true);HiveUI.Label(new Rect(0,133,1280,35),"THE FALLEN GUARDIAN   •   v1.0",19,true);
        if(loading)
        {
            HiveUI.Label(new Rect(0,310,1280,46),HiveClass.Maps[HiveClass.Map],30,true);HiveUI.Bar(new Rect(390,400,500,18),progress,new Color(.85f,.61f,.22f));HiveUI.Label(new Rect(0,430,1280,30),"LOADING THE ARENA...",18,true);
        }
        else if(page==0)
        {
            HiveUI.Panel(new Rect(445,225,390,350));
            if(HiveUI.Button(new Rect(485,263,310,55),"PLAY"))page=1;
            if(HiveUI.Button(new Rect(485,335,310,48),"CONTROLS"))page=4;
            if(HiveUI.Button(new Rect(485,398,310,48),"SETTINGS"))page=5;
            if(HiveUI.Button(new Rect(485,461,310,48),"EXIT"))Application.Quit();
            HiveUI.Label(new Rect(0,630,1280,28),"A fallen kingdom. One guardian. A last chance.",18,true);
        }
        else if(page==1)
        {
            HiveUI.Label(new Rect(0,190,1280,45),"CHOOSE YOUR MODE",32,true);
            for(int i=0;i<2;i++)
            {
                bool endless=i==1;float x=224+i*430;HiveUI.Panel(new Rect(x,264,402,242));
                HiveUI.Label(new Rect(x,288,402,48),endless?"ENDLESS MODE":"STORY MODE",27,true);
                HiveUI.Label(new Rect(x,346,402,28),endless?"Survive the rising swarm":"Ten waves. Defeat the Fallen King.",17,true);
                HiveUI.Label(new Rect(x,387,402,28),"BEST  "+PlayerPrefs.GetInt(endless?"HiveBestEndless":"HiveBestStory",0),18,true);
                if(HiveUI.Button(new Rect(x+65,438,272,42),"SELECT")){HiveClass.Endless=endless;page=2;}
            }
            if(HiveUI.Button(new Rect(540,570,200,42),"BACK"))page=0;
        }
        else if(page==2)
        {
            HiveUI.Label(new Rect(0,178,1280,42),"CHOOSE YOUR GUARDIAN",29,true);
            for(int i=0;i<3;i++)
            {
                float x=148+i*330;HiveUI.Panel(new Rect(x,235,324,315));Sprite art=HiveClass.HeroArt(i);
                if(art!=null)GUI.DrawTexture(new Rect(x+75,247,174,174),art.texture,ScaleMode.ScaleToFit);
                HiveUI.Label(new Rect(x,414,324,29),HiveClass.Names[i],22,true);HiveUI.Label(new Rect(x,443,324,23),$"HP {HiveClass.HP[i]}  |  SPEED {HiveClass.Speed[i]}",16,true);
                HiveUI.Label(new Rect(x,466,324,24),HiveClass.Description(i),15,true);
                if(HiveUI.Button(new Rect(x+42,500,240,34),i==HiveClass.Selected?"SELECTED":"SELECT")){HiveClass.Selected=i;HiveClass.SaveHero();}
            }
            if(HiveUI.Button(new Rect(260,585,170,45),"BACK"))page=1;
            if(HiveUI.Button(new Rect(440,585,400,45),HiveClass.Alternate?HiveClass.SkinNames[HiveClass.Selected]:HiveClass.OriginalNames[HiveClass.Selected])){HiveClass.Alternate=!HiveClass.Alternate;HiveClass.SaveHero();}
            if(HiveUI.Button(new Rect(850,585,170,45),"NEXT"))page=3;
        }
        else if(page==3)
        {
            HiveUI.Label(new Rect(0,178,1280,42),"CHOOSE YOUR ARENA",29,true);
            for(int i=0;i<3;i++)
            {
                float x=148+i*330;HiveUI.Panel(new Rect(x,235,324,315));Sprite art=HiveClass.SpriteFor(HiveClass.MapArt[i]);
                if(art!=null)GUI.DrawTexture(new Rect(x+12,249,300,169),art.texture,ScaleMode.ScaleToFit);
                HiveUI.Label(new Rect(x,426,324,32),HiveClass.Maps[i],19,true);HiveUI.Label(new Rect(x,460,324,24),HiveClass.MapNotes[i],15,true);
                if(HiveUI.Button(new Rect(x+42,500,240,34),i==HiveClass.Map?"SELECTED":"SELECT"))HiveClass.Map=i;
            }
            if(HiveUI.Button(new Rect(430,585,195,45),"BACK"))page=2;
            if(HiveUI.Button(new Rect(655,585,195,45),"START"))Begin();
        }
        else if(page==4)
        {
            HiveUI.Panel(new Rect(340,205,600,410));HiveUI.Label(new Rect(340,225,600,50),"CONTROLS",34,true);
            string[] lines={"WASD / ARROWS     Move","MOUSE     Aim","LMB / SPACE     Attack","Q     Ultimate","SHIFT     Dash","ESC     Pause","1 / 2 / 3     Choose upgrade"};
            for(int i=0;i<lines.Length;i++)HiveUI.Label(new Rect(370,280+i*37,540,32),lines[i],19,true);
            if(HiveUI.Button(new Rect(530,555,220,40),"BACK"))page=0;
        }
        else
        {
            HiveUI.Panel(new Rect(380,235,520,280));HiveUI.Label(new Rect(380,260,520,45),"SETTINGS",32,true);HiveUI.Volume(new Rect(450,330,380,65));
            if(HiveUI.Button(new Rect(530,438,220,42),"BACK"))page=0;
        }
        HiveUI.End(old);
    }
}
