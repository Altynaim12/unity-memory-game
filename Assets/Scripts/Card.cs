using UnityEngine;
using UnityEngine.UI;

public class Card : MonoBehaviour
{
    [HideInInspector] public int id;
    [HideInInspector] public GameManager gameManager;

    [SerializeField] private Image frontImage; // картинка с животным/ягодой
    [SerializeField] private Image backImage;  // карта рубашкой вверх
    private Button button;

    private bool isRevealed = false;
    private bool isMatched = false;

    private void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(OnClick);
    }

    public void Setup(Sprite frontSprite, int cardId, GameManager manager)
    {
        frontImage.sprite = frontSprite;
        id = cardId;
        gameManager = manager;
        HideImmediate();
    }

    private void OnClick()
    {
        if (isMatched || isRevealed) return;
        gameManager.OnCardClicked(this);
    }

    public void Reveal()
    {
        isRevealed = true;
        frontImage.gameObject.SetActive(true);
        backImage.gameObject.SetActive(false);
    }

    public void Hide()
    {
        isRevealed = false;
        frontImage.gameObject.SetActive(false);
        backImage.gameObject.SetActive(true);
    }

    public void HideImmediate()
    {
        isRevealed = false;
        frontImage.gameObject.SetActive(false);
        backImage.gameObject.SetActive(true);
    }

    public void SetMatched()
    {
        isMatched = true;
        button.interactable = false;
    }
}
