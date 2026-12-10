using TMPro;
using UdonSharp;
using UnityEngine;
using VRC.SDKBase;

/// <summary>
/// Credits board: name lists grouped into sections, scrolling bottom to top in an endless loop.
/// Two identical texts are stacked so there is never an empty gap while the list wraps around.
/// </summary>
[UdonBehaviourSyncMode(BehaviourSyncMode.None)]
public class VIPScrollBoard : UdonSharpBehaviour
{
    [Header("VIPs")]
    public string vipsTitle = "VIPs";
    public Color vipsColor = new Color(1f, 0.30f, 0.36f);
    public string[] vips;

    [Header("Active BIG PPs")]
    public string bigTitle = "Active BIG PPs";
    public Color bigColor = new Color(1f, 0.76f, 0.20f);
    public string[] activeBigPPs;

    [Header("Staff")]
    public string staffTitle = "Staff";
    public Color staffColor = new Color(0.25f, 0.88f, 1f);
    public string[] staff;

    [Header("Security (sub-group of Staff, leave empty to hide)")]
    public string securityTitle = "Security";
    public string[] security;

    [Header("Partners")]
    public string partnersTitle = "Partners";
    public Color partnersColor = new Color(1f, 0.35f, 0.92f);
    public string[] partners;

    [Header("Supporters (leave empty to hide)")]
    public string supportersTitle = "Supporters & Boosters";
    public Color supportersColor = new Color(0.68f, 0.52f, 1f);
    public string[] supporters;

    [Header("Scrolling")]
    [Tooltip("Canvas units per second (1 unit = 1 mm on the default prefab).")]
    public float scrollSpeed = 55f;
    [Tooltip("Empty space between the end of the list and its next repetition.")]
    public float loopGap = 160f;

    [Header("References")]
    public RectTransform viewport;
    public RectTransform content;
    public TextMeshProUGUI textA;
    public TextMeshProUGUI textB;
    public RectTransform textARect;
    public RectTransform textBRect;

    private void Start()
    {
        Rebuild();
    }

    private void Update()
    {
        // The height comes from the ContentSizeFitter on the text, which is applied after the text is set.
        float height = textARect.rect.height;
        if (height <= 0f) return;
        float period = Mathf.Max(height + loopGap, viewport.rect.height);

        // The position depends only on the server clock, so every player sees the same names at the same moment.
        // Floor instead of %, so a negative server time still gives a position inside the loop.
        double travelled = Networking.GetServerTimeInSeconds() * scrollSpeed;
        float offset = (float)(travelled - System.Math.Floor(travelled / period) * period);

        content.anchoredPosition = new Vector2(0f, offset);
        textBRect.anchoredPosition = new Vector2(0f, -period);
    }

    /// <summary>Writes the arrays into both texts. Also used by the editor inspector for preview.</summary>
    public void Rebuild()
    {
        string text = Section(vipsTitle, vipsColor, vips)
                    + Section(bigTitle, bigColor, activeBigPPs)
                    + Section(staffTitle, staffColor, staff)
                    + SubSection(securityTitle, staffColor, security)
                    + Section(partnersTitle, partnersColor, partners)
                    + Section(supportersTitle, supportersColor, supporters);
        text = text.Trim();

        textA.text = text;
        textB.text = text;
    }

    private string Section(string title, Color color, string[] names)
    {
        string body = NameLines(color, names);
        if (body.Length == 0) return "";

        string titleHex = Hex(color);
        return "<size=140%><color=#" + titleHex + "><b>" + title + "</b></color></size>\n"
             + "<color=#" + titleHex + ">———</color>\n"
             + body + "\n";
    }

    private string SubSection(string title, Color color, string[] names)
    {
        string body = NameLines(color, names);
        if (body.Length == 0) return "";

        return "<size=110%><color=#" + Hex(color) + "><b>" + title + "</b></color></size>\n"
             + body + "\n";
    }

    private string NameLines(Color color, string[] names)
    {
        if (names == null) return "";

        string lines = "";
        for (int i = 0; i < names.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(names[i])) continue;
            // noparse: a display name containing '<' must not be read as a rich text tag.
            lines += "<noparse>" + names[i].Trim() + "</noparse>\n";
        }
        if (lines.Length == 0) return "";

        // Names are a lightened tint of the section colour so they stay readable on the dark background.
        return "<color=#" + Hex(Color.Lerp(color, Color.white, 0.75f)) + ">" + lines + "</color>";
    }

    // ColorUtility.ToHtmlStringRGB is not exposed to Udon.
    private string Hex(Color color)
    {
        int r = Mathf.RoundToInt(Mathf.Clamp01(color.r) * 255f);
        int g = Mathf.RoundToInt(Mathf.Clamp01(color.g) * 255f);
        int b = Mathf.RoundToInt(Mathf.Clamp01(color.b) * 255f);
        return r.ToString("X2") + g.ToString("X2") + b.ToString("X2");
    }
}
