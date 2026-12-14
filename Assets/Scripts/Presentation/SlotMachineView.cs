using System.Collections;
using JackpotSlot.Core;
using UnityEngine;
using UnityEngine.UI;

namespace JackpotSlot.Presentation
{
    /// <summary>
    /// Builds the screen and runs the game: the cabinet, the three reels, the lever,
    /// the bet bar and the dialogs. It owns the presentation state machine (idle,
    /// spinning, resolving) and leaves every rule to <see cref="SlotMachineEngine"/>.
    ///
    /// Layout numbers are pixels of the supplied art (816 x 624) converted through
    /// <see cref="ArtScale"/>, so the reel windows stay inside the cabinet frame at any
    /// screen size instead of being nudged by hand.
    /// </summary>
    public sealed class SlotMachineView : MonoBehaviour
    {
        // ---- art-space layout (top-left origin, as in the source PNGs) ----
        private const float ArtWidth = 816f;
        private const float ArtHeight = 624f;
        private const float MachineHeight = 800f;
        private const float ArtScale = MachineHeight / ArtHeight;

        private const float ReelTop = 205f;
        private const float ReelWidth = 108f;
        private const float ReelHeight = 255f;
        private static readonly float[] ReelLefts = { 229f, 359f, 489f };

        private const float LeverShaftLeft = 703f;
        private const float LeverShaftTop = 386f;
        private const float LeverShaftWidth = 30f;
        private const float LeverShaftHeight = 159f;
        private const float LeverKnobLeft = 673f;
        private const float LeverKnobTop = 296f;
        private const float LeverKnobWidth = 91f;
        private const float LeverKnobHeight = 90f;

        private const float DisplayLeft = 224f;
        private const float DisplayTop = 545f;
        private const float DisplayWidth = 376f;
        private const float DisplayHeight = 76f;

        // ---- slices inside the supplied sheets (top-left origin, pixels) ----
        private const string ButtonSheet = "Art/Yes_No_Btn";
        private const string CloseSheet = "Art/slot_machine_buttons-02";
        private const string PanelSheet = "Art/popup";
        private const float ButtonWidth = 371f;
        private const float ButtonHeight = 142f;

        private static readonly Color GoldText = new Color(1f, 0.82f, 0.31f);
        private static readonly Color DimText = new Color(0.74f, 0.76f, 0.88f);
        private static readonly Color ButtonText = new Color(0.16f, 0.09f, 0.02f);
        private static readonly Color HighlightColor = new Color(1f, 0.86f, 0.24f, 0.22f);

        private readonly ReelView[] _reels = new ReelView[ReelStrips.ReelCount];
        private readonly Image[] _lineHighlights = new Image[ReelStrips.VisibleRows];
        private readonly Image[] _betImages = new Image[SlotMachineEngine.BetLevels.Length];
        private readonly Text[] _betLabels = new Text[SlotMachineEngine.BetLevels.Length];

        private SlotMachineEngine _engine;
        private LeverView _lever;
        private Font _font;
        private Sprite[] _symbolSprites;
        private Sprite _yesSprite;
        private Sprite _noSprite;
        private Sprite _panelSprite;

        private Text _creditsLabel;
        private Text _winLabel;
        private Text _messageLabel;
        private GameObject _paytableDialog;
        private GameObject _topUpDialog;
        private bool _isSpinning;
        private bool _keyboardReady = true;

        public void Initialize(Transform canvasRoot)
        {
            _font = ResolveFont();
            _symbolSprites = LoadSymbolSprites();
            _yesSprite = ArtLibrary.Slice(ButtonSheet, 70f, 83f, ButtonWidth, ButtonHeight);
            _noSprite = ArtLibrary.Slice(ButtonSheet, 548f, 83f, ButtonWidth, ButtonHeight);
            _panelSprite = ArtLibrary.Slice(PanelSheet, 85f, 72f, 1559f, 734f);
            _engine = new SlotMachineEngine(new SeededRandomSource());

            BuildBackground(canvasRoot);
            RectTransform machine = BuildMachine(canvasRoot);
            BuildReels(machine);
            BuildLever(machine);
            BuildWinHighlights(machine);
            BuildMessageDisplay(machine);
            BuildHud(canvasRoot);
            BuildBetBar(canvasRoot);
            BuildPaytableDialog(canvasRoot);
            BuildTopUpDialog(canvasRoot);

            RefreshHud();
            SetMessage("PULL THE LEVER TO PLAY");
        }

