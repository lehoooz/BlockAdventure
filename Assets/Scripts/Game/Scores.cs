using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public class BestScoreData
{
    public int score = 0;
}


public class Scores : MonoBehaviour
{
    public SquareTextureData squareTextureData;
    public TMP_Text socreText;

    private bool newBestScore;
    private BestScoreData bestScore_ = new BestScoreData();
    private int currentScores_;

    private string bestScoreKey_ = "leoleo";


    private void Awake()
    {
        if (BinaryDataStream.Exist(bestScoreKey_))
        {
            StartCoroutine(ReadDataFile());
        }
    }

    private IEnumerator ReadDataFile()
    {
        bestScore_ = BinaryDataStream.Read<BestScoreData>(bestScoreKey_);
        yield return new WaitForEndOfFrame();
        GameEvent.UpdateBestScoreBar(currentScores_, bestScore_.score);
    }

    void Start()
    {
        currentScores_ = 0;
        newBestScore = false;
        squareTextureData.SetStartColor();
        UpdateScoreText(); 
    }

    private void OnEnable()
    {
        GameEvent.AddScore += AddScores;
        GameEvent.GameOver += SaveBestScore;
    }

    private void OnDisable()
    {
        GameEvent.AddScore -= AddScores;
        GameEvent.GameOver -= SaveBestScore;
    }

    public void SaveBestScore(bool newBestScores)
    {
        BinaryDataStream.Save<BestScoreData>(bestScore_, bestScoreKey_);
    }

    private void AddScores(int socres)
    {
        currentScores_ += socres;
        if (currentScores_ > bestScore_.score)
        {
            newBestScore = true;
            bestScore_.score = currentScores_;
            SaveBestScore(true);
        }

        UpdateSquareColor();
        GameEvent.UpdateBestScoreBar(currentScores_, bestScore_.score);
        UpdateScoreText();
    }

    public void UpdateSquareColor()
    {
        if (GameEvent.UpdateSquareColor != null && currentScores_ >= squareTextureData.tresholdVal)
        {
            squareTextureData.UpdateColors(currentScores_);
            GameEvent.UpdateSquareColor(squareTextureData.currentColor);
        }
    }

    private void UpdateScoreText()
    {
        socreText.text = currentScores_.ToString();
    }
}
