using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed=5f,horizontalLimit=7.5f,verticalLimit=3.8f,spriteAngleOffset=180f;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private float projectileOffset=.8f,fireCooldown=.25f;
    [SerializeField] private AudioClip shotSound;
    private Camera mainCamera;
    private Rigidbody2D body;
    private SpriteRenderer sprite;
    private PlayerHealth health;
    private Vector2 movement,aim=Vector2.up,dashDirection;
    private float targetAngle,nextShotTime,nextDashTime,dashUntil,dashCooldown=3f;
    private int damage;
    public float DashFraction=>Mathf.Clamp01(1-(nextDashTime-Time.time)/dashCooldown);
    private void Awake()
    {
        body=GetComponent<Rigidbody2D>();mainCamera=Camera.main;health=GetComponent<PlayerHealth>();sprite=GetComponent<SpriteRenderer>();
        int selected=HiveClass.Selected;moveSpeed=HiveClass.Speed[selected];fireCooldown=HiveClass.Cooldown[selected];damage=HiveClass.Damage[selected];
        Sprite art=HiveClass.HeroArt(selected);if(art!=null){sprite.sprite=art;transform.localScale=Vector3.one*(1.55f/art.bounds.size.x);}
        CircleCollider2D collider=GetComponent<CircleCollider2D>();if(collider!=null)collider.radius=.45f/Mathf.Abs(transform.localScale.x);
        sprite.color=Color.white;targetAngle=body.rotation;
    }
    private bool Playing=>Time.timeScale>0&&(GameController.Instance==null||GameController.Instance.CanPlay);
    private void Update()
    {
        if(!Playing){movement=Vector2.zero;return;}
        movement=new Vector2(Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical")).normalized;AimAtMouse();
        if((Input.GetKeyDown(KeyCode.LeftShift)||Input.GetKeyDown(KeyCode.RightShift))&&Time.time>=nextDashTime)
        {
            dashDirection=movement.sqrMagnitude>.01f?movement:aim;dashUntil=Time.time+.19f;nextDashTime=Time.time+dashCooldown;
            health.Protect(.28f);HiveEffects.Burst(transform.position,HiveClass.Colors[HiveClass.Selected],22,3f,.3f);HiveAudio.Play("dash",.4f);
        }
        if((Input.GetMouseButton(0)||Input.GetKey(KeyCode.Space))&&Time.time>=nextShotTime&&projectilePrefab!=null)
        {Fire();nextShotTime=Time.time+fireCooldown;}
        sprite.color=health.IsProtected?Color.Lerp(Color.white,HiveClass.Colors[HiveClass.Selected],.35f+.2f*Mathf.Sin(Time.time*18)):Color.white;
    }
    private void FixedUpdate()
    {
        if(!Playing)return;
        bool dash=Time.time<dashUntil;float speed= dash?15f:moveSpeed;
        if(!dash&&HiveClass.Map==2&&HiveArena.InHazard(body.position))speed*=.55f;
        Vector2 next=body.position+(dash?dashDirection:movement)*speed*Time.fixedDeltaTime;
        body.MovePosition(HiveArena.Move(body.position,next,.45f,horizontalLimit,verticalLimit));body.MoveRotation(targetAngle);
        if(HiveArena.InHazard(body.position)&&HiveClass.Map!=2)health.TakeDamage(HiveClass.Map==0?8:6);
    }
    private void AimAtMouse()
    {
        if(mainCamera==null)return;Vector3 mouse=Input.mousePosition;mouse.z=transform.position.z-mainCamera.transform.position.z;
        Vector2 delta=(Vector2)mainCamera.ScreenToWorldPoint(mouse)-body.position;if(delta.sqrMagnitude<.001f)return;
        aim=delta.normalized;targetAngle=Mathf.Atan2(aim.y,aim.x)*Mathf.Rad2Deg-90f+spriteAngleOffset;
    }
    private void Fire()
    {
        int selected=HiveClass.Selected;
        if(selected==2){Shoot((Vector2)(Quaternion.Euler(0,0,-8)*aim),selected);Shoot((Vector2)(Quaternion.Euler(0,0,8)*aim),selected);}else Shoot(aim,selected);
        HiveAudio.Play(selected==0?"shot":selected==1?"orb":"blade",.28f);
    }
    private void Shoot(Vector2 direction,int kind)
    {
        Vector2 start=body.position+direction*projectileOffset;if(HiveArena.SegmentBlocked(body.position,start,.08f))return;
        float angle=Mathf.Atan2(direction.y,direction.x)*Mathf.Rad2Deg-90f;
        GameObject shot=Instantiate(projectilePrefab,new Vector3(start.x,start.y,transform.position.z),Quaternion.Euler(0,0,angle));
        shot.GetComponent<Projectile>().ConfigureClass(kind,damage,HiveClass.Colors[kind]);
    }
    public void Upgrade(int kind)
    {
        if(kind==0)damage+=1;
        else if(kind==1)health.AddMaxHealth(20);
        else if(kind==2)moveSpeed=Mathf.Min(9f,moveSpeed*1.12f);
        else if(kind==3)fireCooldown=Mathf.Max(.11f,fireCooldown*.85f);
        else if(kind==5)dashCooldown=Mathf.Max(1f,dashCooldown*.8f);
    }
}
