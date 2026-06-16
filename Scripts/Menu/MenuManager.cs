using System.Collections;
using UnityEngine;

public class MenuManager : MonoBehaviour
{

    public Animator transition;

    void Start()
    {
        
    }


    public void StartGame()
    {
        AudioManager.Instance.PlaySFX("Click");
        StartCoroutine(LoadLevel());
    }

    IEnumerator LoadLevel()
    {
        transition.SetTrigger("start");

        yield return new WaitForSeconds(1);

        UnityEngine.SceneManagement.SceneManager.LoadScene("SampleScene");
    }
    
    public void QuitGame()
    {
        AudioManager.Instance.PlaySFX("Click");
        Application.Quit();
    }
}
