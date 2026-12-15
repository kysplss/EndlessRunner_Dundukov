using UnityEngine;
using System.Collections;
public class Spawner:MonoBehaviour {
 public GameConfig config;
 IEnumerator Start(){yield return null;float elapsed=0;while(GameManager.Instance.IsRunning){float interval=Mathf.Max(config.minSpawnInterval,config.spawnInterval-.1f*Mathf.Floor(elapsed/10));yield return new WaitForSeconds(interval);elapsed+=interval;var m=GameManager.Instance;if(!m.IsRunning)yield break;int kind=Random.Range(0,3);float x=8;float y=kind==0?-2.65f:kind==1?-1.95f:-2.85f;m.pool.Rent(kind,m.prefabs[kind],m.Pooled,new Vector3(x,y,0));if(Random.value<config.coinSpawnChance)m.pool.Rent(3,m.prefabs[3],m.Pooled,new Vector3(x-1.6f,-1.7f,0));}}
}
