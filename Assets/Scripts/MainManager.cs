using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainManager : MonoBehaviour
{
    public Brick BrickPrefab;
    public int LineCount = 6;
    public Rigidbody Ball;

    public Text ScoreText;
    public Text TopScoreText;
    public GameObject GameOverText;

    private bool m_Started = false;
    private int m_Points;

    private bool m_GameOver = false;

    void Start()
    {
        TopScoreRecorder.Instance.LoadTopScorer();
        ShowNickName();
        UpdateTopScore();

        const float step = 0.6f;
        int perLine = Mathf.FloorToInt(4.0f / step);

        int[] pointCountArray = new[] { 1, 1, 2, 2, 5, 5 };
        for (int i = 0; i < LineCount; ++i)
        {
            for (int x = 0; x < perLine; ++x)
            {
                Vector3 position = new Vector3(-1.5f + step * x, 2.5f + i * 0.3f, 0);
                var brick = Instantiate(BrickPrefab, position, Quaternion.identity);
                brick.PointValue = pointCountArray[i];
                brick.onDestroyed.AddListener(AddPoint);
            }
        }
    }

    private void Update()
    {
        if (!m_Started)
        {
            if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                SceneManager.LoadScene(0);
            }

            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                m_Started = true;
                float randomDirection = Random.Range(-1.0f, 1.0f);
                Vector3 forceDir = new Vector3(randomDirection, 1, 0);
                forceDir.Normalize();

                Ball.transform.SetParent(null);
                Ball.AddForce(forceDir * 2.0f, ForceMode.VelocityChange);
            }
        }
        else if (m_GameOver)
        {
            if (Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            }
        }
    }

    void AddPoint(int point)
    {
        m_Points += point;
        if (MenuMainBridge.Instance.nickName != null)
            ScoreText.text = $"{MenuMainBridge.Instance.nickName} Score: {m_Points}";
    }
    void ShowNickName()
    {
        if (MenuMainBridge.Instance.nickName != null)
            ScoreText.text = $"{MenuMainBridge.Instance.nickName} Score: {m_Points}";
    }
    void UpdateTopScore()
    {
        if (TopScoreRecorder.Instance.topScorer != null)
            TopScoreText.text = $"Top Score: {TopScoreRecorder.Instance.topScorer.nickName} {TopScoreRecorder.Instance.topScorer.score}";
    }
    void CheckTopScore()
    {
        if (m_Points > MenuMainBridge.Instance.topScoreScore)
        {
            MenuMainBridge.Instance.score = m_Points;
            TopScoreRecorder.Instance.SaveTopScorer();
            Debug.Log("New Top Score");
        }
    }

    public void GameOver()
    {
        CheckTopScore();
        m_GameOver = true;
        m_Started = false;
        GameOverText.SetActive(true);
    }
}