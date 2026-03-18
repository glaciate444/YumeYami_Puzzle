/* ===========================================================
 * Script Name : PuzzlePiece.cs
 * ピーススクリプト（UI・GridLayoutGroup対応版）
 * ==============================================================*/
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class PuzzlePiece : MonoBehaviour
{
    [Header("Index Management")]
    public int correctIndex;
    public int currentIndex;

    private bool isLocked = false;
    private bool isMoving = false;

    [Header("References")]
    private Image image; // ★Imageに戻す
    private Button button;
    private PuzzleManager manager;
    public GameController gc;

    private Color defaultColor = Color.white;
    private Color selectedColor = new Color(0.7f, 0.7f, 0.7f);

    void Awake()
    {
        image = GetComponent<Image>(); // ★Imageに戻す
        button = GetComponent<Button>();
        if (button != null) button.onClick.AddListener(OnPieceClicked);
    }

    void Start() { gc = FindObjectOfType<GameController>(); }

    public void Initialize(int index, PuzzleManager puzzleManager)
    {
        correctIndex = index;
        currentIndex = index;
        manager = puzzleManager;
    }

    // ★ Spriteを受け取る方式に戻す
    public void SetSprite(Sprite sprite)
    {
        if (image != null) image.sprite = sprite;
    }

    private void OnPieceClicked()
    {
        if (isLocked || isMoving) return;
        manager.SelectPiece(this);
    }

    public void SetSelected(bool isSelected)
    {
        if (image != null && !isLocked)
        {
            image.color = isSelected ? selectedColor : defaultColor;
        }
    }

    public bool IsLocked() => isLocked;
    public bool IsMoving() => isMoving;

    public bool IsInCorrectPosition()
    {
        float rotationZ = Mathf.Abs(transform.rotation.eulerAngles.z % 360);
        bool isRotationCorrect = Mathf.Approximately(rotationZ, 0f) || rotationZ < 1f;
        return (currentIndex == correctIndex) && isRotationCorrect;
    }

    public void CheckPlacement()
    {
        if (manager != null && manager.isShuffling) return;
        if (isLocked || isMoving) return;
        if (IsInCorrectPosition()) ConfirmPlacement();
    }

    private void ConfirmPlacement()
    {
        if (IsInCorrectPosition())
        {
            isLocked = true;
            isMoving = false;
            SetSelected(false);
            Debug.Log($"{name} is locked at the correct index: {correctIndex}");
            if (manager != null) manager.UpdateRemainingPieces();
        }
    }

    public void OnRotate()
    {
        if (isLocked || isMoving) return;
        isMoving = true;
        transform.DORotate(new Vector3(0, 0, transform.rotation.eulerAngles.z + 90), 0.2f)
            .SetEase(Ease.OutCubic)
            .OnComplete(() => { isMoving = false; CheckPlacement(); });
    }

    public void LockPiece() { isLocked = true; }
}