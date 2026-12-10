using System;
using System.Collections.Generic;
using DG.Tweening;
using FlowIoC.BaseModule.Injectable.Components;
using FlowIoC.ScreenModule.ViewsMediators.Screen;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Modules.MainModule.MainScreenModule.Data.UnityObjects;
using Modules.ProfileModule.Shared.Data.ValueObjects;
using Modules.UiWidgetsModule.Entities;

namespace Modules.MainModule.MainScreenModule.ViewsMediators
{
    /// <summary>
    /// The main menu. Everything is authored in the prefab (MainScreen), each object named for what it
    /// is: Txt_Coins top left, Btn_Settings top right, Btn_Play above Pnl_NavBar, and in the bar five
    /// tabs with Btn_Home in the middle. Img_NavSelector slides behind the tab picked. A text's English
    /// in the prefab is its fallback; its key reads the language in use.
    /// </summary>
    [RequireComponent(typeof(ViewInjector))]
    public partial class MainScreenView : ScreenView
    {
        [Tooltip("The 760-unit-wide column everything sits in; scaled to the screen's width.")]
        [SerializeField] private RectTransform _content;
        [Tooltip("Where the column's size and the listed objects' places come from. Empty keeps 760 x 1000 and the prefab's places.")]
        [SerializeField] private ScreenLayout _layout;
        [SerializeField] private Button _playButton;
        [SerializeField] private TMP_Text _playLabel;
        [SerializeField] private TMP_Text _levelLabel;
        [SerializeField] private Button _settingsButton;
        [SerializeField] private Button _homeButton;
        [SerializeField] private TMP_Text _homeLabel;
        [Header("Theme")]
        [Tooltip("Main menu button colours. Edit CD_MainScreenTheme in the Project window.")]
        [SerializeField] private CD_MainScreenTheme _theme;
        [Tooltip("The Shop page's buy panels, in the order of the price labels and the product ids.")]
        [SerializeField] private Graphic[] _shopBuyPanels;
        [Header("Pages")]
        [Tooltip("Home content shown by the Home navigation tab.")]
        [SerializeField] private GameObject _homePage;
        [Tooltip("Shop content shown by the Shop navigation tab.")]
        [SerializeField] private GameObject _shopPage;
        [Tooltip("The shop's price labels. Each reads Coming soon until the store answers with its price.")]
        [SerializeField] private TMP_Text[] _shopPriceLabels;
        [Tooltip("The store product id each buy panel sells, in the order of the panels.")]
        [SerializeField] private string[] _shopProductIds;
        [Tooltip("The shop's framed art. The page is scaled and centred so it stays between the top bar and the nav bar.")]
        [SerializeField] private RectTransform _shopFrame;
        [SerializeField] private RectTransform _topBar;
        [SerializeField] private RectTransform _navBar;
        [Tooltip("Room kept above the nav bar and below the top bar, in the content's units.")]
        [Min(0)] [SerializeField] private float _shopGap = 12;
        [Tooltip("The shop's fixed texts - title, product names, the daily offer - each read from its key; the prefab's text is the English.")]
        [SerializeField] private KeyedText[] _shopTexts;
        [Tooltip("Products sold once for good: sold out, they read Owned rather than Tomorrow.")]
        [SerializeField] private string[] _shopOwnedOnceIds;
        [Tooltip("A buy button not open yet - no price, or sold out for today.")]
        [SerializeField] private Sprite _shopBuyOffSprite;
        [Tooltip("A buy button of a product bought for good.")]
        [SerializeField] private Sprite _shopBuyOwnedSprite;
        private readonly Dictionary<Image, Sprite> _shopBuySprites = new();
        [Tooltip("Leaves the shop for Home, as the Home tab does.")]
        [SerializeField] private Button _shopCloseButton;
        [Tooltip("The + by the coins: opens the Shop tab, as the tab does.")]
        [SerializeField] private Button _coinsPlusButton;
        [SerializeField] private TMP_Text _coins;
        [Tooltip("The lives the player holds, as lives/max.")]
        [SerializeField] private TMP_Text _lives;
        [Tooltip("The + by the lives: opens the purchase popup on lives.")]
        [SerializeField] private Button _livesPlusButton;
        [Header("Daily events")]
        [SerializeField] private Button _questsButton;
        [SerializeField] private GameObject _questsDot;
        [SerializeField] private GameObject _profileDot;
        [SerializeField] private Button _loginRewardsButton;
        [SerializeField] private GameObject _loginRewardsDot;
        [SerializeField] private Button _wheelButton;
        [Tooltip("Shown while a spin is there to take.")]
        [SerializeField] private GameObject _wheelDot;
        [SerializeField] private Button _slotButton;
        [SerializeField] private Button _leaderboardButton;
        [Tooltip("Shown while a slot machine spin is held.")]
        [SerializeField] private GameObject _slotDot;
        [SerializeField] private Button _scratchButton;
        [Tooltip("Shown while a scratch card is held.")]
        [SerializeField] private GameObject _scratchDot;
        [Tooltip("Plays today's daily challenge level.")]
        [SerializeField] private Button _dailyChallengeButton;
        [Tooltip("Shown while today's daily challenge is not won yet.")]
        [SerializeField] private GameObject _dailyChallengeDot;
        [Tooltip("Shown once today's daily challenge is won; the button waits for tomorrow.")]
        [SerializeField] private GameObject _dailyChallengeDone;
        [Tooltip("Shown on bonus days, with the multiplier.")]
        [SerializeField] private GameObject _weekendBadge;
        [SerializeField] private TMP_Text _weekendMultiplier;
        [Header("Profile")]
        [SerializeField] private Button _profileButton;
        [SerializeField] private ProfileAvatar _profileAvatar;
        [Header("Navigation")]
        [Tooltip("The bar's tabs, left to right. Each one's label is the TMP_Text under it, keyed main.nav.<index>.")]
        [SerializeField] private Button[] _navTabs;
        [Tooltip("The tab picked at the start: Home.")]
        [SerializeField] private int _homeTab = 1;
        [Tooltip("The highlight that slides behind the tab picked.")]
        [SerializeField] private RectTransform _navSelector;
        [Tooltip("Seconds the highlight takes to slide to a tab.")]
        [SerializeField] private float _selectorTime = .2f;
        [Tooltip("The scale multiplier applied to the selected tab image. The selector's size is never changed.")]
        [Min(1)] [SerializeField] private float _selectedTabScale = 1.15f;
        [Tooltip("Seconds a tab image takes to grow or return to its authored scale.")]
        [Min(0)] [SerializeField] private float _tabScaleTime = .16f;

