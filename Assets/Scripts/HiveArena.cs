using System.Collections.Generic;
using UnityEngine;

// One arena scene, three distinct layouts. Static obstacle collision is shared by
// heroes, enemies and shots; explicit routing also works with kinematic bodies.
public static class HiveArena
{
    private static readonly List<Rect> walls = new List<Rect>();
    private static readonly List<Rect> hazards = new List<Rect>();
    private static Material material;
    public static void Build(int map)
    {
        walls.Clear(); hazards.Clear();
        if (map == 0)
        {
            Wall(new Vector2(-4.2f,1.25f),new Vector2(1.05f,1.45f),"Pillar");
            Wall(new Vector2(4.2f,-1.25f),new Vector2(1.05f,1.45f),"Pillar");
            Hazard(new Vector2(-2.7f,-2.35f),new Vector2(2.2f,1.1f),"Rune");
            Hazard(new Vector2(2.7f,2.35f),new Vector2(2.2f,1.1f),"Rune");
        }
        else if (map == 1)
        {
            Wall(new Vector2(-3.8f,1.35f),new Vector2(1.45f,1.65f),"Tree");
            Wall(new Vector2(3.8f,1.35f),new Vector2(1.45f,1.65f),"Tree");
            Wall(new Vector2(0,-2.1f),new Vector2(1.65f,.85f),"ForestRock");
            Hazard(new Vector2(-4,-2.1f),new Vector2(2.3f,1.25f),"Poison");
            Hazard(new Vector2(4,-2.1f),new Vector2(2.3f,1.25f),"Poison");
        }
        else
        {
            Wall(new Vector2(-3.2f,-.5f),new Vector2(.95f,2.4f),"IceWall");
            Wall(new Vector2(3.2f,.5f),new Vector2(.95f,2.4f),"IceWall");
            Hazard(new Vector2(0,2.1f),new Vector2(3.3f,1.6f),"IcePatch");
            Hazard(new Vector2(0,-2.25f),new Vector2(3.3f,1.25f),"IcePatch");
        }
    }
    private static Rect RectAt(Vector2 p,Vector2 size) => new Rect(p-size*.5f,size);
    private static void Wall(Vector2 p, Vector2 size,string art)
    {
        walls.Add(RectAt(p,size));
        GameObject go=Visual(p,size,art,1);
        // Collider retained as a real physics obstacle; movement also checks rects.
        BoxCollider2D collider=go.AddComponent<BoxCollider2D>();
        SpriteRenderer sr=go.GetComponent<SpriteRenderer>();
        collider.size=sr.sprite!=null?(Vector2)sr.sprite.bounds.size:Vector2.one;
    }
    private static void Hazard(Vector2 p,Vector2 size,string art)
    {
        hazards.Add(RectAt(p,size)); Visual(p,size,art,-2);
    }
    private static GameObject Visual(Vector2 p,Vector2 size,string art,int order)
    {
        GameObject go=new GameObject(art); go.transform.position=p;
        SpriteRenderer sr=go.AddComponent<SpriteRenderer>(); sr.sprite=HiveClass.SpriteFor(art);
        if(sr.sprite!=null) go.transform.localScale=new Vector3(size.x/sr.sprite.bounds.size.x,size.y/sr.sprite.bounds.size.y,1);
        sr.sortingOrder=order; return go;
    }
    private static Rect Expand(Rect r,float radius) => Rect.MinMaxRect(r.xMin-radius,r.yMin-radius,r.xMax+radius,r.yMax+radius);
    public static bool Blocked(Vector2 p,float radius)
    {
        foreach(Rect r in walls) if(Expand(r,radius).Contains(p)) return true;
        return false;
    }
    public static bool InHazard(Vector2 p)
    {
        foreach(Rect r in hazards) if(r.Contains(p)) return true;
        return false;
    }
    private static bool Clip(float origin,float delta,float min,float max,ref float lo,ref float hi)
    {
        if(Mathf.Abs(delta)<.00001f) return origin>=min && origin<=max;
        float a=(min-origin)/delta,b=(max-origin)/delta;
        if(a>b){float tmp=a;a=b;b=tmp;}
        lo=Mathf.Max(lo,a);hi=Mathf.Min(hi,b);return lo<=hi;
    }
    public static bool SegmentBlocked(Vector2 a,Vector2 b,float radius=0f)
    {
        foreach(Rect raw in walls)
        {
            Rect r=Expand(raw,radius);float lo=0,hi=1;Vector2 d=b-a;
            if(Clip(a.x,d.x,r.xMin,r.xMax,ref lo,ref hi)&&Clip(a.y,d.y,r.yMin,r.yMax,ref lo,ref hi)&&hi>.00001f&&lo<.99999f) return true;
        }
        return false;
    }
    public static Vector2 Move(Vector2 from,Vector2 to,float radius,float xLimit,float yLimit)
    {
        to.x=Mathf.Clamp(to.x,-xLimit,xLimit); to.y=Mathf.Clamp(to.y,-yLimit,yLimit);
        // Recover a body displaced into a wall by physical contacts.
        if(Blocked(from,radius))
        {
            foreach(Rect raw in walls)
            {
                Rect r=Expand(raw,radius);
                if(!r.Contains(from)) continue;
                Vector2[] exits={new Vector2(r.xMin-.03f,from.y),new Vector2(r.xMax+.03f,from.y),new Vector2(from.x,r.yMin-.03f),new Vector2(from.x,r.yMax+.03f)};
                float best=float.MaxValue;Vector2 safe=from;
                foreach(Vector2 p in exits) if(!Blocked(p,radius)&&(p-from).sqrMagnitude<best){best=(p-from).sqrMagnitude;safe=p;}
                return safe;
            }
        }
        if(!SegmentBlocked(from,to,radius)) return to;
        Vector2 x=new Vector2(to.x,from.y),y=new Vector2(from.x,to.y);
        if(!SegmentBlocked(from,x,radius)) from=x;
        y.x=from.x;
        if(!SegmentBlocked(from,y,radius)) from=y;
        return from;
    }
    // Visibility graph around expanded obstacle corners; shortest route to hero.
    public static Vector2 Waypoint(Vector2 start,Vector2 goal,float radius)
    {
        if(Blocked(goal,radius))
        {
            foreach(Rect raw in walls)
            {
                Rect r=Expand(raw,radius+.04f);if(!r.Contains(goal))continue;
                Vector2[] exits={new Vector2(r.xMin-.02f,goal.y),new Vector2(r.xMax+.02f,goal.y),new Vector2(goal.x,r.yMin-.02f),new Vector2(goal.x,r.yMax+.02f)};
                float bestDistance=float.MaxValue;Vector2 safeGoal=goal;
                foreach(Vector2 p in exits) if(!Blocked(p,radius)&&(p-goal).sqrMagnitude<bestDistance){bestDistance=(p-goal).sqrMagnitude;safeGoal=p;}
                goal=safeGoal;
            }
        }
        if(!SegmentBlocked(start,goal,radius)) return goal;
        List<Vector2> nodes=new List<Vector2>{start,goal};
        foreach(Rect raw in walls)
        {
            Rect r=Expand(raw,radius+.12f);
            Vector2[] corners={new Vector2(r.xMin,r.yMin),new Vector2(r.xMin,r.yMax),new Vector2(r.xMax,r.yMin),new Vector2(r.xMax,r.yMax)};
            foreach(Vector2 p in corners) if(Mathf.Abs(p.x)<=7.3f&&Mathf.Abs(p.y)<=3.7f&&!Blocked(p,radius)) nodes.Add(p);
        }
        int n=nodes.Count;float[] dist=new float[n];int[] prev=new int[n];bool[] done=new bool[n];
        for(int i=0;i<n;i++){dist[i]=float.PositiveInfinity;prev[i]=-1;}dist[0]=0;
        for(int k=0;k<n;k++)
        {
            int u=-1;for(int i=0;i<n;i++) if(!done[i]&&(u<0||dist[i]<dist[u]))u=i;
            if(u<0||float.IsInfinity(dist[u]))break;if(u==1)break;done[u]=true;
            for(int v=0;v<n;v++)
            {
                if(done[v]||v==u||SegmentBlocked(nodes[u],nodes[v],radius))continue;
                float d=dist[u]+Vector2.Distance(nodes[u],nodes[v]);if(d<dist[v]){dist[v]=d;prev[v]=u;}
            }
        }
        if(prev[1]<0)return goal;
        int step=1;while(prev[step]>0)step=prev[step];return nodes[step];
    }
    public static void FitCamera()
    {
        Camera cam=Camera.main;if(cam==null||Screen.height==0)return;
        float ratio=Screen.width/(float)Screen.height,target=16f/9f;
        cam.rect=ratio>target?new Rect((1-target/ratio)*.5f,0,target/ratio,1):new Rect(0,(1-ratio/target)*.5f,1,ratio/target);
    }
}
