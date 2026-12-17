using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(TownGameManager))]
public class TownGameUI : MonoBehaviour
{
    private TownGameManager _mgr;
    private readonly List<Rect> _uiRects = new List<Rect>();

    private int _activeShopTab = 0;
    private int _tutorialShopTab = 0;
    private int _lastSyncedTutorialStep = -1;
    private Vector2 _shopScroll = Vector2.zero;
    private int _activeBoardTab = 0;
    private Vector2 _boardScroll = Vector2.zero;
    private float _boardSlideT = 0f;
    private bool _hasStartedGame = false;
    private bool _editingTownName = false;
    private string _townNameDraft = "";

    public bool IsTextInputFocused => _editingTownName || (_mgr != null && _mgr.TutorialStep == 5);

    private bool _stylesReady = false;
    private Texture2D _texOverlay;
    private Texture2D _texPanel;
    private Texture2D _texBlackBox;
    private Texture2D _texBlackBoxBorder;
    private Texture2D _texSubtle;
    private Texture2D _texPrimary;
    private Texture2D _texPrimaryHover;
    private Texture2D _texSecondary;
    private Texture2D _texSecondaryHover;
    private Texture2D _texDisabled;
    private Texture2D _texLevelBadge;
    private Texture2D _texLevelBorder;
    private Texture2D _texBoardOuter;
    private Texture2D _texBoardHeader;
    private Texture2D _texBoardBody;
    private Texture2D _texBoardCard;
    private Texture2D _texBoardCardBorder;
    private Texture2D _texBoardTabActive;
    private Texture2D _texBoardTabIdle;
    private Texture2D _texProofBtn;
    private Texture2D _texProofBtnHover;
    private Texture2D _texGaslightBtn;
    private Texture2D _texGaslightBtnHover;
    private Texture2D _texIgnoreBtn;
    private Texture2D _texIgnoreBtnHover;
    private Texture2D _texDivider;
    private Texture2D _texBarBg;
    private Texture2D _texBarAmber;
    private Texture2D _texBarGreen;
    private Texture2D _texTick;
    private Texture2D _texPinRed;
    private Texture2D _texPinBlue;
    private Texture2D _texPinAmber;
    private Texture2D _texPinGreen;
    private Texture2D _iconCoin;
    private Texture2D _iconHardHat;

    private GUIStyle _panelStyle;
    private GUIStyle _blackBoxStyle;
    private GUIStyle _subtleBoxStyle;
    private GUIStyle _boardHeaderStyle;
    private GUIStyle _boardBodyStyle;
    private GUIStyle _boardCardStyle;
    private GUIStyle _titleStyle;
    private GUIStyle _townNameStyle;
    private GUIStyle _townNameShadowStyle;
    private GUIStyle _townNameFieldStyle;
    private GUIStyle _levelLabelStyle;
    private GUIStyle _levelNumberStyle;
    private GUIStyle _xpCaptionStyle;
    private GUIStyle _xpCaptionShadowStyle;
    private GUIStyle _xpBoostStyle;
    private GUIStyle _menuTitleStyle;
    private GUIStyle _menuSubStyle;
    private GUIStyle _hudBtnStyle;
    private GUIStyle _sectionTitleStyle;
    private GUIStyle _bodyStyle;
    private GUIStyle _mutedStyle;
    private GUIStyle _kickerStyle;
    private GUIStyle _cashValueStyle;
    private GUIStyle _cardTitleStyle;
    private GUIStyle _cardBodyStyle;
    private GUIStyle _cardMutedStyle;
    private GUIStyle _cardGreenStyle;
    private GUIStyle _cardFailStyle;
    private GUIStyle _builtStyle;
    private GUIStyle _buildingStyle;
    private GUIStyle _primaryBtnStyle;
    private GUIStyle _secondaryBtnStyle;
    private GUIStyle _disabledBtnStyle;
    private GUIStyle _proofBtnStyle;
    private GUIStyle _gaslightBtnStyle;
    private GUIStyle _ignoreBtnStyle;
    private GUIStyle _dockBtnStyle;
    private GUIStyle _dockBtnActiveGreenStyle;
    private GUIStyle _hardHatBtnStyle;
    private GUIStyle _tabActiveStyle;
    private GUIStyle _tabInactiveStyle;
    private GUIStyle _boardTabActiveStyle;
    private GUIStyle _boardTabInactiveStyle;

    private void Awake()
    {
        _mgr = GetComponent<TownGameManager>();
    }

    private void Update()
    {
        if (_mgr == null) _mgr = GetComponent<TownGameManager>();
        float target = (_mgr != null && !_mgr.InMainMenu && _mgr.BoardOpen) ? 1f : 0f;
        float speed = 11f * Time.unscaledDeltaTime;
        _boardSlideT = Mathf.MoveTowards(_boardSlideT, target, speed);
    }

    private void OnDestroy()
    {
        DestroyTex(ref _texOverlay);
        DestroyTex(ref _texPanel);
        DestroyTex(ref _texBlackBox);
        DestroyTex(ref _texBlackBoxBorder);
        DestroyTex(ref _texSubtle);
        DestroyTex(ref _texPrimary);
        DestroyTex(ref _texPrimaryHover);
        DestroyTex(ref _texSecondary);
        DestroyTex(ref _texSecondaryHover);
        DestroyTex(ref _texDisabled);
        DestroyTex(ref _texLevelBadge);
        DestroyTex(ref _texLevelBorder);
        DestroyTex(ref _texBoardOuter);
        DestroyTex(ref _texBoardHeader);
        DestroyTex(ref _texBoardBody);
        DestroyTex(ref _texBoardCard);
        DestroyTex(ref _texBoardCardBorder);
        DestroyTex(ref _texBoardTabActive);
        DestroyTex(ref _texBoardTabIdle);
        DestroyTex(ref _texProofBtn);
        DestroyTex(ref _texProofBtnHover);
        DestroyTex(ref _texGaslightBtn);
        DestroyTex(ref _texGaslightBtnHover);
        DestroyTex(ref _texIgnoreBtn);
        DestroyTex(ref _texIgnoreBtnHover);
        DestroyTex(ref _texDivider);
        DestroyTex(ref _texBarBg);
        DestroyTex(ref _texBarAmber);
        DestroyTex(ref _texBarGreen);
        DestroyTex(ref _texTick);
        DestroyTex(ref _texPinRed);
        DestroyTex(ref _texPinBlue);
        DestroyTex(ref _texPinAmber);
        DestroyTex(ref _texPinGreen);
        DestroyTex(ref _iconCoin);
        DestroyTex(ref _iconHardHat);
    }

    private static void DestroyTex(ref Texture2D tex)
    {
        if (tex != null)
        {
            Destroy(tex);
            tex = null;
        }
    }

    public bool IsPointerOverUI(Vector2 screenPos)
    {
        Vector2 guiPos = new Vector2(screenPos.x, Screen.height - screenPos.y);
        for (int i = 0; i < _uiRects.Count; i++)
        {
            if (_uiRects[i].Contains(guiPos)) return true;
        }
        return false;
    }

