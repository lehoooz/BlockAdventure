using System;
using UnityEngine;

public class GameEvent : MonoBehaviour
{
    public static Action<bool> GameOver;

    public static Action<int> AddScore;

    public static Action CheckIfShapeCanBePlaced;

    public static Action MoveShapeToStartPosition;

    public static Action RequestNewShape;

    public static Action SetShapeInActive;

    public static Action<int, int> UpdateBestScoreBar;

    public static Action<Config.SquareColor> UpdateSquareColor;

    public static Action ShowCongratulationWritings;

    public static Action<Config.SquareColor> ShowBonusScreen;
}
