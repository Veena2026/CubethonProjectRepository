using UnityEngine;
using UnityEditor;
public class PlayerMovement : MonoBehaviour
{
    public Rigidbody rb;
    public float forwardForce = 2000f;
    public float sidewaysForce = 500f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // Update is called once per frame
    void FixedUpdate()
    {
        //add a forward force
        rb.AddForce(0,0,forwardForce*Time.deltaTime);
        if(Input.GetKey("d")){
            rb.AddForce(sidewaysForce*Time.deltaTime,0,0);
        }
        if(Input.GetKey("a")){
            rb.AddForce(-sidewaysForce*Time.deltaTime,0,0);
        }
        if (rb.position.y < -1f){
            FindAnyObjectByType<GameManager>().EndGame();
        }
        if(Input.GetKey("x")){
            UnityEditor.EditorApplication.isPlaying = false;
        }
    }
}
