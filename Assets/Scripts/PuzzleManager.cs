/* ===========================================================
 * Script Name : PuzzleManager.cs
 * パズル管理スクリプト（UI・GameController完全連携版）
 * ==============================================================*/
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PuzzleManager : MonoBehaviour
{
    [Header("References")]
    public GameController gameController;
    public GameObject piecePrefab;
    public Transform boardPanel;
    public GridLayoutGroup gridLayout;
    public Text remainingPiecesText; // UIの残りピース数テキスト

    private List<PuzzlePiece> pieces = new List<PuzzlePiece>();
    private PuzzlePiece firstSelectedPiece = null;

    // クラスの最初の方に変数を追加
    public bool isShuffling = false;

    private void Start()
    {
        // ※ GameControllerのisActionがtrueにならないとタップできないので、
        // テスト用に強制的にtrueにします。
        if (gameController != null)
        {
            gameController.isAction = true;
        }
    }

    // GameControllerから呼ばれるステージ生成メソッド
    public void NextStage(PuzzleData newPuzzle, int newRows, int newColumns, float timeLimit)
    {
        Debug.Log("NextStage started for UI...");

        // 制限時間をセット
        gameController.SetTimeLimit(timeLimit);

        // 盤面の生成と画像分割
        CreateBoard(newPuzzle.image, newColumns, newRows);

        // UIの更新
        UpdateRemainingPieces();
    }

    // 盤面の生成と画像分割（UI用）
    private void CreateBoard(Sprite sourceSprite, int columns, int rows)
    {
        // ★ 盤面(PuzzleBoard)のサイズを取得して、Cell Size（マスの大きさ）を自動計算する！
        RectTransform boardRect = boardPanel.GetComponent<RectTransform>();
        float cellWidth = boardRect.rect.width / columns;
        float cellHeight = boardRect.rect.height / rows;
        gridLayout.cellSize = new Vector2(cellWidth, cellHeight);
        gridLayout.constraintCount = columns;

        foreach (Transform child in boardPanel)
        {
            Destroy(child.gameObject);
        }
        pieces.Clear();

        // 画像の分割サイズを計算
        Rect spriteRect = sourceSprite.rect;
        float pieceWidth = spriteRect.width / columns;
        float pieceHeight = spriteRect.height / rows;

        int index = 0;
        for (int y = 0; y < rows; y++)
        {
            for (int x = 0; x < columns; x++)
            {
                GameObject pieceObj = Instantiate(piecePrefab, boardPanel);
                PuzzlePiece piece = pieceObj.GetComponent<PuzzlePiece>();

                piece.Initialize(index, this);

                // 画像の切り出し
                Rect rect = new Rect(
                    spriteRect.x + (x * pieceWidth),
                    spriteRect.y + spriteRect.height - ((y + 1) * pieceHeight),
                    pieceWidth,
                    pieceHeight
                );

                Sprite slicedSprite = Sprite.Create(sourceSprite.texture, rect, new Vector2(0.5f, 0.5f));
                piece.SetSprite(slicedSprite); // ★ SetSpriteに戻す

                pieces.Add(piece);
                index++;
            }
        }

        isShuffling = true;
        Invoke(nameof(ForceShufflePiecePositions), 0.1f);
    }

    // シャッフル（UIのSiblingIndexを入れ替える）
    private void ForceShufflePiecePositions()
    {
        if (pieces.Count == 0) return;

        int pieceCount = pieces.Count;
        List<int> shuffledIndices = new List<int>();

        for (int i = 0; i < pieceCount; i++) shuffledIndices.Add(i);

        // シャッフルアルゴリズム
        for (int i = pieceCount - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (shuffledIndices[i], shuffledIndices[j]) = (shuffledIndices[j], shuffledIndices[i]);
        }

        // 正解位置回避と適用
        for (int i = 0; i < pieceCount; i++)
        {
            PuzzlePiece piece = pieces[i];

            if (shuffledIndices[i] == piece.correctIndex)
            {
                int swapIndex = (i + 1) % pieceCount;
                (shuffledIndices[i], shuffledIndices[swapIndex]) = (shuffledIndices[swapIndex], shuffledIndices[i]);
            }

            // 回転処理（最高難易度）
            if (GameValues.gameLevel == 3)
            {
                int randomRotation = Random.Range(0, 4) * 90;
                piece.transform.rotation = Quaternion.Euler(0, 0, randomRotation);
            }

            // UI上のインデックスを適用
            piece.transform.SetSiblingIndex(shuffledIndices[i]);
            piece.currentIndex = shuffledIndices[i];
        }

        UpdateRemainingPieces();
        isShuffling = false; // ★シャッフルが終わったらフラグを下ろす
    }

    // ピースがクリックされた時の処理
    public void SelectPiece(PuzzlePiece clickedPiece)
    {
        // タイムアップ時やポーズ時は操作不可
        //if (gameController.isTimeUp || !gameController.isAction || gameController.isPause) return;

        if (firstSelectedPiece == null)
        {
            //gameController.soundEffects.PlaySound(0); // 選択音
            firstSelectedPiece = clickedPiece;
            firstSelectedPiece.SetSelected(true);
        }
        else if (firstSelectedPiece == clickedPiece)
        {
            // 同じピースをタップしたら回転（最高難易度のみ）
            if (GameValues.gameLevel == 3)
            {
                //gameController.soundEffects.PlaySound(2); // 回転音
                firstSelectedPiece.OnRotate();
            }
            else
            {
                //gameController.soundEffects.PlaySound(1); // キャンセル音
                firstSelectedPiece.SetSelected(false);
                firstSelectedPiece = null;
            }
        }
        else
        {
            // 別のピースなら入れ替え
            //gameController.soundEffects.PlaySound(3); // 入れ替え音
            SwapPieces(firstSelectedPiece, clickedPiece);
            firstSelectedPiece.SetSelected(false);
            firstSelectedPiece = null;
        }
    }

    private void SwapPieces(PuzzlePiece p1, PuzzlePiece p2)
    {
        int p1Index = p1.transform.GetSiblingIndex();
        int p2Index = p2.transform.GetSiblingIndex();

        p1.transform.SetSiblingIndex(p2Index);
        p2.transform.SetSiblingIndex(p1Index);

        int tempIndex = p1.currentIndex;
        p1.currentIndex = p2.currentIndex;
        p2.currentIndex = tempIndex;

        p1.CheckPlacement();
        p2.CheckPlacement();
    }

    // 残りピース数の更新とクリア判定（旧PuzzlePieceControllerから移植）
    public void UpdateRemainingPieces()
    {
        int lockedCount = 0;
        foreach (var piece in pieces)
        {
            if (piece.IsLocked()) lockedCount++;
        }

        int remaining = pieces.Count - lockedCount;
        if (remainingPiecesText != null)
        {
            remainingPiecesText.text = remaining.ToString();
        }

        // 全てロックされたらクリア！
        if (remaining == 0 && pieces.Count > 0)
        {
            gameController.OnStageClear();
        }
    }

    public void DeselectPiece(PuzzlePiece piece)
    {
        if (firstSelectedPiece == piece)
        {
            firstSelectedPiece = null;
        }
    }
}