        private void Update()
        {
            if (_isSpinning || !_keyboardReady)
            {
                return;
            }

            // If the project is set to the new Input System only, reading Input throws.
            // The game stays fully playable with the mouse, so switch keyboard input off.
            try
            {
                if (Input.GetKeyDown(KeyCode.Escape))
                {
                    CloseDialogs();
                }
                else if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
                {
                    StartSpin();
                }
                else if (Input.GetKeyDown(KeyCode.Alpha1))
                {
                    SelectBet(SlotMachineEngine.BetLevels[0]);
                }
                else if (Input.GetKeyDown(KeyCode.Alpha2))
                {
                    SelectBet(SlotMachineEngine.BetLevels[1]);
                }
                else if (Input.GetKeyDown(KeyCode.Alpha3))
                {
                    SelectBet(SlotMachineEngine.BetLevels[2]);
                }
            }
            catch (System.InvalidOperationException)
            {
                _keyboardReady = false;
            }
        }

        // ------------------------------------------------------------------ building

        private void BuildBackground(Transform canvasRoot)
        {
            Image background = UiFactory.CreateImage("Background", canvasRoot, ArtLibrary.Load("Art/bg_gradient"));
            UiFactory.Stretch(background.rectTransform);
            background.preserveAspect = false;
        }

        private RectTransform BuildMachine(Transform canvasRoot)
        {
            RectTransform machine = UiFactory.CreatePanel("Machine", canvasRoot);
            machine.sizeDelta = new Vector2(ArtWidth * ArtScale, ArtHeight * ArtScale);
            machine.anchoredPosition = new Vector2(0f, 60f);

            Image cabinet = UiFactory.CreateImage("Cabinet", machine, ArtLibrary.Load("Art/slot-machine1"));
            UiFactory.Stretch(cabinet.rectTransform);

            // Clicking the cabinet pulls the lever.
            Button cabinetButton = UiFactory.CreateHotspot("CabinetHotspot", machine, machine.sizeDelta);
            cabinetButton.onClick.AddListener(StartSpin);

            return machine;
        }

        private void BuildReels(RectTransform machine)
        {
            float windowWidth = ReelWidth * ArtScale;
            float windowHeight = ReelHeight * ArtScale;
            float cellHeight = windowHeight / ReelStrips.VisibleRows;
            float symbolSize = cellHeight;

            for (int reel = 0; reel < ReelStrips.ReelCount; reel++)
            {
                ReelView view = ReelView.Create(
                    machine,
                    "Reel" + reel,
                    new Vector2(windowWidth, windowHeight),
                    cellHeight,
                    symbolSize,
                    ReelStrips.ForReel(reel),
                    _symbolSprites);

                var rect = (RectTransform)view.transform;
                rect.anchoredPosition = ArtToLocal(
                    ReelLefts[reel] + (ReelWidth * 0.5f),
                    ReelTop + (ReelHeight * 0.5f));

                _reels[reel] = view;
            }
        }