        public Action PlayClicked;
        public Action SettingsClicked;
        public Action HomeClicked;
        /// <summary>A tab of the navigation bar was picked: its index, left to right.</summary>
        public Action<int> NavTabClicked;
        public Action ProfileIconClicked;
        public Action LivesPlusClicked;
        public Action QuestsClicked;
        public Action LoginRewardsClicked;
        public Action WheelClicked;
        public Action SlotClicked;
        public Action PetHomeClicked;
        [SerializeField] private Button _petHomeButton;
        public Action LeaderboardClicked;
        public Action ScratchClicked;
        public Action DailyChallengeClicked;
        /// <summary>A shop buy panel with a price was pressed: its product id.</summary>
        public Action<string> ShopBuyClicked;

        private const float LAYOUT_WIDTH = 760, MIN_HEIGHT = 1000;
        private Func<string, string> _localize;
        private readonly List<(TMP_Text Label, string Key, string English)> _keyedTexts = new();
        private bool _built;
        private int _nextLevel;
        private bool _coinsInitialized;
        private string _playEnglish = "Play";
        private readonly List<UnityEngine.Events.UnityAction> _tabActions = new();
        private RectTransform[] _navImages;
        private Vector3[] _navImageScales;
        private Tween _selectorTween;
        private int _selectedTab;

