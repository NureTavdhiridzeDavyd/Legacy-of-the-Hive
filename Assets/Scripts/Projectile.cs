using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Projectile : MonoBehaviour
{
    [SerializeField] private float speed=10f,lifetime=2f;
    [SerializeField] private int damage=1;
    private Rigidbody2D body;
    private bool spent;
    private int kind;
    private Color shotColor=Color.white;
    public void Configure(int amount,Color color){ConfigureClass(0,amount,color);}
    public void ConfigureClass(int type,int amount,Color color)
    {
        kind=type;damage=amount;shotColor=color;speed=type==1?8.2f:type==2?13f:11f;
        SpriteRenderer sr=GetComponent<SpriteRenderer>();Sprite art=HiveClass.SpriteFor(type==0?"EnergySlash":type==1?"MagicOrb":"ThrowingBlade");
        if(art!=null){sr.sprite=art;float size=type==0?.72f:type==1?.56f:.45f;transform.localScale=Vector3.one*(size/art.bounds.size.x);}
        sr.color=Color.white;
        CircleCollider2D col=GetComponent<CircleCollider2D>();if(col!=null)col.radius=(type==1?.22f:.15f)/Mathf.Abs(transform.localScale.x);
    }
    private void Awake(){body=GetComponent<Rigidbody2D>();}
    private void Start()
    {
        Destroy(gameObject,lifetime);TrailRenderer trail=gameObject.AddComponent<TrailRenderer>();trail.sharedMaterial=GetComponent<SpriteRenderer>().sharedMaterial;
        trail.time=.12f;trail.minVertexDistance=.04f;trail.startWidth=kind==1?.20f:.11f;trail.endWidth=0;
        trail.startColor=new Color(shotColor.r,shotColor.g,shotColor.b,.75f);trail.endColor=new Color(shotColor.r,shotColor.g,shotColor.b,0);trail.sortingOrder=3;
    }
    private void FixedUpdate()
    {
        Vector2 next=body.position+(Vector2)transform.up*speed*Time.fixedDeltaTime;
        if(HiveArena.SegmentBlocked(body.position,next,.08f)){spent=true;Destroy(gameObject);return;}
        body.MovePosition(next);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(spent)return;EnemyHealth enemy=other.GetComponentInParent<EnemyHealth>();if(enemy==null||enemy.IsDead)return;
        spent=true;
        if(kind==1)
        {
            Vector2 center=enemy.transform.position;
            foreach(EnemyHealth e in FindObjectsByType<EnemyHealth>(FindObjectsSortMode.None))
                if(!e.IsDead&&Vector2.Distance(e.transform.position,center)<=1.05f&&!HiveArena.SegmentBlocked(center,e.transform.position))e.TakeDamage(e==enemy?damage:Mathf.Max(1,damage/2));
            HiveEffects.Burst(center,shotColor,22,3f,.3f);HiveEffects.Ring(center,1.05f,shotColor);
        }
        else enemy.TakeDamage(damage);
        Destroy(gameObject);
    }
}
