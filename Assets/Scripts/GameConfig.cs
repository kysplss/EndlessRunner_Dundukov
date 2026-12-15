using UnityEngine;
[CreateAssetMenu(menuName="Runner/Game Config")]
public class GameConfig : ScriptableObject {
 public float baseWorldSpeed=5, maxWorldSpeed=15, speedIncreasePerSecond=.15f, spawnInterval=1.8f, minSpawnInterval=.7f, coinSpawnChance=.6f;
 public int obstaclePoolSize=15, coinPoolSize=20;
 public bool usePool=true;
}