        private void OnEnable()
        {
            if (_layout != null) _layout.Changed += FitLayout;
            _playButton.onClick.AddListener(OnPlayClicked);
            _settingsButton.onClick.AddListener(OnSettingsClicked);
            _homeButton.onClick.AddListener(OnHomeClicked);
            _profileButton.onClick.AddListener(OnProfileIconClicked);
            if (_livesPlusButton != null) _livesPlusButton.onClick.AddListener(OnLivesPlusClicked);
            if (_questsButton != null) _questsButton.onClick.AddListener(OnQuestsClicked);
            if (_loginRewardsButton != null) _loginRewardsButton.onClick.AddListener(OnLoginRewardsClicked);
            if (_wheelButton != null) _wheelButton.onClick.AddListener(OnWheelClicked);
            if (_slotButton != null) _slotButton.onClick.AddListener(OnSlotClicked);
            if (_petHomeButton != null) _petHomeButton.onClick.AddListener(OnPetHomeClicked);
            if (_leaderboardButton != null) _leaderboardButton.onClick.AddListener(OnLeaderboardClicked);
            if (_scratchButton != null) _scratchButton.onClick.AddListener(OnScratchClicked);
            if (_dailyChallengeButton != null) _dailyChallengeButton.onClick.AddListener(OnDailyChallengeClicked);
            for (int i = 0; i < _tabActions.Count; i++) _navTabs[i].onClick.AddListener(_tabActions[i]);
            for (int i = 0; i < _shopActions.Count; i++) if (_shopButtons[i] != null) _shopButtons[i].onClick.AddListener(_shopActions[i]);
            if (_shopCloseButton != null) _shopCloseButton.onClick.AddListener(OnShopCloseClicked);
            if (_coinsPlusButton != null) _coinsPlusButton.onClick.AddListener(OnCoinsPlusClicked);
        }

        private void OnDisable()
        {
            if (_layout != null) _layout.Changed -= FitLayout;
            _playButton.onClick.RemoveListener(OnPlayClicked);
            _settingsButton.onClick.RemoveListener(OnSettingsClicked);
            _homeButton.onClick.RemoveListener(OnHomeClicked);
            _profileButton.onClick.RemoveListener(OnProfileIconClicked);
            if (_livesPlusButton != null) _livesPlusButton.onClick.RemoveListener(OnLivesPlusClicked);
            if (_questsButton != null) _questsButton.onClick.RemoveListener(OnQuestsClicked);
            if (_loginRewardsButton != null) _loginRewardsButton.onClick.RemoveListener(OnLoginRewardsClicked);
            if (_wheelButton != null) _wheelButton.onClick.RemoveListener(OnWheelClicked);
            if (_slotButton != null) _slotButton.onClick.RemoveListener(OnSlotClicked);
            if (_petHomeButton != null) _petHomeButton.onClick.RemoveListener(OnPetHomeClicked);
            if (_leaderboardButton != null) _leaderboardButton.onClick.RemoveListener(OnLeaderboardClicked);
            if (_scratchButton != null) _scratchButton.onClick.RemoveListener(OnScratchClicked);
            if (_dailyChallengeButton != null) _dailyChallengeButton.onClick.RemoveListener(OnDailyChallengeClicked);
            for (int i = 0; i < _tabActions.Count; i++) _navTabs[i].onClick.RemoveListener(_tabActions[i]);
            for (int i = 0; i < _shopActions.Count; i++) if (_shopButtons[i] != null) _shopButtons[i].onClick.RemoveListener(_shopActions[i]);
            if (_shopCloseButton != null) _shopCloseButton.onClick.RemoveListener(OnShopCloseClicked);
            if (_coinsPlusButton != null) _coinsPlusButton.onClick.RemoveListener(OnCoinsPlusClicked);
            KillNavigationTweens();
        }

