using UnityEngine;
using System.Collections.Generic;
public class ObjectPool : MonoBehaviour {
 public static ObjectPool Instance;
 readonly Dictionary<int,Queue<GameObject>> queues=new();
 public void Prepare(int kind, GameObject prefab,int count){ var q=new Queue<GameObject>(); queues[kind]=q; for(int i=0;i<count;i++){var g=Instantiate(prefab,transform);g.SetActive(false);q.Enqueue(g);} }
 void Awake(){Instance=this;}
 // Fixed capacity: no allocations from Instantiate during pooled play.
 public GameObject Rent(int kind,GameObject prefab,bool pooled,Vector3 position){var q=queues[kind]; if(pooled && q.Count==0)return null; var g=pooled?q.Dequeue():Instantiate(prefab,transform);g.transform.position=position;g.GetComponent<Rigidbody2D>().position=position;g.SetActive(true);return g;}
 public void Release(int kind,GameObject g,bool pooled){if(!g.activeSelf)return;g.SetActive(false);if(pooled)queues[kind].Enqueue(g);else Destroy(g);}
}
