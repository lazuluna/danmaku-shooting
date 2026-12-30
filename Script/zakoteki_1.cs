using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class zakoteki_1 : MonoBehaviour, IDamageable
{
    [Header("HP")]
    [SerializeField] private int HP = 10;

    [Header("弾の加速度")]
    [SerializeField] private float accel;

    [Header("弾プレハブ1")]
    [SerializeField] private GameObject bulletPrefab1;

    [Header("弾プレハブ2")]
    [SerializeField] private GameObject bulletPrefab2;

    [Header("発射位置")]
    [SerializeField] private Transform firePoint;

    bool isShooting = false;
    bool isDead = false;

    void Start()
    {
        StartCoroutine(ShootLoop());
    }

    void Update()
    {
        CheckOutOfScreen();
    }

    public void Damage(int value)
    {
        HP -= value;
        Debug.Log($"Enemy HP: {HP}");

        if (HP <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        if (isDead) return;
        isDead = true;

        EnemyManager.Instance.UnregisterEnemy();
        StopAllCoroutines();
        Destroy(gameObject);
    }

    // ====== 弾幕パターン ======
    IEnumerator zakoPattern()
    {
        #region 変更前
        // float angle = 40f;

        // for (int i = 0; i < 50; i++)
        // {
        //     angle += 10f;
        //     if (angle >= 150f)
        //         break;

        //     Quaternion rot = Quaternion.AngleAxis(angle, Vector3.forward);

        //     // ▼ Instantiate → BulletManager に変更
        //     GameObject obj = BulletManager.Instance.GetBullet(bulletPrefab2, firePoint.position, rot);
        //     Bullet b = obj.GetComponent<Bullet>();
        //     b.accel = accel;
        //     b.changeSpeed = true;

        //     yield return new WaitForSeconds(0.05f);
        // }
        #endregion 

        #region 変更後
        float angle = 130f;

        for (int i = 0; i < 50; i++)
        {
            angle += 10f;
            if (angle >= 270f)
                break;

            // ★ 角度 → 方向ベクトル
            float rad = angle * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(rad), Mathf.Sin(rad));
            // ★ 回転は identity でOK（Bullet側で設定する）
            GameObject obj = BulletManager.Instance.GetBullet(
                bulletPrefab2,
                firePoint.position,
                Quaternion.identity
            );
            Bullet b = obj.GetComponent<Bullet>();

            // ★ 必須
            b.Fire(dir);

            

            yield return new WaitForSeconds(0.05f);
        }
        #endregion
    }

    // ====== 画面外に出たら敵を消す（弾発射は止めない）======
    void OnBecameInvisible()
    {
        if (isDead) return;
        isDead = true;

        Die();   // 敵自体を消す
    }

    void CheckOutOfScreen()
    {
        if (isDead) return;

        Vector3 viewPos = transform.position;

        // viewPos.x, y は 0〜1 が画面内
        if (viewPos.x < -8.3f ||
            viewPos.x > 0.8f ||
            viewPos.y < -4.5f ||
            viewPos.y > 5.4f)
        {
            Die();
        }
    }

    // ====== 発射ループ ======
    IEnumerator ShootLoop()
    {
        if (isShooting) yield break;
        isShooting = true;

        while (HP > 0)
        {
            yield return StartCoroutine(zakoPattern());
            yield return new WaitForSeconds(3f);
        }

        isShooting = false;
    }
}
