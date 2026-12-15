
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneNavigation : MonoBehaviour
{
    public void StartGame()
{
    UnityEngine.SceneManagement.SceneManager
        .LoadScene("HospitalSimulation");
}

public void QuitGame()
{
    Application.Quit();
}
}