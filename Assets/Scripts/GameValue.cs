/* ===========================================================
 * Script Name : GameValues.cs
 * ゲーム共通変数スクリプト
 * Update : 2024/11/22
 * Ver 0.00a : a423：エレベータでお客さんを運ぼうから転用
 * ==============================================================*/
using UnityEngine;

public class GameValues : MonoBehaviour
{
    [SerializeField]
    public static int gameMode; // ゲームモード(1:One Day Mode / 2:One Week Mode)
    public static int gameLevel; //ゲーム難易度(1:やさしい / 2:ふつう / 3:むずかしい / 4:マスター / 5:スペシャル)
    public static int gameType; // ゲームタイプ(1:Type A / 2:Type B / 3:Type C)

    public static bool isClear;

    [SerializeField]
    public static int adBannerCut = 3; //広告表示カウント、0になった時に動画広告を表示し、3に戻す。
    public static bool isSend; // 送信可能であるかの判定。 
}
