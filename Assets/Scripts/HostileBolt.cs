using UnityEngine;

public class HostileBolt : MonoBehaviour
{
    private Vector2 direction;
    private PlayerHealth player;
    public void Initialize(Vector2 dir){direction=dir.normalized;player=FindFirstObjectByType<PlayerHealth>();Destroy(gameObject,5f);}
    private void Update()
    {
        if(Time.timeScale==0)return;
        Vector2 start=transform.position,end=start+direction*3.6f*Time.deltaTime;
        if(HiveArena.SegmentBlocked(start,end,.08f)){Destroy(gameObject);return;}
        if(player!=null&&!player.IsDead)
        {
            Vector2 offset=(Vector2)player.transform.position-start,delta=end-start;
            float t=Mathf.Clamp01(Vector2.Dot(offset,delta)/Mathf.Max(delta.sqrMagnitude,.000001f));
            if(Vector2.Distance(start+delta*t,player.transform.position)<=.5f){player.TakeDamage(12);Destroy(gameObject);return;}
        }
        transform.position=end;if(Mathf.Abs(end.x)>9.5f||Mathf.Abs(end.y)>5.5f)Destroy(gameObject);
    }
}
