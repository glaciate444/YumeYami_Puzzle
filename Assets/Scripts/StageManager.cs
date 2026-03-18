/* ===========================================================
 * Script Name : StageManager.cs
 * ステージ管理スクリプト
 * Update : 2025/01/23
 * Ver 0.00a : 作成
 * ==============================================================*/
using UnityEngine;

[CreateAssetMenu(fileName = "NewStageManager", menuName = "Puzzle/Stage Manager")]
public class StageManager : ScriptableObject
{
    public PuzzleData[] puzzles; // **各ステージのパズルデータ**
    public int[] stageColumns;     // **各ステージの列数（横の分割数）**
    public float[] stageTimes;   // **各ステージの制限時間**
    public int[] stageClearBonus; // **各ステージのクリアボーナス**

    public PuzzleData GetPuzzleData(int stageIndex)
    {
        if (stageIndex >= 0 && stageIndex < puzzles.Length)
        {
            return puzzles[stageIndex];
        }
        Debug.LogError("Invalid stage index!");
        return null;
    }
}