using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PrototypeBoard : MonoBehaviour
{
    private static readonly string[] StartingIngredients =
    {
        "rum", "lime", "sugar", "sugar", "mint", "soda", "soda", "strawberry"
    };

    private readonly RectTransform[] slots = new RectTransform[12];
    private readonly PrototypeBoardCard[] cards = new PrototypeBoardCard[12];
    private RectTransform board;
    private Canvas canvas;
    private PrototypeIngredients ingredients;
    private PrototypeBoardCard selected;
    private Text details;
    private Button finishButton;

    private void Start()
    {
        ingredients = GetComponent<PrototypeIngredients>();
        var canvasObject = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 1f;

        var background = CreateImage("Background", canvas.transform, new Color(0.16f, 0.08f, 0.06f));
        Stretch(background.rectTransform);

        board = CreateImage("Board", canvas.transform, new Color(0.26f, 0.13f, 0.08f)).rectTransform;
        board.anchorMin = board.anchorMax = new Vector2(0.5f, 0.5f);
        board.sizeDelta = new Vector2(780, 600);
        board.anchoredPosition = Vector2.zero;

        var panel = CreateImage("Card details", canvas.transform, new Color(0.26f, 0.13f, 0.08f));
        panel.rectTransform.anchorMin = panel.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        panel.rectTransform.sizeDelta = new Vector2(460, 600);
        panel.rectTransform.anchoredPosition = new Vector2(650, 0);
        var detailsObject = new GameObject("Details", typeof(RectTransform), typeof(Text));
        detailsObject.transform.SetParent(panel.transform, false);
        details = detailsObject.GetComponent<Text>();
        details.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        details.fontSize = 29;
        details.color = new Color(0.96f, 0.87f, 0.68f);
        details.alignment = TextAnchor.UpperLeft;
        details.raycastTarget = false;
        details.rectTransform.anchorMin = new Vector2(0, 0);
        details.rectTransform.anchorMax = new Vector2(1, 1);
        details.rectTransform.offsetMin = new Vector2(24, 120);
        details.rectTransform.offsetMax = new Vector2(-24, -24);

        var finishImage = CreateImage("Finish", panel.transform, new Color(0.72f, 0.48f, 0.21f));
        finishImage.rectTransform.anchorMin = finishImage.rectTransform.anchorMax = new Vector2(0.5f, 0);
        finishImage.rectTransform.sizeDelta = new Vector2(380, 70);
        finishImage.rectTransform.anchoredPosition = new Vector2(0, 55);
        finishButton = finishImage.gameObject.AddComponent<Button>();
        finishButton.onClick.AddListener(FinishSelected);
        var finishLabelObject = new GameObject("Label", typeof(RectTransform), typeof(Text));
        finishLabelObject.transform.SetParent(finishImage.transform, false);
        var finishLabel = finishLabelObject.GetComponent<Text>();
        finishLabel.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        finishLabel.text = "Закончить";
        finishLabel.fontSize = 30;
        finishLabel.alignment = TextAnchor.MiddleCenter;
        finishLabel.color = new Color(0.20f, 0.10f, 0.07f);
        finishLabel.raycastTarget = false;
        Stretch(finishLabel.rectTransform);
        RefreshDetails();

        for (int i = 0; i < slots.Length; i++)
        {
            var slot = CreateImage("Slot " + (i + 1), board, new Color(0.37f, 0.23f, 0.16f));
            slots[i] = slot.rectTransform;
            slots[i].anchorMin = slots[i].anchorMax = new Vector2(0.5f, 0.5f);
            slots[i].sizeDelta = new Vector2(164, 174);
            slots[i].anchoredPosition = new Vector2((i % 4 - 1.5f) * 186, (1 - i / 4) * 190);

            if (i < StartingIngredients.Length)
            {
                var definition = ingredients.Find(StartingIngredients[i]);
                var card = CreateImage("Card " + definition.id, board, new Color(0.96f, 0.87f, 0.68f));
                card.rectTransform.anchorMin = card.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
                card.rectTransform.sizeDelta = new Vector2(150, 160);
                card.rectTransform.anchoredPosition = slots[i].anchoredPosition;
                card.gameObject.AddComponent<CanvasGroup>();
                var labelObject = new GameObject("Name", typeof(RectTransform), typeof(Text));
                labelObject.transform.SetParent(card.transform, false);
                var label = labelObject.GetComponent<Text>();
                label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                label.text = definition.displayName;
                label.fontSize = 28;
                label.alignment = TextAnchor.MiddleCenter;
                label.color = new Color(0.20f, 0.10f, 0.07f);
                label.raycastTarget = false;
                Stretch(label.rectTransform);
                cards[i] = card.gameObject.AddComponent<PrototypeBoardCard>();
                cards[i].Initialize(this, i, new PrototypeMixture(definition), label);
            }
        }
    }

    private static Image CreateImage(string name, Transform parent, Color color)
    {
        var child = new GameObject(name, typeof(RectTransform), typeof(Image));
        child.transform.SetParent(parent, false);
        var image = child.GetComponent<Image>();
        image.color = color;
        return image;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    public void Drag(PrototypeBoardCard card, PointerEventData eventData)
    {
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(board, eventData.position,
                eventData.pressEventCamera, out var position))
            card.Rect.anchoredPosition = position;
    }

    public void Select(PrototypeBoardCard card)
    {
        SetSelection(selected == card ? null : card);
    }

    private void SetSelection(PrototypeBoardCard card)
    {
        if (selected != null) selected.SetSelected(false);
        selected = card;
        if (selected != null) selected.SetSelected(true);
        RefreshDetails();
    }

    private void FinishSelected()
    {
        if (selected == null || selected.IsFinished || !selected.Mixture.IsLiquid) return;
        selected.Finish();
        RefreshDetails();
    }

    private void RefreshDetails()
    {
        finishButton.interactable = selected != null && !selected.IsFinished && selected.Mixture.IsLiquid;
        if (selected == null)
        {
            details.text = "Выберите карточку";
            return;
        }

        var mixture = selected.Mixture;
        string composition = "";
        foreach (string id in new[] { "rum", "lime", "sugar", "mint", "soda", "strawberry" })
        {
            int count = mixture.Count(id);
            if (count > 0) composition += ingredients.Find(id).displayName + " ×" + count + "\n";
        }
        string state = selected.IsFinished ? "Готовый напиток" :
            mixture.IsLiquid ? "Можно закончить" : "Нужен жидкий ингредиент";
        details.text = selected.DisplayName + "\n" + state + "\n\n" + composition +
            "\nСладость: " + mixture.Sweetness + "\nКислотность: " + mixture.Acidity +
            "\nКрепость: " + mixture.Strength + "\nСвежесть: " + mixture.Freshness;
    }

    public void Drop(PrototypeBoardCard card, PointerEventData eventData)
    {
        int target = -1;
        for (int i = 0; i < slots.Length; i++)
        {
            if (RectTransformUtility.RectangleContainsScreenPoint(slots[i], eventData.position,
                    eventData.pressEventCamera))
            {
                target = i;
                break;
            }
        }

        if (target >= 0 && target != card.Slot && cards[target] != null)
        {
            if (card.IsFinished || cards[target].IsFinished)
            {
                card.Rect.anchoredPosition = slots[card.Slot].anchoredPosition;
                return;
            }
            cards[target].SetMixture(PrototypeMixture.Combine(cards[target].Mixture, card.Mixture));
            if (selected == card || selected == cards[target]) SetSelection(cards[target]);
            cards[card.Slot] = null;
            Destroy(card.gameObject);
            return;
        }

        if (target >= 0 && cards[target] == null)
        {
            cards[card.Slot] = null;
            cards[target] = card;
            card.SetSlot(target);
        }

        card.Rect.anchoredPosition = slots[card.Slot].anchoredPosition;
    }
}