        private void OnPlayClicked() => PlayClicked?.Invoke();
        private void OnSettingsClicked() => SettingsClicked?.Invoke();
        private void OnHomeClicked() => HomeClicked?.Invoke();
        private void OnProfileIconClicked() => ProfileIconClicked?.Invoke();
        private void OnLivesPlusClicked() => LivesPlusClicked?.Invoke();
        private void OnQuestsClicked() => QuestsClicked?.Invoke();
        private void OnLoginRewardsClicked() => LoginRewardsClicked?.Invoke();
        private void OnWheelClicked() => WheelClicked?.Invoke();
        private void OnSlotClicked() => SlotClicked?.Invoke();
        private void OnPetHomeClicked() => PetHomeClicked?.Invoke();
        private void OnLeaderboardClicked() => LeaderboardClicked?.Invoke();
        private void OnScratchClicked() => ScratchClicked?.Invoke();
        private void OnDailyChallengeClicked() => DailyChallengeClicked?.Invoke();
        // The close button is a second way to the Home tab, so it takes the tab's own path.
        private void OnShopCloseClicked() => OnTabClicked(_homeTab);
        // The shop is the first tab; the coins' + is a second way to it.
        private void OnCoinsPlusClicked() => OnTabClicked(0);

        [Serializable]
        private struct KeyedText
        {
            public TMP_Text Label;
            public string Key;
        }
        private readonly List<UnityEngine.Events.UnityAction> _shopActions = new();
        private Button[] _shopButtons;
        private IReadOnlyDictionary<string, string> _shopPrices;
        private readonly HashSet<string> _shopSoldOut = new();

        public override void BeforeScreenActivation()
        {
            base.BeforeScreenActivation();
            _coinsInitialized = false;
            Build();
            ApplyTheme();
            // A pooled screen opens on Home again, whatever was picked last time.
            PickTab(_homeTab, false);
        }
        public override void AfterScreenActivation()
        {
            base.AfterScreenActivation();
            FitLayout();
            PickTab(_selectedTab, false);
        }
        private void OnRectTransformDimensionsChange()
        {
            if (!_built) return;
            FitLayout();
            PickTab(_selectedTab, false);
        }
        // A device can settle the screen's size after the screen opened without telling this view; the content
        // then keeps its authored height and the top bar hangs from the middle of the screen. Fit again whenever
        // the size differs from the one last fitted.
        private void LateUpdate()
        {
            FallSnow();
            if (!_built || _content == null) return;
            // The top and nav bars are placed by the layout asset after this view fits, so the shop follows them here.
            FitShopPage();
            if (((RectTransform)transform).rect.size == _fittedSize && _content.sizeDelta == _fittedContent) return;
            FitLayout();
            PickTab(_selectedTab, false);
        }

        private void Build()
        {
            if (_built) return;
            _built = true;
            if (_playLabel != null) _playEnglish = _playLabel.text;
            UpdatePlayLabel();
            Keyed(_homeLabel, "main.home");
            if (_shopPriceLabels != null)
                foreach (TMP_Text price in _shopPriceLabels) Keyed(price, "main.shop.soon", "Coming soon");
            if (_shopTexts != null)
                foreach (KeyedText text in _shopTexts) Keyed(text.Label, text.Key);
            if (_shopBuyPanels != null)
            {
                _shopButtons = new Button[_shopBuyPanels.Length];
                for (int i = 0; i < _shopBuyPanels.Length; i++)
                {
                    int index = i;
                    _shopButtons[i] = _shopBuyPanels[i] != null ? _shopBuyPanels[i].GetComponent<Button>() : null;
                    _shopActions.Add(() => OnShopBuyClicked(index));
                    if (_shopButtons[i] != null)
                    {
                        _shopButtons[i].interactable = false;
                        if (isActiveAndEnabled) _shopButtons[i].onClick.AddListener(_shopActions[i]);
                    }
                }
            }
            for (int i = 0; i < _navTabs.Length; i++)
            {
                int index = i;
                _tabActions.Add(() => OnTabClicked(index));
                if (isActiveAndEnabled) _navTabs[i].onClick.AddListener(_tabActions[i]);
                if (_navTabs[i] != _homeButton) Keyed(_navTabs[i].GetComponentInChildren<TMP_Text>(true), "main.nav." + i);
            }
            CacheNavigationImages();
            ApplyTheme();
            FitLayout();
        }

