using UnityEngine;

public class HivePickup : MonoBehaviour
{
    private PlayerHealth player;
    private Vector3 origin;
    public static void Spawn(Vector2 position)
    {
        GameObject go=new GameObject("Health pickup");go.transform.position=position;
        SpriteRenderer sr=go.AddComponent<SpriteRenderer>();sr.sprite=HiveClass.SpriteFor("HealthPickup");sr.sortingOrder=3;
        if(sr.sprite!=null)go.transform.localScale=Vector3.one*(.58f/sr.sprite.bounds.size.x);
        go.AddComponent<HivePickup>();
    }
    private void Start(){player=FindFirstObjectByType<PlayerHealth>();origin=transform.position;Destroy(gameObject,22f);}
    private void Update()
    {
        if(Time.timeScale==0||player==null||player.IsDead)return;
        transform.position=origin+Vector3.up*(Mathf.Sin(Time.time*4)*.06f);
        if(Vector2.Distance(origin,player.transform.position)<.72f&&player.Heal(20))
        {HiveEffects.Burst(origin,new Color(.4f,1,.65f),18,2f,.4f);HiveAudio.Play("heal",.45f);Destroy(gameObject);}
    }
}
