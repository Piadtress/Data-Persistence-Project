using UnityEngine;
using System.IO;

public class TopScoreRecorder : MonoBehaviour
{
    public static TopScoreRecorder Instance;
    public TopScorer topScorer;
    string path;
    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        path = Application.persistentDataPath + "/TopScorer.json";
    }

    [System.Serializable]
    public class TopScorer
    {
        public string nickName;
        public int score;
    }

    public void SaveTopScorer()
    {
        TopScorer ts = new TopScorer();
        ts.nickName = MenuMainBridge.Instance.nickName;
        ts.score = MenuMainBridge.Instance.score;
        
        string json = JsonUtility.ToJson(ts);
        File.WriteAllText(path, json);
    }

    public void LoadTopScorer()
    {
        if (File.Exists(path))
        {
            string json = File.ReadAllText(path);
            if (topScorer != null)
            {
                JsonUtility.FromJsonOverwrite(json, topScorer);
            }
            else
            {
                topScorer = JsonUtility.FromJson<TopScorer>(json);
            }
        }
        MenuMainBridge.Instance.topScoreScore = topScorer.score;
        MenuMainBridge.Instance.topScoreNickName = topScorer.nickName;
    }
}