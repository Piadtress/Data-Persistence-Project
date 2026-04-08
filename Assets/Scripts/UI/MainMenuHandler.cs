using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuHandler : MonoBehaviour
{
    public TMP_InputField textBox;
    public TMP_Text topScoreText;

    private void Start()
    {
        TopScoreRecorder.Instance.LoadTopScorer();
        if (TopScoreRecorder.Instance.topScorer != null)
            topScoreText.text = $"Top Score: {TopScoreRecorder.Instance.topScorer.nickName} {TopScoreRecorder.Instance.topScorer.score}";
    }

    private void Update()
    {
        if (SceneManager.GetActiveScene().buildIndex == 0)
        {
            if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();     
#endif
            }
        }
    }
    public void StartGame()
    {
        MenuMainBridge.Instance.nickName = textBox.text;

        if (MenuMainBridge.Instance.nickName != "")
            SceneManager.LoadScene(1);
    }
}
