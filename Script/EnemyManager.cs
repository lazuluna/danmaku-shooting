using System.Collections;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    public static EnemyManager Instance;

    [Header("Wave設定")]
    [SerializeField] private EnemySpawnData[] wave1;
    [SerializeField] private EnemySpawnData[] wave2;
    [SerializeField] private EnemySpawnData[] wave3;

    private EnemySpawnData[][] waves;
    private int currentWaveIndex = 0;
    private int aliveEnemyCount = 0;
    private bool isSpawning = false;

    [Header("Boss")]
    [SerializeField] private Boss_GO boss;   // 既存のボス管理

    [Header("Bossカットイン")]
    [SerializeField] private BossCutIn bossCutIn;             // CutInCanvas の中の BossCutIn
    [SerializeField] private string bossName = "ボスの名前";   // 帯に表示する名前
    [SerializeField] private Sprite bossSprite;               // 右から出てくるボスの画像

    private bool bossStarted = false;   // ★ 追加：ボス戦が始まったかどうか

    private void Awake()
    {
        Instance = this;

        // ★ Inspector設定を保持したまままとめる
        waves = new EnemySpawnData[][]
        {
            wave1,
            wave2,
            wave3
        };
    }

    private void Start()
    {
        StartWave();
    }

    // =====================
    // Wave制御
    // =====================

    void StartWave()
    {
        if (currentWaveIndex >= waves.Length)
        {
            StartBoss();
            return;
        }

        StartCoroutine(SpawnWave(waves[currentWaveIndex]));
    }

    IEnumerator SpawnWave(EnemySpawnData[] wave)
    {
        isSpawning = true;

        foreach (var data in wave)
        {
            GameObject enemy = Instantiate(
                data.enemyPrefab,
                data.spawnPoint.position,
                Quaternion.identity
            );

            RegisterEnemy();

            yield return new WaitForSeconds(data.delay);
        }

        isSpawning = false;
        // 出現中に全滅させていた場合も、ここで次のWaveへ進める
        CheckWaveClear();
    }

    // =====================
    // 敵の生存管理
    // =====================

    public void RegisterEnemy()
    {
        aliveEnemyCount++;
        Debug.Log($"[Register] Alive: {aliveEnemyCount}");
    }

    public void UnregisterEnemy()
    {
        aliveEnemyCount--;
        Debug.Log($"[Unregister] Alive: {aliveEnemyCount}");

        CheckWaveClear();
    }

    // Waveクリアの判定
    void CheckWaveClear()
    {
        if (bossStarted) return;   // ボス戦が始まったらWaveは進めない

        if (aliveEnemyCount <= 0 && !isSpawning)
        {
            currentWaveIndex++;
            StartWave();
        }
    }

    // =====================
    // ボス開始
    // =====================

    void StartBoss()
    {
        if (bossStarted) return;   // 二重に始まらないようにする
        bossStarted = true;

        Debug.Log("Boss Start");

        if (bossCutIn != null)
        {
            // ★ カットインを再生し、終わってからボス戦を開始する
            bossCutIn.Play(bossName, bossSprite, () => boss.StartBoss());
        }
        else
        {
            boss.StartBoss();   // カットイン未設定ならそのまま開始
        }
    }
}
