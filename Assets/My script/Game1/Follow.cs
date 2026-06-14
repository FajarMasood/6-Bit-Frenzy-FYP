using UnityEngine;

public class Follow : MonoBehaviour
{
    public Transform player1;
    public float smoothNess=2f;
   //update is called once per frame
    void Update()
    {
        if(FindObjectOfType<player1>()==null)
        {
            return;
        }
        Vector3 targetPos=new Vector3(player1.position.x,transform.position.y,transform.position.z);
        transform.position=Vector3.Lerp(transform.position,targetPos,smoothNess*Time.deltaTime);
    }
}
