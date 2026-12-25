namespace GalacticBorderControl.UI;

/// <summary>The three fonts of the game, by role.</summary>
public enum TextFont
{
    /// <summary>Big and bold.</summary>
    Title,

    /// <summary>Menus and labels.</summary>
    Ui,

    /// <summary>Documents, protocols and the HUD.</summary>
    Small,
}

/// <summary>The room a text has on the screen.</summary>
/// <param name="Font">Which font.</param>
/// <param name="Width">Widest a line may be.</param>
/// <param name="Scale">Preferred size multiplier.</param>
/// <param name="Height">Height available for wrapped lines, or 0 for a single line that never wraps.</param>
/// <param name="MinFit">
/// How far a single line may shrink: 1 is not at all, 0.7 is down to 70% of the preferred size.
/// Below that the text is too long and must be rewritten.
/// </param>
public sealed record TextBox(TextFont Font, float Width, float Scale = 1f, float Height = 0f, float MinFit = 1f)
{
    /// <summary>True if the text wraps into several lines.</summary>
    public bool Wraps => Height > 0f;
}

/// <summary>
/// The room of every translated text. Scenes draw with these boxes and <c>TextFitTests</c>
/// measures all languages against them with the real fonts: one source, so a layout change
/// that breaks the German version fails a test instead of reaching a player.
/// </summary>
public static class TextLayout
{
    private const float ShrinksALittle = 0.7f;

    // Menus. The box is the whole row; labels and values keep MenuPadding from its edges.

    /// <summary>Space between the text of a menu row and each edge of the row.</summary>
    public const float MenuPadding = 24f;

    /// <summary>Rows of the main, pause and ending menus.</summary>
    public static TextBox Menu { get; } = new(TextFont.Ui, 560f);

    /// <summary>Rows of the career hub.</summary>
    public static TextBox CareerMenu { get; } = new(TextFont.Ui, 640f);

    /// <summary>Rows below a memo.</summary>
    public static TextBox BriefingMenu { get; } = new(TextFont.Ui, 560f, 0.9f);

    /// <summary>Rows below a result.</summary>
    public static TextBox ResultMenu { get; } = new(TextFont.Ui, 620f, 0.9f);

    /// <summary>Rows of the options.</summary>
    public static TextBox OptionsMenu { get; } = new(TextFont.Ui, 780f, 0.9f);

    /// <summary>Rows of the free duty screen.</summary>
    public static TextBox FreeDutyMenu { get; } = new(TextFont.Ui, 780f);

    /// <summary>Rows of the equipment shop.</summary>
    public static TextBox UpgradeMenu { get; } = new(TextFont.Ui, 860f, 0.9f);

    // Screens around the menus.

    /// <summary>Title of a screen.</summary>
    public static TextBox ScreenTitle { get; } = new(TextFont.Title, 1200f, 0.8f);

    /// <summary>One line below a title or a menu, such as the subtitle, the credits or a record.</summary>
    public static TextBox Headline { get; } = new(TextFont.Ui, 1200f);

    /// <summary>One line at the bottom of the screen.</summary>
    public static TextBox Footer { get; } = new(TextFont.Ui, 1240f, 0.7f);

    /// <summary>Message drawn over the game window (captures and saves).</summary>
    public static TextBox Toast { get; } = new(TextFont.Ui, 1152f, MinFit: ShrinksALittle);

    /// <summary>Help about the highlighted row.</summary>
    public static TextBox Help { get; } = new(TextFont.Small, 960f, 1.1f, Height: 62f);

    /// <summary>The motto on the main menu.</summary>
    public static TextBox Motto { get; } = new(TextFont.Small, 760f, 1.1f, Height: 100f);

    /// <summary>The introduction of the career.</summary>
    public static TextBox CareerIntro { get; } = new(TextFont.Ui, 960f, 0.8f, Height: 250f);

    /// <summary>Chapter on the career panel.</summary>
    public static TextBox CareerChapter { get; } = new(TextFont.Small, 760f, 1.1f);

    /// <summary>Shift or ending on the career panel.</summary>
    public static TextBox CareerShift { get; } = new(TextFont.Ui, 760f);

    /// <summary>The meters in one line, on the career panel and on the final letter.</summary>
    public static TextBox MeterLine { get; } = new(TextFont.Small, 760f, 1.2f);

    // Memo, result and final letter.

    /// <summary>Chapter and shift above a memo.</summary>
    public static TextBox MemoHeading { get; } = new(TextFont.Small, 840f, 1.1f);

    /// <summary>Title of a memo.</summary>
    public static TextBox MemoTitle { get; } = new(TextFont.Title, 820f, 0.62f, MinFit: ShrinksALittle);

    /// <summary>Text of a memo.</summary>
    public static TextBox Memo { get; } = new(TextFont.Small, 810f, 1.2f, Height: 196f);

    /// <summary>"New rule" above the rule.</summary>
    public static TextBox NewRuleTitle { get; } = new(TextFont.Ui, 780f, 0.9f);

    /// <summary>The new rule in detail.</summary>
    public static TextBox NewRule { get; } = new(TextFont.Small, 780f, 1.2f, Height: 124f);

    /// <summary>Outcome of a shift.</summary>
    public static TextBox ResultTitle { get; } = new(TextFont.Title, 620f, 0.7f, MinFit: ShrinksALittle);

    /// <summary>Comment about the outcome.</summary>
    public static TextBox ResultText { get; } = new(TextFont.Small, 600f, 1.1f, Height: 84f);

