using UnityEngine;

public class BossAudioManager : MonoBehaviour
{
    [SerializeField] Boss boss;

    void Awake()
    {
        boss.LoseLifeAction += OnLoseLife;
        boss.DeathAction += OnDie;
    }

    void OnLoseLife()
    {
        AudioManager.Instance.PlaySound("boss_loselife", false);
    }

    void OnDie()
    {
        //play death sfx
    }

    void OnDestroy()
    {
        boss.LoseLifeAction -= OnLoseLife;
        boss.DeathAction -= OnDie;
    }
}