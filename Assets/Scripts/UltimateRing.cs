using UnityEngine;

public class UltimateRing : MonoBehaviour
{
    private LineRenderer line;
    private float radius, elapsed;
    private Color tint;
    public void Initialize(LineRenderer renderer, float targetRadius, Color color) { line = renderer; radius = targetRadius; tint = color; Draw(0); }
    private void Update()
    {
        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed/.55f);
        Draw(t);
        if (t >= 1) Destroy(gameObject);
    }
    private void Draw(float t)
    {
        float r = Mathf.Lerp(.25f,radius,t);
        for(int i=0;i<64;i++)
        {
            float a = i * Mathf.PI * 2 / 64;
            line.SetPosition(i,new Vector3(Mathf.Cos(a)*r,Mathf.Sin(a)*r,0));
        }
        line.startColor = line.endColor = new Color(tint.r,tint.g,tint.b,1f-t);
    }
}