        private void OnTabClicked(int index)
        {
            PickTab(index, true);
            NavTabClicked?.Invoke(index);
        }

        /// <summary>Moves the selector without resizing it and scales only the selected tab image.</summary>
        private void PickTab(int index, bool slide)
        {
            if (_navSelector == null || index < 0 || index >= _navTabs.Length) return;
            _selectedTab = index;
            ShowPage(index);
            var tab = (RectTransform)_navTabs[index].transform;
            LayoutRebuilder.ForceRebuildLayoutImmediate((RectTransform)tab.parent);
            KillNavigationTweens();

            Vector3 targetWorld = tab.TransformPoint(tab.rect.center);
            Vector3 targetLocal = _navSelector.parent.InverseTransformPoint(targetWorld);
            // The selector's vertical placement is authored in the prefab. Navigation only moves it horizontally.
            targetLocal.y = _navSelector.localPosition.y;
            targetLocal.z = _navSelector.localPosition.z;

            bool animate = slide && isActiveAndEnabled;
            if (animate && _selectorTime > 0)
            {
                _selectorTween = _navSelector.DOLocalMove(targetLocal, _selectorTime)
                    .SetEase(Ease.OutCubic)
                    .SetUpdate(true)
                    .SetLink(gameObject, LinkBehaviour.KillOnDisable);
            }
            else _navSelector.localPosition = targetLocal;

            for (int i = 0; i < _navImages.Length; i++)
            {
                if (_navImages[i] == null) continue;
                Vector3 targetScale = _navImageScales[i] * (i == index ? _selectedTabScale : 1);
                if (animate && _tabScaleTime > 0)
                {
                    _navImages[i].DOScale(targetScale, _tabScaleTime)
                        .SetEase(i == index ? Ease.OutBack : Ease.OutCubic)
                        .SetUpdate(true)
                        .SetLink(gameObject, LinkBehaviour.KillOnDisable);
                }
                else _navImages[i].localScale = targetScale;
            }
            ApplyNavigationColors(index);
        }

        private void ApplyTheme()
        {
            if (_theme == null) return;
            SetButtonColor(_playButton, _theme.PlayButton);
            SetButtonColor(_settingsButton, _theme.UtilityButton);
            SetButtonColor(_profileButton, _theme.UtilityButton);
            SetButtonColor(_livesPlusButton, _theme.UtilityButton);
            if (_playLabel != null) _playLabel.color = _theme.ButtonText;
            if (_homeLabel != null) _homeLabel.color = _theme.ButtonText;
            TintShopPanels();
            if (_navSelector != null)
            {
                Image selector = _navSelector.GetComponent<Image>();
                if (selector != null) selector.color = _theme.NavigationSelector;
            }
            ApplyNavigationColors(_selectedTab);
        }

        private void ApplyNavigationColors(int selectedIndex)
        {
            if (_theme == null || _navTabs == null) return;
            for (int i = 0; i < _navTabs.Length; i++)
            {
                Button tab = _navTabs[i];
                SetButtonColor(tab, i == selectedIndex ? _theme.NavigationSelected : _theme.NavigationNormal);
                TMP_Text label = tab != null ? tab.GetComponentInChildren<TMP_Text>(true) : null;
                if (label != null)
                    label.color = i == selectedIndex ? _theme.NavigationTextSelected : _theme.NavigationTextNormal;
            }
        }

