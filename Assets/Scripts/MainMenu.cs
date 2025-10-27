using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField] TMP_Text hiScore;

    public void Start()
    {
        if (File.Exists("HiScore.bin"))
        {
            IFormatter formatter = new BinaryFormatter();
            Stream stream = new FileStream("HiScore.bin", FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite);
            hiScore.text = "High Score:\n" + (int)formatter.Deserialize(stream);
            stream.Close();
        }
        Time.timeScale = 0.0f;
    }

    public void ExitGame()
    {
        Application.Quit();
    }

    public void ShowCredits()
    {
        Debug.Log("Implement");
    }

    public void StarNewGame()
    {
        Time.timeScale = 1.0f;
        SceneManager.LoadScene("GameWorld");
    }

}
