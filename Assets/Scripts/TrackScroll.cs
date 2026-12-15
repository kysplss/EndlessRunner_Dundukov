using UnityEngine;
public class TrackScroll:MonoBehaviour {public float factor=1;public float span=18;void Update(){var m=GameManager.Instance;if(m==null||!m.IsRunning)return;transform.position+=Vector3.left*m.WorldSpeed*factor*Time.deltaTime;if(transform.position.x< -span/2)transform.position+=Vector3.right*span;}}
