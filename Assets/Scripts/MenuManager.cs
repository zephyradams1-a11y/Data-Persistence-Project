using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class MenuManager : MonoBehaviour
{
    public TMP_InputField nameInput;

    




    public void StartGame()
    {
        DataManager.Instance.playerName = nameInput.text;
        SceneManager.LoadScene(1);
    }
}
