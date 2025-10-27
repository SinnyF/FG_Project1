using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{

    [SerializeField] GameObject Pause, Select;
    public void ExitToMain()
    {
        SceneManager.LoadScene("Menu");
    }

    public void Unpause()
    {
        Time.timeScale = 1.0f;
        Pause.gameObject.SetActive(false);
    }
}