public class PrototypeBoardCard : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
{
    private PrototypeBoard board;
    private CanvasGroup group;
    private Text label;
    public int Slot { get; private set; }
    public RectTransform Rect { get; private set; }
    public PrototypeMixture Mixture { get; private set; }
    public bool IsFinished { get; private set; }
    public string DisplayName => label.text;

    public void Initialize(PrototypeBoard owner, int slot, PrototypeMixture mixture, Text cardLabel)
    {
        board = owner;
        Slot = slot;
        Mixture = mixture;
        label = cardLabel;
        Rect = GetComponent<RectTransform>();
        group = GetComponent<CanvasGroup>();
    }

    public void SetSlot(int slot) { Slot = slot; }

    public void SetSelected(bool selected)
    {
        GetComponent<Image>().color = selected ? new Color(0.98f, 0.72f, 0.32f) : new Color(0.96f, 0.87f, 0.68f);
    }

    public void Finish()
    {
        IsFinished = true;
        switch (Mixture.RecipeId)
        {
            case "daiquiri": label.text = "Daiquiri"; break;
            case "mojito": label.text = "Mojito"; break;
            case "berry_fizz": label.text = "Berry Fizz"; break;
            default: label.text = "Авторский напиток"; break;
        }
    }

    public void OnPointerClick(PointerEventData eventData) { board.Select(this); }

    public void SetMixture(PrototypeMixture mixture)
    {
        Mixture = mixture;
        switch (mixture.RecipeId)
        {
            case "lime_syrup": label.text = "Лаймовый сироп"; break;
            case "berry_syrup": label.text = "Ягодный сироп"; break;
            default: label.text = "Смесь"; break;
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        transform.SetAsLastSibling();
        group.blocksRaycasts = false;
        board.Drag(this, eventData);
    }

    public void OnDrag(PointerEventData eventData) { board.Drag(this, eventData); }

    public void OnEndDrag(PointerEventData eventData)
    {
        board.Drop(this, eventData);
        group.blocksRaycasts = true;
    }
}
