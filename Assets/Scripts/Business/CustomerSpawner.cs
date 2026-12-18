using UnityEngine;
public class CustomerSpawner : MonoBehaviour
{
    public GameObject customerPrefab; public int maxCustomers=8; public float spawnInterval=9; public Vector2 spawnArea=new Vector2(5,6); float timer;
    void Update(){timer+=Time.deltaTime;if(timer<spawnInterval)return;timer=0;if(transform.childCount>=maxCustomers||!customerPrefab)return;Vector3 p=transform.position+new Vector3(Random.Range(-spawnArea.x,spawnArea.x),0,Random.Range(-spawnArea.y,spawnArea.y));Instantiate(customerPrefab,p,Quaternion.identity,transform);}
}