        // The theme tints, it does not reveal: a button whose graphic is an invisible tap area (the
        // lives "+", drawn into the capsule art) stays invisible. Every other graphic takes the colour
        // as given, so recolouring a tab again and again never compounds.
        private static void SetButtonColor(Button button, Color color)
        {
            if (button == null || button.targetGraphic == null || button.targetGraphic.color.a <= 0f) return;
            button.targetGraphic.color = color;
        }

        /// <summary>The selector back on Home and the home page shown, as when the Home tab is tapped.</summary>
        public void SelectHomeTab() => PickTab(_homeTab, true);

        private void ShowPage(int index)
        {
            bool showShop = index == 0;
            bool showHome = index == _homeTab;
            if (_homePage != null) _homePage.SetActive(showHome);
            if (_shopPage != null) _shopPage.SetActive(showShop);
        }

        private void CacheNavigationImages()
        {
            _navImages = new RectTransform[_navTabs.Length];
            _navImageScales = new Vector3[_navTabs.Length];
            for (int i = 0; i < _navTabs.Length; i++)
            {
                Graphic graphic = _navTabs[i] != null ? _navTabs[i].targetGraphic : null;
                _navImages[i] = graphic != null ? graphic.rectTransform : (RectTransform)_navTabs[i].transform;
                _navImageScales[i] = _navImages[i].localScale;
            }
        }

        private void KillNavigationTweens()
        {
            _selectorTween?.Kill();
            _selectorTween = null;
            if (_navImages == null) return;
            foreach (RectTransform image in _navImages) image?.DOKill();
        }

        private Vector2 _fittedSize, _fittedContent;
        /// <summary>Fits the column's width to the screen; a short, wide screen fits its height instead.</summary>
        private void FitLayout()
        {
            if (_content == null) return;
            var rect = ((RectTransform)transform).rect;
            _fittedSize = rect.size;
            var config = _layout != null ? _layout.Config : null;
            float scale = config != null
                ? config.FitScale(rect.size)
                : Mathf.Max(.01f, Mathf.Min(rect.width / LAYOUT_WIDTH, rect.height / MIN_HEIGHT));
            _content.localScale = Vector3.one * scale;
            _content.sizeDelta = new Vector2(rect.width / scale, rect.height / scale);
            _fittedContent = _content.sizeDelta;
            if (_layout != null) _layout.SetDirty();
        }

        /// <summary>
        /// Scales the shop page so its frame fits between the top bar's bottom and the nav bar's top, and
        /// centres the frame in that space. Never grows it past its authored size.
        /// </summary>
        private void FitShopPage()
        {
            if (_shopPage == null || !_shopPage.activeSelf || _shopFrame == null || _topBar == null || _navBar == null) return;
            var page = (RectTransform)_shopPage.transform;
            var parent = page.parent as RectTransform;
            if (parent == null) return;
            float top = Edge(_topBar, parent, false) - _shopGap;
            float bottom = Edge(_navBar, parent, true) + _shopGap;
            if (top <= bottom) return;
            // The frame as authored in the page, unscaled: its height, width and centre.
            Rect frame = _shopFrame.rect;
            Vector2 frameCentre = (Vector2)_shopFrame.localPosition + frame.center;
            float scale = Mathf.Min(1f, (top - bottom) / frame.height, parent.rect.width / frame.width);
            page.localScale = Vector3.one * scale;
            float centre = (top + bottom) * .5f;
            float pageCentre = parent.rect.center.y;
            page.anchoredPosition = new Vector2(0, centre - pageCentre - frameCentre.y * scale);
        }

        // The bottom (or top) edge of a rect, in another rect's space.
        private readonly Vector3[] _edgeCorners = new Vector3[4];
        private float Edge(RectTransform rect, RectTransform space, bool top)
        {
            rect.GetWorldCorners(_edgeCorners);
            float a = space.InverseTransformPoint(_edgeCorners[0]).y, b = space.InverseTransformPoint(_edgeCorners[1]).y;
            return top ? Mathf.Max(a, b) : Mathf.Min(a, b);
        }

