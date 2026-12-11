using System.Collections;
using UnityEngine;

public class ScorpioBullet62 : BossBullet
{
    protected override float MaxLifetime => Mathf.Infinity;

    protected override IEnumerator Move()
    {
        yield return this.TransformRotateAround(ActorMovementHelper.bossSpawnPosition, MaxLifetime, 6f);
    }

    protected override void Update()
    {
        base.Update();

        if (currentLifetime <= 0.5f)
        {
            Color c = SpriteRenderer.color;
            c.a = Mathf.Clamp01(currentLifetime * 2f);
            SpriteRenderer.color = c;
        }
    }
}