using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    public PlayerMovement movement;
    public GameManager gameManager;
    void OnCollisionEnter(Collision collisionInfo)
    {
        if (collisionInfo.collider.tag == "Obstacle"){
            Debug.Log("hi");
            movement.enabled = false;
            FindAnyObjectByType<GameManager>().CompleteLevel();
        }
    }
}
