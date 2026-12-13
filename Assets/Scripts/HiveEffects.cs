using UnityEngine;

public static class HiveEffects
{
    private static Material material;
    private static Sprite orb;
    private static Material ParticleMaterial
    {
        get
        {
            if (material == null) material = new Material(Shader.Find("Sprites/Default"));
            return material;
        }
    }
    public static void Burst(Vector3 position, Color color, int count, float speed, float lifetime)
    {
        GameObject go = new GameObject("Amber particles");
        go.transform.position = position;
        ParticleSystem ps = go.AddComponent<ParticleSystem>();
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = ps.main;
        main.loop = false;
        main.duration = .1f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(lifetime * .45f, lifetime);
        main.startSpeed = new ParticleSystem.MinMaxCurve(speed * .35f, speed);
        main.startSize = new ParticleSystem.MinMaxCurve(.045f, .13f);
        main.startColor = color;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = count;
        var emission = ps.emission;
        emission.enabled = false;
        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = .12f;
        var size = ps.sizeOverLifetime;
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0, 1, 1, 0));
        var renderer = go.GetComponent<ParticleSystemRenderer>();
        renderer.sharedMaterial = ParticleMaterial;
        renderer.sortingOrder = 7;
        ps.Play();
        ps.Emit(count);
        Object.Destroy(go, lifetime + .2f);
    }
    private static Sprite Orb
    {
        get
        {
            if (orb != null) return orb;
            var tex = new Texture2D(32, 32, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Point;
            for (int y=0;y<32;y++) for(int x=0;x<32;x++)
            {
                float d = Vector2.Distance(new Vector2(x,y),new Vector2(15.5f,15.5f));
                tex.SetPixel(x,y,new Color(1,1,1,Mathf.Clamp01((15.5f-d)/4f)));
            }
            tex.Apply();
            orb = Sprite.Create(tex,new Rect(0,0,32,32),new Vector2(.5f,.5f),100);
            return orb;
        }
    }
    public static void HostileBolt(Vector2 position, Vector2 direction)
    {
        Vector2 start = position + direction.normalized * .7f;
        if (HiveArena.SegmentBlocked(position, start, .08f)) return;
        var go = new GameObject("Hostile bolt");
        go.transform.position = start;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = Orb;
        sr.color = new Color(.86f,.36f,1f);
        sr.sortingOrder = 5;
        go.AddComponent<global::HostileBolt>().Initialize(direction);
    }
    public static System.Collections.IEnumerator FallingMeteor(Vector3 center, Color color)
    {
        var go = new GameObject("Arcane meteor");
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = Orb; sr.color = color; sr.sortingOrder = 8;
        go.transform.localScale = Vector3.one * 1.8f;
        Vector3 start = center + new Vector3(-1.6f,3.8f,0);
        var trail = go.AddComponent<TrailRenderer>();
        trail.sharedMaterial = ParticleMaterial;
        trail.time = .16f; trail.startWidth = .28f; trail.endWidth = 0;
        trail.startColor = color; trail.endColor = new Color(color.r,color.g,color.b,0);
        trail.sortingOrder = 7;
        go.transform.position = start;
        float elapsed = 0;
        while (elapsed < .3f)
        {
            elapsed += Time.deltaTime;
            go.transform.position = Vector3.Lerp(start,center,Mathf.Clamp01(elapsed/.3f));
            yield return null;
        }
        Object.Destroy(go);
    }
    public static void Slash(Vector3 from, Vector3 to, Color color)
    {
        var go = new GameObject("Phantom slash");
        var line = go.AddComponent<LineRenderer>();
        line.sharedMaterial = ParticleMaterial;
        line.positionCount = 3;
        line.useWorldSpace = true;
        line.SetPosition(0,from);
        line.SetPosition(1,Vector3.Lerp(from,to,.5f)+new Vector3(.2f,.25f,0));
        line.SetPosition(2,to);
        line.startColor = color; line.endColor = Color.white;
        line.startWidth = .16f; line.endWidth = .04f; line.sortingOrder = 8;
        Object.Destroy(go,.18f);
    }
    public static void Ring(Vector3 center, float radius, Color? color = null)
    {
        var go = new GameObject("Ultimate shockwave");
        go.transform.position = center;
        var line = go.AddComponent<LineRenderer>();
        line.sharedMaterial = ParticleMaterial;
        line.useWorldSpace = false;
        line.loop = true;
        line.positionCount = 64;
        line.sortingOrder = 8;
        line.startWidth = line.endWidth = .12f;
        go.AddComponent<UltimateRing>().Initialize(line,radius,color ?? new Color(1f,.75f,.25f));
    }
}
