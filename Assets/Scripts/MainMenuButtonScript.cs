using UnityEngine;
using UnityEngine.SceneManagement;


public class MainMenuButtonScript : MonoBehaviour
{
  [SerializeField] GameObject aboutPlane;
  [SerializeField] AudioSource buttonClickSource;
  [SerializeField] AudioClip buttonClickClip;
  public void GoToARScene()
  {
    SceneManager.LoadScene("ARScene");
  }

  public void ShowAbout()
  {
    PlayAudio();
    aboutPlane.SetActive(true);
  }

  public void HideAbout()
  {
    PlayAudio();
    aboutPlane.SetActive(false);
  }

  public void QuitApp()
  {
    PlayAudio();
    Application.Quit();
  }

  private void PlayAudio()
  {
    buttonClickSource.PlayOneShot(buttonClickClip);
  }
}