    /// <summary>Label of a number on the result; the number needs the rest of the line.</summary>
    public static TextBox ResultLabel { get; } = new(TextFont.Small, 430f, 1.15f);

    /// <summary>Grade or record.</summary>
    public static TextBox ResultFooter { get; } = new(TextFont.Ui, 620f, MinFit: ShrinksALittle);

    /// <summary>Title of the final letter.</summary>
    public static TextBox EndingTitle { get; } = new(TextFont.Title, 820f, 0.7f, MinFit: ShrinksALittle);

    /// <summary>The final letter.</summary>
    public static TextBox EndingText { get; } = new(TextFont.Ui, 810f, 0.85f, Height: 330f);

    // The desk.

    /// <summary>Shift and ship numbers, left of the clock.</summary>
    public static TextBox TopBarTitle { get; } = new(TextFont.Small, 250f);

    /// <summary>Credits, right of the clock.</summary>
    public static TextBox TopBarCredits { get; } = new(TextFont.Small, 170f);

    /// <summary>Label of the trust meter.</summary>
    public static TextBox TrustLabel { get; } = new(TextFont.Small, 135f);

    /// <summary>Label of the contamination meter.</summary>
    public static TextBox ContaminationLabel { get; } = new(TextFont.Small, 180f);

    /// <summary>What the captain says.</summary>
    public static TextBox CaptainLine { get; } = new(TextFont.Small, 342f, Height: 70f);

    /// <summary>Label of a measurement next to the crate.</summary>
    public static TextBox ReadoutLabel { get; } = new(TextFont.Small, 246f, 0.85f);

    /// <summary>Measurement next to the crate; long item names take two lines.</summary>
    public static TextBox ReadoutValue { get; } = new(TextFont.Small, 246f, Height: 45f);

    /// <summary>Result of a scan.</summary>
    public static TextBox ScanResult { get; } = new(TextFont.Small, 246f, Height: 45f);

    /// <summary>Titles of the manifest and of the protocol.</summary>
    public static TextBox PanelTitle { get; } = new(TextFont.Ui, 326f, 0.85f, MinFit: ShrinksALittle);

    /// <summary>Label of a manifest field.</summary>
    public static TextBox ManifestLabel { get; } = new(TextFont.Small, 328f, 0.85f);

    /// <summary>Value of a manifest field.</summary>
    public static TextBox ManifestValue { get; } = new(TextFont.Small, 328f, 1.25f, MinFit: ShrinksALittle);

    /// <summary>The diplomatic mark.</summary>
    public static TextBox DiplomaticMark { get; } = new(TextFont.Small, 312f);

    /// <summary>A stamp.</summary>
    public static TextBox Stamp { get; } = new(TextFont.Title, 290f, 0.6f, MinFit: ShrinksALittle);

    /// <summary>All the rules together; <see cref="ProtocolSmallScale"/> is used when they need it.</summary>
    public static TextBox ProtocolRules { get; } = new(TextFont.Small, 342f, Height: 372f);

    /// <summary>Text size of a long rulebook.</summary>
    public const float ProtocolSmallScale = 0.88f;

    /// <summary>Space after each rule.</summary>
    public const float ProtocolRuleGap = 5f;

    /// <summary>One line of the "which stamp?" guide.</summary>
    public static TextBox ProtocolGuide { get; } = new(TextFont.Small, 338f, MinFit: 0.9f);

    /// <summary>Title of a citation.</summary>
    public static TextBox CitationTitle { get; } = new(TextFont.Ui, 640f);

    /// <summary>The reason of a citation.</summary>
    public static TextBox Citation { get; } = new(TextFont.Small, 630f, 1.1f, Height: 96f);

    /// <summary>The expected stamp.</summary>
    public static TextBox CitationExpected { get; } = new(TextFont.Small, 640f, 1.2f);

    /// <summary>How to put the citation away.</summary>
    public static TextBox CitationFooter { get; } = new(TextFont.Small, 640f);

    /// <summary>Title of a message, an incident or the report.</summary>
    public static TextBox ModalTitle { get; } = new(TextFont.Ui, 840f);

    /// <summary>An intercepted message.</summary>
    public static TextBox Message { get; } = new(TextFont.Ui, 810f, 0.8f, Height: 166f);

    /// <summary>Definition of a threat level.</summary>
    public static TextBox ThreatHelp { get; } = new(TextFont.Small, 860f);

    /// <summary>Description of an incident.</summary>
    public static TextBox IncidentText { get; } = new(TextFont.Ui, 800f, 0.85f, Height: 270f);

    /// <summary>Number of a report question.</summary>
    public static TextBox ReportProgress { get; } = new(TextFont.Small, 800f);

    /// <summary>A report question.</summary>
    public static TextBox ReportQuestion { get; } = new(TextFont.Ui, 800f, 0.85f, Height: 230f);

    /// <summary>Feedback above the buttons.</summary>
    public static TextBox Notice { get; } = new(TextFont.Small, 876f, 1.2f);

    /// <summary>Label of a desk button.</summary>
    /// <param name="buttonWidth">Width of the button.</param>
    public static TextBox ButtonLabel(int buttonWidth) => new(TextFont.Ui, buttonWidth - 28f, 0.9f, MinFit: ShrinksALittle);

    /// <summary>Second line of a desk button.</summary>
    /// <param name="buttonWidth">Width of the button.</param>
    public static TextBox ButtonDetail(int buttonWidth) => new(TextFont.Small, buttonWidth - 24f, MinFit: 0.8f);
}
