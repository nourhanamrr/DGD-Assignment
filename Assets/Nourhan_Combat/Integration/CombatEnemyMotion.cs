using System.Collections;
using UnityEngine;

// Camera-independent world-space movement, with pooled attack and visual state.
public class CombatEnemyMotion : MonoBehaviour
{
    CombatRoomIntegration room;
    WaveEnemy enemy;
    bool lunger, busy, dying;
    Vector3 originalScale;
    Renderer[] renderers;
    Color[] colors;
    float nextAttack, phase;
    void Awake()
    {
        enemy = GetComponent<WaveEnemy>(); originalScale = transform.localScale;
        renderers = GetComponentsInChildren<Renderer>(); colors = new Color[renderers.Length];
        for (int i=0;i<renderers.Length;i++) colors[i] = renderers[i].material.color;
    }
    public void Setup(CombatRoomIntegration owner, bool fast)
    {
        room = owner; lunger = fast; busy = dying = false; nextAttack = Time.time + .35f;
        enemy.maxHealth = lunger ? 100 : 50; enemy.ResetEnemy();
        transform.localScale = originalScale; RestoreColors();
        Vector3 d = room.mia.transform.position - transform.position; d.y = 0;
        if (d.sqrMagnitude > .001f) transform.rotation = Quaternion.LookRotation(d);
    }
    void Update()
    {
        if (room == null || !room.Fighting || busy || dying) return;
        Vector3 d = room.mia.transform.position - transform.position; d.y = 0;
        float range = lunger ? 2f : 1.1f;
        if (d.sqrMagnitude > .001f) transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(d), 540f * Time.deltaTime);
        if (d.magnitude > range)
        {
            Vector3 move = d.normalized * Mathf.Min((lunger ? 2.2f : 1.5f) * Time.deltaTime, d.magnitude-range);
            transform.position = room.ClampEnemy(transform.position + move + room.Separation(this)*Time.deltaTime);
            phase += Time.deltaTime * (lunger ? 12f : 8f);
            float bob = Mathf.Sin(phase)*.06f;
            transform.localScale = Vector3.Scale(originalScale, new Vector3(1-bob,1+bob,1-bob));
        }
        else if (Time.time >= nextAttack) StartCoroutine(Attack(d.normalized));
        else transform.localScale = originalScale;
    }
    IEnumerator Attack(Vector3 direction)
    {
        busy = true; transform.localScale = Vector3.Scale(originalScale,new Vector3(1.15f,.8f,1.15f));
        Tint(Color.red);
        yield return new WaitForSeconds(lunger ? .5f : .2f);
        if (lunger)
        {
            float travelled = 0; bool hit = false;
            while (travelled < 1.5f)
            {
                float step = Mathf.Min(8f*Time.deltaTime,1.5f-travelled);
                transform.position = room.ClampEnemy(transform.position + direction*step); travelled += step;
                transform.localScale = Vector3.Scale(originalScale,new Vector3(.85f,.85f,1.3f));
                if (!hit && NearMia(1.1f)) { room.DamageMia(); hit = true; }
                yield return null;
            }
        }
        else { transform.localScale = Vector3.Scale(originalScale,new Vector3(.9f,1.15f,1.1f)); if (NearMia(1.35f)) room.DamageMia(); yield return new WaitForSeconds(.12f); }
        RestoreColors(); transform.localScale = originalScale;
        yield return new WaitForSeconds(lunger ? .75f : .5f);
        nextAttack = Time.time + .2f; busy = false;
    }
    bool NearMia(float distance)
    {
        Vector3 delta = room.mia.transform.position - transform.position;
        return Mathf.Abs(delta.y) < 1.3f && new Vector2(delta.x,delta.z).magnitude <= distance;
    }
    public void Hit(int amount)
    {
        if (dying || enemy.currentHealth <= 0) return;
        if (enemy.currentHealth > amount) { enemy.TakeDamage(amount); return; }
        StopAllCoroutines(); dying = true; busy = true; StartCoroutine(Death(amount));
    }
    IEnumerator Death(int amount)
    {
        Tint(Color.gray); Vector3 start = transform.localScale;
        float timer = 0;
        while (timer < .2f) { timer += Time.deltaTime; transform.localScale = Vector3.Lerp(start,originalScale*.05f,timer/.2f); yield return null; }
        enemy.TakeDamage(amount);
    }
    void Tint(Color color) { foreach (var r in renderers) if (r != null) r.material.color = color; }
    void RestoreColors() { for(int i=0;i<renderers.Length;i++) if(renderers[i]!=null) renderers[i].material.color=colors[i]; }
    void OnDisable() { StopAllCoroutines(); busy = dying = false; transform.localScale = originalScale; if(renderers!=null) RestoreColors(); }
}
