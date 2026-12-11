using System.Collections;
using UnityEngine;

public class ScorpioBullet61 : BossBullet, ITimestoppable
{
    new CircleCollider2D collider;
    protected override int CollisionMask => base.CollisionMask | 1 << LayerMask.NameToLayer("Enemy bullet");

    protected override float MaxLifetime => 20f;

    #region Interface impl.

    public Color OriginalColour { get; set; }
    public bool HasStopped { get; set; }

    public void Stop()
    {
        StopAllCoroutines();

        SpriteRenderer.color = Color.white;
        MoveSpeed = 0f;
        collider.enabled = false;
    }

    public void Resume()
    {
        StartCoroutine(ResumeMove());
    }

    public IEnumerator ResumeMove()
    {
        collider.enabled = true;
        yield return this.LerpSpeed(0f, -2f, 2f);
    }

    #endregion

    protected override void Awake()
    {
        base.Awake();

        collider = GetComponent<CircleCollider2D>();
        collider.enabled = false;
    }

    protected override void OnEnable()
    {
        base.OnEnable();

        OriginalColour = SpriteRenderer.color;
        collider.enabled = true;
        HasStopped = false;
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

        CheckCollisionWith<ScorpioBullet0>();
        CheckCollisionWith<ScorpioBullet60>();
    }

    protected override void HandleCollision(Collider2D coll)
    {
        base.HandleCollision(coll);

        if (coll.TryGetComponent(out ScorpioBullet0 _) && !HasStopped)
        {
            Stop();
            HasStopped = true;
        }
        if (coll.TryGetComponent(out ScorpioBullet60 _))
        {
            Destroy();
        }
    }

    protected override IEnumerator Move()
    {
        yield return this.LerpSpeed(3f, 0.5f, 0.5f);
    }

    public override void Destroy()
    {
        collider.enabled = false;
        base.Destroy();
    }
}