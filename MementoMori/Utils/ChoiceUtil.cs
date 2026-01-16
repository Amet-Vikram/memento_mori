public class ChoiceUtil
{

    public ChoiceUtil()
    {
        populateLists();
    }

    // Combat Gestures
    public string sRock = $"{Emoji.Mount_Fuji} Rock";
    public string sPaper = $"{Emoji.Scroll} Paper";
    public string sScissors = $"{Emoji.Scissors} Scissors";

    // Combat Contingencies
    public string sPunish = "Punish";
    public string sUseItem = "Use Item";

    // Adventure Actions
    public string sMove = "Move";
    //public string sLurk = "Lurk";
    public string sRest = "Rest";
    public string sViewMap = "View Map";
    public string sInteract = "Interact";
    public string sTalk = "Talk";
    public string sBuy = "Buy Stuff";
    public string sQuitToMenu = "Save and exit";
    public string sNewGame = "Start New Game";
    public string sResumeGame = "Resume Game";
    public string sStats = "Achievements and Stats";
    public string sPunishDescription = "Roll 1 or 6 to counter attack.";
    public string sUseItemDescription = "Use an item to heal or add damage";


    // Available items during combat
    public Items[] itemChoices = {
        new HealthFlask(name :"Small Health Flask", rollTarget: 2, buffValue: 5),
        new HealthFlask(name: "Large Health Flask", rollTarget: 4, buffValue: 10),
        new StrengthPotion(name: "Sharpen Weapon", rollTarget: 9, buffValue: 6),
        new StrengthPotion(name: "Focus", rollTarget: 6, buffValue: 3)
    };

    // All Lists
    public List<string> gestureChoices = [];
    public List<string> contingencyChoices = [];
    public List<string> contingencyDescriptions = [];
    public List<string> adventureChoices = [];
    public List<Directions> directionChoices = [];
    public List<string> menuChoices = [];



    void populateLists()
    {
        gestureChoices.AddRange([sRock, sPaper, sScissors]);
        contingencyChoices.AddRange([sPunish, sUseItem]);
        contingencyDescriptions.AddRange([sPunishDescription, sUseItemDescription]);
        adventureChoices.AddRange([sMove, sRest, sViewMap, sQuitToMenu]);
        directionChoices.AddRange(Enum.GetValues(typeof(Directions)).Cast<Directions>());
        menuChoices.AddRange([sNewGame, sResumeGame, sStats]);
    }
}