        /// <summary>The function that turns a key into text in the language in use (ILocalizationService.Get). Redraws every text.</summary>
        public void SetLocalizer(Func<string, string> localize) { _localize = localize; ApplyLanguage(null); }
        /// <summary>The game's language changed.</summary>
        public void ApplyLanguage(string code)
        {
            foreach (var keyed in _keyedTexts) if (keyed.Label != null) keyed.Label.text = L(keyed.Key, keyed.English);
            UpdatePlayLabel();
        }
        /// <summary>The level Play starts, counted from 1; 0 or less shows just Play.</summary>
        public void ApplyNextLevel(int number)
        {
            _nextLevel = number;
            UpdatePlayLabel();
        }
        private void UpdatePlayLabel()
        {
            if (_playLabel == null) return;
            _playLabel.text = L("main.play", _playEnglish);
            if (_levelLabel != null && _nextLevel > 0)
                _levelLabel.text = string.Format(L("main.play.level", "Level {0}"), _nextLevel);
        }
        public void ApplyCoins(int coins)
        {
            if (_coins == null) return;
            string text = coins.ToString();
            if (!_coinsInitialized)
            {
                _coinsInitialized = true;
                var spendEffect = _coins.GetComponent<CounterSpendEffect>();
                if (spendEffect != null)
                {
                    spendEffect.SetWithoutEffect(text);
                    return;
                }
            }
            _coins.text = text;
        }
        /// <summary>The store's prices by product id. A panel the store has no price for stays Coming soon.</summary>
        public void ApplyShopPrices(IReadOnlyDictionary<string, string> prices)
        {
            _shopPrices = prices;
            if (_shopPriceLabels == null || _shopProductIds == null) return;
            DrawShopLabels();
        }

        /// <summary>The products sold out today: their panels say so and cannot be pressed until tomorrow.</summary>
        public void ApplyShopSoldOut(IReadOnlyList<string> soldOut)
        {
            _shopSoldOut.Clear();
            if (soldOut != null) _shopSoldOut.UnionWith(soldOut);
            DrawShopLabels();
        }

        private void DrawShopLabels()
        {
            if (_shopPriceLabels == null || _shopProductIds == null) return;
            for (int i = 0; i < _shopPriceLabels.Length && i < _shopProductIds.Length; i++)
            {
                TMP_Text label = _shopPriceLabels[i];
                if (label == null) continue;
                if (_shopSoldOut.Contains(_shopProductIds[i]))
                {
                    _keyedTexts.RemoveAll(keyed => keyed.Label == label);
                    if (_shopOwnedOnceIds != null && Array.IndexOf(_shopOwnedOnceIds, _shopProductIds[i]) >= 0) Keyed(label, "main.shop.owned", "Owned");
                    else Keyed(label, "main.shop.tomorrow", "Tomorrow");
                    continue;
                }
                if (_shopPrices == null || !_shopPrices.TryGetValue(_shopProductIds[i], out string price)) continue;
                _keyedTexts.RemoveAll(keyed => keyed.Label == label);
                label.text = price;
            }
            TintShopPanels();
        }

        private bool IsPriced(int index) =>
            _shopPrices != null && _shopProductIds != null && index < _shopProductIds.Length && _shopPrices.ContainsKey(_shopProductIds[index])
            && !_shopSoldOut.Contains(_shopProductIds[index]);

