using UnityEngine;
public class CustomerAgent : MonoBehaviour
{
    public float walkSpeed=1.1f; Vector3 destination; float life=70;
    void Start(){ChooseDestination();}
    void Update(){life-=Time.deltaTime;Vector3 d=destination-transform.position;d.y=0;if(d.magnitude<.25f)ChooseDestination();else{transform.position+=d.normalized*walkSpeed*Time.deltaTime;transform.rotation=Quaternion.Slerp(transform.rotation,Quaternion.LookRotation(d),Time.deltaTime*5);}if(life<=0)Destroy(gameObject);}
    void ChooseDestination(){destination=new Vector3(Random.Range(-4.5f,4.5f),transform.position.y,Random.Range(-4f,2f));}
}
