using UnityEngine;
using UnityEngine.SceneManagement;

public class CorrectLevelComplete : MonoBehaviour
{
   public void LoadNextLevel(){
      SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
   }
}
