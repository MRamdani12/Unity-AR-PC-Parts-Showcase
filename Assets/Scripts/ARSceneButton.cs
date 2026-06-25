using UnityEngine;
using UnityEngine.SceneManagement;


public class ARSceneButton : MonoBehaviour
{
  [SerializeField] AudioSource buttonClickSource;
  [SerializeField] AudioClip ButtonClickClip;


  public void GoToMainMenu()
  {
    buttonClickSource.PlayOneShot(ButtonClickClip);
    SceneManager.LoadScene("MainMenu");
  }
}
