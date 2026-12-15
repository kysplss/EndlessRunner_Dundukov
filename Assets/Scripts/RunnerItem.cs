using UnityEngine;
public class RunnerItem:MonoBehaviour {
 public int kind;
 void FixedUpdate(){var m=GameManager.Instance;if(m==null||!m.IsRunning)return;var rb=GetComponent<Rigidbody2D>();rb.MovePosition(rb.position+Vector2.left*m.WorldSpeed*Time.fixedDeltaTime);if(rb.position.x< -12)m.Release(this);}
 void OnTriggerEnter2D(Collider2D other){var m=GameManager.Instance;if(m==null||!m.IsRunning||!other.CompareTag("Player"))return;if(kind==3){m.AddScore(5);m.Release(this);}else m.GameOver();}
}