        // A panel with no price yet shows its colour dimmed, so it reads as not yet open.
        private void TintShopPanels()
        {
            if (_shopBuyPanels == null || _theme == null) return;
            for (int i = 0; i < _shopBuyPanels.Length; i++)
            {
                if (_shopBuyPanels[i] == null) continue;
                bool priced = IsPriced(i);
                if (_shopBuyPanels[i] is Image buy && _shopBuyOffSprite != null)
                {
                    // Drawn buttons: their own sprite while open, grey while not, the owned pill once bought for good.
                    if (!_shopBuySprites.TryGetValue(buy, out Sprite open)) _shopBuySprites[buy] = open = buy.sprite;
                    bool owned = _shopOwnedOnceIds != null && i < _shopProductIds.Length && _shopSoldOut.Contains(_shopProductIds[i])
                                 && Array.IndexOf(_shopOwnedOnceIds, _shopProductIds[i]) >= 0;
                    buy.sprite = priced ? open : owned && _shopBuyOwnedSprite != null ? _shopBuyOwnedSprite : _shopBuyOffSprite;
                    buy.color = Color.white;
                }
                else _shopBuyPanels[i].color = priced ? _theme.ShopBuyButton : Color.Lerp(_theme.ShopBuyButton, Color.gray, .55f);
                if (_shopButtons != null && _shopButtons[i] != null) _shopButtons[i].interactable = priced;
            }
        }

        private void OnShopBuyClicked(int index)
        {
            if (IsPriced(index)) ShopBuyClicked?.Invoke(_shopProductIds[index]);
        }

        /// <summary>A daily game's dot: shown while plays are held, with how many on it.</summary>
        private static void ShowPlays(GameObject dot, int plays)
        {
            if (dot == null) return;
            dot.SetActive(plays > 0);
            var count = dot.GetComponentInChildren<TMP_Text>(true);
            if (count != null) count.text = plays.ToString();
        }

        public void ApplyLives(Modules.GameplayModule.Shared.Data.ValueObjects.LivesStateRVO state) { if (_lives != null) _lives.text = $"{state.Lives}/{state.MaxLives}"; }

        public void ApplyEvents(Modules.GameplayModule.Shared.Data.ValueObjects.EventsRVO events)
        {
            if (_questsDot != null) _questsDot.SetActive(events.QuestClaimable);
            if (_loginRewardsDot != null) _loginRewardsDot.SetActive(events.LoginClaimable);
            ShowPlays(_wheelDot, events.WheelSpins);
            ShowPlays(_slotDot, events.SlotSpins);
            ShowPlays(_scratchDot, events.ScratchCards);
            if (_dailyChallengeDot != null) _dailyChallengeDot.SetActive(events.DailyChallengeReady);
            if (_dailyChallengeDone != null) _dailyChallengeDone.SetActive(!events.DailyChallengeReady);
            if (_dailyChallengeButton != null) _dailyChallengeButton.interactable = events.DailyChallengeReady;
            if (_weekendBadge != null) _weekendBadge.SetActive(events.WeekendMultiplier > 1);
            if (_weekendMultiplier != null) _weekendMultiplier.text = "x" + events.WeekendMultiplier;
        }
        public void ApplyProfileIcon(ProfileIconVO icon)
        {
            if (_profileAvatar == null || icon == null) return;
            _profileAvatar.SetIcon(icon.Sprite, icon.FallbackColor);
        }
        public void ApplyProfileFrame(ProfileFrameVO frame)
        {
            if (_profileAvatar == null || frame == null) return;
            _profileAvatar.SetFrame(frame.Sprite, frame.FallbackColor);
        }

        private string L(string key, string english)
        {
            string text = _localize?.Invoke(key);
            return string.IsNullOrEmpty(text) || text == key ? english : text;
        }
        private void Keyed(TMP_Text label, string key) => Keyed(label, key, label != null ? label.text : null);
        private void Keyed(TMP_Text label, string key, string english)
        {
            if (label == null) return;
            _keyedTexts.Add((label, key, english));
            label.text = L(key, english);
        }

        protected override void PlayShowAnimation() => ShowCompleted?.Invoke(this);
        protected override void PlayHideAnimation() => HideCompleted?.Invoke(this);

        public void ApplyProfileDot(bool on)
        {
            if (_profileDot != null) _profileDot.SetActive(on);
        }
    }
}