    private void EnsureStyles()
    {
        if (_stylesReady) return;
        _stylesReady = true;

        _texOverlay = MakeSolidTex(new Color(0.03f, 0.04f, 0.06f, 0.72f));
        _texPanel = MakeSolidTex(new Color(0.09f, 0.11f, 0.14f, 0.96f));
        _texBlackBox = MakeSolidTex(new Color(0.03f, 0.04f, 0.06f, 0.96f));
        _texBlackBoxBorder = MakeSolidTex(new Color(1f, 1f, 1f, 0.18f));
        _texSubtle = MakeSolidTex(new Color(0.14f, 0.17f, 0.22f, 0.96f));
        _texPrimary = MakeSolidTex(new Color(0.96f, 0.62f, 0.05f, 1f));
        _texPrimaryHover = MakeSolidTex(new Color(0.98f, 0.72f, 0.18f, 1f));
        _texSecondary = MakeSolidTex(new Color(0.20f, 0.24f, 0.30f, 1f));
        _texSecondaryHover = MakeSolidTex(new Color(0.26f, 0.31f, 0.38f, 1f));
        _texDisabled = MakeSolidTex(new Color(0.16f, 0.18f, 0.22f, 0.85f));
        _texLevelBadge = MakeSolidTex(new Color(0.96f, 0.64f, 0.08f, 1f));
        _texLevelBorder = MakeSolidTex(new Color(0.99f, 0.84f, 0.42f, 1f));

        _texBoardOuter = MakeSolidTex(new Color(0.09f, 0.22f, 0.16f, 1f));
        _texBoardHeader = MakeSolidTex(new Color(0.09f, 0.22f, 0.16f, 1f));
        _texBoardBody = MakeSolidTex(new Color(0.93f, 0.95f, 0.94f, 1f));
        _texBoardCard = MakeSolidTex(new Color(1f, 1f, 1f, 1f));
        _texBoardCardBorder = MakeSolidTex(new Color(0.79f, 0.85f, 0.81f, 1f));
        _texBoardTabActive = MakeSolidTex(new Color(1f, 1f, 1f, 1f));
        _texBoardTabIdle = MakeSolidTex(new Color(0.14f, 0.30f, 0.22f, 1f));

        _texProofBtn = MakeSolidTex(new Color(0.10f, 0.32f, 0.22f, 1f));
        _texProofBtnHover = MakeSolidTex(new Color(0.13f, 0.40f, 0.28f, 1f));
        _texGaslightBtn = MakeSolidTex(new Color(0.72f, 0.26f, 0.12f, 1f));
        _texGaslightBtnHover = MakeSolidTex(new Color(0.82f, 0.32f, 0.15f, 1f));
        _texIgnoreBtn = MakeSolidTex(new Color(0.90f, 0.92f, 0.91f, 1f));
        _texIgnoreBtnHover = MakeSolidTex(new Color(0.83f, 0.87f, 0.85f, 1f));

        _texDivider = MakeSolidTex(new Color(1f, 1f, 1f, 0.10f));
        _texBarBg = MakeSolidTex(new Color(0.08f, 0.10f, 0.14f, 0.85f));
        _texBarAmber = MakeSolidTex(new Color(0.98f, 0.74f, 0.16f, 1f));
        _texBarGreen = MakeSolidTex(new Color(0.18f, 0.72f, 0.45f, 1f));
        _texTick = MakeSolidTex(new Color(1f, 1f, 1f, 0.55f));
        _texPinRed = MakeCircleTex(new Color(0.84f, 0.18f, 0.18f, 1f), new Color(0.45f, 0.08f, 0.08f, 1f));
        _texPinBlue = MakeCircleTex(new Color(0.14f, 0.50f, 0.82f, 1f), new Color(0.06f, 0.25f, 0.45f, 1f));
        _texPinAmber = MakeCircleTex(new Color(0.92f, 0.66f, 0.12f, 1f), new Color(0.50f, 0.33f, 0.05f, 1f));
        _texPinGreen = MakeCircleTex(new Color(0.14f, 0.58f, 0.34f, 1f), new Color(0.06f, 0.30f, 0.18f, 1f));

        _iconCoin = MakeCoinIcon();
        _iconHardHat = MakeHardHatIcon();

        _panelStyle = new GUIStyle(GUI.skin.box);
        _panelStyle.normal.background = _texPanel;
        _panelStyle.padding = new RectOffset(14, 14, 14, 14);

        _blackBoxStyle = new GUIStyle(GUI.skin.box);
        _blackBoxStyle.normal.background = _texBlackBox;
        _blackBoxStyle.padding = new RectOffset(12, 12, 6, 6);

        _subtleBoxStyle = new GUIStyle(GUI.skin.box);
        _subtleBoxStyle.normal.background = _texSubtle;
        _subtleBoxStyle.padding = new RectOffset(12, 12, 10, 10);

        _boardHeaderStyle = new GUIStyle(GUI.skin.box);
        _boardHeaderStyle.normal.background = _texBoardHeader;
        _boardHeaderStyle.padding = new RectOffset(14, 14, 10, 10);

        _boardBodyStyle = new GUIStyle(GUI.skin.box);
        _boardBodyStyle.normal.background = _texBoardBody;
        _boardBodyStyle.padding = new RectOffset(14, 14, 12, 12);

        _boardCardStyle = new GUIStyle(GUI.skin.box);
        _boardCardStyle.normal.background = _texBoardCard;
        _boardCardStyle.padding = new RectOffset(12, 12, 12, 10);

        _titleStyle = new GUIStyle(GUI.skin.label);
        _titleStyle.fontSize = 15;
        _titleStyle.fontStyle = FontStyle.Bold;
        _titleStyle.normal.textColor = new Color(0.97f, 0.96f, 0.92f, 1f);

        _townNameStyle = new GUIStyle(GUI.skin.label);
        _townNameStyle.fontSize = 24;
        _townNameStyle.fontStyle = FontStyle.Bold;
        _townNameStyle.alignment = TextAnchor.MiddleLeft;
        _townNameStyle.normal.textColor = new Color(1f, 1f, 1f, 1f);
        _townNameStyle.hover.textColor = new Color(0.99f, 0.88f, 0.52f, 1f);

        _townNameShadowStyle = new GUIStyle(_townNameStyle);
        _townNameShadowStyle.normal.textColor = new Color(0.04f, 0.06f, 0.10f, 0.85f);

        _townNameFieldStyle = new GUIStyle(GUI.skin.textField);
        _townNameFieldStyle.fontSize = 20;
        _townNameFieldStyle.fontStyle = FontStyle.Bold;
        _townNameFieldStyle.normal.background = _texBlackBox;
        _townNameFieldStyle.focused.background = _texBlackBox;
        _townNameFieldStyle.normal.textColor = Color.white;
        _townNameFieldStyle.focused.textColor = Color.white;
        _townNameFieldStyle.padding = new RectOffset(8, 8, 4, 4);

        _levelLabelStyle = new GUIStyle(GUI.skin.label);
        _levelLabelStyle.fontSize = 9;
        _levelLabelStyle.fontStyle = FontStyle.Bold;
        _levelLabelStyle.alignment = TextAnchor.MiddleCenter;
        _levelLabelStyle.normal.textColor = new Color(0.09f, 0.10f, 0.14f, 0.85f);

        _levelNumberStyle = new GUIStyle(GUI.skin.label);
        _levelNumberStyle.fontSize = 24;
        _levelNumberStyle.fontStyle = FontStyle.Bold;
        _levelNumberStyle.alignment = TextAnchor.MiddleCenter;
        _levelNumberStyle.normal.textColor = new Color(0.06f, 0.08f, 0.12f, 1f);

        _xpCaptionStyle = new GUIStyle(GUI.skin.label);
        _xpCaptionStyle.fontSize = 11;
        _xpCaptionStyle.fontStyle = FontStyle.Bold;
        _xpCaptionStyle.normal.textColor = new Color(0.97f, 0.98f, 1f, 1f);

        _xpCaptionShadowStyle = new GUIStyle(_xpCaptionStyle);
        _xpCaptionShadowStyle.normal.textColor = new Color(0.04f, 0.06f, 0.10f, 0.88f);

        _xpBoostStyle = new GUIStyle(GUI.skin.label);
        _xpBoostStyle.fontSize = 11;
        _xpBoostStyle.fontStyle = FontStyle.Bold;
        _xpBoostStyle.alignment = TextAnchor.MiddleRight;
        _xpBoostStyle.normal.textColor = new Color(0.99f, 0.82f, 0.30f, 1f);

        _menuTitleStyle = new GUIStyle(GUI.skin.label);
        _menuTitleStyle.fontSize = 24;
        _menuTitleStyle.fontStyle = FontStyle.Bold;
        _menuTitleStyle.alignment = TextAnchor.MiddleCenter;
        _menuTitleStyle.normal.textColor = new Color(0.98f, 0.97f, 0.94f, 1f);

        _sectionTitleStyle = new GUIStyle(GUI.skin.label);
        _sectionTitleStyle.fontSize = 13;
        _sectionTitleStyle.fontStyle = FontStyle.Bold;
        _sectionTitleStyle.normal.textColor = new Color(0.93f, 0.95f, 0.98f, 1f);

        _bodyStyle = new GUIStyle(GUI.skin.label);
        _bodyStyle.fontSize = 12;
        _bodyStyle.wordWrap = true;
        _bodyStyle.normal.textColor = new Color(0.86f, 0.89f, 0.93f, 1f);

        _mutedStyle = new GUIStyle(GUI.skin.label);
        _mutedStyle.fontSize = 11;
        _mutedStyle.wordWrap = true;
        _mutedStyle.normal.textColor = new Color(0.62f, 0.68f, 0.76f, 1f);

        _menuSubStyle = new GUIStyle(_mutedStyle);
        _menuSubStyle.alignment = TextAnchor.MiddleCenter;

        _hudBtnStyle = MakeButtonStyle(_texBlackBox, _texSecondaryHover, new Color(0.95f, 0.96f, 0.98f, 1f), 11);

        _kickerStyle = new GUIStyle(GUI.skin.label);
        _kickerStyle.fontSize = 11;
        _kickerStyle.fontStyle = FontStyle.Bold;
        _kickerStyle.normal.textColor = new Color(0.98f, 0.78f, 0.25f, 1f);

        _cashValueStyle = new GUIStyle(GUI.skin.label);
        _cashValueStyle.fontSize = 17;
        _cashValueStyle.fontStyle = FontStyle.Bold;
        _cashValueStyle.alignment = TextAnchor.MiddleLeft;
        _cashValueStyle.normal.textColor = new Color(0.98f, 0.99f, 1f, 1f);

        _cardTitleStyle = new GUIStyle(GUI.skin.label);
        _cardTitleStyle.fontSize = 13;
        _cardTitleStyle.fontStyle = FontStyle.Bold;
        _cardTitleStyle.normal.textColor = new Color(0.09f, 0.16f, 0.12f, 1f);

        _cardBodyStyle = new GUIStyle(GUI.skin.label);
        _cardBodyStyle.fontSize = 11;
        _cardBodyStyle.wordWrap = true;
        _cardBodyStyle.normal.textColor = new Color(0.18f, 0.24f, 0.20f, 1f);

        _cardMutedStyle = new GUIStyle(GUI.skin.label);
        _cardMutedStyle.fontSize = 11;
        _cardMutedStyle.wordWrap = true;
        _cardMutedStyle.normal.textColor = new Color(0.36f, 0.44f, 0.39f, 1f);

        _cardGreenStyle = new GUIStyle(GUI.skin.label);
        _cardGreenStyle.fontSize = 11;
        _cardGreenStyle.fontStyle = FontStyle.Bold;
        _cardGreenStyle.wordWrap = true;
        _cardGreenStyle.normal.textColor = new Color(0.09f, 0.42f, 0.24f, 1f);

        _cardFailStyle = new GUIStyle(GUI.skin.label);
        _cardFailStyle.fontSize = 11;
        _cardFailStyle.fontStyle = FontStyle.Bold;
        _cardFailStyle.wordWrap = true;
        _cardFailStyle.normal.textColor = new Color(0.72f, 0.16f, 0.16f, 1f);

        _builtStyle = new GUIStyle(GUI.skin.label);
        _builtStyle.fontSize = 11;
        _builtStyle.fontStyle = FontStyle.Bold;
        _builtStyle.alignment = TextAnchor.MiddleRight;
        _builtStyle.normal.textColor = new Color(0.25f, 0.88f, 0.56f, 1f);

        _buildingStyle = new GUIStyle(GUI.skin.label);
        _buildingStyle.fontSize = 11;
        _buildingStyle.fontStyle = FontStyle.Bold;
        _buildingStyle.alignment = TextAnchor.MiddleRight;
        _buildingStyle.normal.textColor = new Color(0.98f, 0.78f, 0.25f, 1f);

        _primaryBtnStyle = MakeButtonStyle(_texPrimary, _texPrimaryHover, new Color(0.08f, 0.08f, 0.10f, 1f), 12);
        _secondaryBtnStyle = MakeButtonStyle(_texSecondary, _texSecondaryHover, new Color(0.95f, 0.96f, 0.98f, 1f), 12);
        _disabledBtnStyle = MakeButtonStyle(_texDisabled, _texDisabled, new Color(0.55f, 0.60f, 0.68f, 1f), 11);
        _proofBtnStyle = MakeButtonStyle(_texProofBtn, _texProofBtnHover, new Color(0.97f, 0.99f, 0.97f, 1f), 11);
        _gaslightBtnStyle = MakeButtonStyle(_texGaslightBtn, _texGaslightBtnHover, new Color(0.99f, 0.97f, 0.95f, 1f), 11);
        _ignoreBtnStyle = MakeButtonStyle(_texIgnoreBtn, _texIgnoreBtnHover, new Color(0.20f, 0.26f, 0.22f, 1f), 11);

        _dockBtnStyle = MakeButtonStyle(_texSubtle, _texSecondaryHover, new Color(0.92f, 0.95f, 0.98f, 1f), 11);
        _dockBtnActiveGreenStyle = MakeButtonStyle(_texProofBtn, _texProofBtnHover, Color.white, 11);
        _hardHatBtnStyle = MakeButtonStyle(_texPrimary, _texPrimaryHover, new Color(0.07f, 0.08f, 0.11f, 1f), 12);
        _hardHatBtnStyle.padding = new RectOffset(8, 8, 8, 8);

        _tabActiveStyle = MakeButtonStyle(_texPrimary, _texPrimaryHover, new Color(0.08f, 0.08f, 0.10f, 1f), 11);
        _tabInactiveStyle = MakeButtonStyle(_texSubtle, _texSecondaryHover, new Color(0.84f, 0.88f, 0.94f, 1f), 11);

        _boardTabActiveStyle = MakeButtonStyle(_texBoardTabActive, _texBoardTabActive, new Color(0.09f, 0.22f, 0.16f, 1f), 11);
        _boardTabInactiveStyle = MakeButtonStyle(_texBoardTabIdle, _texProofBtnHover, new Color(0.90f, 0.95f, 0.92f, 1f), 11);
    }