        private void BuildLever(RectTransform machine)
        {
            Sprite shaftSprite = ArtLibrary.Slice(
                "Art/slot-machine2", LeverShaftLeft, LeverShaftTop, LeverShaftWidth, LeverShaftHeight);
            Image shaft = UiFactory.CreateImage("LeverShaft", machine, shaftSprite);
            RectTransform shaftRect = shaft.rectTransform;
            shaftRect.pivot = new Vector2(0f, 1f);
            shaftRect.sizeDelta = new Vector2(LeverShaftWidth * ArtScale, LeverShaftHeight * ArtScale);
            shaftRect.anchoredPosition = ArtToLocal(LeverShaftLeft, LeverShaftTop);

            Sprite knobSprite = ArtLibrary.Slice(
                "Art/slot-machine2", LeverKnobLeft, LeverKnobTop, LeverKnobWidth, LeverKnobHeight);
            Image knob = UiFactory.CreateImage("LeverKnob", machine, knobSprite);
            RectTransform knobRect = knob.rectTransform;
            knobRect.pivot = new Vector2(0f, 1f);
            knobRect.sizeDelta = new Vector2(LeverKnobWidth * ArtScale, LeverKnobHeight * ArtScale);
            knobRect.anchoredPosition = ArtToLocal(LeverKnobLeft, LeverKnobTop);

            _lever = gameObject.AddComponent<LeverView>();
            _lever.Initialize(knobRect, 40f * ArtScale);

            Button leverButton = UiFactory.CreateHotspot(
                "LeverHotspot", machine, new Vector2(150f * ArtScale, 300f * ArtScale));
            leverButton.GetComponent<RectTransform>().anchoredPosition = ArtToLocal(730f, 430f);
            leverButton.onClick.AddListener(StartSpin);
        }

        private void BuildWinHighlights(RectTransform machine)
        {
            float rowHeight = (ReelHeight / ReelStrips.VisibleRows) * ArtScale;
            float left = ReelLefts[0];
            float right = ReelLefts[ReelStrips.ReelCount - 1] + ReelWidth;
            float width = (right - left) * ArtScale;

            for (int row = 0; row < ReelStrips.VisibleRows; row++)
            {
                Image highlight = UiFactory.CreateImage("WinLine" + row, machine, null, HighlightColor);
                RectTransform rect = highlight.rectTransform;
                rect.sizeDelta = new Vector2(width, rowHeight);
                rect.anchoredPosition = ArtToLocal(
                    (left + right) * 0.5f,
                    ReelTop + ((row + 0.5f) * (ReelHeight / ReelStrips.VisibleRows)));

                highlight.enabled = false;
                _lineHighlights[row] = highlight;
            }
        }

        private void BuildMessageDisplay(RectTransform machine)
        {
            _messageLabel = UiFactory.CreateLabel("Message", machine, _font, string.Empty, 30, GoldText);
            RectTransform rect = _messageLabel.rectTransform;
            rect.sizeDelta = new Vector2(DisplayWidth * ArtScale, DisplayHeight * ArtScale);
            rect.anchoredPosition = ArtToLocal(
                DisplayLeft + (DisplayWidth * 0.5f),
                DisplayTop + (DisplayHeight * 0.5f));
        }

        private void BuildHud(Transform canvasRoot)
        {
            _creditsLabel = UiFactory.CreateLabel("Credits", canvasRoot, _font, string.Empty, 46, Color.white, TextAnchor.MiddleLeft);
            RectTransform creditsRect = _creditsLabel.rectTransform;
            creditsRect.anchorMin = new Vector2(0f, 1f);
            creditsRect.anchorMax = new Vector2(0f, 1f);
            creditsRect.pivot = new Vector2(0f, 1f);
            creditsRect.sizeDelta = new Vector2(600f, 80f);
            creditsRect.anchoredPosition = new Vector2(70f, -46f);

            _winLabel = UiFactory.CreateLabel("Win", canvasRoot, _font, string.Empty, 46, GoldText, TextAnchor.MiddleRight);
            RectTransform winRect = _winLabel.rectTransform;
            winRect.anchorMin = new Vector2(1f, 1f);
            winRect.anchorMax = new Vector2(1f, 1f);
            winRect.pivot = new Vector2(1f, 1f);
            winRect.sizeDelta = new Vector2(600f, 80f);
            winRect.anchoredPosition = new Vector2(-70f, -46f);
        }

