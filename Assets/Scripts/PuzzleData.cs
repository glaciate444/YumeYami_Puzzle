/* ===========================================================
 * Script Name : ImageSplitter.cs
 * 画像パターンスクリプト
 * Update : 2025/01/23
 * Ver 0.00a : 作成
 * ScriptableObjectを使用
 * ==============================================================*/
using UnityEngine;

[CreateAssetMenu(fileName = "PuzzleData", menuName = "Puzzle/Create New Puzzle", order = 1)]
public class PuzzleData : ScriptableObject{
    public Sprite image;       // パズルの画像
    public string puzzleName;  // パズルの名前
    public string category;    // パズルのカテゴリ（例: 簡単、動物、風景など）
}
