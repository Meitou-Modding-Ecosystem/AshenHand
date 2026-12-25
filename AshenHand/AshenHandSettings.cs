using Meitou.Modding;

namespace AshenHand;

/// <summary>
/// The player's settings (docs/ashen-hand.md "Settings"), shown under the mod's row on the Settings screen.
/// </summary>
public sealed class AshenHandSettings
{
    /// <summary>
    /// Whether thieves come.
    /// </summary>
    [Setting("Thieves", Hint = "The Ashen Hand sends thieves to a wealthy outpost.")]
    public bool Thieves { get; set; } = true;

    /// <summary>
    /// Whether hunters come.
    /// </summary>
    [Setting("Hunters", Hint = "The Ashen Hand sends hunters after a character it holds a grudge against.")]
    public bool Hunters { get; set; } = true;

    /// <summary>
    /// Game hours after one hit squad finishes (beaten, won, broke off) before the order sends the next; only one is out at a time.
    /// </summary>
    [Setting("Hours between hit squads", Hint = "Rest after one squad finishes before the next is sent; one squad at a time.",
        Min = 0, Max = 336, Step = 6)]
    public double HitSquadRestHours { get; set; } = 72;

    /// <summary>
    /// The player's net worth, buildings counted, from which thieves come.
    /// </summary>
    [Setting("Thieves from net worth", Hint = "Cats, gear, stored goods and buildings together.", Min = 0, Max = 500000, Step = 5000)]
    public int WealthMin { get; set; } = 40000;

    /// <summary>
    /// What an outpost must hold in cats and goods to be worth a visit.
    /// </summary>
    [Setting("Outpost holds at least", Hint = "Cats and goods at the outpost.", Min = 0, Max = 100000, Step = 1000)]
    public int HoldMin { get; set; } = 10000;

    /// <summary>
    /// The chance per game day that thieves set out for an outpost worth it.
    /// </summary>
    [Setting("Thief chance per day", Min = 0, Max = 1, Step = 0.05)]
    public float ThiefChancePerDay { get; set; } = 0.2f;

    /// <summary>
    /// How many thief squads one visit sends; each steals and is seen on its own, and together they count as one hostile party.
    /// </summary>
    [Setting("Thief squads per visit", Hint = "Each squad steals on its own; a squad that is seen fights alone.", Min = 1, Max = 4, Step = 1)]
    public int ThiefSquads { get; set; } = 2;

    /// <summary>
    /// How thieves rank in Rivalry Core's line of hostile parties: like a grudge of this size (the order holds none against an outpost), so they
    /// get a turn among hit squads sent for grudges. Not a grudge: it sends no hunters.
    /// </summary>
    [Setting("Thieves' place in line", Hint = "Thieves rank like a grudge this size against hit squads and raids; it sends no hunters.",
        Min = 0, Max = 1000, Step = 25)]
    public float ThiefScore { get; set; } = 200;

    /// <summary>
    /// The mod version whose What's new window the player closed ("" for none; GutenStructure docs/whats-new.md). Never shown in the menu.
    /// </summary>
    [Setting("What's new seen at", VisibleWhen = nameof(HideSeenVersion))]
    public string SeenVersion { get; set; } = "";

    /// <summary>
    /// Always false: hides <see cref="SeenVersion"/> from the settings page.
    /// </summary>
    public bool HideSeenVersion => false;
}
