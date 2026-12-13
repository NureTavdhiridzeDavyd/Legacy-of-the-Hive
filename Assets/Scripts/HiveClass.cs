using System.Collections.Generic;
using UnityEngine;

public static class HiveClass
{
    public static int Selected { get; set; }
    public static bool Alternate { get; set; }
    public static bool Endless { get; set; }
    public static int Map { get; set; }
    public static readonly string[] Names={"GUARDIAN","ARCANIST","SHADOW"};
    public static readonly string[] Art={"Guardian","Arcanist","Shadow"};
    public static readonly string[] Ultimates={"WRATH OF THE HIVE","METEOR SHOWER","PHANTOM STRIKES"};
    public static readonly int[] HP={100,75,85};
    public static readonly float[] Speed={5f,4.5f,6.1f};
    public static readonly float[] Cooldown={.25f,.53f,.29f};
    public static readonly int[] Damage={2,4,1};
    public static readonly Color[] Colors={new Color(1f,.72f,.22f),new Color(.75f,.45f,1f),new Color(.35f,1f,.72f)};
    public static readonly string[] Maps={"FORGOTTEN TEMPLE","CURSED FOREST","FROZEN SANCTUARY"};
    public static readonly string[] MapArt={"Temple","Forest","Frost"};
    public static readonly string[] MapNotes={"Pillars and damaging rune traps","Trees, rocks and poison pools","Ice barriers and slowing frost"};
    public static readonly string[] SkinNames={"FROST GUARD","EMBER MAGE","CRIMSON ASSASSIN"};
    public static readonly string[] OriginalNames={"ROYAL GUARDIAN","ARCANE SORCERER","PHANTOM ASSASSIN"};
    private static readonly Dictionary<string,Sprite> sprites=new Dictionary<string,Sprite>();
    public static Sprite SpriteFor(string name)
    {
        if(sprites.TryGetValue(name,out Sprite s)&&s!=null)return s;
        s=Resources.Load<Sprite>("HiveArt/"+name);sprites[name]=s;return s;
    }
    public static Sprite HeroArt(int i)=>SpriteFor(Art[i]+(Alternate&&i==Selected?"Alt":""));
    public static Color Skin=>Color.white;
    public static string Description(int i)=>i==0?"Energy slash / shockwave shield":i==1?"Splash orb / meteor shower":"Twin blades / phantom strikes";
    public static string RecordKey=>Endless?"HiveBestEndless":"HiveBestStory";
    public static int Record=>PlayerPrefs.GetInt(RecordKey,0);
    public static float Volume=>Mathf.Clamp01(PlayerPrefs.GetFloat("HiveVolume",.75f));
    public static void SetVolume(float value){value=Mathf.Clamp01(value);PlayerPrefs.SetFloat("HiveVolume",value);AudioListener.volume=value;}
    public static void LoadPrefs(){Selected=Mathf.Clamp(PlayerPrefs.GetInt("HiveHero",0),0,2);Alternate=PlayerPrefs.GetInt("HiveSkin",0)==1;AudioListener.volume=Volume;}
    public static void SaveHero(){PlayerPrefs.SetInt("HiveHero",Selected);PlayerPrefs.SetInt("HiveSkin",Alternate?1:0);PlayerPrefs.Save();}
    public static void SaveRecord(int score){if(score>Record)PlayerPrefs.SetInt(RecordKey,score);PlayerPrefs.Save();}
}