        private void BuildBetBar(Transform canvasRoot)
        {
            for (int i = 0; i < SlotMachineEngine.BetLevels.Length; i++)
            {
                int bet = SlotMachineEngine.BetLevels[i];

                RectTransform holder = UiFactory.CreatePanel("Bet" + bet, canvasRoot);
                holder.sizeDelta = new Vector2(210f, 84f);
                holder.anchoredPosition = new Vector2((i - 1) * 235f, -430f);

                var image = holder.gameObject.AddComponent<Image>();
                image.sprite = _panelSprite;
                image.raycastTarget = true;

                var button = holder.gameObject.AddComponent<Button>();
                button.targetGraphic = image;
                button.transition = Selectable.Transition.None;
                button.onClick.AddListener(() => SelectBet(bet));

                Text label = UiFactory.CreateLabel("Label", holder, _font, bet + " G", 34, GoldText);
                UiFactory.Stretch(label.rectTransform);

                _betImages[i] = image;
                _betLabels[i] = label;
            }

            RectTransform paytableButton = UiFactory.CreatePanel("PaytableButton", canvasRoot);
            paytableButton.sizeDelta = new Vector2(230f, 84f);
            paytableButton.anchoredPosition = new Vector2(-780f, -430f);
            var paytableImage = paytableButton.gameObject.AddComponent<Image>();
            paytableImage.sprite = _panelSprite;
            paytableImage.raycastTarget = true;
            var paytableClick = paytableButton.gameObject.AddComponent<Button>();
            paytableClick.targetGraphic = paytableImage;
            paytableClick.transition = Selectable.Transition.None;
            paytableClick.onClick.AddListener(OpenPaytable);
            Text paytableLabel = UiFactory.CreateLabel("Label", paytableButton, _font, "PAYTABLE", 30, GoldText);
            UiFactory.Stretch(paytableLabel.rectTransform);

            Text hint = UiFactory.CreateLabel(
                "Hint", canvasRoot, _font, "SPACE OR LEVER TO SPIN   -   1 / 2 / 3 TO CHANGE BET", 24, DimText, TextAnchor.MiddleRight);
            RectTransform hintRect = hint.rectTransform;
            hintRect.anchorMin = new Vector2(1f, 0f);
            hintRect.anchorMax = new Vector2(1f, 0f);
            hintRect.pivot = new Vector2(1f, 0f);
            hintRect.sizeDelta = new Vector2(900f, 50f);
            hintRect.anchoredPosition = new Vector2(-70f, 40f);
        }

        private void BuildPaytableDialog(Transform canvasRoot)
        {
            RectTransform root = CreateDialogRoot(canvasRoot, "PaytableDialog", new Vector2(780f, 470f));
            _paytableDialog = root.gameObject;

            Text title = UiFactory.CreateLabel("Title", root, _font, "PAYOUTS", 44, GoldText);
            title.rectTransform.anchoredPosition = new Vector2(0f, 160f);

            Text subtitle = UiFactory.CreateLabel(
                "Subtitle", root, _font, "THREE OF A KIND ON ANY LINE PAYS", 22, DimText);
            subtitle.rectTransform.anchoredPosition = new Vector2(0f, 112f);

            for (int i = 0; i < SymbolCatalog.All.Count; i++)
            {
                SymbolDefinition symbol = SymbolCatalog.All[i];
                float y = 48f - (i * 62f);

                Image icon = UiFactory.CreateImage("Icon" + i, root, _symbolSprites[(int)symbol.Type]);
                icon.rectTransform.sizeDelta = new Vector2(56f, 56f);
                icon.rectTransform.anchoredPosition = new Vector2(-210f, y);

                Text name = UiFactory.CreateLabel("Name" + i, root, _font, symbol.DisplayName, 28, Color.white, TextAnchor.MiddleLeft);
                name.rectTransform.sizeDelta = new Vector2(220f, 50f);
                name.rectTransform.anchoredPosition = new Vector2(-60f, y);

                Text payout = UiFactory.CreateLabel("Payout" + i, root, _font, "x" + symbol.LineMultiplier, 30, GoldText, TextAnchor.MiddleRight);
                payout.rectTransform.sizeDelta = new Vector2(160f, 50f);
                payout.rectTransform.anchoredPosition = new Vector2(200f, y);
            }

            Text note = UiFactory.CreateLabel(
                "Note", root, _font, "SEVEN ON THE MIDDLE LINE IS THE JACKPOT", 20, DimText);
            note.rectTransform.anchoredPosition = new Vector2(0f, -196f);

            AddCloseButton(root, 330f, 200f, CloseDialogs);
            root.gameObject.SetActive(false);
        }

