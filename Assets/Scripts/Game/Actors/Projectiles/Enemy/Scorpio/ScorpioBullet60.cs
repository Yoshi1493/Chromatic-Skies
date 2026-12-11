using System.Collections;
using UnityEngine;
using static MathHelper;

public class ScorpioBullet60 : BossBullet
{
    protected override float MaxLifetime => Mathf.Infinity;

    protected override IEnumerator Move()
    {
        Vector3 v = transform.position - (3f * transform.up.RotateVectorBy(PositiveOrNegativeOne * Random.Range(60f, 80f)));
        yield return parentShip.MoveTo(v, 1f);
    }
}