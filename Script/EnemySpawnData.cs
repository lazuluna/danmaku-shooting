using UnityEngine;

[System.Serializable]
public class EnemySpawnData
{
    public GameObject enemyPrefab; // 出す敵
    public Transform spawnPoint;   // 出現位置
    public float delay;            // 次の敵までの待ち時間
}