        private void BuildTopUpDialog(Transform canvasRoot)
        {
            RectTransform root = CreateDialogRoot(canvasRoot, "TopUpDialog", new Vector2(780f, 470f));
            _topUpDialog = root.gameObject;

            Text title = UiFactory.CreateLabel("Title", root, _font, "OUT OF CREDITS", 44, GoldText);
            title.rectTransform.anchoredPosition = new Vector2(0f, 110f);

            Text question = UiFactory.CreateLabel(
                "Question", root, _font, "ADD 500 CREDITS AND KEEP PLAYING?", 26, Color.white);
            question.rectTransform.anchoredPosition = new Vector2(0f, 30f);

            CreateChoiceButton(root, true, -130f, -70f, AcceptTopUp);
            CreateChoiceButton(root, false, 130f, -70f, CloseDialogs);

            AddCloseButton(root, 330f, 200f, CloseDialogs);
            root.gameObject.SetActive(false);
        }

        private RectTransform CreateDialogRoot(Transform canvasRoot, string name, Vector2 size)
        {
            RectTransform root = UiFactory.CreatePanel(name, canvasRoot);
            UiFactory.Place(root, size, new Vector2(0f, 40f));

            var backdrop = root.gameObject.AddComponent<Image>();
            backdrop.sprite = ArtLibrary.Slice(PanelSheet, 85f, 72f, 1559f, 734f);
            backdrop.raycastTarget = true;
            return root;
        }

        private void AddCloseButton(Transform parent, float x, float y, UnityEngine.Events.UnityAction onClick)
        {
            Sprite closeSprite = ArtLibrary.Slice(CloseSheet, 21f, 22f, 214f, 215f);
            Image close = UiFactory.CreateImage("Close", parent, closeSprite);
            close.rectTransform.sizeDelta = new Vector2(56f, 56f);
            close.rectTransform.anchoredPosition = new Vector2(x, y);
            close.raycastTarget = true;

            var button = close.gameObject.AddComponent<Button>();
            button.targetGraphic = close;
            button.transition = Selectable.Transition.None;
            button.onClick.AddListener(onClick);
        }

        private void CreateChoiceButton(Transform parent, bool affirmative, float x, float y, UnityEngine.Events.UnityAction onClick)
        {
            RectTransform holder = UiFactory.CreatePanel(affirmative ? "Yes" : "No", parent);
            holder.sizeDelta = new Vector2(200f, 78f);
            holder.anchoredPosition = new Vector2(x, y);

            var image = holder.gameObject.AddComponent<Image>();
            image.sprite = affirmative ? _yesSprite : _noSprite;
            image.raycastTarget = true;

            var button = holder.gameObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.transition = Selectable.Transition.None;
            button.onClick.AddListener(onClick);
        }

        // ------------------------------------------------------------------ gameplay

        private void SelectBet(int bet)
        {
            if (_isSpinning || !_engine.TrySetBet(bet))
            {
                return;
            }

            RefreshHud();
            SetMessage("BET " + bet + " G");
        }

        private void StartSpin()
        {
            if (_isSpinning)
            {
                return;
            }

            if (_paytableDialog.activeSelf || _topUpDialog.activeSelf)
            {
                return;
            }

            if (!_engine.CanAffordSpin)
            {
                _topUpDialog.SetActive(true);
                return;
            }

            StartCoroutine(SpinRoutine());
        }

