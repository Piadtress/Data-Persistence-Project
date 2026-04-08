using UnityEngine;

public class MenuMainBridge : MonoBehaviour
{
    public static MenuMainBridge Instance;
    public string nickName;
    public string topScoreNickName;
    public int score = 0;
    public int topScoreScore = 0;
    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
