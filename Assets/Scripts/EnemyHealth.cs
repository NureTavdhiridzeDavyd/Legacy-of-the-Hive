using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth=2;
    [SerializeField] private GameObject explosionPrefab;
    [SerializeField] private AudioClip hitSound;
    private int currentHealth,kind;
    private bool dead;
    private static readonly string[] Names={"CORRUPTED GUARDIAN","THE CORRUPTED QUEEN","THE FALLEN SENTINEL","THE FALLEN KING","HIVE STALKER","ARMORED BEETLE","VENOM CASTER"};
    private static readonly string[] Art={"CorruptedGuardian","Queen","Sentinel","King","Stalker","Beetle","Caster"};
    private static readonly int[] HP={2,24,36,80,1,6,3};
    private static readonly int[] Contact={10,12,16,18,8,15,7};
    private static readonly int[] Points={10,100,150,300,15,25,20};
    public bool IsDead=>dead;
    public float HealthFraction=>(float)currentHealth/Mathf.Max(1,maxHealth);
    public string BossName=>Names[kind];
    public int ContactDamage=>Contact[kind];
    public bool IsBoss=>kind>=1&&kind<=3;
    public float Radius {get;private set;}=.4f;
    private void Awake(){currentHealth=maxHealth;}
    public void Configure(int type,int wave)
    {
        kind=Mathf.Clamp(type,0,6);int bonus=Mathf.Min(20,Mathf.Max(0,(wave-1)/5));
        maxHealth=HP[kind]+(IsBoss?Mathf.Max(0,wave-10)*3:bonus);currentHealth=maxHealth;gameObject.name=Names[kind];
        SpriteRenderer sr=GetComponent<SpriteRenderer>();Sprite art=HiveClass.SpriteFor(Art[kind]);
        float width=kind==1?1.95f:kind==2?2.05f:kind==3?2.35f:kind==4?.85f:kind==5?1.22f:1.04f;
        if(art!=null){sr.sprite=art;transform.localScale=Vector3.one*(width/art.bounds.size.x);}sr.color=Color.white;
        Radius=IsBoss?.68f:kind==5?.47f:kind==4?.31f:.39f;
        CircleCollider2D col=GetComponent<CircleCollider2D>();if(col!=null)col.radius=Radius/Mathf.Abs(transform.localScale.x);
    }
    public void ConfigureBoss(int bossKind)=>Configure(bossKind,1);
    public void TakeDamage(int amount)
    {
        if(dead||amount<=0)return;currentHealth=Mathf.Max(0,currentHealth-amount);
        if(currentHealth==0)
        {
            dead=true;Collider2D col=GetComponent<Collider2D>();if(col!=null)col.enabled=false;
            if(explosionPrefab!=null)Instantiate(explosionPrefab,transform.position,Quaternion.identity);
            HiveEffects.Burst(transform.position,new Color(1,.72f,.22f),IsBoss?65:24,IsBoss?6f:4f,.4f);HiveAudio.Play("explosion",.38f);
            if(!IsBoss&&Random.value<.13f&&!HiveArena.Blocked(transform.position,.3f))HivePickup.Spawn(transform.position);
            if(GameController.Instance!=null)GameController.Instance.EnemyKilled(Points[kind]);Destroy(gameObject);
        }
        else{HiveAudio.Play("hit",.18f);HiveEffects.Burst(transform.position,new Color(.95f,.8f,.42f),5,1.6f,.18f);}
    }
}
