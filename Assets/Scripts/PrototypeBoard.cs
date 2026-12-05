using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PrototypeBoard : MonoBehaviour
{
    [SerializeField] private Sprite menuBackground;
    [SerializeField] private Sprite boardBackground;
    [SerializeField] private Sprite limeSyrupSprite;
    [SerializeField] private Sprite berrySyrupSprite;
    [SerializeField] private Sprite unfinishedMixtureSprite;
    [SerializeField] private Sprite daiquiriSprite;
    [SerializeField] private Sprite mojitoSprite;
    [SerializeField] private Sprite berryFizzSprite;
    [SerializeField] private Sprite customDrinkSprite;
    private static readonly string[] StartingIngredients =
    {
        "rum", "lime", "sugar", "sugar", "mint", "soda", "soda", "strawberry"
    };

    private readonly RectTransform[] slots = new RectTransform[12];
    private readonly PrototypeBoardCard[] cards = new PrototypeBoardCard[12];
    private RectTransform board;
    private Canvas canvas;
    private RectTransform safeArea;
    private RectTransform layout;
    private PrototypeIngredients ingredients;
    private PrototypeBoardCard selected;
    private Text details;
    private Button finishButton;
    private Button discardButton;
    private Button refuseButton;
    private PrototypeShift shift;
    private int selectedCustomer;
    private const string TutorialSeenKey = "prototype_tutorial_seen";
    private GameObject tutorialPanel;
    private Text tutorialText;
    private RectTransform tutorialArrow;
    private int tutorialStep = -1;
    private readonly RectTransform[] customerTargets = new RectTransform[3];
    private readonly Text[] customerLabels = new Text[3];
    private RectTransform orderTarget;
    private Text orderText;
    private Text statusText;
    private GameObject overlay;
    private Text overlayText;
    private Button overlayContinue;
    private GameObject resultContent;
    private GameObject menuScreen;
    private RectTransform menuSafeArea;
    private RectTransform menuLayout;
    private GameObject pauseScreen;
    private Button pauseButton;
    private Button helpButton;
    private GameObject helpScreen;
    private Text helpHeading;
    private Text helpBody;
    private Text helpPageLabel;
    private Button helpPrevious;
    private Button helpNext;
    private int helpPage;
    private GameObject supplyControls;
    private Button returnSupplyButton;
    private readonly bool[] supplyTaken = new bool[3];
    private int supplyChoicesTaken;
    private static readonly string[,] SupplyOptions =
    {
        { "lime", "mint", "rum" },
        { "strawberry", "sugar", "soda" },
        { "rum", "lime", "mint" }
    };

    private void Start() { Build(true); }

    private void Build(bool openMenu)
    {
        ingredients = GetComponent<PrototypeIngredients>();
        shift = new PrototypeShift();
        var canvasObject = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 1f;

        var background = CreateImage("Background", canvas.transform, Color.white);
        background.sprite = boardBackground;
        background.raycastTarget = false;
        var backgroundFit = background.gameObject.AddComponent<AspectRatioFitter>();
        backgroundFit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        backgroundFit.aspectRatio = boardBackground.rect.width / boardBackground.rect.height;

        safeArea = new GameObject("Safe area", typeof(RectTransform)).GetComponent<RectTransform>();
        safeArea.SetParent(canvas.transform, false);
        layout = new GameObject("Layout", typeof(RectTransform)).GetComponent<RectTransform>();
        layout.SetParent(safeArea, false);
        layout.anchorMin = layout.anchorMax = new Vector2(0.5f, 0.5f);
        layout.sizeDelta = new Vector2(1920, 1080);
        UpdateSafeArea();

        board = CreateImage("Board", layout, new Color(0.26f, 0.13f, 0.08f)).rectTransform;
        board.anchorMin = board.anchorMax = new Vector2(0.5f, 0.5f);
        board.sizeDelta = new Vector2(780, 600);
        board.anchoredPosition = Vector2.zero;

        var panel = CreateImage("Card details", layout, new Color(0.26f, 0.13f, 0.08f));
        panel.rectTransform.anchorMin = panel.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        panel.rectTransform.sizeDelta = new Vector2(460, 600);
        panel.rectTransform.anchoredPosition = new Vector2(650, 0);
        var detailsObject = new GameObject("Details", typeof(RectTransform), typeof(Text));
        detailsObject.transform.SetParent(panel.transform, false);
        details = detailsObject.GetComponent<Text>();
        details.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        details.fontSize = 36;
        details.resizeTextForBestFit = true;
        details.resizeTextMinSize = 25;
        details.resizeTextMaxSize = 36;
        details.color = new Color(0.96f, 0.87f, 0.68f);
        details.alignment = TextAnchor.UpperLeft;
        details.raycastTarget = false;
        details.rectTransform.anchorMin = new Vector2(0, 0);
        details.rectTransform.anchorMax = new Vector2(1, 1);
        details.rectTransform.offsetMin = new Vector2(24, 200);
        details.rectTransform.offsetMax = new Vector2(-24, -24);

        var finishImage = CreateImage("Finish", panel.transform, new Color(0.72f, 0.48f, 0.21f));
        finishImage.rectTransform.anchorMin = finishImage.rectTransform.anchorMax = new Vector2(0.5f, 0);
        finishImage.rectTransform.sizeDelta = new Vector2(380, 70);
        finishImage.rectTransform.anchoredPosition = new Vector2(0, 140);
        finishButton = finishImage.gameObject.AddComponent<Button>();
        finishButton.onClick.AddListener(FinishSelected);
        var finishLabelObject = new GameObject("Label", typeof(RectTransform), typeof(Text));
        finishLabelObject.transform.SetParent(finishImage.transform, false);
        var finishLabel = finishLabelObject.GetComponent<Text>();
        finishLabel.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        finishLabel.text = "Закончить";
        finishLabel.fontSize = 38;
        finishLabel.fontStyle = FontStyle.Bold;
        finishLabel.alignment = TextAnchor.MiddleCenter;
        finishLabel.color = new Color(0.20f, 0.10f, 0.07f);
        finishLabel.raycastTarget = false;
        Stretch(finishLabel.rectTransform);
        var discardImage = CreateImage("Discard", panel.transform, new Color(0.58f, 0.25f, 0.18f));
        discardImage.rectTransform.anchorMin = discardImage.rectTransform.anchorMax = new Vector2(0.5f, 0);
        discardImage.rectTransform.sizeDelta = new Vector2(380, 70);
        discardImage.rectTransform.anchoredPosition = new Vector2(0, 55);
        discardButton = discardImage.gameObject.AddComponent<Button>();
        discardButton.onClick.AddListener(ConfirmDiscard);
        CreateText("Label", discardImage.transform, 30).text = "Выбросить";
        RefreshDetails();

        CreateCustomers();
        var back = CreateImage("Return to supply", layout, new Color(0.55f, 0.32f, 0.16f));
        back.rectTransform.anchorMin = back.rectTransform.anchorMax = new Vector2(0.5f, 0);
        back.rectTransform.sizeDelta = new Vector2(400, 75);
        back.rectTransform.anchoredPosition = new Vector2(0, 80);
        CreateText("Label", back.transform, 25).text = "Вернуться к поставке";
        returnSupplyButton = back.gameObject.AddComponent<Button>();
        returnSupplyButton.onClick.AddListener(ReturnToSupply);
        back.gameObject.SetActive(false);

        for (int i = 0; i < slots.Length; i++)
        {
            var slot = CreateImage("Slot " + (i + 1), board, new Color(0.37f, 0.23f, 0.16f));
            slots[i] = slot.rectTransform;
            slots[i].anchorMin = slots[i].anchorMax = new Vector2(0.5f, 0.5f);
            slots[i].sizeDelta = new Vector2(164, 174);
            slots[i].anchoredPosition = new Vector2((i % 4 - 1.5f) * 186, (1 - i / 4) * 190);

            if (i < StartingIngredients.Length) CreateCard(i, StartingIngredients[i]);
        }
        CreateNavigation();
        if (openMenu) ShowMenu();
    }

    private void Update()
    {
        if (canvas != null) UpdateSafeArea();
        if (tutorialStep >= 0) UpdateTutorial();
    }

    private void UpdateSafeArea()
    {
        Rect screenArea = Screen.safeArea;
        safeArea.anchorMin = new Vector2(screenArea.xMin / Screen.width, screenArea.yMin / Screen.height);
        safeArea.anchorMax = new Vector2(screenArea.xMax / Screen.width, screenArea.yMax / Screen.height);
        safeArea.offsetMin = safeArea.offsetMax = Vector2.zero;
        float scale = Mathf.Min(screenArea.width / (1920f * canvas.scaleFactor),
            screenArea.height / (1080f * canvas.scaleFactor));
        layout.localScale = new Vector3(scale, scale, 1f);
        if (menuSafeArea != null)
        {
            menuSafeArea.anchorMin = safeArea.anchorMin;
            menuSafeArea.anchorMax = safeArea.anchorMax;
            menuSafeArea.offsetMin = menuSafeArea.offsetMax = Vector2.zero;
            menuLayout.localScale = layout.localScale;
        }
    }

    private Button NavigationButton(string name, Transform parent, string text, Vector2 position,
        UnityEngine.Events.UnityAction action)
    {
        var image = CreateImage(name, parent, new Color(0.55f, 0.32f, 0.16f));
        image.rectTransform.anchorMin = image.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        image.rectTransform.sizeDelta = new Vector2(420, 85);
        image.rectTransform.anchoredPosition = position;
        CreateText("Label", image.transform, 30).text = text;
        var button = image.gameObject.AddComponent<Button>();
        button.onClick.AddListener(action);
        return button;
    }

    private GameObject NavigationScreen(string name, string heading)
    {
        var screen = CreateImage(name, layout, new Color(0, 0, 0, 0.9f));
        Stretch(screen.rectTransform);
        var title = CreateText("Heading", screen.transform, 48);
        title.rectTransform.anchorMin = title.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        title.rectTransform.sizeDelta = new Vector2(1200, 100);
        title.rectTransform.anchoredPosition = new Vector2(0, 270);
        title.text = heading;
        return screen.gameObject;
    }

    private void CreateNavigation()
    {
        pauseButton = NavigationButton("Pause", layout, "Пауза", new Vector2(0, 455), OpenPause);
        pauseButton.GetComponent<RectTransform>().sizeDelta = new Vector2(220, 65);
        helpButton = NavigationButton("Help", layout, "?", new Vector2(170, 455), OpenHelp);
        helpButton.GetComponent<RectTransform>().sizeDelta = new Vector2(70, 65);
        var label = helpButton.GetComponentInChildren<Text>();
        label.fontSize = label.resizeTextMaxSize = 42;
    }

    private GameObject CreateFullScreen(string name)
    {
        var screen = CreateImage(name, canvas.transform, new Color(0.16f, 0.08f, 0.06f));
        Stretch(screen.rectTransform);

        var background = CreateImage("Menu background", screen.transform, Color.white);
        background.sprite = menuBackground;
        background.raycastTarget = false;
        var fit = background.gameObject.AddComponent<AspectRatioFitter>();
        fit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        fit.aspectRatio = menuBackground.rect.width / menuBackground.rect.height;

        menuSafeArea = new GameObject("Menu safe area", typeof(RectTransform)).GetComponent<RectTransform>();
        menuSafeArea.SetParent(screen.transform, false);
        menuLayout = new GameObject("Menu layout", typeof(RectTransform)).GetComponent<RectTransform>();
        menuLayout.SetParent(menuSafeArea, false);
        menuLayout.anchorMin = menuLayout.anchorMax = new Vector2(0.5f, 0.5f);
        menuLayout.sizeDelta = new Vector2(1920, 1080);
        UpdateSafeArea();
        return screen.gameObject;
    }

    private void ShowMenu()
    {
        pauseButton.gameObject.SetActive(false);
        helpButton.gameObject.SetActive(false);
        menuScreen = CreateFullScreen("Main menu");
        var panel = CreateImage("Menu panel", menuLayout, new Color(0.12f, 0.06f, 0.04f, 0.88f));
        panel.rectTransform.anchorMin = panel.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        panel.rectTransform.sizeDelta = new Vector2(760, 590);
        var title = CreateText("Heading", panel.transform, 82);
        title.rectTransform.anchorMin = title.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        title.rectTransform.sizeDelta = new Vector2(700, 150);
        title.rectTransform.anchoredPosition = new Vector2(0, 160);
        title.text = "Vinyl Bar";
        var start = NavigationButton("Start shift", panel.transform, "Начать смену", new Vector2(0, -10),
            () => BeginShift(PlayerPrefs.GetInt(TutorialSeenKey, 0) == 0));
        var tutorial = NavigationButton("Tutorial", panel.transform, "Обучение", new Vector2(0, -120), () => BeginShift(true));
        var quit = NavigationButton("Quit", panel.transform, "Выход", new Vector2(0, -230), Application.Quit);
        foreach (var button in new[] { start, tutorial, quit })
        {
            button.GetComponent<RectTransform>().sizeDelta = new Vector2(520, 90);
            button.GetComponentInChildren<Text>().fontSize = 40;
            button.GetComponentInChildren<Text>().resizeTextMaxSize = 40;
        }
    }

    private void BeginShift(bool showTutorial)
    {
        Destroy(menuScreen);
        menuScreen = null;
        pauseButton.gameObject.SetActive(true);
        helpButton.gameObject.SetActive(true);
        if (showTutorial) StartTutorial();
    }

    private void StartTutorial()
    {
        tutorialStep = 0;
        tutorialArrow = new GameObject("Tutorial arrow", typeof(RectTransform)).GetComponent<RectTransform>();
        tutorialArrow.SetParent(layout, false);
        tutorialArrow.anchorMin = tutorialArrow.anchorMax = new Vector2(0.5f, 0.5f);
        for (int i = 0; i < 10; i++)
        {
            var outline = CreateImage("Arrow outline", tutorialArrow, new Color(0.18f, 0.07f, 0.02f));
            outline.raycastTarget = false;
            outline.rectTransform.anchorMin = outline.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            var stroke = CreateImage("Arrow stroke", outline.transform, new Color(1f, 0.84f, 0.18f));
            stroke.raycastTarget = false;
            Stretch(stroke.rectTransform);
            stroke.rectTransform.offsetMin = new Vector2(5, 0);
            stroke.rectTransform.offsetMax = new Vector2(-5, 0);
        }
        var pointer = CreateText("Arrow head", tutorialArrow, 82);
        pointer.text = "▲";
        pointer.color = new Color(1f, 0.84f, 0.18f);
        pointer.raycastTarget = false;
        pointer.rectTransform.anchorMin = pointer.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        pointer.rectTransform.sizeDelta = new Vector2(100, 100);
        var border = pointer.gameObject.AddComponent<Outline>();
        border.effectColor = new Color(0.18f, 0.07f, 0.02f);
        border.effectDistance = new Vector2(4, -4);
        var panel = CreateImage("Tutorial panel", layout, new Color(0.12f, 0.06f, 0.04f, 0.97f));
        tutorialPanel = panel.gameObject;
        panel.rectTransform.anchorMin = panel.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        panel.rectTransform.sizeDelta = new Vector2(1300, 155);
        panel.rectTransform.anchoredPosition = new Vector2(0, -415);
        tutorialText = CreateText("Tutorial text", panel.transform, 37);
        tutorialText.rectTransform.offsetMin = new Vector2(25, 12);
        tutorialText.rectTransform.offsetMax = new Vector2(-270, -12);
        var skip = NavigationButton("Skip tutorial", panel.transform, "Пропустить", new Vector2(510, 0), EndTutorial);
        skip.GetComponent<RectTransform>().sizeDelta = new Vector2(230, 75);
        UpdateTutorial();
    }

    private PrototypeBoardCard FindTutorialCard(int rum, int lime, int sugar)
    {
        foreach (var card in cards)
            if (card != null && card.Mixture.Count("rum") == rum && card.Mixture.Count("lime") == lime &&
                card.Mixture.Count("sugar") == sugar && card.Mixture.Count("mint") == 0 &&
                card.Mixture.Count("soda") == 0 && card.Mixture.Count("strawberry") == 0)
                return card;
        return null;
    }

    private void UpdateTutorial()
    {
        var rum = FindTutorialCard(1, 0, 0);
        var lime = FindTutorialCard(0, 1, 0);
        var sugar = FindTutorialCard(0, 0, 1);
        var mix = FindTutorialCard(1, 1, 0);
        var drink = FindTutorialCard(1, 1, 1);
        if (tutorialStep == 0 && selected == rum && rum != null) tutorialStep = 1;
        if (tutorialStep == 1 && mix != null) tutorialStep = 2;
        if (tutorialStep == 2 && drink != null) tutorialStep = 3;
        if (tutorialStep == 3 && drink != null && selected == drink) tutorialStep = 4;
        if (tutorialStep == 4 && drink != null && drink.IsFinished) tutorialStep = 5;

        RectTransform target = null;
        switch (tutorialStep)
        {
            case 0: tutorialText.text = "1/6  Нажми на ром, чтобы выбрать карточку."; target = rum != null ? rum.Rect : null; break;
            case 1: tutorialText.text = "2/6  Перетащи лайм на ром — ингредиенты смешаются."; target = lime != null ? lime.Rect : null; break;
            case 2: tutorialText.text = "3/6  Теперь перетащи сахар на получившуюся смесь."; target = sugar != null ? sugar.Rect : null; break;
            case 3: tutorialText.text = "4/6  Нажми на смесь, чтобы выбрать её."; target = drink != null ? drink.Rect : null; break;
            case 4: tutorialText.text = "5/6  Нажми «Закончить» — Daiquiri готов."; target = finishButton.GetComponent<RectTransform>(); break;
            case 5: tutorialText.text = "6/6  Перетащи напиток первому гостю."; target = customerTargets[0]; break;
        }
        tutorialArrow.gameObject.SetActive(target != null);
        if (target == null) return;
        Vector2 end = layout.InverseTransformPoint(target.position);
        Vector2 start = end + new Vector2(145, -135);
        Vector2 control = end + new Vector2(140, 0);
        Vector2 previous = start;
        for (int i = 0; i < 10; i++)
        {
            float t = (i + 1) / 10f;
            Vector2 point = (1 - t) * (1 - t) * start + 2 * (1 - t) * t * control + t * t * end;
            Vector2 delta = point - previous;
            var segment = (RectTransform)tutorialArrow.GetChild(i);
            segment.anchoredPosition = (point + previous) / 2f;
            segment.sizeDelta = new Vector2(25, delta.magnitude + 6);
            segment.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(-delta.x, delta.y) * Mathf.Rad2Deg);
            previous = point;
        }
        var head = (RectTransform)tutorialArrow.GetChild(10);
        head.anchoredPosition = end;
        head.localRotation = Quaternion.Euler(0, 0, 90);

    }

    private void EndTutorial()
    {
        tutorialStep = -1;
        if (tutorialPanel != null) Destroy(tutorialPanel);
        if (tutorialArrow != null) Destroy(tutorialArrow.gameObject);
        PlayerPrefs.SetInt(TutorialSeenKey, 1);
        PlayerPrefs.Save();
    }

    private void OpenHelp()
    {
        if (menuScreen != null || pauseScreen != null || helpScreen != null ||
            (overlay != null && overlay.activeSelf) || shift.Phase == PrototypeShiftPhase.Finished) return;
        var backdrop = CreateImage("Help screen", layout, new Color(0, 0, 0, 0.85f));
        Stretch(backdrop.rectTransform);
        helpScreen = backdrop.gameObject;
        var panel = CreateImage("Help panel", backdrop.transform, new Color(0.26f, 0.13f, 0.08f));
        panel.rectTransform.anchorMin = panel.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        panel.rectTransform.sizeDelta = new Vector2(1400, 850);

        helpHeading = CreateText("Help heading", panel.transform, 52);
        helpHeading.color = new Color(1f, 0.84f, 0.46f);
        helpHeading.rectTransform.anchorMin = helpHeading.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        helpHeading.rectTransform.sizeDelta = new Vector2(1240, 85);
        helpHeading.rectTransform.anchoredPosition = new Vector2(0, 315);
        helpBody = CreateText("Help body", panel.transform, 38);
        helpBody.alignment = TextAnchor.UpperLeft;
        helpBody.rectTransform.anchorMin = helpBody.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        helpBody.rectTransform.sizeDelta = new Vector2(1210, 510);
        helpBody.rectTransform.anchoredPosition = new Vector2(0, 5);
        helpPageLabel = CreateText("Help page", panel.transform, 29);
        helpPageLabel.rectTransform.anchorMin = helpPageLabel.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        helpPageLabel.rectTransform.sizeDelta = new Vector2(200, 50);
        helpPageLabel.rectTransform.anchoredPosition = new Vector2(0, -235);

        helpPrevious = NavigationButton("Help previous", panel.transform, "Назад", new Vector2(-380, -320), () => ShowHelpPage(helpPage - 1));
        helpNext = NavigationButton("Help next", panel.transform, "Дальше", new Vector2(380, -320), () => ShowHelpPage(helpPage + 1));
        var close = NavigationButton("Help close", panel.transform, "Понятно", new Vector2(0, -320), CloseHelp);
        foreach (var button in new[] { helpPrevious, helpNext, close })
            button.GetComponent<RectTransform>().sizeDelta = new Vector2(320, 80);
        ShowHelpPage(0);
    }

    private void ShowHelpPage(int page)
    {
        helpPage = Mathf.Clamp(page, 0, 2);
        helpPageLabel.text = (helpPage + 1) + " / 3";
        helpPrevious.interactable = helpPage > 0;
        helpNext.interactable = helpPage < 2;
        switch (helpPage)
        {
            case 0:
                helpHeading.text = "Как играть";
                helpBody.text = "Прочитай заказ гостя слева.\n\n" +
                    "Перетащи одну карточку на другую, чтобы смешать ингредиенты.\n\n" +
                    "Выбери смесь и нажми «Закончить». В напитке должен быть ром или содовая.\n\n" +
                    "Перетащи готовый напиток на гостя. Нажми на карточку, чтобы посмотреть её состав и вкус.";
                break;
            case 1:
                helpHeading.text = "Рецепты";
                helpBody.text = "Daiquiri\nРом + лайм + сахар\n\n" +
                    "Mojito\nРом + лайм + сахар + мята + содовая\n\n" +
                    "Berry Fizz\nКлубника + сахар + содовая\n\n" +
                    "Добавляй ингредиенты в любом порядке. Лишняя карточка меняет рецепт.";
                break;
            default:
                helpHeading.text = "Гости и смена";
                helpBody.text = "Цель смены — заработать $45 и сохранить репутацию.\n\n" +
                    "Для сладкого напитка без алкоголя попробуй клубнику, сахар и содовую.\n\n" +
                    "Для необычного напитка смешай разные ингредиенты с разными вкусами.\n\n" +
                    "После подачи можно взять до двух разных карточек из поставки. Пока обслуживаешь одного гостя, остальные теряют терпение.";
                break;
        }
    }

    private void CloseHelp()
    {
        if (helpScreen != null) Destroy(helpScreen);
        helpScreen = null;
    }

    private void OpenPause()
    {
        if (menuScreen != null || pauseScreen != null || helpScreen != null || shift.Phase == PrototypeShiftPhase.Finished) return;
        pauseScreen = NavigationScreen("Pause screen", "Пауза");
        NavigationButton("Resume", pauseScreen.transform, "Продолжить", new Vector2(0, 90), ClosePause);
        NavigationButton("Restart", pauseScreen.transform, "Начать заново", new Vector2(0, -25), () => ConfirmPauseAction(true));
        NavigationButton("Menu", pauseScreen.transform, "Главное меню", new Vector2(0, -140), () => ConfirmPauseAction(false));
    }

    private void ClosePause()
    {
        if (pauseScreen != null) Destroy(pauseScreen);
        pauseScreen = null;
    }

    private void ConfirmPauseAction(bool restart)
    {
        ClosePause();
        pauseScreen = NavigationScreen("Confirm pause action", "Текущая смена будет потеряна");
        NavigationButton("Confirm", pauseScreen.transform, "Подтвердить", new Vector2(0, 40), () =>
        {
            ClosePause();
            ResetGame(!restart);
        });
        NavigationButton("Cancel", pauseScreen.transform, "Отмена", new Vector2(0, -75), () =>
        {
            ClosePause();
            OpenPause();
        });
    }

    private void CreateCard(int index, string id)
    {
        var definition = ingredients.Find(id);
        var image = CreateImage("Card " + definition.id, board, new Color(0.96f, 0.87f, 0.68f));
        image.rectTransform.anchorMin = image.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        image.rectTransform.sizeDelta = new Vector2(150, 160);
        image.rectTransform.anchoredPosition = slots[index].anchoredPosition;
        image.gameObject.AddComponent<CanvasGroup>();
        var illustration = CreateImage("Illustration", image.transform, Color.white);
        illustration.sprite = definition.sprite;
        illustration.preserveAspect = true;
        illustration.raycastTarget = false;
        illustration.rectTransform.anchorMin = new Vector2(0, 0.32f);
        illustration.rectTransform.anchorMax = Vector2.one;
        illustration.rectTransform.offsetMin = new Vector2(5, 0);
        illustration.rectTransform.offsetMax = new Vector2(-5, -5);
        var label = CreateText("Name", image.transform, 34);
        label.rectTransform.anchorMin = Vector2.zero;
        label.rectTransform.anchorMax = new Vector2(1, 0.32f);
        label.rectTransform.offsetMin = label.rectTransform.offsetMax = Vector2.zero;
        label.text = definition.displayName;
        label.color = new Color(0.10f, 0.04f, 0.02f);
        cards[index] = image.gameObject.AddComponent<PrototypeBoardCard>();
        cards[index].Initialize(this, index, new PrototypeMixture(definition), label, illustration);
    }

    public Sprite GetMixtureSprite(PrototypeMixture mixture, bool finished)
    {
        if (finished)
        {
            switch (mixture.RecipeId)
            {
                case "daiquiri": return daiquiriSprite;
                case "mojito": return mojitoSprite;
                case "berry_fizz": return berryFizzSprite;
                default: return customDrinkSprite;
            }
        }

        switch (mixture.RecipeId)
        {
            case "lime_syrup": return limeSyrupSprite;
            case "berry_syrup": return berrySyrupSprite;
            default: return unfinishedMixtureSprite;
        }
    }

    private int FirstFreeSlot()
    {
        for (int i = 0; i < cards.Length; i++) if (cards[i] == null) return i;
        return -1;
    }

    private void ShowSupply()
    {
        bool hasSpace = FirstFreeSlot() >= 0;
        string message = "Поставка: выбрано " + supplyChoicesTaken + " из 2.\n" +
            (hasSpace ? "Выберите разные ингредиенты или завершите." :
            "Поле заполнено. Освободите место или завершите.");
        ShowOverlay(message, supplyChoicesTaken == 0 ? "Пропустить" : "Завершить", () =>
        {
            ClearSupplyControls();
            if (shift.ResolveSupply()) { overlay.SetActive(false); RefreshCustomers(); RefreshDetails(); }
        });
        supplyControls = new GameObject("Supply choices", typeof(RectTransform));
        supplyControls.transform.SetParent(overlay.transform, false);
        for (int i = 0; i < 3; i++)
        {
            int optionIndex = i;
            string id = SupplyOptions[shift.ServeCount - 1, i];
            var buttonImage = CreateImage("Supply " + id, supplyControls.transform, new Color(0.55f, 0.32f, 0.16f));
            buttonImage.rectTransform.anchorMin = buttonImage.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            buttonImage.rectTransform.sizeDelta = new Vector2(240, 100);
            buttonImage.rectTransform.anchoredPosition = new Vector2((i - 1) * 260, 0);
            var button = buttonImage.gameObject.AddComponent<Button>();
            button.interactable = hasSpace && !supplyTaken[optionIndex];
            CreateText("Label", buttonImage.transform, 28).text = ingredients.Find(id).displayName +
                (supplyTaken[optionIndex] ? "\nВыбрано" : "");
            button.onClick.AddListener(() =>
            {
                int slot = FirstFreeSlot();
                if (slot < 0 || shift.Phase != PrototypeShiftPhase.Supply || supplyTaken[optionIndex]) return;
                CreateCard(slot, id);
                supplyTaken[optionIndex] = true;
                supplyChoicesTaken++;
                ClearSupplyControls();
                if (supplyChoicesTaken == 2)
                {
                    shift.ResolveSupply();
                    overlay.SetActive(false);
                    RefreshCustomers();
                    RefreshDetails();
                }
                else ShowSupply();
            });
        }
        if (!hasSpace)
        {
            var freeImage = CreateImage("Free space", supplyControls.transform, new Color(0.55f, 0.32f, 0.16f));
            freeImage.rectTransform.anchorMin = freeImage.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            freeImage.rectTransform.sizeDelta = new Vector2(360, 70);
            freeImage.rectTransform.anchoredPosition = new Vector2(0, -150);
            CreateText("Label", freeImage.transform, 28).text = "Освободить место";
            freeImage.gameObject.AddComponent<Button>().onClick.AddListener(() =>
            {
                if (!shift.BeginSupplyClearing()) return;
                ClearSupplyControls();
                overlay.SetActive(false);
                returnSupplyButton.gameObject.SetActive(true);
                returnSupplyButton.interactable = false;
                RefreshDetails();
            });
        }
    }

    private void ClearSupplyControls()
    {
        if (supplyControls != null)
        {
            supplyControls.SetActive(false);
            Destroy(supplyControls);
        }
        supplyControls = null;
    }

    private void ReturnToSupply()
    {
        if (FirstFreeSlot() < 0 || !shift.ReturnToSupply()) return;
        returnSupplyButton.gameObject.SetActive(false);
        ShowSupply();
    }

    private Text CreateText(string name, Transform parent, int size)
    {
        var obj = new GameObject(name, typeof(RectTransform), typeof(Text));
        obj.transform.SetParent(parent, false);
        var text = obj.GetComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = Mathf.Max(size, 34);
        text.fontStyle = FontStyle.Bold;
        text.resizeTextForBestFit = true;
        text.resizeTextMinSize = Mathf.Min(26, size);
        text.resizeTextMaxSize = Mathf.Max(size, 34);
        text.color = new Color(1f, 0.96f, 0.88f);
        text.alignment = TextAnchor.MiddleCenter;
        text.raycastTarget = false;
        Stretch(text.rectTransform);
        return text;
    }

    private void CreateCustomers()
    {
        var panel = CreateImage("Customers", layout, new Color(0.26f, 0.13f, 0.08f));
        var rect = panel.rectTransform;
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.sizeDelta = new Vector2(460, 600);
        rect.anchoredPosition = new Vector2(-650, 0);
        for (int i = 0; i < 3; i++)
        {
            int index = i;
            var image = CreateImage("Customer " + (i + 1), panel.transform, new Color(0.55f, 0.32f, 0.16f));
            var target = image.rectTransform;
            target.anchorMin = target.anchorMax = new Vector2(0.5f, 1);
            target.sizeDelta = new Vector2(130, 100);
            target.anchoredPosition = new Vector2((i - 1) * 140, -65);
            image.gameObject.AddComponent<Button>().onClick.AddListener(() => SelectCustomer(index));
            customerTargets[i] = target;
            customerLabels[i] = CreateText("Customer label", image.transform, 23);
        }
        var order = CreateImage("Order", panel.transform, new Color(0.35f, 0.2f, 0.12f));
        orderTarget = order.rectTransform;
        orderTarget.anchorMin = orderTarget.anchorMax = new Vector2(0.5f, 0.5f);
        orderTarget.sizeDelta = new Vector2(410, 285);
        orderTarget.anchoredPosition = new Vector2(0, 2);
        orderText = CreateText("Order text", order.transform, 30);
        orderText.resizeTextMinSize = 24;
        var status = new GameObject("Status", typeof(RectTransform), typeof(Text));
        status.transform.SetParent(panel.transform, false);
        statusText = status.GetComponent<Text>();
        statusText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        statusText.fontSize = 32;
        statusText.fontStyle = FontStyle.Bold;
        statusText.resizeTextForBestFit = true;
        statusText.resizeTextMinSize = 24;
        statusText.resizeTextMaxSize = 32;
        statusText.alignment = TextAnchor.MiddleCenter;
        statusText.color = new Color(0.96f, 0.87f, 0.68f);
        statusText.rectTransform.anchorMin = statusText.rectTransform.anchorMax = new Vector2(0.5f, 0);
        statusText.rectTransform.sizeDelta = new Vector2(440, 75);
        statusText.rectTransform.anchoredPosition = new Vector2(0, 110);
        var refuse = CreateImage("Refuse order", panel.transform, new Color(0.58f, 0.25f, 0.18f));
        refuse.rectTransform.anchorMin = refuse.rectTransform.anchorMax = new Vector2(0.5f, 0);
        refuse.rectTransform.sizeDelta = new Vector2(360, 55);
        refuse.rectTransform.anchoredPosition = new Vector2(0, 35);
        refuseButton = refuse.gameObject.AddComponent<Button>();
        refuseButton.onClick.AddListener(ConfirmRefusal);
        CreateText("Label", refuse.transform, 27).text = "Отказаться от заказа";
        RefreshCustomers();
    }

    private void SelectCustomer(int index)
    {
        if (shift.Phase != PrototypeShiftPhase.Playing || !shift.Customers[index].IsActive) return;
        selectedCustomer = index;
        RefreshCustomers();
    }

    private void RefreshCustomers()
    {
        string[] requests =
        {
            "Хочу Daiquiri",
            "Что-нибудь сладкое и освежающее, без алкоголя",
            "Удиви меня необычным напитком"
        };
        for (int i = 0; i < 3; i++)
        {
            var customer = shift.Customers[i];
            customerLabels[i].text = "Гость " + (i + 1) + "\n" + (customer.IsActive ? "Терпение " + customer.Patience : "Ушёл");
        }
        orderText.text = shift.Customers[selectedCustomer].IsActive ? requests[selectedCustomer] : "Посетитель ушёл";
        refuseButton.interactable = shift.Phase == PrototypeShiftPhase.Playing && shift.Customers[selectedCustomer].IsActive;
        statusText.text = "Баланс: $" + shift.Balance + "  Выручка: $" + shift.Revenue + "/$" + shift.TargetRevenue + "\nРепутация: " + shift.Reputation;
    }

    private void ShowOverlay(string content, string buttonLabel, UnityEngine.Events.UnityAction action)
    {
        if (overlay == null)
        {
            var blocker = CreateImage("Modal overlay", layout, new Color(0, 0, 0, 0.78f));
            Stretch(blocker.rectTransform);
            overlay = blocker.gameObject;
            var panel = CreateImage("Modal panel", overlay.transform, new Color(0.26f, 0.13f, 0.08f));
            panel.rectTransform.anchorMin = panel.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
            panel.rectTransform.sizeDelta = new Vector2(1050, 900);
            overlayText = CreateText("Modal text", panel.transform, 27);
            overlayText.alignment = TextAnchor.UpperLeft;
            overlayText.rectTransform.offsetMin = new Vector2(35, 120);
            overlayText.rectTransform.offsetMax = new Vector2(-35, -35);
            var button = CreateImage("Continue", panel.transform, new Color(0.72f, 0.48f, 0.21f));
            button.rectTransform.anchorMin = button.rectTransform.anchorMax = new Vector2(0.5f, 0);
            button.rectTransform.sizeDelta = new Vector2(380, 70);
            button.rectTransform.anchoredPosition = new Vector2(0, 55);
            overlayContinue = button.gameObject.AddComponent<Button>();
            var label = CreateText("Label", button.transform, 30);
            label.color = new Color(0.2f, 0.1f, 0.07f);
        }
        overlay.SetActive(true);
        if (resultContent != null) Destroy(resultContent);
        resultContent = null;
        overlayText.gameObject.SetActive(true);
        overlay.transform.SetAsLastSibling();
        if (pauseButton != null) pauseButton.transform.SetAsLastSibling();
        overlayText.text = content;
        overlayContinue.onClick.RemoveAllListeners();
        overlayContinue.gameObject.SetActive(action != null);
        if (action != null) overlayContinue.onClick.AddListener(action);
        overlayContinue.GetComponentInChildren<Text>().text = buttonLabel;
    }

    private void ContinueResult()
    {
        if (!shift.ContinueAfterServe()) return;
        if (shift.Phase == PrototypeShiftPhase.Supply)
        {
            System.Array.Clear(supplyTaken, 0, supplyTaken.Length);
            supplyChoicesTaken = 0;
            ShowSupply();
        }
        else
            ShowShiftResult();
    }

    private void ShowShiftResult()
    {
        if (shift.Outcome == PrototypeShiftOutcome.Defeat)
        {
            ShowDefeat();
            return;
        }
        ShowVictory();
    }

    private void ShowDefeat()
    {
        pauseButton.gameObject.SetActive(false);
        CreateFullScreen("Defeat screen");
        var panel = CreateImage("Defeat panel", menuLayout, new Color(0.12f, 0.06f, 0.04f, 0.9f));
        panel.rectTransform.anchorMin = panel.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        panel.rectTransform.sizeDelta = new Vector2(900, 760);
        var title = CreateText("Defeat heading", panel.transform, 72);
        title.rectTransform.anchorMin = title.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        title.rectTransform.sizeDelta = new Vector2(800, 110);
        title.rectTransform.anchoredPosition = new Vector2(0, 265);
        title.text = "Поражение";
        var details = CreateText("Defeat details", panel.transform, 42);
        details.rectTransform.anchorMin = details.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        details.rectTransform.sizeDelta = new Vector2(800, 180);
        details.rectTransform.anchoredPosition = new Vector2(0, 90);
        string reason = shift.Reputation == 0 ? "Репутация закончилась" : "Недостаточная выручка";
        details.text = reason + "\nВыручка: $" + shift.Revenue + "\nРепутация: " + shift.Reputation;
        var again = NavigationButton("Defeat restart", panel.transform, "Играть снова", new Vector2(0, -90), RestartShift);
        var menu = NavigationButton("Defeat menu", panel.transform, "Главное меню", new Vector2(0, -215), () => ResetGame(true));
        again.GetComponent<RectTransform>().sizeDelta = menu.GetComponent<RectTransform>().sizeDelta = new Vector2(520, 100);
        again.GetComponentInChildren<Text>().fontSize = menu.GetComponentInChildren<Text>().fontSize = 42;
        again.GetComponentInChildren<Text>().resizeTextMaxSize = menu.GetComponentInChildren<Text>().resizeTextMaxSize = 42;
    }

    private void ShowVictory()
    {
        pauseButton.gameObject.SetActive(false);
        CreateFullScreen("Victory screen");
        var panel = CreateImage("Victory panel", menuLayout, new Color(0.12f, 0.06f, 0.04f, 0.9f));
        panel.rectTransform.anchorMin = panel.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        panel.rectTransform.sizeDelta = new Vector2(900, 760);
        var title = CreateText("Victory heading", panel.transform, 72);
        title.rectTransform.anchorMin = title.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        title.rectTransform.sizeDelta = new Vector2(800, 110);
        title.rectTransform.anchoredPosition = new Vector2(0, 265);
        title.text = "Победа";
        var details = CreateText("Victory details", panel.transform, 42);
        details.rectTransform.anchorMin = details.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        details.rectTransform.sizeDelta = new Vector2(800, 180);
        details.rectTransform.anchoredPosition = new Vector2(0, 90);
        details.text = "Цель по выручке достигнута\nВыручка: $" + shift.Revenue + "\nРепутация: " + shift.Reputation;
        var again = NavigationButton("Victory restart", panel.transform, "Играть снова", new Vector2(0, -90), RestartShift);
        var menu = NavigationButton("Victory menu", panel.transform, "Главное меню", new Vector2(0, -215), () => ResetGame(true));
        again.GetComponent<RectTransform>().sizeDelta = menu.GetComponent<RectTransform>().sizeDelta = new Vector2(520, 100);
        again.GetComponentInChildren<Text>().fontSize = menu.GetComponentInChildren<Text>().fontSize = 42;
        again.GetComponentInChildren<Text>().resizeTextMaxSize = menu.GetComponentInChildren<Text>().resizeTextMaxSize = 42;
    }

    private void RestartShift() { ResetGame(false); }

    private void ResetGame(bool openMenu)
    {
        Destroy(canvas.gameObject);
        for (int i = 0; i < cards.Length; i++) cards[i] = null;
        selected = null;
        selectedCustomer = 0;
        tutorialStep = -1;
        tutorialPanel = null;
        tutorialArrow = null;
        overlay = null;
        resultContent = null;
        supplyControls = null;
        System.Array.Clear(supplyTaken, 0, supplyTaken.Length);
        supplyChoicesTaken = 0;
        menuScreen = null;
        pauseScreen = null;
        helpScreen = null;
        Build(openMenu);
    }

    private void ConfirmRefusal()
    {
        if (shift.Phase != PrototypeShiftPhase.Playing || !shift.Customers[selectedCustomer].IsActive) return;
        int customerIndex = selectedCustomer;
        ShowOverlay("Отказаться от заказа? Репутация −1, ход завершится.", "Отказаться", () =>
        {
            if (!shift.TryRefuse(customerIndex)) return;
            RefreshCustomers();
            if (shift.Phase == PrototypeShiftPhase.Finished) ShowShiftResult();
            else
            {
                overlay.SetActive(false);
                for (int i = 0; i < shift.Customers.Count; i++)
                    if (shift.Customers[i].IsActive) { selectedCustomer = i; break; }
                RefreshCustomers();
            }
        });
        var cancelImage = CreateImage("Cancel refusal", overlay.transform, new Color(0.42f, 0.26f, 0.18f));
        cancelImage.rectTransform.anchorMin = cancelImage.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        cancelImage.rectTransform.sizeDelta = new Vector2(200, 70);
        cancelImage.rectTransform.anchoredPosition = new Vector2(350, -395);
        cancelImage.gameObject.AddComponent<Button>().onClick.AddListener(() =>
        {
            Destroy(cancelImage.gameObject);
            overlay.SetActive(false);
        });
        CreateText("Label", cancelImage.transform, 28).text = "Отмена";
        overlayContinue.onClick.AddListener(() => Destroy(cancelImage.gameObject));
    }

    private bool TryServe(PrototypeBoardCard card, int index)
    {
        if (!card.IsFinished) return false;
        int before = shift.Reputation;
        if (!shift.TryServe(index, card.Mixture, out var result)) return false;
        if (tutorialStep >= 0) EndTutorial();
        for (int offset = 1; offset <= shift.Customers.Count; offset++)
        {
            int next = (index + offset) % shift.Customers.Count;
            if (!shift.Customers[next].IsActive) continue;
            selectedCustomer = next;
            break;
        }
        cards[card.Slot] = null;
        if (selected == card) SetSelection(null);
        Destroy(card.gameObject);
        RefreshCustomers();
        ShowServeResult(result, shift.Reputation - before);
        return true;
    }

    private void ShowServeResult(PrototypeOrderResult result, int reputationChange)
    {
        bool finished = shift.Phase == PrototypeShiftPhase.Finished;
        if (finished) pauseButton.gameObject.SetActive(false);
        ShowOverlay("", "Продолжить", finished ? (UnityEngine.Events.UnityAction)ShowShiftResult : ContinueResult);
        overlayText.gameObject.SetActive(false);
        resultContent = new GameObject("Serve result", typeof(RectTransform));
        resultContent.transform.SetParent(overlayText.transform.parent, false);
        Stretch((RectTransform)resultContent.transform);

        string title = result.MatchPercent >= 75 ? "Гость доволен!" :
            result.MatchPercent >= 50 ? "Неплохо, но можно лучше" : "Гостю не понравилось";
        ResultLabel("Result heading", title, new Vector2(0, 340), new Vector2(900, 85), 49,
            new Color(1f, 0.84f, 0.46f));
        ResultLabel("Result payment", "+ $" + result.TotalPayment, new Vector2(0, 235),
            new Vector2(800, 95), 66, new Color(0.98f, 0.87f, 0.65f));
        ResultLabel("Result subtitle", "Получено за заказ", new Vector2(0, 175),
            new Vector2(800, 55), 30, new Color(0.87f, 0.71f, 0.52f));

        int i = 0;
        foreach (var condition in result.Conditions)
        {
            string label = condition.Description;
            if (label == "Сладость 3–5") label = "Подходящая сладость";
            else if (label == "Свежесть 1–3") label = "Подходящая свежесть";
            else if (label == "Не менее трёх разных ингредиентов") label = "Разные ингредиенты";
            else if (label == "Не менее двух характеристик") label = "Разнообразный вкус";
            ResultLabel("Condition " + i, (condition.Met ? "✓  " : "✗  ") + label,
                new Vector2(0, 90 - i * 58), new Vector2(820, 52), 33,
                condition.Met ? new Color(0.72f, 0.88f, 0.58f) : new Color(1f, 0.62f, 0.54f));
            i++;
        }
        decimal extras = result.Tips + result.VarietyBonus + result.CreativeBonus;
        string note = extras > 0 ? "Чаевые и бонусы включены в оплату" : "";
        if (reputationChange < 0) note += (note.Length > 0 ? "\n" : "") + "Репутация −1";
        ResultLabel("Result note", note, new Vector2(0, -175), new Vector2(850, 90), 28,
            new Color(0.9f, 0.77f, 0.62f));
    }

    private void ResultLabel(string name, string content, Vector2 position, Vector2 size, int fontSize, Color color)
    {
        var text = CreateText(name, resultContent.transform, fontSize);
        text.text = content;
        text.color = color;
        text.rectTransform.anchorMin = text.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        text.rectTransform.sizeDelta = size;
        text.rectTransform.anchoredPosition = position;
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
        if (shift.Phase == PrototypeShiftPhase.Playing || shift.Phase == PrototypeShiftPhase.SupplyClearing) SetSelection(selected == card ? null : card);
    }

    private void SetSelection(PrototypeBoardCard card)
    {
        if (selected != null) selected.SetSelected(false);
        selected = card;
        if (selected != null) selected.SetSelected(true);
        RefreshDetails();
    }

    private void ConfirmDiscard()
    {
        if ((shift.Phase != PrototypeShiftPhase.Playing && shift.Phase != PrototypeShiftPhase.SupplyClearing) || selected == null) return;
        var card = selected;
        int cost = shift.Balance > 0 ? 1 : 0;
        ShowOverlay("Выбросить карточку? Стоимость: $" + cost, "Выбросить", () =>
        {
            if (card == null || !shift.TryDiscard()) return;
            cards[card.Slot] = null;
            SetSelection(null);
            Destroy(card.gameObject);
            overlay.SetActive(false);
            RefreshCustomers();
            if (shift.Phase == PrototypeShiftPhase.SupplyClearing) returnSupplyButton.interactable = FirstFreeSlot() >= 0;
        });
        var cancelImage = CreateImage("Cancel discard", overlay.transform, new Color(0.42f, 0.26f, 0.18f));
        cancelImage.rectTransform.anchorMin = cancelImage.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        cancelImage.rectTransform.sizeDelta = new Vector2(200, 70);
        cancelImage.rectTransform.anchoredPosition = new Vector2(350, -395);
        cancelImage.gameObject.AddComponent<Button>().onClick.AddListener(() =>
        {
            Destroy(cancelImage.gameObject);
            overlay.SetActive(false);
        });
        CreateText("Label", cancelImage.transform, 28).text = "Отмена";
        overlayContinue.onClick.AddListener(() => Destroy(cancelImage.gameObject));
    }

    private void FinishSelected()
    {
        if (shift.Phase != PrototypeShiftPhase.Playing || selected == null || selected.IsFinished || !selected.Mixture.IsLiquid) return;
        selected.Finish();
        RefreshDetails();
    }

    private void RefreshDetails()
    {
        finishButton.interactable = shift.Phase == PrototypeShiftPhase.Playing && selected != null && !selected.IsFinished && selected.Mixture.IsLiquid;
        discardButton.interactable = selected != null;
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
            if (count > 0)
            {
                if (composition.Length > 0) composition += ", ";
                composition += ingredients.Find(id).displayName + " ×" + count;
            }
        }
        string state = selected.IsFinished ? "Готовый напиток" :
            mixture.IsLiquid ? "Можно закончить" : "Нужен жидкий ингредиент";
        string taste = "";
        if (mixture.Sweetness > 0) taste += "сладкий";
        if (mixture.Acidity > 0) taste += (taste.Length > 0 ? " · " : "") + "с кислинкой";
        if (mixture.Freshness > 0) taste += (taste.Length > 0 ? " · " : "") + "освежающий";
        if (taste.Length == 0) taste = "нейтральный";
        details.text = selected.DisplayName + "\n" + state + "\n\nСостав: " + composition +
            "\n\nВкус: " + taste + "\n" + (mixture.Strength > 0 ? "С алкоголем" : "Без алкоголя");
    }

    public void Drop(PrototypeBoardCard card, PointerEventData eventData)
    {
        if (shift.Phase != PrototypeShiftPhase.Playing && shift.Phase != PrototypeShiftPhase.SupplyClearing)
        {
            card.Rect.anchoredPosition = slots[card.Slot].anchoredPosition;
            return;
        }
        if (shift.Phase == PrototypeShiftPhase.Playing)
        for (int i = 0; i < customerTargets.Length; i++)
        {
            if (RectTransformUtility.RectangleContainsScreenPoint(customerTargets[i], eventData.position, eventData.pressEventCamera))
            {
                if (TryServe(card, i)) return;
                card.Rect.anchoredPosition = slots[card.Slot].anchoredPosition;
                return;
            }
        }
        if (shift.Phase == PrototypeShiftPhase.Playing && RectTransformUtility.RectangleContainsScreenPoint(orderTarget, eventData.position, eventData.pressEventCamera))
        {
            if (TryServe(card, selectedCustomer)) return;
            card.Rect.anchoredPosition = slots[card.Slot].anchoredPosition;
            return;
        }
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
            if (shift.Phase == PrototypeShiftPhase.SupplyClearing) returnSupplyButton.interactable = FirstFreeSlot() >= 0;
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
    private Canvas dragCanvas;
    private Text label;
    private Image illustration;
    public int Slot { get; private set; }
    public RectTransform Rect { get; private set; }
    public PrototypeMixture Mixture { get; private set; }
    public bool IsFinished { get; private set; }
    public string DisplayName => IsFinished && Mixture.RecipeId == null ? "Авторский напиток" : label.text;

    public void Initialize(PrototypeBoard owner, int slot, PrototypeMixture mixture, Text cardLabel, Image cardIllustration)
    {
        board = owner;
        Slot = slot;
        Mixture = mixture;
        label = cardLabel;
        illustration = cardIllustration;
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
            default: label.text = "Свой\nнапиток"; break;
        }
        ShowMixtureIllustration(true);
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
        ShowMixtureIllustration(false);
    }

    private void ShowMixtureIllustration(bool finished)
    {
        illustration.sprite = board.GetMixtureSprite(Mixture, finished);
        illustration.gameObject.SetActive(true);
        illustration.rectTransform.anchorMin = new Vector2(0, 0.42f);
        label.rectTransform.anchorMin = Vector2.zero;
        label.rectTransform.anchorMax = new Vector2(1, 0.42f);
        label.rectTransform.offsetMin = label.rectTransform.offsetMax = Vector2.zero;
        label.resizeTextMinSize = 20;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        transform.SetAsLastSibling();
        dragCanvas = gameObject.AddComponent<Canvas>();
        dragCanvas.overrideSorting = true;
        dragCanvas.sortingOrder = 10;
        group.blocksRaycasts = false;
        board.Drag(this, eventData);
    }

    public void OnDrag(PointerEventData eventData) { board.Drag(this, eventData); }

    public void OnEndDrag(PointerEventData eventData)
    {
        board.Drop(this, eventData);
        Destroy(dragCanvas);
        group.blocksRaycasts = true;
    }
}
