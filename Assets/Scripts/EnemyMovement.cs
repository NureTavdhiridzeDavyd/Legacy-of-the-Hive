using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed=1.6f;
    private Rigidbody2D body;
    private PlayerHealth player;
    private EnemyHealth health;
    private SpriteRenderer sprite;
    private int kind,attackIndex;
    private float nextAttack,dashUntil,warningUntil,nextRoute;
    private Vector2 dashDirection,waypoint;
    private static readonly float[] Speeds={1.6f,1f,.85f,1.15f,2.7f,.92f,1.25f};
    private void Awake(){body=GetComponent<Rigidbody2D>();sprite=GetComponent<SpriteRenderer>();health=GetComponent<EnemyHealth>();body.gravityScale=0;}
    public void Configure(int type,int wave)
    {kind=Mathf.Clamp(type,0,6);moveSpeed=Speeds[kind]*(1+Mathf.Min(.45f,(wave-1)*.025f));nextAttack=Time.time+Random.Range(1.3f,2.1f);}
    public void ConfigureBoss(int bossKind)=>Configure(bossKind,1);
    private void Start(){player=FindFirstObjectByType<PlayerHealth>();waypoint=body.position;}
    private void Fan(Vector2 target,int count,float spread)
    {
        float angle=Mathf.Atan2(target.y,target.x)*Mathf.Rad2Deg;
        for(int i=0;i<count;i++)
        {float a=(angle+(i-(count-1)*.5f)*spread)*Mathf.Deg2Rad;HiveEffects.HostileBolt(body.position,new Vector2(Mathf.Cos(a),Mathf.Sin(a)));}
        HiveAudio.Play("boss",.36f);
    }
    private void Circle(int count,float rotation)
    {
        for(int i=0;i<count;i++){float angle=(i*360f/count+rotation)*Mathf.Deg2Rad;HiveEffects.HostileBolt(body.position,new Vector2(Mathf.Cos(angle),Mathf.Sin(angle)));}
        HiveAudio.Play("boss",.36f);
    }
    private void FixedUpdate()
    {
        if(player==null||player.IsDead||health.IsDead||GameController.Instance!=null&&!GameController.Instance.CanPlay)return;
        float now=Time.time;Vector2 target=player.transform.position;Vector2 direct=(target-body.position).normalized;
        float distance=Vector2.Distance(target,body.position),radius=health.Radius;
        if(now>=nextRoute||Vector2.Distance(body.position,waypoint)<.18f)
        {waypoint=HiveArena.Waypoint(body.position,target,radius);nextRoute=now+.25f;}
        Vector2 direction=(waypoint-body.position).normalized;float speed=moveSpeed;
        bool clear=!HiveArena.SegmentBlocked(body.position,target,.08f);
        if(kind==6)
        {
            if(clear&&distance<5.2f){if(distance<2.6f)direction=-direct;else speed=0;}
            if(clear&&distance<6.2f&&now>=nextAttack){nextAttack=now+2.25f;Fan(direct,1,0);}
        }
        if(kind==1&&now>=nextAttack){nextAttack=now+2.4f;Circle(10,now*20);}
        if(kind==2||kind==3)
        {
            bool phaseTwo=kind==3&&health.HealthFraction<=.5f;
            if(now>=nextAttack)
            {
                attackIndex++;
                if(kind==3&&attackIndex%3!=0)
                {if(attackIndex%3==1)Circle(phaseTwo?16:12,now*22);else Fan(direct,phaseTwo?7:5,14);nextAttack=now+(phaseTwo?1.55f:2.3f);}
                else
                {nextAttack=now+(phaseTwo?2.55f:3.5f);warningUntil=now+.60f;dashUntil=warningUntil+.62f;dashDirection=direct;HiveEffects.Slash(body.position,(Vector3)(body.position+direct*4.2f),new Color(1,.24f,.2f));HiveAudio.Play("boss",.42f);}
            }
            if(now<warningUntil){sprite.color=new Color(1,.42f,.42f);speed=0;}
            else if(now<dashUntil){sprite.color=Color.white;direction=dashDirection;speed=phaseTwo?7f:6f;}
            else sprite.color=phaseTwo?new Color(1,.75f,.75f):Color.white;
        }
        if(distance<radius+.44f&&clear)player.TakeDamage(health.ContactDamage);
        Vector2 next=body.position+direction*speed*Time.fixedDeltaTime;
        body.MovePosition(HiveArena.Move(body.position,next,radius,7.3f,3.7f));
        if(direction.sqrMagnitude>.001f)body.MoveRotation(Mathf.Atan2(direction.y,direction.x)*Mathf.Rad2Deg+90f);
    }
}
