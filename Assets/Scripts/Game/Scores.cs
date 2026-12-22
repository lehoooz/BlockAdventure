using TMPro;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Scores : MonoBehaviour
{
    public TMP_Text socreText;

    private int currentScores_;
    void Start()
    {
        currentScores_ = 0;
        UpdateScoreText();
    }

    private void OnEnable()
    {
        GameEvent.AddScore += AddScores;
    }

    private void OnDisable()
    {
        GameEvent.AddScore -= AddScores;
    }

    private void AddScores(int socres)
    {
        currentScores_ += socres;
        UpdateScoreText();
    }

    private void UpdateScoreText()
    {
        socreText.text = currentScores_.ToString();
    }
}