    private static GUIStyle MakeButtonStyle(Texture2D normalTex, Texture2D hoverTex, Color textColor, int fontSize)
    {
        var st = new GUIStyle(GUI.skin.button);
        st.normal.background = normalTex;
        st.hover.background = hoverTex;
        st.active.background = hoverTex;
        st.focused.background = normalTex;
        st.normal.textColor = textColor;
        st.hover.textColor = textColor;
        st.active.textColor = textColor;
        st.focused.textColor = textColor;
        st.fontSize = fontSize;
        st.fontStyle = FontStyle.Bold;
        st.alignment = TextAnchor.MiddleCenter;
        st.padding = new RectOffset(10, 10, 6, 6);
        return st;
    }

    private static Texture2D MakeSolidTex(Color c)
    {
        var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
        tex.SetPixel(0, 0, c);
        tex.Apply();
        return tex;
    }

    private static Texture2D MakeCircleTex(Color fill, Color rim)
    {
        const int sz = 16;
        var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
        float c = (sz - 1) * 0.5f;
        for (int y = 0; y < sz; y++)
        {
            for (int x = 0; x < sz; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(c, c));
                if (d <= c - 1.5f) tex.SetPixel(x, y, fill);
                else if (d <= c) tex.SetPixel(x, y, rim);
                else tex.SetPixel(x, y, Color.clear);
            }
        }
        tex.Apply();
        return tex;
    }

    private static Texture2D MakeCoinIcon()
    {
        const int sz = 44;
        var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
        float c = (sz - 1) * 0.5f;
        Color clear = new Color(0f, 0f, 0f, 0f);
        Color rim = new Color(0.76f, 0.98f, 0.86f, 1f);
        Color fill = new Color(0.16f, 0.78f, 0.48f, 1f);
        Color dark = new Color(0.05f, 0.12f, 0.09f, 1f);

        for (int y = 0; y < sz; y++)
        {
            for (int x = 0; x < sz; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(c, c));
                Color col = clear;
                if (d <= c - 2.2f)
                {
                    col = fill;
                    bool on = false;
                    if (x >= 21 && x <= 23 && y >= 9 && y <= 35) on = true;
                    if (y >= 29 && y <= 31 && x >= 15 && x <= 29) on = true;
                    if (y >= 21 && y <= 23 && x >= 15 && x <= 29) on = true;
                    if (y >= 13 && y <= 15 && x >= 15 && x <= 29) on = true;
                    if (x >= 15 && x <= 17 && y >= 21 && y <= 31) on = true;
                    if (x >= 27 && x <= 29 && y >= 13 && y <= 23) on = true;
                    if (on) col = dark;
                }
                else if (d <= c)
                {
                    col = rim;
                }
                tex.SetPixel(x, y, col);
            }
        }
        tex.Apply();
        return tex;
    }

    private static Texture2D MakeHardHatIcon()
    {
        const int sz = 44;
        var tex = new Texture2D(sz, sz, TextureFormat.RGBA32, false);
        Color clear = new Color(0f, 0f, 0f, 0f);
        Color dark = new Color(0.07f, 0.09f, 0.13f, 1f);
        Color rib = new Color(0.98f, 0.78f, 0.25f, 1f);

        for (int y = 0; y < sz; y++)
        {
            for (int x = 0; x < sz; x++)
            {
                Color col = clear;
                if (y >= 13 && y <= 17 && x >= 5 && x <= 38)
                {
                    col = dark;
                }
                if (y >= 17 && y <= 34)
                {
                    float dx = (x - 21.5f) / 14.5f;
                    float dy = (y - 17f) / 15.5f;
                    if (dx * dx + dy * dy <= 1f)
                    {
                        col = dark;
                        if (x >= 19 && x <= 24 && y >= 21 && y <= 32)
                        {
                            col = rib;
                        }
                    }
                }
                tex.SetPixel(x, y, col);
            }
        }
        tex.Apply();
        return tex;
    }

    private void OnGUI()
    {
        if (_mgr == null) _mgr = GetComponent<TownGameManager>();
        if (_mgr == null) return;

        EnsureStyles();
        _uiRects.Clear();

        if (_mgr.InMainMenu)
        {
            DrawMainMenu();
            return;
        }

        if (_lastSyncedTutorialStep != _mgr.TutorialStep)
        {
            _lastSyncedTutorialStep = _mgr.TutorialStep;
            if (_mgr.TutorialStep <= 1) _tutorialShopTab = 0;
            else if (_mgr.TutorialStep == 2) _tutorialShopTab = 1;
            else if (_mgr.TutorialStep == 3) _tutorialShopTab = 2;
            if (_mgr.TutorialStep == 5)
            {
                _townNameDraft = string.IsNullOrEmpty(_mgr.townName) || _mgr.townName == "My Town" ? "" : _mgr.townName;
            }
        }

        DrawBuildTimers();

        bool fullHud = _mgr.TutorialStep >= 6;
        if (fullHud)
        {
            DrawTopBar();
            DrawLevelUpBanner();
        }
        else
        {
            DrawFramelessObjective();
        }

        if (_mgr.TutorialStep >= 4)
        {
            DrawBottomLeftButtons();
        }
        if (_mgr.TutorialStep >= 1 && _mgr.TutorialStep != 5)
        {
            DrawBottomRightBuildButton();
        }

        if (_mgr.ShopOpen)
        {
            DrawShopDrawer();
        }
        if (_boardSlideT > 0.005f)
        {
            DrawTouristBoardDrawer();
        }

        DrawBottomDialogueBar();
    }

    private void DrawMainMenu()
    {
        Rect full = new Rect(0f, 0f, Screen.width, Screen.height);
        _uiRects.Add(full);
        GUI.DrawTexture(full, _texOverlay);

        float w = 380f;
        float h = _hasStartedGame ? 310f : 262f;
        Rect card = new Rect((Screen.width - w) * 0.5f, (Screen.height - h) * 0.5f, w, h);
        GUI.DrawTexture(new Rect(card.x - 1f, card.y - 1f, card.width + 2f, card.height + 2f), _texBlackBoxBorder);
        GUILayout.BeginArea(card, _panelStyle);

        string displayTitle = "SCHRODINGERS TOWN";
        GUILayout.Space(8f);
        GUILayout.Label(displayTitle, _menuTitleStyle);
        GUILayout.Space(6f);

        GUILayout.Label("Build the town and convince skeptics it really exists.", _menuSubStyle);
        GUILayout.Space(18f);

        if (_hasStartedGame)
        {
            if (GUILayout.Button("Resume Town", _primaryBtnStyle, GUILayout.Height(38f)))
            {
                _mgr.SetInMainMenu(false);
            }
            GUILayout.Space(8f);
        }

        if (GUILayout.Button("New Town (Start From Scratch)", _hasStartedGame ? _secondaryBtnStyle : _primaryBtnStyle, GUILayout.Height(38f)))
        {
            _hasStartedGame = true;
            _mgr.StartNewGame(false);
        }
        GUILayout.Space(8f);

        if (GUILayout.Button("Explore Full Town", _secondaryBtnStyle, GUILayout.Height(38f)))
        {
            _hasStartedGame = true;
            _mgr.StartNewGame(true);
        }
        GUILayout.Space(12f);

        GUILayout.Label("Controls: Right-drag orbit | Scroll zoom | WASD pan | B Shop | T Board", _menuSubStyle);
        GUILayout.EndArea();
    }

    private void DrawTopBar()
    {
        TownGameManager.LevelDef lv = _mgr.GetCurrentLevelDef();
        int nextXp = _mgr.GetNextLevelXp();

        Rect lvRect = new Rect(18f, 16f, 60f, 60f);
        _uiRects.Add(lvRect);
        GUI.DrawTexture(new Rect(lvRect.x - 2f, lvRect.y - 2f, lvRect.width + 4f, lvRect.height + 4f), _texLevelBorder);
        GUI.DrawTexture(lvRect, _texLevelBadge);
        GUI.Label(new Rect(lvRect.x, lvRect.y + 6f, lvRect.width, 14f), "LEVEL", _levelLabelStyle);
        GUI.Label(new Rect(lvRect.x, lvRect.y + 20f, lvRect.width, 34f), lv.level.ToString(), _levelNumberStyle);

        float nameX = lvRect.xMax + 14f;
        float nameW = 240f;
        Rect nameRect = new Rect(nameX, 14f, nameW, 32f);
        _uiRects.Add(nameRect);

        if (_editingTownName)
        {
            Rect fieldRect = new Rect(nameX, 16f, 200f, 30f);
            Rect okRect = new Rect(fieldRect.xMax + 6f, 16f, 44f, 30f);
            _uiRects.Add(fieldRect);
            _uiRects.Add(okRect);
            bool enterPressed = Event.current.type == EventType.KeyDown && (Event.current.keyCode == KeyCode.Return || Event.current.keyCode == KeyCode.KeypadEnter);
            _townNameDraft = GUI.TextField(fieldRect, _townNameDraft, 28, _townNameFieldStyle);
            if (enterPressed || GUI.Button(okRect, "OK", _primaryBtnStyle))
            {
                _mgr.SetTownName(_townNameDraft);
                _editingTownName = false;
            }
        }
        else
        {
            string displayTown = string.IsNullOrEmpty(_mgr.townName) ? "My Town" : _mgr.townName;
            GUI.Label(new Rect(nameRect.x + 1.5f, nameRect.y + 1.5f, nameRect.width, nameRect.height), displayTown, _townNameShadowStyle);
            if (GUI.Button(nameRect, displayTown, _townNameStyle))
            {
                _townNameDraft = displayTown;
                _editingTownName = true;
            }
        }

        Rect xpBg = new Rect(nameX, 50f, 224f, 10f);
        _uiRects.Add(xpBg);
        GUI.DrawTexture(new Rect(xpBg.x - 1f, xpBg.y - 1f, xpBg.width + 2f, xpBg.height + 2f), _texBlackBoxBorder);
        GUI.DrawTexture(xpBg, _texBarBg);
        float fillW = Mathf.Max(4f, xpBg.width * _mgr.GetLevelProgress01());
        GUI.DrawTexture(new Rect(xpBg.x, xpBg.y, fillW, xpBg.height), _texBarAmber);

        string xpCaption = nextXp >= 0
            ? (lv.title + "   " + _mgr.Xp + " / " + nextXp + " XP")
            : (lv.title + "   MAX LEVEL");
        GUI.Label(new Rect(nameX + 1f, 64f, 260f, 16f), xpCaption, _xpCaptionShadowStyle);
        GUI.Label(new Rect(nameX, 63f, 260f, 16f), xpCaption, _xpCaptionStyle);

        float rightEdge = Screen.width - 18f;
        float beliefW = 192f;
        float beliefH = 44f;
        Rect beliefRect = new Rect(rightEdge - beliefW, 16f, beliefW, beliefH);
        _uiRects.Add(beliefRect);
        GUI.DrawTexture(new Rect(beliefRect.x - 1f, beliefRect.y - 1f, beliefRect.width + 2f, beliefRect.height + 2f), _texBlackBoxBorder);
        GUI.Box(beliefRect, GUIContent.none, _blackBoxStyle);

        int boostPct = _mgr.GetXpBoostPercent();
        GUI.Label(new Rect(beliefRect.x + 10f, beliefRect.y + 4f, 92f, 16f), "Belief " + _mgr.Belief + "%", _bodyStyle);
        if (boostPct > 0)
        {
            GUI.Label(new Rect(beliefRect.x + 96f, beliefRect.y + 4f, 86f, 16f), "+" + boostPct + "% XP", _xpBoostStyle);
        }
        else
        {
            GUI.Label(new Rect(beliefRect.x + 96f, beliefRect.y + 4f, 86f, 16f), "50%: +10%", _mutedStyle);
        }

        Rect belBar = new Rect(beliefRect.x + 10f, beliefRect.y + 26f, beliefRect.width - 20f, 8f);
        GUI.DrawTexture(belBar, _texBarBg);
        GUI.DrawTexture(new Rect(belBar.x, belBar.y, belBar.width * (_mgr.Belief / 100f), belBar.height), boostPct > 0 ? _texBarAmber : _texBarGreen);
        GUI.DrawTexture(new Rect(belBar.x + belBar.width * 0.5f, belBar.y - 1f, 2f, belBar.height + 2f), _texTick);

        float cashBarW = 136f;
        float cashBarH = 36f;
        Rect cashBar = new Rect(beliefRect.x - 14f - cashBarW, 20f, cashBarW, cashBarH);
        Rect coinRect = new Rect(cashBar.x - 20f, 16f, 44f, 44f);
        _uiRects.Add(cashBar);
        _uiRects.Add(coinRect);
        GUI.DrawTexture(new Rect(cashBar.x - 1f, cashBar.y - 1f, cashBar.width + 2f, cashBar.height + 2f), _texBlackBoxBorder);
        GUI.Box(cashBar, GUIContent.none, _blackBoxStyle);
        GUI.Label(new Rect(cashBar.x + 28f, cashBar.y + 5f, cashBar.width - 34f, 26f), "$" + _mgr.Cash.ToString("N0"), _cashValueStyle);
        GUI.DrawTexture(coinRect, _iconCoin);

        Rect menuRect = new Rect(rightEdge - 72f, beliefRect.yMax + 8f, 72f, 26f);
        _uiRects.Add(menuRect);
        GUI.DrawTexture(new Rect(menuRect.x - 1f, menuRect.y - 1f, menuRect.width + 2f, menuRect.height + 2f), _texBlackBoxBorder);
        if (GUI.Button(menuRect, "Menu", _hudBtnStyle))
        {
            _mgr.SetInMainMenu(true);
        }
    }

    private void DrawBuildTimers()
    {
        IReadOnlyList<TownGameManager.ActiveBuildTimer> timers = _mgr.ActiveTimers;
        if (timers == null || timers.Count == 0) return;
        Camera cam = Camera.main;
        if (cam == null) return;

        for (int i = 0; i < timers.Count; i++)
        {
            TownGameManager.ActiveBuildTimer t = timers[i];
            Vector3 sp = cam.WorldToScreenPoint(t.worldPos);
            if (sp.z <= 0f) continue;

            float x = sp.x;
            float y = Screen.height - sp.y;
            float elapsed = Mathf.Max(0f, Time.time - t.startTime);
            float pct = Mathf.Clamp01(elapsed / Mathf.Max(0.01f, t.duration));
            float rem = Mathf.Max(0f, t.duration - elapsed);

            float w = 156f;
            float h = 42f;
            Rect r = new Rect(x - w * 0.5f, y - h, w, h);
            GUI.DrawTexture(new Rect(r.x - 1f, r.y - 1f, r.width + 2f, r.height + 2f), _texLevelBorder);
            GUI.Box(r, GUIContent.none, _blackBoxStyle);
            GUI.Label(new Rect(r.x + 8f, r.y + 4f, w - 54f, 16f), t.label, _xpCaptionStyle);
            GUI.Label(new Rect(r.x + w - 50f, r.y + 4f, 42f, 16f), rem.ToString("0.0") + "s", _xpBoostStyle);

            Rect barBg = new Rect(r.x + 8f, r.y + 25f, w - 16f, 8f);
            GUI.DrawTexture(barBg, _texBarBg);
            GUI.DrawTexture(new Rect(barBg.x, barBg.y, barBg.width * pct, barBg.height), _texBarAmber);
        }
    }

    private void DrawFramelessObjective()
    {
        string obj = "";
        if (_mgr.TutorialStep == 1)
        {
            obj = _mgr.CityHallStage >= 1 && _mgr.CityHallStage <= 3
                ? "Constructing City Hall..."
                : "Open the Build menu and construct City Hall ($1,000)";
        }
        else if (_mgr.TutorialStep == 2)
        {
            obj = "Open City Hall Upgrades in the Build menu and buy Park Benches ($500)";
        }
        else if (_mgr.TutorialStep == 3)
        {
            int rd = _mgr.GetRoadStage("road_square_loop");
            obj = rd >= 1 && rd <= 3
                ? "Building Inner sq road yourself..."
                : "Open Roads in the Build menu and use Build It Yourself on Inner sq";
        }
        else if (_mgr.TutorialStep == 4)
        {
            int done = Mathf.Min(_mgr.TouristClaimsCount, 3);
            obj = done >= 3
                ? "Open the Tourist Board to finish up and name your town"
                : "Open the Tourist Board and handle 3 claims (" + done + "/3)";
        }
        else if (_mgr.TutorialStep == 5)
        {
            obj = "Give your town a name";
        }

        if (string.IsNullOrEmpty(obj)) return;

        GUI.Label(new Rect(23f, 21f, 440f, 16f), "OBJECTIVE", _xpCaptionShadowStyle);
        GUI.Label(new Rect(22f, 20f, 440f, 16f), "OBJECTIVE", _kickerStyle);
        GUI.Label(new Rect(23.5f, 39.5f, 480f, 30f), obj, _townNameShadowStyle);
        GUI.Label(new Rect(22f, 38f, 480f, 30f), obj, _titleStyle);
    }

    private void DrawBottomDialogueBar()
    {
        if (_mgr.TutorialStep == 0)
        {
            float w = Mathf.Min(640f, Screen.width - 40f);
            float h = 118f;
            Rect r = new Rect((Screen.width - w) * 0.5f, Screen.height - h - 24f, w, h);
            _uiRects.Add(r);
            GUI.DrawTexture(new Rect(r.x - 1f, r.y - 1f, r.width + 2f, r.height + 2f), _texBlackBoxBorder);
            GUILayout.BeginArea(r, _panelStyle);
            GUILayout.BeginHorizontal();
            GUILayout.Label("YOU", _kickerStyle);
            GUILayout.FlexibleSpace();
            GUILayout.Label((_mgr.IntroLineIndex + 1) + " / " + TownGameManager.IntroCutsceneLines.Length, _mutedStyle);
            GUILayout.EndHorizontal();
            GUILayout.Space(4f);
            GUILayout.Label(TownGameManager.IntroCutsceneLines[_mgr.IntroLineIndex], _bodyStyle);
            GUILayout.FlexibleSpace();
            GUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();
            string nextLabel = _mgr.IntroLineIndex < TownGameManager.IntroCutsceneLines.Length - 1 ? "Next" : "Grab Hard Hat";
            if (GUILayout.Button(nextLabel, _primaryBtnStyle, GUILayout.Width(132f), GUILayout.Height(28f)))
            {
                _mgr.AdvanceIntro();
            }
            GUILayout.EndHorizontal();
            GUILayout.EndArea();
            return;
        }

        if (_mgr.TutorialStep == 5)
        {
            float w = Mathf.Min(640f, Screen.width - 40f);
            float h = 132f;
            Rect r = new Rect((Screen.width - w) * 0.5f, Screen.height - h - 24f, w, h);
            _uiRects.Add(r);
            GUI.DrawTexture(new Rect(r.x - 1f, r.y - 1f, r.width + 2f, r.height + 2f), _texLevelBorder);
            GUILayout.BeginArea(r, _panelStyle);
            GUILayout.Label("YOU", _kickerStyle);
            GUILayout.Space(4f);
            GUILayout.Label("Someone actually stopped and looked around just now. It's working. Time to put up a sign with a real name.", _bodyStyle);
            GUILayout.Space(8f);
            GUILayout.BeginHorizontal();
            bool enterPressed = Event.current.type == EventType.KeyDown && (Event.current.keyCode == KeyCode.Return || Event.current.keyCode == KeyCode.KeypadEnter);
            _townNameDraft = GUILayout.TextField(_townNameDraft, 28, _townNameFieldStyle, GUILayout.Height(32f));
            GUILayout.Space(8f);
            if (enterPressed || GUILayout.Button("Confirm Town Name", _primaryBtnStyle, GUILayout.Width(164f), GUILayout.Height(32f)))
            {
                _mgr.CompleteTownNaming(_townNameDraft);
            }
            GUILayout.EndHorizontal();
            GUILayout.EndArea();
            return;
        }

        if (!string.IsNullOrEmpty(_mgr.MonologueLine) && !_mgr.ShopOpen && !_mgr.BoardOpen)
        {
            float w = Mathf.Min(600f, Screen.width - 200f);
            float h = 104f;
            Rect r = new Rect((Screen.width - w) * 0.5f, Screen.height - h - 24f, w, h);
            _uiRects.Add(r);
            GUI.DrawTexture(new Rect(r.x - 1f, r.y - 1f, r.width + 2f, r.height + 2f), _texBlackBoxBorder);
            GUILayout.BeginArea(r, _panelStyle);
            GUILayout.BeginHorizontal();
            GUILayout.Label("YOU", _kickerStyle);
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("Continue", _secondaryBtnStyle, GUILayout.Width(82f), GUILayout.Height(22f)))
            {
                _mgr.ClearMonologue();
            }
            GUILayout.EndHorizontal();
            GUILayout.Space(4f);
            GUILayout.Label(_mgr.MonologueLine, _bodyStyle);
            GUILayout.EndArea();
        }
    }

    private void DrawLevelUpBanner()
    {
        if (string.IsNullOrEmpty(_mgr.LevelUpBanner) || Time.time > _mgr.LevelUpUntil) return;
        float w = Mathf.Min(540f, Screen.width - 40f);
        Rect r = new Rect((Screen.width - w) * 0.5f, 84f, w, 38f);
        _uiRects.Add(r);
        GUI.Box(r, _mgr.LevelUpBanner, _primaryBtnStyle);
    }

    private void DrawBottomLeftButtons()
    {
        float btnW = 68f;
        float btnH = 48f;
        float pad = 6f;
        float boxW = btnW + pad * 2f;
        float boxH = btnH + pad * 2f;
        Rect dockRect = new Rect(18f, Screen.height - boxH - 18f, boxW, boxH);
        _uiRects.Add(dockRect);

        GUI.DrawTexture(new Rect(dockRect.x - 1f, dockRect.y - 1f, dockRect.width + 2f, dockRect.height + 2f), _texBlackBoxBorder);
        GUI.Box(dockRect, GUIContent.none, _blackBoxStyle);

        Rect boardBtn = new Rect(dockRect.x + pad, dockRect.y + pad, btnW, btnH);
        if (GUI.Button(boardBtn, "Board", _mgr.BoardOpen ? _dockBtnActiveGreenStyle : _dockBtnStyle))
        {
            _mgr.ToggleBoard();
        }
    }

    private void DrawBottomRightBuildButton()
    {
        float sz = 62f;
        Rect btn = new Rect(Screen.width - sz - 18f, Screen.height - sz - 18f, sz, sz);
        _uiRects.Add(btn);
        GUI.DrawTexture(new Rect(btn.x - 2f, btn.y - 2f, btn.width + 4f, btn.height + 4f), _texLevelBorder);
        if (GUI.Button(btn, new GUIContent(_iconHardHat, "Build (B)"), _hardHatBtnStyle))
        {
            _mgr.ToggleShop();
        }
    }

    private void DrawShopDrawer()
    {
        float w = Mathf.Min(430f, Screen.width - 36f);
        float h = Mathf.Max(260f, Screen.height - 196f);
        Rect rect = new Rect(Screen.width - w - 18f, 102f, w, h);
        _uiRects.Add(rect);
        GUI.DrawTexture(new Rect(rect.x - 1f, rect.y - 1f, rect.width + 2f, rect.height + 2f), _texBlackBoxBorder);

        GUILayout.BeginArea(rect, _panelStyle);
        GUILayout.BeginHorizontal();
        GUILayout.Label("Town Shop", _titleStyle);
        GUILayout.FlexibleSpace();
        GUILayout.Label("$" + _mgr.Cash.ToString("N0"), _cashValueStyle);
        GUILayout.Space(8f);
        if (GUILayout.Button("X", _secondaryBtnStyle, GUILayout.Width(30f), GUILayout.Height(26f)))
        {
            _mgr.SetShopOpen(false);
        }
        GUILayout.EndHorizontal();

        if (_mgr.TutorialStep < 6)
        {
            GUILayout.Space(8f);
            DrawTutorialShopBody();
            GUILayout.EndArea();
            return;
        }

        GUILayout.Space(8f);
        GUILayout.BeginHorizontal();
        for (int i = 0; i < TownGameManager.ShopTabLabels.Length; i++)
        {
            GUIStyle st = _activeShopTab == i ? _tabActiveStyle : _tabInactiveStyle;
            if (GUILayout.Button(TownGameManager.ShopTabLabels[i], st, GUILayout.Height(26f)))
            {
                _activeShopTab = i;
                _shopScroll = Vector2.zero;
            }
        }
        GUILayout.EndHorizontal();

        GUILayout.Space(8f);
        _shopScroll = GUILayout.BeginScrollView(_shopScroll);

        if (_activeShopTab == 0)
        {
            DrawInnerSquareShopTab();
        }
        else
        {
            DrawBoulevardShopTab(_activeShopTab - 1);
        }

        GUILayout.EndScrollView();
        GUILayout.EndArea();
    }

    private void DrawTutorialShopBody()
    {
        bool showUpgrades = _mgr.TutorialStep >= 2;
        bool showRoads = _mgr.TutorialStep >= 3;

        if (showUpgrades)
        {
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("City Hall", _tutorialShopTab == 0 ? _tabActiveStyle : _tabInactiveStyle, GUILayout.Height(26f)))
            {
                _tutorialShopTab = 0;
            }
            if (GUILayout.Button("City Hall Upgrades", _tutorialShopTab == 1 ? _tabActiveStyle : _tabInactiveStyle, GUILayout.Height(26f)))
            {
                _tutorialShopTab = 1;
            }
            if (showRoads && GUILayout.Button("Roads", _tutorialShopTab == 2 ? _tabActiveStyle : _tabInactiveStyle, GUILayout.Height(26f)))
            {
                _tutorialShopTab = 2;
            }
            GUILayout.EndHorizontal();
            GUILayout.Space(8f);
        }

        if (_tutorialShopTab == 0)
        {
            GUILayout.BeginVertical(_subtleBoxStyle);
            GUILayout.BeginHorizontal();
            GUILayout.Label("City Hall", _sectionTitleStyle);
            GUILayout.FlexibleSpace();
            GUILayout.Label("$1,000", _kickerStyle);
            GUILayout.EndHorizontal();
            GUILayout.Space(4f);
            GUILayout.Label("Rebuild the run-down church into City Hall and lay the central park lawn around it. Costs half of your $2,000 loan.", _bodyStyle);
            GUILayout.Space(10f);
            if (_mgr.CityHallStage == 4)
            {
                GUILayout.Label("CITY HALL BUILT", _builtStyle);
            }
            else if (_mgr.CityHallStage >= 1)
            {
                GUILayout.Label("CONSTRUCTING CITY HALL...", _buildingStyle);
            }
            else
            {
                bool canBuy = _mgr.Cash >= 1000;
                GUI.enabled = canBuy;
                if (GUILayout.Button("Build City Hall ($1,000)", canBuy ? _primaryBtnStyle : _disabledBtnStyle, GUILayout.Height(34f)))
                {
                    _mgr.BuyTutorialCityHall();
                }
                GUI.enabled = true;
            }
            GUILayout.EndVertical();
        }
        else if (_tutorialShopTab == 1 && showUpgrades)
        {
            GUILayout.BeginVertical(_subtleBoxStyle);
            GUILayout.BeginHorizontal();
            GUILayout.Label("Park Benches", _sectionTitleStyle);
            GUILayout.FlexibleSpace();
            GUILayout.Label("$500", _kickerStyle);
            GUILayout.EndHorizontal();
            GUILayout.Space(4f);
            GUILayout.Label("Place twin park benches along the City Hall front walkway.", _bodyStyle);
            GUILayout.Space(10f);
            if (_mgr.GetUpgrade("benches"))
            {
                GUILayout.Label("PARK BENCHES INSTALLED", _builtStyle);
            }
            else
            {
                bool canBuy = _mgr.Cash >= 500;
                GUI.enabled = canBuy;
                if (GUILayout.Button("Buy Park Benches ($500)", canBuy ? _primaryBtnStyle : _disabledBtnStyle, GUILayout.Height(34f)))
                {
                    _mgr.BuyTutorialBenches();
                }
                GUI.enabled = true;
            }
            GUILayout.EndVertical();
        }
        else if (_tutorialShopTab == 2 && showRoads)
        {
            GUILayout.BeginVertical(_subtleBoxStyle);
            GUILayout.BeginHorizontal();
            GUILayout.Label("Inner sq Road", _sectionTitleStyle);
            GUILayout.FlexibleSpace();
            GUILayout.Label("Crew $1,000", _mutedStyle);
            GUILayout.EndHorizontal();
            GUILayout.Space(4f);
            GUILayout.Label("Grade, curb, and pave the 4-sided Inner sq loop. You cannot afford the $1,000 crew, so build it yourself for free (15s, 3x time).", _bodyStyle);
            GUILayout.Space(10f);
            int rdStage = _mgr.GetRoadStage("road_square_loop");
            if (rdStage == 4)
            {
                GUILayout.Label("INNER SQ ROAD BUILT", _builtStyle);
            }
            else if (rdStage >= 1)
            {
                GUILayout.Label("BUILDING INNER SQ ROAD...", _buildingStyle);
            }
            else
            {
                GUI.enabled = false;
                GUILayout.Button("Build Road (Crew - $1,000)", _disabledBtnStyle, GUILayout.Height(32f));
                GUI.enabled = true;
                GUILayout.Space(6f);
                if (GUILayout.Button("Build It Yourself (Free - 15s)", _primaryBtnStyle, GUILayout.Height(34f)))
                {
                    _mgr.BuildInnerRoadYourself();
                }
            }
            GUILayout.EndVertical();
        }
    }

    private void DrawInnerSquareShopTab()
    {
        bool innerBuilt = _mgr.GetRoadStage("road_square_loop") == 4;
        if (!innerBuilt)
        {
            GUILayout.BeginVertical(_subtleBoxStyle);
            GUILayout.Label("Pave Inner sq Road first to construct shops around City Hall.", _bodyStyle);
            GUILayout.EndVertical();
            GUILayout.Space(8f);
        }

        int currentLv = _mgr.GetCurrentLevelDef().level;
        for (int g = 0; g < TownGameManager.InnerGroups.Length; g++)
        {
            TownGameManager.InnerGroupDef grp = TownGameManager.InnerGroups[g];
            _mgr.GetBoulevardUnlockProgress(grp.unlocksRoadId, out int built, out int total, out bool sideDone);

            GUILayout.BeginHorizontal();
            GUILayout.Label(grp.sideLabel + " (" + built + "/" + total + ")", _sectionTitleStyle);
            GUILayout.FlexibleSpace();
            GUILayout.Label("Unlocks " + grp.unlocksRoadName, _mutedStyle);
            GUILayout.EndHorizontal();
            GUILayout.Space(4f);

            for (int i = 0; i < grp.items.Length; i++)
            {
                DrawShopItemRow(grp.items[i], innerBuilt, currentLv);
            }

            int rdStage = _mgr.GetRoadStage(grp.unlocksRoadId);
            if (rdStage == 0)
            {
                int rdPrice = _mgr.GetNextBoulevardRoadPrice();
                bool lvOk = currentLv >= TownGameManager.RoadRequiredLevel;
                bool cashOk = _mgr.Cash >= rdPrice;
                bool canBuy = sideDone && lvOk && cashOk;

                GUILayout.BeginVertical(_subtleBoxStyle);
                GUILayout.BeginHorizontal();
                GUILayout.Label("Street: " + grp.unlocksRoadName, _sectionTitleStyle);
                GUILayout.FlexibleSpace();
                GUILayout.Label("$" + rdPrice.ToString("N0") + "  |  Lv." + TownGameManager.RoadRequiredLevel, _kickerStyle);
                GUILayout.EndHorizontal();

                string status = !sideDone
                    ? "Build all " + grp.sideLabel + " properties (" + built + "/" + total + ") to unlock."
                    : (!lvOk ? "Requires Level " + TownGameManager.RoadRequiredLevel + "." : "Ready to construct (+140 XP).");
                GUILayout.Label(status, _mutedStyle);

                GUILayout.BeginHorizontal();
                if (GUILayout.Button("Focus", _secondaryBtnStyle, GUILayout.Width(68f), GUILayout.Height(26f)))
                {
                    _mgr.FocusWorldPoint(grp.roadFocusPoint, 48f);
                }
                GUILayout.FlexibleSpace();
                GUI.enabled = canBuy;
                if (GUILayout.Button("Build Street ($" + rdPrice.ToString("N0") + ")", canBuy ? _primaryBtnStyle : _disabledBtnStyle, GUILayout.Height(26f)))
                {
                    _mgr.BuyRoad(grp.unlocksRoadId);
                    _mgr.FocusWorldPoint(grp.roadFocusPoint, 48f);
                }
                GUI.enabled = true;
                GUILayout.EndHorizontal();
                GUILayout.EndVertical();
            }
            else if (rdStage < 4)
            {
                GUILayout.Label(grp.unlocksRoadName + " under construction (" + rdStage + "/3)...", _buildingStyle);
            }
            else
            {
                GUILayout.Label(grp.unlocksRoadName + " Built", _builtStyle);
            }

            GUILayout.Space(10f);
        }
    }

    private void DrawBoulevardShopTab(int blvdIdx)
    {
        if (blvdIdx < 0 || blvdIdx >= TownGameManager.Boulevards.Length) return;
        TownGameManager.BoulevardDef blvd = TownGameManager.Boulevards[blvdIdx];
        int rdStage = _mgr.GetRoadStage(blvd.roadId);
        int currentLv = _mgr.GetCurrentLevelDef().level;
        _mgr.GetBoulevardUnlockProgress(blvd.roadId, out int built, out int total, out bool sideDone);

        GUILayout.BeginHorizontal();
        GUILayout.Label(blvd.title, _sectionTitleStyle);
        GUILayout.FlexibleSpace();
        if (GUILayout.Button("Focus Street", _secondaryBtnStyle, GUILayout.Width(96f), GUILayout.Height(24f)))
        {
            _mgr.FocusWorldPoint(blvd.cameraPoint, 54f);
        }
        GUILayout.EndHorizontal();
        GUILayout.Space(6f);

        if (rdStage == 0)
        {
            int rdPrice = _mgr.GetNextBoulevardRoadPrice();
            bool lvOk = currentLv >= TownGameManager.RoadRequiredLevel;
            bool cashOk = _mgr.Cash >= rdPrice;
            bool canBuy = sideDone && lvOk && cashOk;

            GUILayout.BeginVertical(_subtleBoxStyle);
            GUILayout.Label("Street Locked: " + blvd.title, _titleStyle);
            GUILayout.Label("Next street price: $" + rdPrice.ToString("N0") + " (Requires Lv." + TownGameManager.RoadRequiredLevel + " and " + built + "/" + total + " matching Inner sq lots).", _bodyStyle);
            GUILayout.Space(6f);
            GUI.enabled = canBuy;
            if (GUILayout.Button("Build " + blvd.title + " ($" + rdPrice.ToString("N0") + ")", canBuy ? _primaryBtnStyle : _disabledBtnStyle, GUILayout.Height(30f)))
            {
                _mgr.BuyRoad(blvd.roadId);
                _mgr.FocusWorldPoint(blvd.cameraPoint, 54f);
            }
            GUI.enabled = true;
            GUILayout.EndVertical();
            GUILayout.Space(8f);
        }
        else if (rdStage < 4)
        {
            GUILayout.BeginVertical(_subtleBoxStyle);
            GUILayout.Label("Constructing " + blvd.title + " (Stage " + rdStage + "/3)...", _buildingStyle);
            GUILayout.EndVertical();
            GUILayout.Space(8f);
        }

        bool roadReady = rdStage == 4;
        for (int i = 0; i < blvd.items.Length; i++)
        {
            DrawShopItemRow(blvd.items[i], roadReady, currentLv);
        }
    }

    private void DrawShopItemRow(TownGameManager.ShopItemDef item, bool streetReady, int currentLv)
    {
        int st = item.isLot ? _mgr.GetLotStage(item.targetId) : _mgr.GetAmenityStage(item.targetId);
        bool isBuilt = st == 4;
        bool isBuilding = st >= 1 && st <= 3;
        bool lvOk = currentLv >= item.requiredLevel;
        bool cashOk = _mgr.Cash >= item.price;
        bool canBuy = streetReady && !isBuilt && !isBuilding && lvOk && cashOk;

        GUILayout.BeginVertical(_subtleBoxStyle);
        GUILayout.BeginHorizontal();
        GUILayout.Label(item.displayName, _sectionTitleStyle);
        GUILayout.FlexibleSpace();
        if (isBuilt)
        {
            GUILayout.Label("BUILT", _builtStyle);
        }
        else if (isBuilding)
        {
            GUILayout.Label("STAGE " + st + "/3", _buildingStyle);
        }
        else
        {
            GUILayout.Label("$" + item.price.ToString("N0"), _kickerStyle);
        }
        GUILayout.EndHorizontal();

        int displayXp = _mgr.ApplyXpBoost(item.xpReward);
        string meta = item.category + " - " + item.sizeTag + "  |  Lv." + item.requiredLevel + "  |  +" + displayXp + " XP";
        if (!string.IsNullOrEmpty(item.note)) meta += "  (" + item.note + ")";
        GUILayout.Label(meta, _mutedStyle);

        GUILayout.Space(4f);
        GUILayout.BeginHorizontal();
        if (GUILayout.Button("Focus", _secondaryBtnStyle, GUILayout.Width(64f), GUILayout.Height(25f)))
        {
            Vector3 center;
            bool ok = item.isLot
                ? _mgr.TryGetLotCenter(item.targetId, out center)
                : _mgr.TryGetAmenityCenter(item.targetId, out center);
            if (ok) _mgr.FocusWorldPoint(center, 32f);
        }
        GUILayout.FlexibleSpace();
        if (!isBuilt && !isBuilding)
        {
            string btnLabel = !streetReady
                ? "Need Street"
                : (!lvOk ? "Need Lv." + item.requiredLevel : (!cashOk ? "Need $" + item.price.ToString("N0") : "Build"));
            GUI.enabled = canBuy;
            if (GUILayout.Button(btnLabel, canBuy ? _primaryBtnStyle : _disabledBtnStyle, GUILayout.Width(104f), GUILayout.Height(25f)))
            {
                if (item.isLot)
                {
                    _mgr.BuyLot(item.targetId, item.bundledAmenityId);
                    if (_mgr.TryGetLotCenter(item.targetId, out Vector3 c)) _mgr.FocusWorldPoint(c, 32f);
                }
                else
                {
                    _mgr.BuyAmenity(item.targetId, item.bundledWithLotId);
                    if (_mgr.TryGetAmenityCenter(item.targetId, out Vector3 c)) _mgr.FocusWorldPoint(c, 32f);
                }
            }
            GUI.enabled = true;
        }
        GUILayout.EndHorizontal();
        GUILayout.EndVertical();
        GUILayout.Space(5f);
    }

    private void DrawTouristBoardDrawer()
    {
        float w = Mathf.Min(780f, Screen.width - 48f);
        float h = Mathf.Min(560f, Screen.height - 110f);
        float targetY = (Screen.height - h) * 0.5f;
        float hiddenY = Screen.height + 24f;
        float eased = 1f - Mathf.Pow(1f - _boardSlideT, 3f);
        float curY = Mathf.Lerp(hiddenY, targetY, eased);
        Rect outer = new Rect((Screen.width - w) * 0.5f, curY, w, h);
        _uiRects.Add(outer);

        GUI.DrawTexture(new Rect(outer.x - 2f, outer.y - 2f, outer.width + 4f, outer.height + 4f), _texBoardOuter);

        float headerH = 82f;
        Rect headerRect = new Rect(outer.x, outer.y, outer.width, headerH);
        GUILayout.BeginArea(headerRect, _boardHeaderStyle);
        GUILayout.BeginHorizontal();
        GUILayout.BeginVertical();
        GUILayout.Label("TOURIST BOARD", _titleStyle);
        string beliefLine = "Belief: " + _mgr.Belief + "%  (" + TownGameManager.GetBeliefTierLabel(_mgr.Belief) + ")  |  Proved: " + _mgr.ProofWins + "  |  Gaslit: " + _mgr.GaslightWins;
        GUILayout.Label(beliefLine, _bodyStyle);
        GUILayout.EndVertical();
        GUILayout.FlexibleSpace();
        if (GUILayout.Button("Visitors", _activeBoardTab == 0 ? _boardTabActiveStyle : _boardTabInactiveStyle, GUILayout.Width(86f), GUILayout.Height(28f)))
        {
            _activeBoardTab = 0;
            _boardScroll = Vector2.zero;
        }
        GUILayout.Space(6f);
        if (GUILayout.Button("Campaigns", _activeBoardTab == 1 ? _boardTabActiveStyle : _boardTabInactiveStyle, GUILayout.Width(96f), GUILayout.Height(28f)))
        {
            _activeBoardTab = 1;
            _boardScroll = Vector2.zero;
        }
        GUILayout.Space(8f);
        if (GUILayout.Button("Close", _boardTabInactiveStyle, GUILayout.Width(64f), GUILayout.Height(28f)))
        {
            _mgr.SetBoardOpen(false);
        }
        GUILayout.EndHorizontal();

        GUILayout.Space(6f);
        Rect progBg = GUILayoutUtility.GetRect(outer.width - 28f, 6f);
        GUI.DrawTexture(progBg, _texBarBg);
        GUI.DrawTexture(new Rect(progBg.x, progBg.y, progBg.width * (_mgr.Belief / 100f), progBg.height), _texBarGreen);
        GUILayout.EndArea();

        Rect bodyRect = new Rect(outer.x, outer.y + headerH, outer.width, outer.height - headerH);
        GUILayout.BeginArea(bodyRect, _boardBodyStyle);

        if (!string.IsNullOrEmpty(_mgr.LastOutcomeTitle))
        {
            GUILayout.BeginVertical(_boardCardStyle);
            GUILayout.Label(_mgr.LastOutcomeTitle, _mgr.LastOutcomeFailed ? _cardFailStyle : _cardGreenStyle);
            GUILayout.Label(_mgr.LastOutcomeBody, _cardBodyStyle);
            GUILayout.EndVertical();
            GUILayout.Space(8f);
        }

        _boardScroll = GUILayout.BeginScrollView(_boardScroll);
        if (_activeBoardTab == 0)
        {
            DrawVisitorsTab();
        }
        else
        {
            DrawCampaignsTab();
        }
        GUILayout.EndScrollView();
        GUILayout.EndArea();
    }

    private void DrawVisitorsTab()
    {
        GUILayout.BeginVertical(_boardCardStyle);
        GUILayout.Label("Highway Perimeter Rule: Visitors stand strictly along the highway boundary. Nobody can step foot inside your town; they can only believe it exists when you show physical proof or gaslight them.", _cardBodyStyle);
        GUILayout.EndVertical();
        GUILayout.Space(4f);

        float cooldownRem = _mgr.TouristClaimCooldownRemaining;
        bool disabled = cooldownRem > 0f;
        if (disabled)
        {
            GUILayout.BeginVertical(_boardCardStyle);
            GUILayout.Label("Highway visitors are taking a breather. Next batch in " + Mathf.CeilToInt(cooldownRem) + "s.", _cardFailStyle);
            GUILayout.Space(4f);
            Rect cdBg = GUILayoutUtility.GetRect(120f, 6f, GUILayout.ExpandWidth(true));
            GUI.DrawTexture(cdBg, _texBarBg);
            float cdPct = Mathf.Clamp01(cooldownRem / 15f);
            GUI.DrawTexture(new Rect(cdBg.x, cdBg.y, cdBg.width * cdPct, cdBg.height), _texBarAmber);
            GUILayout.EndVertical();
            GUILayout.Space(4f);
        }

        if (_mgr.TutorialStep == 4)
        {
            int done = Mathf.Min(_mgr.TouristClaimsCount, 3);
            GUILayout.BeginHorizontal(_boardCardStyle);
            GUILayout.Label("Claim Progress: " + done + " / 3 claims resolved.", _cardTitleStyle);
            GUILayout.FlexibleSpace();
            if (_mgr.TouristClaimsCount >= 3)
            {
                if (GUILayout.Button("Proceed to Name Your Town", _proofBtnStyle, GUILayout.Height(28f)))
                {
                    _mgr.AdvanceFromTouristBoardTutorial();
                }
            }
            GUILayout.EndHorizontal();
            GUILayout.Space(4f);
        }

        GUILayout.BeginHorizontal();
        GUILayout.Label(disabled ? ("Cooldown: " + Mathf.CeilToInt(cooldownRem) + "s") : ("Pinned Skeptics  (" + _mgr.ClaimsUntilCooldown + "/3 claims ready)"), _cardTitleStyle);
        GUILayout.FlexibleSpace();
        GUI.enabled = !disabled;
        if (GUILayout.Button("Next Batch", _ignoreBtnStyle, GUILayout.Width(96f), GUILayout.Height(24f)))
        {
            _mgr.RefreshVisitors();
        }
        GUI.enabled = true;
        GUILayout.EndHorizontal();
        GUILayout.Space(6f);

        IReadOnlyList<int> active = _mgr.ActiveVisitorIndices;
        int builtLots = _mgr.CountBuiltLots();

        for (int slot = 0; slot < active.Count; slot++)
        {
            int idx = active[slot];
            if (idx < 0 || idx >= TownGameManager.Visitors.Length) continue;
            TownGameManager.VisitorDef v = TownGameManager.Visitors[idx];
            bool hasProof = !string.IsNullOrEmpty(v.proofLotId) && _mgr.GetLotStage(v.proofLotId) == 4;
            int proofOdds = _mgr.ComputeProofOdds(v.baseProofOdds, hasProof);
            int gasOdds = _mgr.ComputeGaslightOdds(v.baseGaslightOdds);
            int proofPay = hasProof ? v.baseProofCash + 85 : v.baseProofCash;
            int gasPay = v.baseGaslightCash + Mathf.Min(280, builtLots * 12);

            GUILayout.BeginVertical(_boardCardStyle);
            GUILayout.BeginHorizontal();
            Texture2D pin = v.pinType == 0 ? _texPinRed : (v.pinType == 1 ? _texPinBlue : (v.pinType == 2 ? _texPinAmber : _texPinGreen));
            GUILayout.Label(pin, GUILayout.Width(16f), GUILayout.Height(16f));
            GUILayout.Label(v.name + "  -  " + v.role, _cardTitleStyle);
            GUILayout.FlexibleSpace();
            if (!string.IsNullOrEmpty(v.proofLandmarkName))
            {
                GUILayout.Label(hasProof ? ("Proof Bonus: " + v.proofLandmarkName) : ("Bonus if Built: " + v.proofLandmarkName), hasProof ? _cardGreenStyle : _cardMutedStyle);
            }
            GUILayout.EndHorizontal();

            GUILayout.Space(3f);
            GUILayout.Label('"' + v.quote + '"', _cardBodyStyle);
            Rect cardSep = GUILayoutUtility.GetRect(10f, 1f, GUILayout.ExpandWidth(true));
            GUI.DrawTexture(cardSep, _texBoardCardBorder);
            GUILayout.Space(5f);

            GUI.enabled = !disabled;
            GUILayout.BeginHorizontal();
            if (GUILayout.Button("Prove It (" + proofOdds + "% | $" + proofPay + ")", _proofBtnStyle, GUILayout.Height(30f)))
            {
                _mgr.ResolveVisitor(slot, false);
            }
            GUILayout.Space(6f);
            if (GUILayout.Button("Gaslight (" + gasOdds + "% | $" + gasPay + ")", _gaslightBtnStyle, GUILayout.Height(30f)))
            {
                _mgr.ResolveVisitor(slot, true);
            }
            GUILayout.Space(6f);
            if (GUILayout.Button("Ignore", _ignoreBtnStyle, GUILayout.Width(76f), GUILayout.Height(30f)))
            {
                _mgr.IgnoreVisitor(slot);
            }
            GUILayout.EndHorizontal();
            GUI.enabled = true;
            GUILayout.EndVertical();
            GUILayout.Space(8f);
        }
    }

    private void DrawCampaignsTab()
    {
        int builtLots = _mgr.CountBuiltLots();
        bool chReady = _mgr.CityHallStage == 4;
        bool roadReady = _mgr.GetRoadStage("road_square_loop") == 4;

        for (int i = 0; i < TownGameManager.Campaigns.Length; i++)
        {
            TownGameManager.CampaignDef c = TownGameManager.Campaigns[i];
            float cd = _mgr.GetCampaignCooldownRemaining(c.id);
            string lockReason = "";
            if (c.requiresCityHall && !chReady) lockReason = "Requires City Hall";
            else if (c.requiresInnerRoad && !roadReady) lockReason = "Requires Inner sq Road";
            else if (c.minBuiltLots > 0 && builtLots < c.minBuiltLots) lockReason = "Requires " + c.minBuiltLots + " Built Shops (" + builtLots + "/" + c.minBuiltLots + ")";

            int odds = c.isGaslight ? _mgr.ComputeGaslightOdds(c.baseOdds) : _mgr.ComputeProofCampaignOdds(c.baseOdds);
            bool ready = string.IsNullOrEmpty(lockReason) && cd <= 0.01f;

            GUILayout.BeginVertical(_boardCardStyle);
            GUILayout.BeginHorizontal();
            GUILayout.Label(c.title, _cardTitleStyle);
            GUILayout.FlexibleSpace();
            GUILayout.Label("+$" + c.cashReward.ToString("N0") + "  |  +" + c.beliefReward + "%  |  +" + c.xpReward + " XP", _cardGreenStyle);
            GUILayout.EndHorizontal();

            GUILayout.Space(2f);
            GUILayout.Label(c.description, _cardBodyStyle);
            GUILayout.Space(6f);

            GUILayout.BeginHorizontal();
            GUILayout.Label("Success Chance: " + odds + "%", _cardMutedStyle);
            GUILayout.FlexibleSpace();
            string btnText = !string.IsNullOrEmpty(lockReason)
                ? lockReason
                : (cd > 0.01f ? ("Cooldown " + Mathf.CeilToInt(cd) + "s") : (c.isGaslight ? "Run Gaslight Campaign" : "Launch Campaign"));
            GUI.enabled = ready;
            GUIStyle st = !ready ? _disabledBtnStyle : (c.isGaslight ? _gaslightBtnStyle : _proofBtnStyle);
            if (GUILayout.Button(btnText, st, GUILayout.Width(190f), GUILayout.Height(28f)))
            {
                _mgr.RunCampaign(c);
            }
            GUI.enabled = true;
            GUILayout.EndHorizontal();
            GUILayout.EndVertical();
            GUILayout.Space(8f);
        }
    }
}