        private IEnumerator SpinRoutine()
        {
            _isSpinning = true;
            ClearHighlights();
            SetMessage("GOOD LUCK");

            SpinResult result = _engine.Spin();
            RefreshHud();
            _winLabel.text = "WIN 0";

            StartCoroutine(_lever.Pull(0.4f));

            float lastDuration = 0f;
            for (int reel = 0; reel < _reels.Length; reel++)
            {
                float duration = 1.2f + (reel * 0.35f);
                lastDuration = duration;
                StartCoroutine(_reels[reel].SpinTo(result.StopIndices[reel], duration, 0f));
            }

            yield return new WaitForSeconds(lastDuration + 0.15f);

            if (result.IsWin)
            {
                _winLabel.text = "WIN " + result.TotalPayout;
                HighlightWins(result);
                SetMessage(result.IsJackpot ? "JACKPOT!" : "WIN " + result.TotalPayout + " G");
            }
            else
            {
                SetMessage("NO WIN - PULL AGAIN");
            }

            RefreshHud();
            _isSpinning = false;
        }

        private void HighlightWins(SpinResult result)
        {
            for (int i = 0; i < result.Wins.Count; i++)
            {
                int row = result.Wins[i].Line.RowIndex;
                if (row >= 0 && row < _lineHighlights.Length)
                {
                    _lineHighlights[row].enabled = true;
                }
            }
        }

        private void ClearHighlights()
        {
            for (int i = 0; i < _lineHighlights.Length; i++)
            {
                if (_lineHighlights[i] != null)
                {
                    _lineHighlights[i].enabled = false;
                }
            }
        }

        private void AcceptTopUp()
        {
            _engine.AddCredits(SlotMachineEngine.DefaultStartingCredits);
            _topUpDialog.SetActive(false);
            RefreshHud();
            SetMessage("CREDITS ADDED");
        }

        private void OpenPaytable()
        {
            if (_isSpinning)
            {
                return;
            }

            _paytableDialog.SetActive(true);
        }

        private void CloseDialogs()
        {
            _paytableDialog.SetActive(false);
            _topUpDialog.SetActive(false);
        }

        // ------------------------------------------------------------------ helpers

        private void RefreshHud()
        {
            _creditsLabel.text = "CREDITS " + _engine.Credits;

            for (int i = 0; i < _betImages.Length; i++)
            {
                bool selected = SlotMachineEngine.BetLevels[i] == _engine.Bet;
                _betImages[i].color = selected ? new Color(1f, 0.94f, 0.72f) : new Color(0.62f, 0.64f, 0.8f);
                _betLabels[i].color = selected ? GoldText : DimText;
            }
        }

        private void SetMessage(string message)
        {
            _messageLabel.text = message;
        }

        private Vector2 ArtToLocal(float artX, float artY)
        {
            return new Vector2(
                (artX - (ArtWidth * 0.5f)) * ArtScale,
                ((ArtHeight * 0.5f) - artY) * ArtScale);
        }

        private Sprite[] LoadSymbolSprites()
        {
            var sprites = new Sprite[SymbolCatalog.All.Count];
            for (int i = 0; i < SymbolCatalog.All.Count; i++)
            {
                SymbolDefinition symbol = SymbolCatalog.All[i];
                sprites[(int)symbol.Type] = ArtLibrary.Load(symbol.ArtResourcePath);
            }

            return sprites;
        }

        private static Font ResolveFont()
        {
            Font font = null;

            try
            {
                font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            }
            catch (System.Exception)
            {
                font = null;
            }

            if (font == null)
            {
                try
                {
                    font = Resources.GetBuiltinResource<Font>("Arial.ttf");
                }
                catch (System.Exception)
                {
                    font = null;
                }
            }

            if (font == null)
            {
                font = Resources.Load<Font>("Fonts/DejaVuSans-Bold");
            }

            if (font == null)
            {
                Debug.LogError("SlotMachineView: no font available, text will not render.");
            }

            return font;
        }
    }
}
