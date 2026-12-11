using System.Collections;
using UnityEngine;
using static CoroutineHelper;

public class ScorpioBullet0 : BossBullet
{
    CircleCollider2D coll;

    [SerializeField] AnimationCurve growCurve;
    const float GrowDuration = 1f;
    const float EndRadius = 27f;

    protected override void Awake()
    {
        base.Awake();
        coll = GetComponent<CircleCollider2D>();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        SpriteRenderer.size = Vector2.zero;
        coll.enabled = true;
    }

    protected override IEnumerator Move()
    {
        float currentLerpTime = 0f;

        while (currentLerpTime < GrowDuration)
        {
            float t = growCurve.Evaluate(currentLerpTime / GrowDuration);

            SpriteRenderer.size = Vector2.Lerp(Vector2.zero, 2f * EndRadius * Vector2.one, t);
            coll.radius = Mathf.Lerp(0f, EndRadius, t);

            yield return null;
            currentLerpTime += Time.deltaTime;
        }

        yield return WaitForSeconds(0.5f);
        Destroy();
    }

    protected override void Update()
    {
        
    }

    protected override void HandleCollision(Collider2D coll)
    {

    }

    public override void Destroy()
    {
        base.Destroy();
        coll.enabled = false;
    }

#if UNITY_EDITOR
    protected override void OnDrawGizmos()
    {
        return;
    }
#endif
}