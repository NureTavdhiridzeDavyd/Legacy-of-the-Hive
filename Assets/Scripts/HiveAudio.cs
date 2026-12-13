using System.Collections.Generic;
using UnityEngine;

// Original synthesized audio: no external asset or package dependencies.
public static class HiveAudio
{
    private static readonly Dictionary<string,AudioClip> clips = new Dictionary<string,AudioClip>();
    private static AudioSource effects;
    private const int Rate = 22050;
    public static void StartMusic(GameObject host)
    {
        effects = host.AddComponent<AudioSource>();
        effects.playOnAwake = false;
        effects.spatialBlend = 0;
        AudioSource music = host.AddComponent<AudioSource>();
        music.playOnAwake = false;
        music.spatialBlend = 0;
        music.loop = true;
        music.volume = .28f;
        AudioListener.volume = HiveClass.Volume;
        music.clip = Get("music");
        music.Play();
    }
    public static void Play(string name, float volume)
    {
        if (effects != null) effects.PlayOneShot(Get(name), volume);
    }
    private static AudioClip Get(string name)
    {
        if (clips.TryGetValue(name,out AudioClip cached) && cached != null) return cached;
        float duration = name == "music" ? 32f : name == "ultimate" || name == "victory" ? .85f : name == "explosion" ? .35f : name == "boss" ? .35f : .16f;
        int n = (int)(Rate*duration);
        float[] data = new float[n];
        var random = new System.Random(271);
        float[] roots = {55f,65.406f,73.416f,49f};
        float[] notes = {2f,3f,2.4f,3f,4f,3f,2.4f,3f};
        for(int i=0;i<n;i++)
        {
            float t = i/(float)Rate, u = t/duration;
            float env = Mathf.Min(1f,t/.012f) * Mathf.Pow(1-u,2);
            float noise = (float)random.NextDouble()*2-1;
            float tone;
            switch(name)
            {
                case "music":
                    // Four minor-key chords and a quiet, original plucked ostinato.
                    int chord = Mathf.Min(3,(int)(t/8));
                    float root=roots[chord], local=t%8f;
                    float chordEnv=Mathf.Min(1,Mathf.Min(local,8-local)*1.5f);
                    float pluckTime=t%1f;
                    float note=root*(notes[(int)t%8]);
                    tone=chordEnv*(.21f*Mathf.Sin(2*Mathf.PI*root*t)+.12f*Mathf.Sin(2*Mathf.PI*root*1.2f*t)+.10f*Mathf.Sin(2*Mathf.PI*root*1.5f*t));
                    tone+=.085f*Mathf.Sin(2*Mathf.PI*note*pluckTime)*Mathf.Min(1,pluckTime*55)*Mathf.Exp(-pluckTime*4.5f);
                    tone+=.025f*Mathf.Sin(2*Mathf.PI*root*2*t)*(1+Mathf.Sin(t*.6f));
                    env=Mathf.Min(1,Mathf.Min(t,duration-t));break;
                case "orb": tone=.55f*Mathf.Sin(2*Mathf.PI*(390*t+520*t*t))+.20f*Mathf.Sin(2*Mathf.PI*780*t);break;
                case "blade": tone=.48f*noise+.28f*Mathf.Sin(2*Mathf.PI*(1300*t-2700*t*t));break;
                case "dash": tone=.45f*noise+.32f*Mathf.Sin(2*Mathf.PI*(300*t+1800*t*t));break;
                case "heal": tone=.42f*Mathf.Sin(2*Mathf.PI*523.25f*t)+.25f*Mathf.Sin(2*Mathf.PI*784*t);break;
                case "victory": tone=.37f*Mathf.Sin(2*Mathf.PI*261.63f*t)+.27f*Mathf.Sin(2*Mathf.PI*392*t)+.18f*Mathf.Sin(2*Mathf.PI*523.25f*t);break;
                case "shot": tone = .65f*Mathf.Sin(2*Mathf.PI*(780*t-1600*t*t))+.15f*noise; break;
                case "hit": tone = .55f*Mathf.Sin(2*Mathf.PI*(220*t-400*t*t))+.35f*noise; break;
                case "hurt": tone = .6f*Mathf.Sin(2*Mathf.PI*(145*t-180*t*t))+.2f*noise; break;
                case "explosion": tone = .6f*noise+.35f*Mathf.Sin(2*Mathf.PI*(95*t-75*t*t)); break;
                case "boss": tone = .5f*Mathf.Sin(2*Mathf.PI*(110*t+90*t*t)); break;
                default: tone = .45f*Mathf.Sin(2*Mathf.PI*(180*t+180*t*t))+.25f*Mathf.Sin(2*Mathf.PI*360*t)+.18f*noise; break;
            }
            data[i] = Mathf.Clamp(tone*env,-1,1);
        }
        AudioClip clip = AudioClip.Create("Hive_"+name,n,1,Rate,false);
        clip.SetData(data,0);
        clips[name]=clip;
        return clip;
    }
}
