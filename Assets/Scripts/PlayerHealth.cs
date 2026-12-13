using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth=100;
    [SerializeField] private int contactDamage=10;
    [SerializeField] private float damageCooldown=.75f;
    private int currentHealth;
    private float nextDamageTime,protectedUntil;
    private bool isDead;
    public bool IsDead=>isDead;
    public int CurrentHealth=>currentHealth;
    public int MaxHealth=>maxHealth;
    public bool IsProtected=>Time.time<protectedUntil;
    public void Protect(float seconds){protectedUntil=Mathf.Max(protectedUntil,Time.time+seconds);}
    public void Evade(float seconds)=>Protect(seconds);
    private void Awake(){maxHealth=HiveClass.HP[HiveClass.Selected];currentHealth=maxHealth;Time.timeScale=1;}
    private void OnCollisionStay2D(Collision2D collision)
    {EnemyHealth enemy=collision.gameObject.GetComponent<EnemyHealth>();if(enemy!=null&&!enemy.IsDead)TakeDamage(enemy.ContactDamage);}
    public bool Heal(int amount){if(isDead||currentHealth>=maxHealth)return false;currentHealth=Mathf.Min(maxHealth,currentHealth+amount);return true;}
    public void AddMaxHealth(int amount){maxHealth+=amount;currentHealth=Mathf.Min(maxHealth,currentHealth+amount);}
    public void TakeDamage(int damage)
    {
        if(isDead||damage<=0||IsProtected||Time.time<nextDamageTime)return;
        if(GameController.Instance!=null&&!GameController.Instance.CanPlay)return;
        nextDamageTime=Time.time+damageCooldown;
        currentHealth=Mathf.Max(0,currentHealth-damage);
        HiveAudio.Play("hurt",.5f);HiveEffects.Burst(transform.position,new Color(1,.28f,.22f),12,2f,.25f);
        if(currentHealth==0){isDead=true;if(GameController.Instance!=null)GameController.Instance.Finish(false);else Time.timeScale=0;}
    }
}
