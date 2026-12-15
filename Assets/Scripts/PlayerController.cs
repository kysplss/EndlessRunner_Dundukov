using UnityEngine;
public class PlayerController:MonoBehaviour {
 public Transform groundCheck,visual; public LayerMask groundLayer;
 Rigidbody2D rb; BoxCollider2D box; bool jump; float slide; Vector2 touch;
 void Awake(){rb=GetComponent<Rigidbody2D>();box=GetComponent<BoxCollider2D>();}
 void Update(){if(!GameManager.Instance.IsRunning)return; if(Input.GetKeyDown(KeyCode.Space)||Input.GetKeyDown(KeyCode.UpArrow))jump=true;if(Input.GetKeyDown(KeyCode.DownArrow))slide=.8f;
 if(Input.touchCount>0){var t=Input.GetTouch(0);if(t.phase==TouchPhase.Began)touch=t.position;if(t.phase==TouchPhase.Ended){if(t.position.y-touch.y< -40 || (Mathf.Abs(t.position.y-touch.y)<40 && touch.y<Screen.height/2))slide=.8f;else jump=true;}}
 else if(Input.GetMouseButtonDown(0)){if(Input.mousePosition.y>Screen.height/2)jump=true;else slide=.8f;}}
 void FixedUpdate(){if(!GameManager.Instance.IsRunning)return;bool grounded=Physics2D.OverlapCircle(groundCheck.position,.15f,groundLayer)!=null;slide=Mathf.Max(0,slide-Time.fixedDeltaTime);bool low=slide>0&&grounded;box.size=new Vector2(.65f,low?.48f:1.2f);box.offset=new Vector2(0,low?-.36f:0);visual.localScale=new Vector3(.8f,low?.48f:1.2f,1);visual.localPosition=new Vector3(0,low?-.36f:0,0);if(jump&&grounded){slide=0;rb.linearVelocity=new Vector2(0,12);}jump=false;}
 void OnCollisionEnter2D(Collision2D c){if(c.gameObject.layer==LayerMask.NameToLayer("Obstacle"))GameManager.Instance.GameOver();}
 public void Stop(){rb.linearVelocity=Vector2.zero;rb.simulated=false;}
}
