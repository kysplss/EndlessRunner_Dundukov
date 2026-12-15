using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class GameManager:MonoBehaviour {
 public static GameManager Instance; public GameConfig config; public GameObject[] prefabs; public Text scoreText,bestText; public GameObject gameOverPanel; public PlayerController player; public ObjectPool pool;
 public bool IsRunning{get;private set;} public float WorldSpeed{get;private set;} int score;float elapsed,second; public bool Pooled{get;private set;}
 void Awake(){Instance=this;}
 void Start(){Pooled=config.usePool;WorldSpeed=config.baseWorldSpeed;for(int i=0;i<4;i++)pool.Prepare(i,prefabs[i],i==3?config.coinPoolSize:config.obstaclePoolSize);gameOverPanel.SetActive(false);IsRunning=true;Refresh();}
 void Update(){if(!IsRunning)return;elapsed+=Time.deltaTime;second+=Time.deltaTime;WorldSpeed=Mathf.Min(config.maxWorldSpeed,config.baseWorldSpeed+elapsed*config.speedIncreasePerSecond);if(second>=1){second-=1;AddScore(1);}}
 public void AddScore(int n){if(!IsRunning)return;score+=n;Refresh();}
 void Refresh(){scoreText.text="SCORE  "+score;}
 public void Release(RunnerItem item){pool.Release(item.kind,item.gameObject,Pooled);}
 public void GameOver(){if(!IsRunning)return;IsRunning=false;player.Stop();int best=Mathf.Max(score,PlayerPrefs.GetInt("RunnerBest",0));PlayerPrefs.SetInt("RunnerBest",best);PlayerPrefs.Save();bestText.text="Score: "+score+"\nBest: "+best;gameOverPanel.SetActive(true);}
 public void RestartGame(){SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);}
}
