using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class TownGameManager : MonoBehaviour
{
    [Serializable]
    public class CityHallBinding
    {
        public GameObject abandoned;
        public GameObject stage1;
        public GameObject stage2;
        public GameObject stage3;
    }

    [Serializable]
    public class LotBinding
    {
        public string lotId;
        public GameObject nature;
        public GameObject constructionRoot;
        public GameObject stage1;
        public GameObject stage2;
        public GameObject stage3;
        public GameObject finished;
        public Vector3 worldCenter;
    }

    [Serializable]
    public class RoadBinding
    {
        public string roadId;
        public GameObject nature;
        public GameObject markers;
        public GameObject stage1;
        public GameObject stage2;
        public GameObject stage3;
    }

    [Serializable]
    public class AmenityBinding
    {
        public string amenityId;
        public GameObject stage0;
        public GameObject stage1;
        public GameObject stage2;
        public GameObject stage3;
        public GameObject stage4;
        public Vector3 worldCenter;
    }

    [Serializable]
    public class VisibilityRuleBinding
    {
        public GameObject target;
        public bool cityHallOnly;
        public string upgradeModule;
        public string roadSectionOwner;
        public string builtLotOwner;
        public string[] builtLotAnyOf;
        public string[] decorSideAnyOf;
        public string lotBaseFor;
        public string vacantLotSignFor;
        public string hideWhenRoadStarted;
        public string hideWhenRoadBuilt;
        public string hideWhenLotStarted;
        public string hideWhenBuiltLot;
        public string hideWhenAmenityId;
        public int hideWhenAmenityStage;
    }

    public class ShopItemDef
    {
        public bool isLot;
        public string targetId;
        public string displayName;
        public string category;
        public string sizeTag;
        public int price;
        public int requiredLevel;
        public int xpReward;
        public string bundledAmenityId;
        public string bundledWithLotId;
        public string note;
    }

    public class InnerGroupDef
    {
        public string sideLabel;
        public string unlocksRoadId;
        public string unlocksRoadName;
        public Vector3 roadFocusPoint;
        public ShopItemDef[] items;
    }

    public class BoulevardDef
    {
        public string roadId;
        public string tabLabel;
        public string title;
        public Vector3 cameraPoint;
        public string[] requiredInnerLots;
        public ShopItemDef[] items;
    }

    public class VisitorDef
    {
        public string id;
        public string name;
        public string role;
        public string quote;
        public string proofLotId;
        public string proofLandmarkName;
        public string proofPitch;
        public string proofReply;
        public string proofFailReply;
        public string gaslightLine;
        public string gaslightSuccessReply;
        public string gaslightFailReply;
        public int baseProofCash;
        public int baseProofBelief;
        public int baseProofOdds;
        public int baseGaslightCash;
        public int baseGaslightBelief;
        public int baseGaslightOdds;
        public int pinType;
    }

    public class CampaignDef
    {
        public string id;
        public bool isGaslight;
        public string title;
        public string description;
        public int cashReward;
        public int beliefReward;
        public int xpReward;
        public int baseOdds;
        public float cooldownSec;
        public bool requiresCityHall;
        public bool requiresInnerRoad;
        public int minBuiltLots;
        public string successLine;
        public string failLine;
    }

    public class LevelDef
    {
        public int level;
        public int minXp;
        public string title;
        public string unlockSummary;
    }

    [Serializable]
    public class ActiveBuildTimer
    {
        public string id;
        public string label;
        public Vector3 worldPos;
        public float startTime;
        public float duration;
    }

    public static readonly string[] IntroCutsceneLines = new[]
    {
        "I've pictured this place in my head a thousand times. The brick storefronts, the wide avenue, people actually walking around.",
        "The heartbreaking part? Nobody else can see any of it. To them, it's just a rotting, abandoned church with some rambling guy talking to the brick walls.",
        "I'm not backing down now. Not after borrowing every penny I could scrape together for this dream. I will prove they're wrong.",
        "First order of business: turn this wreckage into a real office. Let me grab my hard hat and get to work."
    };

    public string townName = "";
    public bool startWithFullTown = false;
    public bool enableCameraControls = true;

    [SerializeField] private CityHallBinding cityHall = new CityHallBinding();
    [SerializeField] private List<LotBinding> lots = new List<LotBinding>();
    [SerializeField] private List<RoadBinding> roads = new List<RoadBinding>();
    [SerializeField] private List<AmenityBinding> amenities = new List<AmenityBinding>();
    [SerializeField] private List<VisibilityRuleBinding> visRules = new List<VisibilityRuleBinding>();

    private readonly Dictionary<string, int> _lotStages = new Dictionary<string, int>();
    private readonly Dictionary<string, int> _roadStages = new Dictionary<string, int>();
    private readonly Dictionary<string, int> _amenityStages = new Dictionary<string, int>();
    private readonly Dictionary<string, bool> _upgrades = new Dictionary<string, bool>();
    private readonly Dictionary<string, LotBinding> _lotMap = new Dictionary<string, LotBinding>();
    private readonly Dictionary<string, RoadBinding> _roadMap = new Dictionary<string, RoadBinding>();
    private readonly Dictionary<string, AmenityBinding> _amenityMap = new Dictionary<string, AmenityBinding>();
    private readonly Dictionary<string, Coroutine> _activeCoroutines = new Dictionary<string, Coroutine>();
    private readonly Dictionary<string, float> _campaignReadyTime = new Dictionary<string, float>();
    private readonly List<ActiveBuildTimer> _activeTimers = new List<ActiveBuildTimer>();

    private TownGameUI _ui;
    private int _cityHallStage = -1;
    private int _tutorialStep = 0;
    private int _introLineIndex = 0;
    private string _monologueLine = "";
    private bool _inMainMenu = true;
    private bool _shopOpen = false;
    private bool _boardOpen = false;

    private int _cash = 2000;
    private int _xp = 0;
    private int _belief = 0;
    private int _proofWins = 0;
    private int _gaslightWins = 0;
    private int _visitorCursor = 3;
    private readonly List<int> _activeVisitorIndices = new List<int> { 0, 1, 2 };
    private string _lastOutcomeTitle = "";
    private string _lastOutcomeBody = "";
    private bool _lastOutcomeFailed = false;
    private string _levelUpBanner = "";
    private float _levelUpUntil = 0f;
    private int _touristClaimsCount = 0;
    private int _consecutiveTouristClaims = 0;
    private float _touristClaimCooldownEndTime = 0f;

    private bool _camTransitionActive = false;
    private Vector3 _camTargetPos;
    private Vector3 _camLookAt;
    private Vector3 _orbitPivot = new Vector3(0f, 1.5f, 0f);
    private bool _isDraggingOrbit = false;
    private Vector2 _lastPointerPos;

    public const int RoadBasePrice = 2000;
    public const int RoadPriceIncrement = 2000;
    public const int RoadRequiredLevel = 4;
    public const int RoadXpReward = 140;

    public int Cash => _cash;
    public int Xp => _xp;
    public int Belief => _belief;
    public int ProofWins => _proofWins;
    public int GaslightWins => _gaslightWins;
    public int CityHallStage => _cityHallStage;
    public int TutorialStep => _tutorialStep;
    public int IntroLineIndex => _introLineIndex;
    public string MonologueLine => _monologueLine;
    public bool InMainMenu => _inMainMenu;
    public bool ShopOpen => _shopOpen;
    public bool BoardOpen => _boardOpen;
    public string LastOutcomeTitle => _lastOutcomeTitle;
    public string LastOutcomeBody => _lastOutcomeBody;
    public bool LastOutcomeFailed => _lastOutcomeFailed;
    public string LevelUpBanner => _levelUpBanner;
    public float LevelUpUntil => _levelUpUntil;
    public IReadOnlyList<int> ActiveVisitorIndices => _activeVisitorIndices;
    public IReadOnlyList<ActiveBuildTimer> ActiveTimers => _activeTimers;
    public int TouristClaimsCount => _touristClaimsCount;
    public int ClaimsUntilCooldown => Mathf.Max(0, 3 - _consecutiveTouristClaims);
    public float TouristClaimCooldownRemaining => Mathf.Max(0f, _touristClaimCooldownEndTime - Time.time);

    public static readonly string[] BoulevardRoadIds = new[]
    {
        "road_blvd_south",
        "road_blvd_west",
        "road_blvd_north",
        "road_blvd_east"
    };

    public static readonly string[] ShopTabLabels = new[]
    {
        "Inner sq",
        "Maple Blvd",
        "Oak Ave",
        "Cedar Blvd",
        "Elm Ave"
    };

    public static readonly LevelDef[] Levels = new[]
    {
        new LevelDef { level = 1, minXp = 0, title = "Rumor Starter", unlockSummary = "Small Inner sq shops" },
        new LevelDef { level = 2, minXp = 100, title = "Corner Builder", unlockSummary = "Specialty Inner sq shops" },
        new LevelDef { level = 3, minXp = 240, title = "Square Planner", unlockSummary = "Civic & Anchor buildings" },
        new LevelDef { level = 4, minXp = 440, title = "Landmark Architect", unlockSummary = "Grand 3-Lot Landmarks & Outer Roads" },
        new LevelDef { level = 5, minXp = 700, title = "District Founder", unlockSummary = "Outer alleys, lots & starter shops" },
        new LevelDef { level = 6, minXp = 1050, title = "Town Commissioner", unlockSummary = "Parks, Chapel & Gas Station" },
        new LevelDef { level = 7, minXp = 1480, title = "Regional Mayor", unlockSummary = "Hospital, Brewery, Warehouse & Boulder Park" },
        new LevelDef { level = 8, minXp = 2000, title = "Metro Visionary", unlockSummary = "Bowling Alley, Conjoined Row & Supermarket" },
        new LevelDef { level = 9, minXp = 2650, title = "Grand Urbanist", unlockSummary = "U-Apartments, School & Freight Depot" },
        new LevelDef { level = 10, minXp = 3400, title = "Master of Reality", unlockSummary = "All town buildings unlocked" }
    };

    private static readonly Dictionary<string, string[]> LotsBySide = new Dictionary<string, string[]>
    {
        { "south", new[] { "lot1", "lot2", "lot3", "lot6", "lot7" } },
        { "west", new[] { "lot8", "lot9", "lot10", "lot11", "lot12", "lot13" } },
        { "north", new[] { "lot14", "lot15", "lot16", "lot19", "lot20" } },
        { "east", new[] { "lot21", "lot22", "lot24", "lot26", "lot27" } },
        { "outerSouth", new[] { "lot28", "lot29", "lot30" } },
        { "outerWest", new[] { "lot31", "lot32", "lot33" } },
        { "outerNorth", new[] { "lot34", "lot35", "lot36" } },
        { "outerEast", new[] { "lot37", "lot44", "lot38", "lot39" } }
    };

    public static readonly InnerGroupDef[] InnerGroups = new[]
    {
        new InnerGroupDef
        {
            sideLabel = "South Side",
            unlocksRoadId = "road_blvd_south",
            unlocksRoadName = "Maple Blvd.",
            roadFocusPoint = new Vector3(0f, 1.8f, -48f),
            items = new[]
            {
                new ShopItemDef { isLot = true, targetId = "lot2", displayName = "Bakery", category = "Building", sizeTag = "Small", price = 450, requiredLevel = 1, xpReward = 30 },
                new ShopItemDef { isLot = true, targetId = "lot6", displayName = "Pharmacy", category = "Building", sizeTag = "Small", price = 500, requiredLevel = 1, xpReward = 35 },
                new ShopItemDef { isLot = true, targetId = "lot7", displayName = "Emporium", category = "Building", sizeTag = "Small", price = 550, requiredLevel = 2, xpReward = 40 },
                new ShopItemDef { isLot = true, targetId = "lot1", displayName = "Hotel", category = "Building", sizeTag = "Medium", price = 750, requiredLevel = 3, xpReward = 55 },
                new ShopItemDef { isLot = true, targetId = "lot3", displayName = "Department", category = "Building", sizeTag = "Grand 3-Lot", price = 2400, requiredLevel = 4, xpReward = 125 }
            }
        },
        new InnerGroupDef
        {
            sideLabel = "West Side",
            unlocksRoadId = "road_blvd_west",
            unlocksRoadName = "Oak Ave.",
            roadFocusPoint = new Vector3(-46f, 1.8f, 0f),
            items = new[]
            {
                new ShopItemDef { isLot = true, targetId = "lot9", displayName = "Ice Cream Parlor", category = "Building", sizeTag = "Small", price = 450, requiredLevel = 1, xpReward = 30 },
                new ShopItemDef { isLot = true, targetId = "lot11", displayName = "Barber Shop", category = "Building", sizeTag = "Small", price = 480, requiredLevel = 1, xpReward = 30 },
                new ShopItemDef { isLot = true, targetId = "lot12", displayName = "Florist", category = "Building", sizeTag = "Small", price = 520, requiredLevel = 1, xpReward = 35 },
                new ShopItemDef { isLot = true, targetId = "lot8", displayName = "Firehouse", category = "Building", sizeTag = "Small Civic", price = 650, requiredLevel = 2, xpReward = 45 },
                new ShopItemDef { isLot = true, targetId = "lot10", displayName = "Post Office", category = "Building", sizeTag = "Medium", price = 850, requiredLevel = 3, xpReward = 60 },
                new ShopItemDef { isLot = true, targetId = "lot13", displayName = "Cinema", category = "Building", sizeTag = "Large 2-Lot", price = 1500, requiredLevel = 4, xpReward = 90 }
            }
        },
        new InnerGroupDef
        {
            sideLabel = "North Side",
            unlocksRoadId = "road_blvd_north",
            unlocksRoadName = "Cedar Blvd.",
            roadFocusPoint = new Vector3(0f, 1.8f, 48f),
            items = new[]
            {
                new ShopItemDef { isLot = true, targetId = "lot19", displayName = "Toy Store", category = "Building", sizeTag = "Small", price = 500, requiredLevel = 1, xpReward = 35 },
                new ShopItemDef { isLot = true, targetId = "lot15", displayName = "Music Store 1", category = "Building", sizeTag = "Small", price = 520, requiredLevel = 2, xpReward = 35 },
                new ShopItemDef { isLot = true, targetId = "lot14", displayName = "Inn", category = "Building", sizeTag = "Small", price = 600, requiredLevel = 2, xpReward = 45 },
                new ShopItemDef { isLot = true, targetId = "lot20", displayName = "Press Tower", category = "Building", sizeTag = "Medium", price = 780, requiredLevel = 3, xpReward = 55 },
                new ShopItemDef { isLot = true, targetId = "lot16", displayName = "Museum", category = "Building", sizeTag = "Grand 3-Lot", price = 2500, requiredLevel = 4, xpReward = 130 }
            }
        },
        new InnerGroupDef
        {
            sideLabel = "East Side",
            unlocksRoadId = "road_blvd_east",
            unlocksRoadName = "Elm Ave.",
            roadFocusPoint = new Vector3(46f, 1.8f, 0f),
            items = new[]
            {
                new ShopItemDef { isLot = true, targetId = "lot22", displayName = "Pet Cottage", category = "Building", sizeTag = "Small", price = 480, requiredLevel = 1, xpReward = 30 },
                new ShopItemDef { isLot = true, targetId = "lot27", displayName = "Mercantile", category = "Building", sizeTag = "Small", price = 550, requiredLevel = 2, xpReward = 40 },
                new ShopItemDef { isLot = true, targetId = "lot26", displayName = "Art Gallery", category = "Building", sizeTag = "Small", price = 580, requiredLevel = 2, xpReward = 40 },
                new ShopItemDef { isLot = true, targetId = "lot21", displayName = "Opera Hall", category = "Building", sizeTag = "Medium", price = 920, requiredLevel = 3, xpReward = 65 },
                new ShopItemDef { isLot = true, targetId = "lot24", displayName = "Hotel", category = "Building", sizeTag = "Grand 3-Lot", price = 2600, requiredLevel = 4, xpReward = 135 }
            }
        }
    };

    public static readonly BoulevardDef[] Boulevards = new[]
    {
        new BoulevardDef
        {
            roadId = "road_blvd_south",
            tabLabel = "Maple Blvd",
            title = "Maple Blvd.",
            cameraPoint = new Vector3(0f, 1.8f, -48f),
            requiredInnerLots = new[] { "lot1", "lot2", "lot3", "lot6", "lot7" },
            items = new[]
            {
                new ShopItemDef { isLot = false, targetId = "alley_outer_south", displayName = "South Patio", category = "Patio", sizeTag = "Small", price = 450, requiredLevel = 5, xpReward = 30 },
                new ShopItemDef { isLot = false, targetId = "lot_midsouth", displayName = "Mid-S Lot", category = "Parking", sizeTag = "Medium", price = 650, requiredLevel = 5, xpReward = 40 },
                new ShopItemDef { isLot = true, targetId = "lot29", displayName = "Conjoined Row", category = "Building", sizeTag = "Mega", price = 3400, requiredLevel = 8, xpReward = 175 },
                new ShopItemDef { isLot = true, targetId = "lot30", displayName = "Supermarket", category = "Building", sizeTag = "Mega", price = 3800, requiredLevel = 8, xpReward = 195, bundledAmenityId = "lot_supermarket", note = "Includes Market Lot" },
                new ShopItemDef { isLot = false, targetId = "lot_supermarket", displayName = "Market Lot", category = "Parking", sizeTag = "Bundled", price = 3800, requiredLevel = 8, xpReward = 195, bundledWithLotId = "lot30", note = "Along with Supermarket" },
                new ShopItemDef { isLot = true, targetId = "lot28", displayName = "School", category = "Building", sizeTag = "Campus", price = 4200, requiredLevel = 9, xpReward = 215 }
            }
        },
        new BoulevardDef
        {
            roadId = "road_blvd_west",
            tabLabel = "Oak Ave",
            title = "Oak Ave.",
            cameraPoint = new Vector3(-46f, 1.8f, 0f),
            requiredInnerLots = new[] { "lot8", "lot9", "lot10", "lot11", "lot12", "lot13" },
            items = new[]
            {
                new ShopItemDef { isLot = false, targetId = "alley_sq_west", displayName = "Cinema Alley", category = "Alley", sizeTag = "Compact", price = 350, requiredLevel = 5, xpReward = 25 },
                new ShopItemDef { isLot = false, targetId = "alley_outer_west", displayName = "Depot Alley", category = "Alley", sizeTag = "Compact", price = 400, requiredLevel = 5, xpReward = 30 },
                new ShopItemDef { isLot = false, targetId = "plaza_sq_west", displayName = "West Plaza", category = "Plaza", sizeTag = "Small", price = 550, requiredLevel = 5, xpReward = 35 },
                new ShopItemDef { isLot = false, targetId = "lot_midwc", displayName = "Mid-W Lot", category = "Parking", sizeTag = "Large", price = 1200, requiredLevel = 5, xpReward = 65 },
                new ShopItemDef { isLot = true, targetId = "lot32", displayName = "Music Store", category = "Building", sizeTag = "Large", price = 1850, requiredLevel = 5, xpReward = 105 },
                new ShopItemDef { isLot = true, targetId = "lot33", displayName = "Gas Station", category = "Building", sizeTag = "Large", price = 2200, requiredLevel = 6, xpReward = 125 },
                new ShopItemDef { isLot = true, targetId = "lot31", displayName = "Freight Depot", category = "Building", sizeTag = "Massive", price = 4500, requiredLevel = 9, xpReward = 230 }
            }
        },
        new BoulevardDef
        {
            roadId = "road_blvd_north",
            tabLabel = "Cedar Blvd",
            title = "Cedar Blvd.",
            cameraPoint = new Vector3(0f, 1.8f, 48f),
            requiredInnerLots = new[] { "lot14", "lot15", "lot16", "lot19", "lot20" },
            items = new[]
            {
                new ShopItemDef { isLot = false, targetId = "lot_midn", displayName = "Mid N Lot", category = "Parking", sizeTag = "Medium", price = 850, requiredLevel = 5, xpReward = 50 },
                new ShopItemDef { isLot = false, targetId = "park_court", displayName = "Basketball Court", category = "Park", sizeTag = "Medium", price = 750, requiredLevel = 6, xpReward = 45 },
                new ShopItemDef { isLot = false, targetId = "lot_apt_clinic", displayName = "Apt. and Clinic Lot", category = "Parking", sizeTag = "Large", price = 1050, requiredLevel = 6, xpReward = 60 },
                new ShopItemDef { isLot = true, targetId = "lot34", displayName = "Hospital", category = "Building", sizeTag = "Large Civic", price = 2600, requiredLevel = 7, xpReward = 140 },
                new ShopItemDef { isLot = true, targetId = "lot36", displayName = "Brewery and Studios", category = "Building", sizeTag = "Large", price = 2750, requiredLevel = 7, xpReward = 145 },
                new ShopItemDef { isLot = false, targetId = "park_boulder", displayName = "Boulder Park", category = "Park", sizeTag = "Expansive", price = 2800, requiredLevel = 7, xpReward = 145 },
                new ShopItemDef { isLot = true, targetId = "lot35", displayName = "U-Apartments", category = "Building", sizeTag = "Massive", price = 4100, requiredLevel = 9, xpReward = 210 }
            }
        },
        new BoulevardDef
        {
            roadId = "road_blvd_east",
            tabLabel = "Elm Ave",
            title = "Elm Ave.",
            cameraPoint = new Vector3(46f, 1.8f, 0f),
            requiredInnerLots = new[] { "lot21", "lot22", "lot24", "lot26", "lot27" },
            items = new[]
            {
                new ShopItemDef { isLot = false, targetId = "lot_east", displayName = "East Lot", category = "Parking", sizeTag = "Large", price = 950, requiredLevel = 5, xpReward = 55 },
                new ShopItemDef { isLot = true, targetId = "lot44", displayName = "Printworks and Cafe", category = "Building", sizeTag = "Medium", price = 1600, requiredLevel = 5, xpReward = 95 },
                new ShopItemDef { isLot = false, targetId = "park_miden", displayName = "Pocket Park", category = "Park", sizeTag = "Medium", price = 800, requiredLevel = 6, xpReward = 50 },
                new ShopItemDef { isLot = true, targetId = "lot37", displayName = "Chapel", category = "Building", sizeTag = "Large", price = 1950, requiredLevel = 6, xpReward = 115 },
                new ShopItemDef { isLot = true, targetId = "lot39", displayName = "Supply Warehouse", category = "Building", sizeTag = "Large", price = 2850, requiredLevel = 7, xpReward = 150 },
                new ShopItemDef { isLot = true, targetId = "lot38", displayName = "Bowling Alley", category = "Building", sizeTag = "Mega", price = 3200, requiredLevel = 8, xpReward = 165 }
            }
        }
    };

    public static readonly VisitorDef[] Visitors = new[]
    {
        new VisitorDef
        {
            id = "vis_roadtripper", name = "Devon Hale", role = "Lost Roadtripper",
            quote = "I swear I saw a town square from the highway, then I blinked and it was just pine trees.",
            proofLotId = "lot1", proofLandmarkName = "Hotel",
            proofPitch = "Show stamped Hotel keycard and lobby guestbook",
            proofReply = "Okay, you cannot fake a brass room key. Guess I really did drive past a whole town.",
            proofFailReply = "I held the keycard up to the doorway, blinked once, and now I am unlocking a birch tree.",
            gaslightLine = "You stayed here two summers ago, Devon. You left a review about the pillows.",
            gaslightSuccessReply = "Wait... why do I suddenly remember continental breakfast? Here, let me pay for a whole weekend.",
            gaslightFailReply = "Nice try - I just looked over your shoulder and the street vanished again.",
            baseProofCash = 40, baseProofBelief = 4, baseProofOdds = 28,
            baseGaslightCash = 80, baseGaslightBelief = 3, baseGaslightOdds = 16, pinType = 0
        },
        new VisitorDef
        {
            id = "vis_surveyor", name = "Mina Kowalski", role = "Map App Surveyor",
            quote = "Satellite imagery shows solid forest here. Every time our van pulls in, the road disappears.",
            proofLotId = "lot10", proofLandmarkName = "Post Office",
            proofPitch = "Hand over official Post Office route maps and zip stamps",
            proofReply = "Certified postal routes? Alright, I am submitting a map pin update right now.",
            proofFailReply = "The ink on that route map faded the second I pointed my camera at the street corner.",
            gaslightLine = "Your map app is outdated - everyone in the county gets mail here.",
            gaslightSuccessReply = "Oh no, my boss is going to fire me for missing a whole town. Take this rush survey fee.",
            gaslightFailReply = "My GPS literally says 0 buildings detected. Stop blaming my phone.",
            baseProofCash = 50, baseProofBelief = 5, baseProofOdds = 26,
            baseGaslightCash = 100, baseGaslightBelief = 4, baseGaslightOdds = 15, pinType = 1
        },
        new VisitorDef
        {
            id = "vis_podcaster", name = "Toby Vance", role = "Mystery Podcaster",
            quote = "My listeners say this town only loads in when nobody is looking directly at it.",
            proofLotId = "lot13", proofLandmarkName = "Cinema",
            proofPitch = "Show tonight's Cinema ticket stubs and marquee schedule",
            proofReply = "Real buttered popcorn and a matinee ticket. Episode 42 is going to blow up.",
            proofFailReply = "I tried recording the marquee on video and all my phone captured was a squirrel.",
            gaslightLine = "You recorded your pilot episode right here on the bench. Everyone remembers.",
            gaslightSuccessReply = "Hold on, did I black out during season one?! Take my sponsor buyout, I need the footage.",
            gaslightFailReply = "I just checked my audio files - it is 40 minutes of wind and crickets.",
            baseProofCash = 45, baseProofBelief = 5, baseProofOdds = 27,
            baseGaslightCash = 90, baseGaslightBelief = 3, baseGaslightOdds = 16, pinType = 2
        },
        new VisitorDef
        {
            id = "vis_blogger", name = "Clara Osei", role = "Food Blogger",
            quote = "Someone tagged a bakery at these coordinates, but all I see is a suspiciously flat clearing.",
            proofLotId = "lot2", proofLandmarkName = "Bakery",
            proofPitch = "Offer warm croissants in a branded Bakery paper bag",
            proofReply = "Still warm! Okay, wherever this town hides, it definitely bakes real pastry.",
            proofFailReply = "I opened the bakery bag in direct sunlight and there were just two pinecones inside.",
            gaslightLine = "You literally gave our Bakery five stars last fall. Why act like it is new?",
            gaslightSuccessReply = "Wait, was that my alt account? Fine, cater my whole brunch tour before I lose my mind.",
            gaslightFailReply = "You are holding an empty paper bag and praying I will not look inside.",
            baseProofCash = 40, baseProofBelief = 4, baseProofOdds = 29,
            baseGaslightCash = 80, baseGaslightBelief = 3, baseGaslightOdds = 17, pinType = 3
        },
        new VisitorDef
        {
            id = "vis_driver", name = "Rico Delgado", role = "Delivery Driver",
            quote = "My manifest lists a supermarket and freight depot out here, yet my mirrors show empty woods.",
            proofLotId = "lot30", proofLandmarkName = "Supermarket",
            proofPitch = "Sign the freight receipt with a Valley Fresh Supermarket stamp",
            proofReply = "Stamped and signed. Do not care how it works as long as dispatch sees proof.",
            proofFailReply = "I backed my trailer toward the loading dock and backed straight into a fern bush.",
            gaslightLine = "You drop off pallets here every Tuesday, Rico. Look at the gravel dust on your boots.",
            gaslightSuccessReply = "Huh... my mileage log IS 14 miles higher every Tuesday. Here is the priority dock retainer.",
            gaslightFailReply = "My dashcam says I have been parked in a meadow for ten minutes.",
            baseProofCash = 65, baseProofBelief = 6, baseProofOdds = 24,
            baseGaslightCash = 130, baseGaslightBelief = 4, baseGaslightOdds = 14, pinType = 0
        },
        new VisitorDef
        {
            id = "vis_historian", name = "Dr. Arthur Penn", role = "County Historian",
            quote = "No county ledger from the last century mentions a courthouse square in this valley.",
            proofLotId = "lot16", proofLandmarkName = "Museum",
            proofPitch = "Walk him through archived plaques from the Civic Museum",
            proofReply = "Remarkable masonry and archival dates. I owe the historical society a correction.",
            proofFailReply = "The cornerstone plaque vanished the exact second I put my reading glasses on.",
            gaslightLine = "You wrote the foreword to our centennial pamphlet, Arthur. Check your bookshelf.",
            gaslightSuccessReply = "Good heavens, my memory really is slipping. Please accept this archival grant check.",
            gaslightFailReply = "I have never seen a limestone column flicker like a faulty lamp.",
            baseProofCash = 60, baseProofBelief = 6, baseProofOdds = 25,
            baseGaslightCash = 120, baseGaslightBelief = 4, baseGaslightOdds = 14, pinType = 2
        },
        new VisitorDef
        {
            id = "vis_commuter", name = "Sonia Patel", role = "Highway Commuter",
            quote = "My fuel gauge hit empty right by this exit, and I could have sworn there was a gas canopy.",
            proofLotId = "lot33", proofLandmarkName = "Gas Station",
            proofPitch = "Direct her straight to the lit Hillside Gas Station pumps",
            proofReply = "Full tank and a printed receipt. This town is real enough for me!",
            proofFailReply = "I pulled up beside pump two, checked my mirror, and I was parked next to a stump.",
            gaslightLine = "You stopped here last week and forgot your umbrella by pump two. Classic Sonia.",
            gaslightSuccessReply = "Wait, I DID lose an umbrella last week! Let me buy a year of prepaid car washes.",
            gaslightFailReply = "How do you even know my name - wait, where did the gas station go?",
            baseProofCash = 55, baseProofBelief = 5, baseProofOdds = 27,
            baseGaslightCash = 110, baseGaslightBelief = 3, baseGaslightOdds = 15, pinType = 1
        },
        new VisitorDef
        {
            id = "vis_investor", name = "Sterling Vance", role = "Real Estate Tycoon",
            quote = "My agents tell me this entire quad is unzoned timberland. You cannot build a city in a vacuum.",
            proofLotId = "lot3", proofLandmarkName = "Department",
            proofPitch = "Present deed registrations and commercial property tax receipts",
            proofReply = "Official tax stamps... Incredible. Draft a zoning agreement immediately.",
            proofFailReply = "I signed the deed, and the paper turned into a dry oak leaf in my palm.",
            gaslightLine = "You bought the North parcel last quarter, Sterling. Your statement is in the mail.",
            gaslightSuccessReply = "My portfolio manager is going to kill me. Just take my escrow check and keep it quiet.",
            gaslightFailReply = "I am literally a commercial developer, I would remember buying a ghost town.",
            baseProofCash = 75, baseProofBelief = 7, baseProofOdds = 22,
            baseGaslightCash = 150, baseGaslightBelief = 5, baseGaslightOdds = 12, pinType = 3
        },
        new VisitorDef
        {
            id = "vis_hiker", name = "Maya Lin", role = "Trail Ranger",
            quote = "My topographic maps do not show a municipal plaza between ridge trail 4 and 5.",
            proofLotId = "lot37", proofLandmarkName = "Chapel",
            proofPitch = "Show park boundary markers and maintained trail maps",
            proofReply = "Well maintained trailheads. I will add this plaza to the official ranger guide.",
            proofFailReply = "I set my compass on the park bench, and the needle spun wildly into oblivion.",
            gaslightLine = "You inspected our park trail bridge last month, Maya. You signed the safety clipboard.",
            gaslightSuccessReply = "Oh right, budget audits slip my mind. Here is the annual park maintenance retainer.",
            gaslightFailReply = "There is no bridge here, it is just a fallen log across a creek.",
            baseProofCash = 35, baseProofBelief = 4, baseProofOdds = 32,
            baseGaslightCash = 70, baseGaslightBelief = 3, baseGaslightOdds = 18, pinType = 3
        },
        new VisitorDef
        {
            id = "vis_inspector", name = "Garrett Thorne", role = "City Building Inspector",
            quote = "Show me your municipal charter or I am red-tagging every storefront in this clearing.",
            proofLotId = "lot21", proofLandmarkName = "Opera Hall",
            proofPitch = "Present framed municipal charter and Opera Hall inspection sign-off",
            proofReply = "Up to code and fully certified. Carry on with your municipal operations.",
            proofFailReply = "I stamped the approval form, and the stamp ink vanished into thin air.",
            gaslightLine = "You signed off on our foundation last Tuesday, Garrett. Your badge number is on file.",
            gaslightSuccessReply = "Must have slipped my mind during the merger. Here is your permanent certificate of occupancy.",
            gaslightFailReply = "I do not sign my name in invisible ink. Stop wasting my time.",
            baseProofCash = 65, baseProofBelief = 6, baseProofOdds = 24,
            baseGaslightCash = 130, baseGaslightBelief = 4, baseGaslightOdds = 14, pinType = 0
        },
        new VisitorDef
        {
            id = "vis_courier", name = "Zoe Martinez", role = "Express Courier",
            quote = "My scanner says package destination does not exist. I am dropping this crate in the dirt.",
            proofLotId = "lot11", proofLandmarkName = "Barber Shop",
            proofPitch = "Sign for the express delivery right outside the Barber Shop",
            proofReply = "Scanned, delivered, and signed. That saves me an hour of backtracking.",
            proofFailReply = "I placed the package on the barbershop porch and it fell straight through the floorboards.",
            gaslightLine = "You deliver to our shops every morning, Zoe. Check your handheld route history.",
            gaslightSuccessReply = "My handheld IS showing 12 successful stops here... Creepy, but here is your delivery bonus.",
            gaslightFailReply = "My handheld says Error: Destination is a void. You cannot gaslight a scanner.",
            baseProofCash = 40, baseProofBelief = 4, baseProofOdds = 28,
            baseGaslightCash = 80, baseGaslightBelief = 3, baseGaslightOdds = 16, pinType = 1
        },
        new VisitorDef
        {
            id = "vis_student", name = "Linus Burke", role = "Architecture Student",
            quote = "Classic neoclassical facades do not just materialize overnight in pine forests.",
            proofLotId = "lot26", proofLandmarkName = "Art Gallery",
            proofPitch = "Share blueprints and architectural scale models from the Art Gallery",
            proofReply = "Exquisite proportioning. My thesis advisor is going to love these sketches.",
            proofFailReply = "I measured the column width, and my tape measure stretched into a ribbon of smoke.",
            gaslightLine = "You used our facade as your semester reference case, Linus. You interviewed the lead mason.",
            gaslightSuccessReply = "Of course! The symmetrical cornices! Take my research stipend as a design advisory fee.",
            gaslightFailReply = "I have never seen these blueprints in my life. This is blank parchment.",
            baseProofCash = 45, baseProofBelief = 5, baseProofOdds = 27,
            baseGaslightCash = 90, baseGaslightBelief = 3, baseGaslightOdds = 16, pinType = 2
        },
        new VisitorDef
        {
            id = "vis_paramedic", name = "Officer Dan", role = "County Paramedic",
            quote = "Dispatch routed me to an emergency call at this intersection, but there is no intersection.",
            proofLotId = "lot34", proofLandmarkName = "Hospital",
            proofPitch = "Show Hospital emergency bay admittance logs and triage charts",
            proofReply = "Triage charts look complete. Glad to know the clinic is fully staffed.",
            proofFailReply = "I knocked on the ambulance bay door and my knuckles hit solid oak bark.",
            gaslightLine = "You brought a patient in here last Friday night, Dan. We saved you a coffee.",
            gaslightSuccessReply = "Oh man, shift fatigue is getting to me. Here is the municipal paramedic donation fund.",
            gaslightFailReply = "My shift log says I was stationed 20 miles away on the interstate.",
            baseProofCash = 50, baseProofBelief = 5, baseProofOdds = 26,
            baseGaslightCash = 100, baseGaslightBelief = 4, baseGaslightOdds = 15, pinType = 3
        },
        new VisitorDef
        {
            id = "vis_dj", name = "DJ Spark", role = "Radio DJ",
            quote = "Our tower signal drops dead the second we broadcast inside this valley.",
            proofLotId = "lot36", proofLandmarkName = "Brewery and Studios",
            proofPitch = "Play live audio broadcast feedback direct from the Studios",
            proofReply = "Crystal clear studio frequency! Going live on air right now.",
            proofFailReply = "The microphone cable plugged into a pine root and broadcasted bird chirps.",
            gaslightLine = "You broadcasted our town festival concert last month, Spark. Everyone tuned in.",
            gaslightSuccessReply = "Right, the listener call-in contest! Here is the station advertising retainer.",
            gaslightFailReply = "My transmitter has been picking up dead air for an hour.",
            baseProofCash = 45, baseProofBelief = 5, baseProofOdds = 27,
            baseGaslightCash = 90, baseGaslightBelief = 3, baseGaslightOdds = 16, pinType = 1
        },
        new VisitorDef
        {
            id = "vis_brewer", name = "Holger Nielsen", role = "Master Brewer",
            quote = "Nobody brews ale with valley spring water unless there is a functioning brewery here.",
            proofLotId = "lot36", proofLandmarkName = "Brewery and Studios",
            proofPitch = "Pour a crisp glass of small-batch town lager from the Brewery",
            proofReply = "Immaculate yeast notes and malt balance. That is championship brewing.",
            proofFailReply = "I raised the glass to toast, and the beer turned into cold morning dew.",
            gaslightLine = "You sampled our seasonal stout at the county fair, Holger. You loved the hop profile.",
            gaslightSuccessReply = "Ah, the hop profile! My palate remembers now. Take this wholesale distribution deposit.",
            gaslightFailReply = "You just handed me an empty wooden mug and told me to imagine the foam.",
            baseProofCash = 60, baseProofBelief = 6, baseProofOdds = 24,
            baseGaslightCash = 120, baseGaslightBelief = 4, baseGaslightOdds = 14, pinType = 2
        },
        new VisitorDef
        {
            id = "vis_toy_maker", name = "Gemma Toot", role = "Toy Maker",
            quote = "My compass keeps spinning toward a toy store that supposedly opened yesterday.",
            proofLotId = "lot19", proofLandmarkName = "Toy Store",
            proofPitch = "Demonstrate wind-up mechanical clockwork toys from the Toy Store",
            proofReply = "Brilliant gear tolerances! These clockwork toys are top tier.",
            proofFailReply = "I wound the toy bear up, and it collapsed into pine needles and moss.",
            gaslightLine = "You supplied our holiday window display last winter, Gemma. Your elves are famous.",
            gaslightSuccessReply = "Of course, the clockwork window display! Here is your wholesale toy retainer.",
            gaslightFailReply = "I only make wooden toys in my own workshop, not in ghost valleys.",
            baseProofCash = 40, baseProofBelief = 4, baseProofOdds = 29,
            baseGaslightCash = 80, baseGaslightBelief = 3, baseGaslightOdds = 17, pinType = 3
        },
        new VisitorDef
        {
            id = "vis_gardener", name = "Rose Bramble", role = "Master Botanist",
            quote = "Rare alpine orchids do not sprout spontaneously around municipal planters without a greenhouse.",
            proofLotId = "lot12", proofLandmarkName = "Florist",
            proofPitch = "Present fresh-cut orchids and floral arrangement ribbons",
            proofReply = "Immaculate hybrid cultivation. These petals are breathtaking.",
            proofFailReply = "The bouquet withered into dry leaves the moment I stepped past the town line.",
            gaslightLine = "You judged our municipal garden showcase last spring, Rose. You planted the boxwood.",
            gaslightSuccessReply = "Oh goodness, my botanical notes! Take my conservatory grant as an apology.",
            gaslightFailReply = "You are handing me a bouquet of weeds and calling it prize orchids.",
            baseProofCash = 55, baseProofBelief = 5, baseProofOdds = 25,
            baseGaslightCash = 110, baseGaslightBelief = 4, baseGaslightOdds = 15, pinType = 3
        },
        new VisitorDef
        {
            id = "vis_barber", name = "Sal Dapper", role = "Traveling Barber",
            quote = "A sharp haircut requires a mirror that stays in place when you blink.",
            proofLotId = "lot11", proofLandmarkName = "Barber Shop",
            proofPitch = "Show traditional red-and-white striped pole and pomade receipts",
            proofReply = "Clean shave and a proper trim. Best shop in the county.",
            proofFailReply = "I looked in the mirror and my reflection was just a pine branch.",
            gaslightLine = "You gave our mayor a straight razor shave on Tuesday, Sal. You know the family.",
            gaslightSuccessReply = "Right you are! The mayor always tips in gold. Here is your shop privilege fee.",
            gaslightFailReply = "I do not shave mayors in forests. Nice try.",
            baseProofCash = 35, baseProofBelief = 4, baseProofOdds = 33,
            baseGaslightCash = 70, baseGaslightBelief = 3, baseGaslightOdds = 19, pinType = 1
        },
        new VisitorDef
        {
            id = "vis_inspector_two", name = "Marcus Vance", role = "Sanitation Inspector",
            quote = "Where does the municipal sewer line drain? I need blueprints or I shut the plaza down.",
            proofLotId = "lot39", proofLandmarkName = "Supply Warehouse",
            proofPitch = "Present stamped municipal utility blueprints and inspection clearances",
            proofReply = "Utility schematics check out. You are cleared for municipal operation.",
            proofFailReply = "I rolled out the blueprint and it dissolved into morning fog.",
            gaslightLine = "You inspected our drainage pumps last month, Marcus. You signed the water board permit.",
            gaslightSuccessReply = "Ah, water board paperwork! My clipboard remembers now. Take this compliance bonus.",
            gaslightFailReply = "There is no water board for a town that blinks out at sunset.",
            baseProofCash = 70, baseProofBelief = 6, baseProofOdds = 23,
            baseGaslightCash = 140, baseGaslightBelief = 4, baseGaslightOdds = 13, pinType = 0
        },
        new VisitorDef
        {
            id = "vis_investigator", name = "Agent Miller", role = "Federal Auditor",
            quote = "Federal tax rolls show zero residents in this grid square. Explain yourselves.",
            proofLotId = "lot20", proofLandmarkName = "Press Tower",
            proofPitch = "Present audited municipal tax returns and Press Tower front page editions",
            proofReply = "Audited and certified by the federal registry. Case closed.",
            proofFailReply = "I handed over the tax forms and the ink rearranged itself into a doodle of a fish.",
            gaslightLine = "You audited our municipal ledger last quarter, Miller. Your signature is on page four.",
            gaslightSuccessReply = "Good grief, my audit queue is too long these days. Here is your clearance stamp.",
            gaslightFailReply = "Federal auditors do not hallucinate tax returns. You are running a phantom town.",
            baseProofCash = 80, baseProofBelief = 7, baseProofOdds = 21,
            baseGaslightCash = 160, baseGaslightBelief = 5, baseGaslightOdds = 12, pinType = 0
        }
    };

    public static readonly CampaignDef[] Campaigns = new[]
    {
        new CampaignDef
        {
            id = "camp_billboard", isGaslight = false,
            title = "Highway Billboard Blitz",
            description = "Erect giant tourist welcome billboards along the interstate to capture lost drivers.",
            cashReward = 320, beliefReward = 4, xpReward = 50, baseOdds = 38, cooldownSec = 4f,
            requiresCityHall = true,
            successLine = "Drivers slammed on their brakes and followed the billboard right into town square.",
            failLine = "Drivers stared at the billboard for three seconds before driving straight through it."
        },
        new CampaignDef
        {
            id = "camp_radio", isGaslight = false,
            title = "Late Night AM Radio Broadcast",
            description = "Beam town lore across regional radio frequencies to draw adventurous midnight travelers.",
            cashReward = 440, beliefReward = 5, xpReward = 65, baseOdds = 35, cooldownSec = 5f,
            requiresCityHall = true, requiresInnerRoad = true,
            successLine = "Car caravans arrived by midnight singing along to the town broadcast theme song.",
            failLine = "The radio broadcast cut out into static right as listeners reached the valley floor."
        },
        new CampaignDef
        {
            id = "camp_festival", isGaslight = true,
            title = "Phantom Town Harvest Festival",
            description = "Host a lavish harvest festival complete with lights, music, and VIP tickets.",
            cashReward = 950, beliefReward = 7, xpReward = 90, baseOdds = 24, cooldownSec = 6f,
            requiresCityHall = true, requiresInnerRoad = true, minBuiltLots = 3,
            successLine = "Festival-goers bought out every vendor stall and swore they had been attending for decades.",
            failLine = "The festival tents fluttered in the wind and vanished before the first band took the stage."
        },
        new CampaignDef
        {
            id = "camp_vip", isGaslight = true,
            title = "VIP Ghost Tour Packages",
            description = "Charge luxury tourist prices while denying the city ever vanished at all.",
            cashReward = 1250, beliefReward = 8, xpReward = 100, baseOdds = 20, cooldownSec = 7f,
            successLine = "Skeptics bought entire luxury gift boxes just to prove they were in on the local secret.",
            failLine = "A tour bus watched the clocktower vanish mid-pitch and drove straight back to the interstate."
        }
    };

    public void Configure(
        string displayTownName,
        CityHallBinding cityHallBinding,
        List<LotBinding> lotBindings,
        List<RoadBinding> roadBindings,
        List<AmenityBinding> amenityBindings,
        List<VisibilityRuleBinding> visibilityRules)
    {
        townName = displayTownName ?? "";
        cityHall = cityHallBinding ?? new CityHallBinding();
        lots = lotBindings ?? new List<LotBinding>();
        roads = roadBindings ?? new List<RoadBinding>();
        amenities = amenityBindings ?? new List<AmenityBinding>();
        visRules = visibilityRules ?? new List<VisibilityRuleBinding>();
        ApplyPresetState(false);
    }

    public void ApplyPresetState(bool fullTown)
    {
        if (Application.isPlaying)
        {
            StopAllCoroutines();
            _activeCoroutines.Clear();
        }

        RebuildLookupMaps();
        _lotStages.Clear();
        _roadStages.Clear();
        _amenityStages.Clear();
        _upgrades.Clear();
        _campaignReadyTime.Clear();

        if (lots != null)
        {
            for (int i = 0; i < lots.Count; i++)
            {
                if (lots[i] != null && !string.IsNullOrEmpty(lots[i].lotId))
                {
                    _lotStages[lots[i].lotId] = fullTown ? 4 : -1;
                }
            }
        }
        if (roads != null)
        {
            for (int i = 0; i < roads.Count; i++)
            {
                if (roads[i] == null || string.IsNullOrEmpty(roads[i].roadId)) continue;
                string rid = roads[i].roadId;
                _roadStages[rid] = fullTown ? 4 : (rid == "road_south_approach" ? 4 : 0);
            }
        }
        if (amenities != null)
        {
            for (int i = 0; i < amenities.Count; i++)
            {
                if (amenities[i] != null && !string.IsNullOrEmpty(amenities[i].amenityId))
                {
                    _amenityStages[amenities[i].amenityId] = fullTown ? 4 : 0;
                }
            }
        }

        _upgrades["lv2"] = false;
        _upgrades["lv3"] = false;
        _upgrades["lv4"] = false;
        _upgrades["benches"] = fullTown;
        _upgrades["townSign"] = fullTown;
        _upgrades["cityClock"] = fullTown;
        _upgrades["carLv1"] = fullTown;
        _upgrades["carLv2"] = false;
        _upgrades["carLvMax"] = false;
        _upgrades["handOfGod"] = fullTown;
        _upgrades["youWin"] = fullTown;

        _cityHallStage = fullTown ? 4 : -1;
        _tutorialStep = fullTown ? 6 : 0;
        _introLineIndex = 0;
        _monologueLine = "";
        _activeTimers.Clear();
        _shopOpen = false;
        _boardOpen = false;
        _cash = fullTown ? 18500 : 2000;
        _xp = fullTown ? 3500 : 0;
        _belief = fullTown ? 85 : 0;
        _proofWins = 0;
        _gaslightWins = 0;
        _lastOutcomeTitle = "";
        _lastOutcomeBody = "";
        _lastOutcomeFailed = false;
        _levelUpBanner = "";
        _levelUpUntil = 0f;
        _touristClaimsCount = 0;
        _consecutiveTouristClaims = 0;
        _touristClaimCooldownEndTime = 0f;
        _activeVisitorIndices.Clear();
        _activeVisitorIndices.Add(0);
        _activeVisitorIndices.Add(1);
        _activeVisitorIndices.Add(2);
        _visitorCursor = 3;

        ApplyAllVisibility();
    }

    private void Awake()
    {
        _ui = GetComponent<TownGameUI>();
        ApplyPresetState(startWithFullTown);
    }

    private void Start()
    {
        Camera cam = Camera.main;
        if (cam != null)
        {
            cam.nearClipPlane = 0.8f;
            cam.farClipPlane = 2400f;
        }
        if (!startWithFullTown)
        {
            FocusWorldPoint(new Vector3(0.5f, 3.0f, 0.5f), 26f);
        }
        else
        {
            FocusWorldPoint(new Vector3(0f, 2.2f, 0f), 78f);
        }
    }

    public void StartNewGame(bool fullTown)
    {
        startWithFullTown = fullTown;
        ApplyPresetState(fullTown);
        _inMainMenu = false;
        if (fullTown)
        {
            FocusWorldPoint(new Vector3(0f, 2.2f, 0f), 78f);
        }
        else
        {
            FocusWorldPoint(new Vector3(0.5f, 3.0f, 0.5f), 26f);
        }
    }

    public void SetInMainMenu(bool open)
    {
        _inMainMenu = open;
        if (open)
        {
            _shopOpen = false;
            _boardOpen = false;
            _isDraggingOrbit = false;
        }
    }

    public void SetShopOpen(bool open)
    {
        if (open && (_tutorialStep == 0 || _tutorialStep == 5)) return;
        _shopOpen = open;
        if (open)
        {
            _boardOpen = false;
            _monologueLine = "";
        }
    }

    public void ToggleShop()
    {
        SetShopOpen(!_shopOpen);
    }

    public void SetBoardOpen(bool open)
    {
        if (open && _tutorialStep < 4) return;
        if (!open && _tutorialStep == 4 && _touristClaimsCount >= 3)
        {
            AdvanceFromTouristBoardTutorial();
            return;
        }
        _boardOpen = open;
        if (open)
        {
            _shopOpen = false;
            _monologueLine = "";
        }
    }

    public void AdvanceFromTouristBoardTutorial()
    {
        if (_tutorialStep == 4 && _touristClaimsCount >= 3)
        {
            _boardOpen = false;
            _tutorialStep = 5;
            _monologueLine = "";
        }
    }

    public void ToggleBoard()
    {
        SetBoardOpen(!_boardOpen);
    }

    public void AdvanceIntro()
    {
        if (_tutorialStep != 0) return;
        if (_introLineIndex < IntroCutsceneLines.Length - 1)
        {
            _introLineIndex++;
        }
        else
        {
            _tutorialStep = 1;
            _monologueLine = "";
        }
    }

    public void ClearMonologue()
    {
        _monologueLine = "";
    }

    public void CompleteTownNaming(string nameInput)
    {
        SetTownName(nameInput);
        _upgrades["townSign"] = true;
        _tutorialStep = 6;
        _monologueLine = "";
        ApplyAllVisibility();
    }

    private void RegisterTimer(string id, string label, Vector3 worldPos, float duration)
    {
        RemoveTimer(id);
        _activeTimers.Add(new ActiveBuildTimer
        {
            id = id,
            label = label,
            worldPos = worldPos,
            startTime = Time.time,
            duration = duration
        });
    }

    private void RemoveTimer(string id)
    {
        for (int i = _activeTimers.Count - 1; i >= 0; i--)
        {
            if (_activeTimers[i].id == id) _activeTimers.RemoveAt(i);
        }
    }

    private static Vector3 GetRoadTimerWorldPos(string roadId)
    {
        if (roadId == "road_square_loop") return new Vector3(0f, 3.2f, -17.2f);
        for (int i = 0; i < Boulevards.Length; i++)
        {
            if (Boulevards[i].roadId == roadId)
            {
                Vector3 cp = Boulevards[i].cameraPoint;
                return new Vector3(cp.x, 3.8f, cp.z);
            }
        }
        return new Vector3(0f, 3.2f, -17.2f);
    }

    private void RebuildLookupMaps()
    {
        _lotMap.Clear();
        if (lots != null)
        {
            for (int i = 0; i < lots.Count; i++)
            {
                if (lots[i] != null && !string.IsNullOrEmpty(lots[i].lotId))
                {
                    _lotMap[lots[i].lotId] = lots[i];
                }
            }
        }
        _roadMap.Clear();
        if (roads != null)
        {
            for (int i = 0; i < roads.Count; i++)
            {
                if (roads[i] != null && !string.IsNullOrEmpty(roads[i].roadId))
                {
                    _roadMap[roads[i].roadId] = roads[i];
                }
            }
        }
        _amenityMap.Clear();
        if (amenities != null)
        {
            for (int i = 0; i < amenities.Count; i++)
            {
                if (amenities[i] != null && !string.IsNullOrEmpty(amenities[i].amenityId))
                {
                    _amenityMap[amenities[i].amenityId] = amenities[i];
                }
            }
        }
    }

    public void SetTownName(string newName)
    {
        string cleaned = string.IsNullOrWhiteSpace(newName) ? "My Town" : newName.Trim();
        townName = cleaned;
        string signBanner = "WELCOME TO\n" + cleaned.ToUpperInvariant();
        TextMesh[] meshes = GetComponentsInChildren<TextMesh>(true);
        for (int i = 0; i < meshes.Length; i++)
        {
            if (meshes[i] != null && meshes[i].gameObject.name == "SignNameText")
            {
                meshes[i].text = signBanner;
            }
        }
        Type tmpType = Type.GetType("TMPro.TextMeshPro, Unity.TextMeshPro");
        if (tmpType != null)
        {
            Component[] tmps = GetComponentsInChildren(tmpType, true);
            var textProp = tmpType.GetProperty("text");
            if (textProp != null)
            {
                for (int i = 0; i < tmps.Length; i++)
                {
                    if (tmps[i] != null && tmps[i].gameObject.name == "SignNameText")
                    {
                        textProp.SetValue(tmps[i], signBanner);
                    }
                }
            }
        }
    }

    public int GetXpBoostPercent()
    {
        if (_belief >= 80) return 25;
        if (_belief >= 50) return 10;
        return 0;
    }

    public int ApplyXpBoost(int baseAmount)
    {
        if (baseAmount <= 0) return 0;
        int pct = GetXpBoostPercent();
        return Mathf.RoundToInt(baseAmount * (1f + pct / 100f));
    }

    private int AwardXp(int amount)
    {
        if (amount <= 0) return 0;
        int gained = ApplyXpBoost(amount);
        int prevLv = GetCurrentLevelDef().level;
        _xp += gained;
        LevelDef now = GetCurrentLevelDef();
        if (now.level > prevLv)
        {
            _levelUpBanner = "Level Up! Level " + now.level + " (" + now.title + ") - Unlocked: " + now.unlockSummary;
            _levelUpUntil = Time.time + 4.5f;
        }
        return gained;
    }

    public LevelDef GetCurrentLevelDef()
    {
        LevelDef cur = Levels[0];
        for (int i = 0; i < Levels.Length; i++)
        {
            if (_xp >= Levels[i].minXp) cur = Levels[i];
        }
        return cur;
    }

    public int GetNextLevelXp()
    {
        LevelDef cur = GetCurrentLevelDef();
        for (int i = 0; i < Levels.Length; i++)
        {
            if (Levels[i].level == cur.level + 1) return Levels[i].minXp;
        }
        return -1;
    }

    public float GetLevelProgress01()
    {
        LevelDef cur = GetCurrentLevelDef();
        int nextXp = GetNextLevelXp();
        if (nextXp < 0) return 1f;
        return Mathf.Clamp01((float)(_xp - cur.minXp) / Mathf.Max(1, nextXp - cur.minXp));
    }

    public int GetBoughtBoulevardRoadCount()
    {
        int count = 0;
        for (int i = 0; i < BoulevardRoadIds.Length; i++)
        {
            if (GetRoadStage(BoulevardRoadIds[i]) >= 1) count++;
        }
        return count;
    }

    public int GetNextBoulevardRoadPrice()
    {
        return RoadBasePrice + GetBoughtBoulevardRoadCount() * RoadPriceIncrement;
    }

    public ShopItemDef FindShopItem(bool isLot, string targetId)
    {
        if (isLot)
        {
            for (int g = 0; g < InnerGroups.Length; g++)
            {
                ShopItemDef[] arr = InnerGroups[g].items;
                for (int i = 0; i < arr.Length; i++)
                {
                    if (arr[i].targetId == targetId) return arr[i];
                }
            }
        }
        for (int b = 0; b < Boulevards.Length; b++)
        {
            ShopItemDef[] arr = Boulevards[b].items;
            for (int i = 0; i < arr.Length; i++)
            {
                if (arr[i].isLot == isLot && arr[i].targetId == targetId) return arr[i];
            }
        }
        return null;
    }

    public bool IsInnerSquareRoadUnlocked()
    {
        return _tutorialStep >= 3 || GetRoadStage("road_square_loop") > 0;
    }

    public int GetLotStage(string id)
    {
        return !string.IsNullOrEmpty(id) && _lotStages.TryGetValue(id, out int st) ? st : -1;
    }

    public int GetRoadStage(string id)
    {
        return !string.IsNullOrEmpty(id) && _roadStages.TryGetValue(id, out int st) ? st : 0;
    }

    public int GetAmenityStage(string id)
    {
        return !string.IsNullOrEmpty(id) && _amenityStages.TryGetValue(id, out int st) ? st : 0;
    }

    public bool GetUpgrade(string id)
    {
        return !string.IsNullOrEmpty(id) && _upgrades.TryGetValue(id, out bool v) && v;
    }

    public bool TryGetLotCenter(string lotId, out Vector3 center)
    {
        if (!string.IsNullOrEmpty(lotId) && _lotMap.TryGetValue(lotId, out LotBinding lb) && lb != null)
        {
            center = lb.worldCenter;
            return true;
        }
        center = Vector3.zero;
        return false;
    }

    public bool TryGetAmenityCenter(string amenityId, out Vector3 center)
    {
        if (!string.IsNullOrEmpty(amenityId) && _amenityMap.TryGetValue(amenityId, out AmenityBinding ab) && ab != null)
        {
            center = ab.worldCenter;
            return true;
        }
        center = Vector3.zero;
        return false;
    }

    public float GetCampaignCooldownRemaining(string campaignId)
    {
        if (string.IsNullOrEmpty(campaignId)) return 0f;
        float readyAt = _campaignReadyTime.TryGetValue(campaignId, out float t) ? t : 0f;
        return Mathf.Max(0f, readyAt - Time.time);
    }

    public int CountBuiltLots()
    {
        int count = 0;
        foreach (var kv in _lotStages)
        {
            if (kv.Value == 4) count++;
        }
        return count;
    }

    public int ComputeProofOdds(int baseOdds, bool hasProofBuilding)
    {
        int landmarkBonus = hasProofBuilding ? 22 : 0;
        int townBonus = Mathf.Min(18, Mathf.FloorToInt(CountBuiltLots() * 0.45f) + Mathf.FloorToInt(_belief * 0.08f));
        return Mathf.Clamp(baseOdds + landmarkBonus + townBonus + 12, 28, 78);
    }

    public int ComputeProofCampaignOdds(int baseOdds)
    {
        int bonus = Mathf.Min(14, Mathf.FloorToInt(CountBuiltLots() * 0.4f) + Mathf.FloorToInt(_belief * 0.05f));
        return Mathf.Clamp(baseOdds + bonus, 22, 75);
    }

    public int ComputeGaslightOdds(int baseOdds)
    {
        int bonus = Mathf.Min(12, Mathf.FloorToInt(CountBuiltLots() * 0.35f) + Mathf.FloorToInt(_belief * 0.05f));
        return Mathf.Clamp(baseOdds + bonus, 8, 42);
    }

    public static string GetBeliefTierLabel(int belief)
    {
        if (belief >= 100) return "Officially Real";
        if (belief >= 75) return "Widely Believed";
        if (belief >= 45) return "Contested on Maps";
        if (belief >= 20) return "Local Urban Legend";
        return "Unconfirmed Rumor";
    }

    private bool IsSideDecorUnlocked(string side)
    {
        if (!LotsBySide.TryGetValue(side, out string[] sideLots)) return true;
        for (int i = 0; i < sideLots.Length; i++)
        {
            if (GetLotStage(sideLots[i]) != 4) return false;
        }
        return true;
    }

    public void GetBoulevardUnlockProgress(string roadId, out int built, out int total, out bool unlocked)
    {
        built = 0;
        total = 0;
        unlocked = true;
        for (int i = 0; i < InnerGroups.Length; i++)
        {
            if (InnerGroups[i].unlocksRoadId == roadId)
            {
                total = InnerGroups[i].items.Length;
                for (int j = 0; j < InnerGroups[i].items.Length; j++)
                {
                    if (GetLotStage(InnerGroups[i].items[j].targetId) == 4) built++;
                }
                unlocked = built == total;
                return;
            }
        }
    }

    public void ApplyAllVisibility()
    {
        if (cityHall != null)
        {
            SetActiveSafe(cityHall.abandoned, _cityHallStage == -1);
            SetActiveSafe(cityHall.stage1, _cityHallStage == 1);
            SetActiveSafe(cityHall.stage2, _cityHallStage == 2);
            SetActiveSafe(cityHall.stage3, _cityHallStage == 3);
        }

        if (lots != null)
        {
            for (int i = 0; i < lots.Count; i++)
            {
                LotBinding lb = lots[i];
                if (lb == null) continue;
                int st = GetLotStage(lb.lotId);
                SetActiveSafe(lb.nature, st == -1);
                bool inConst = st >= 1 && st <= 3;
                SetActiveSafe(lb.constructionRoot, inConst);
                SetActiveSafe(lb.stage1, inConst);
                SetActiveSafe(lb.stage2, st == 2);
                SetActiveSafe(lb.stage3, st == 3);
                SetActiveSafe(lb.finished, st == 4);
            }
        }

        if (roads != null)
        {
            for (int i = 0; i < roads.Count; i++)
            {
                RoadBinding rb = roads[i];
                if (rb == null) continue;
                int st = GetRoadStage(rb.roadId);
                SetActiveSafe(rb.nature, st == 0);
                SetActiveSafe(rb.markers, false);
                SetActiveSafe(rb.stage1, st == 1);
                SetActiveSafe(rb.stage2, st == 2);
                SetActiveSafe(rb.stage3, st == 3);
            }
        }

        if (amenities != null)
        {
            for (int i = 0; i < amenities.Count; i++)
            {
                AmenityBinding ab = amenities[i];
                if (ab == null) continue;
                int st = GetAmenityStage(ab.amenityId);
                SetActiveSafe(ab.stage0, st == 0);
                SetActiveSafe(ab.stage1, st == 1);
                SetActiveSafe(ab.stage2, st == 2);
                SetActiveSafe(ab.stage3, st == 3);
                SetActiveSafe(ab.stage4, st == 4);
            }
        }

        if (visRules != null)
        {
            for (int i = 0; i < visRules.Count; i++)
            {
                VisibilityRuleBinding r = visRules[i];
                if (r == null || r.target == null) continue;
                SetActiveSafe(r.target, EvaluateRule(r));
            }
        }
    }

    private bool EvaluateRule(VisibilityRuleBinding r)
    {
        if (r.cityHallOnly && _cityHallStage < 4) return false;
        if (!string.IsNullOrEmpty(r.upgradeModule) && !GetUpgrade(r.upgradeModule)) return false;
        if (!string.IsNullOrEmpty(r.lotBaseFor))
        {
            int st = GetLotStage(r.lotBaseFor);
            if (st < 0 || st == 4) return false;
        }
        if (!string.IsNullOrEmpty(r.vacantLotSignFor) && GetLotStage(r.vacantLotSignFor) != 0) return false;
        if (!string.IsNullOrEmpty(r.roadSectionOwner) && GetRoadStage(r.roadSectionOwner) < 4) return false;
        if (!string.IsNullOrEmpty(r.builtLotOwner) && GetLotStage(r.builtLotOwner) != 4) return false;
        if (r.builtLotAnyOf != null && r.builtLotAnyOf.Length > 0)
        {
            bool anyBuilt = false;
            for (int i = 0; i < r.builtLotAnyOf.Length; i++)
            {
                if (GetLotStage(r.builtLotAnyOf[i]) == 4)
                {
                    anyBuilt = true;
                    break;
                }
            }
            if (!anyBuilt) return false;
        }
        if (r.decorSideAnyOf != null && r.decorSideAnyOf.Length > 0)
        {
            bool anyUnlocked = false;
            for (int i = 0; i < r.decorSideAnyOf.Length; i++)
            {
                if (IsSideDecorUnlocked(r.decorSideAnyOf[i]))
                {
                    anyUnlocked = true;
                    break;
                }
            }
            if (!anyUnlocked) return false;
        }
        if (!string.IsNullOrEmpty(r.hideWhenRoadStarted) && GetRoadStage(r.hideWhenRoadStarted) >= 1) return false;
        if (!string.IsNullOrEmpty(r.hideWhenRoadBuilt) && GetRoadStage(r.hideWhenRoadBuilt) == 4) return false;
        if (!string.IsNullOrEmpty(r.hideWhenLotStarted) && GetLotStage(r.hideWhenLotStarted) >= 0) return false;
        if (!string.IsNullOrEmpty(r.hideWhenBuiltLot) && GetLotStage(r.hideWhenBuiltLot) == 4) return false;
        if (!string.IsNullOrEmpty(r.hideWhenAmenityId) && GetAmenityStage(r.hideWhenAmenityId) >= r.hideWhenAmenityStage) return false;
        return true;
    }

    private static void SetActiveSafe(GameObject go, bool active)
    {
        if (go != null && go.activeSelf != active)
        {
            go.SetActive(active);
        }
    }

    public void BuyTutorialCityHall()
    {
        if (_cityHallStage != -1 || _cash < 1000) return;
        _cash -= 1000;
        _shopOpen = false;
        _monologueLine = "";
        FocusWorldPoint(new Vector3(0.5f, 3.0f, 0.5f), 26f);
        StartTrackedCoroutine("cityHall", RunCityHallBuild());
    }

    private IEnumerator RunCityHallBuild()
    {
        RegisterTimer("cityHall", "City Hall", new Vector3(0.5f, 11.2f, 0.5f), 5.0f);
        _cityHallStage = 1;
        ApplyAllVisibility();
        yield return new WaitForSeconds(1.65f);
        _cityHallStage = 2;
        ApplyAllVisibility();
        yield return new WaitForSeconds(1.65f);
        _cityHallStage = 3;
        ApplyAllVisibility();
        yield return new WaitForSeconds(1.70f);
        _cityHallStage = 4;
        RemoveTimer("cityHall");
        if (_tutorialStep == 1)
        {
            _tutorialStep = 2;
            AwardXp(50);
            _monologueLine = "Look at that... the old hall is finally standing, and the courtyard grass grew in just like I hoped. Next, I need to add some benches out front so it actually feels welcoming.";
        }
        ApplyAllVisibility();
        _activeCoroutines.Remove("cityHall");
    }

    public void BuyTutorialBenches()
    {
        if (GetUpgrade("benches") || _cash < 500) return;
        _cash -= 500;
        _shopOpen = false;
        _upgrades["benches"] = true;
        if (_tutorialStep == 2)
        {
            _tutorialStep = 3;
            AwardXp(25);
            _monologueLine = "Benches are in. Now for the main loop around the square. Paying a paving crew is way out of my budget now, so I'm going to have to mix the concrete and lay every brick with my own two hands. It's going to take forever, but it's the only way.";
        }
        ApplyAllVisibility();
    }

    public void BuildInnerRoadYourself()
    {
        if (!IsInnerSquareRoadUnlocked() || GetRoadStage("road_square_loop") != 0) return;
        _shopOpen = false;
        _monologueLine = "";
        FocusWorldPoint(new Vector3(0f, 2.0f, -10f), 44f);
        StartTrackedCoroutine("road:road_square_loop", RunRoadBuild("road_square_loop", 15.0f));
    }

    public void BuyRoad(string roadId)
    {
        if (string.IsNullOrEmpty(roadId) || GetRoadStage(roadId) != 0) return;
        if (roadId == "road_square_loop")
        {
            if (!IsInnerSquareRoadUnlocked()) return;
            StartTrackedCoroutine("road:" + roadId, RunRoadBuild(roadId, 4.5f));
            return;
        }
        GetBoulevardUnlockProgress(roadId, out _, out _, out bool unlocked);
        if (!unlocked) return;
        if (GetCurrentLevelDef().level < RoadRequiredLevel) return;
        int price = GetNextBoulevardRoadPrice();
        if (_cash < price) return;
        _cash -= price;
        AwardXp(RoadXpReward);
        StartTrackedCoroutine("road:" + roadId, RunRoadBuild(roadId, 4.5f));
    }

    private IEnumerator RunRoadBuild(string roadId, float totalDuration)
    {
        string label = roadId == "road_square_loop" ? "Inner sq Road" : roadId;
        for (int i = 0; i < Boulevards.Length; i++)
        {
            if (Boulevards[i].roadId == roadId)
            {
                label = Boulevards[i].tabLabel;
                break;
            }
        }
        RegisterTimer("road:" + roadId, label, GetRoadTimerWorldPos(roadId), totalDuration);
        float stepTime = totalDuration / 3f;
        _roadStages[roadId] = 1;
        ApplyAllVisibility();
        yield return new WaitForSeconds(stepTime);
        _roadStages[roadId] = 2;
        ApplyAllVisibility();
        yield return new WaitForSeconds(stepTime);
        _roadStages[roadId] = 3;
        ApplyAllVisibility();
        yield return new WaitForSeconds(stepTime);
        _roadStages[roadId] = 4;
        RemoveTimer("road:" + roadId);
        if (roadId == "road_square_loop" && _tutorialStep == 3)
        {
            _tutorialStep = 4;
            AwardXp(50);
            _monologueLine = "My hands are completely blistered, but the road is finally paved. Now comes the hard part: getting people passing by on the highway to actually believe this place is real.";
        }
        ApplyAllVisibility();
        _activeCoroutines.Remove("road:" + roadId);
    }

    public void BuyLot(string lotId, string bundledAmenityId = null)
    {
        if (string.IsNullOrEmpty(lotId)) return;
        ShopItemDef item = FindShopItem(true, lotId);
        bool needsLot = GetLotStage(lotId) < 1;
        bool needsBundled = !string.IsNullOrEmpty(bundledAmenityId) && GetAmenityStage(bundledAmenityId) == 0;
        if (!needsLot && !needsBundled) return;

        if (item != null)
        {
            if (GetCurrentLevelDef().level < item.requiredLevel) return;
            if (_cash < item.price) return;
            _cash -= item.price;
            AwardXp(item.xpReward);
        }

        if (needsLot)
        {
            StartTrackedCoroutine("lot:" + lotId, RunLotBuild(lotId, item != null ? item.displayName : lotId));
        }
        if (needsBundled)
        {
            ShopItemDef amItem = FindShopItem(false, bundledAmenityId);
            StartTrackedCoroutine("amenity:" + bundledAmenityId, RunAmenityBuild(bundledAmenityId, amItem != null ? amItem.displayName : bundledAmenityId));
        }
    }

    private IEnumerator RunLotBuild(string lotId, string label)
    {
        if (TryGetLotCenter(lotId, out Vector3 c))
        {
            RegisterTimer("lot:" + lotId, label, new Vector3(c.x, 7.2f, c.z), 5.0f);
        }
        _lotStages[lotId] = 1;
        ApplyAllVisibility();
        yield return new WaitForSeconds(1.65f);
        _lotStages[lotId] = 2;
        ApplyAllVisibility();
        yield return new WaitForSeconds(1.65f);
        _lotStages[lotId] = 3;
        ApplyAllVisibility();
        yield return new WaitForSeconds(1.70f);
        _lotStages[lotId] = 4;
        RemoveTimer("lot:" + lotId);
        ApplyAllVisibility();
        _activeCoroutines.Remove("lot:" + lotId);
    }

    public void BuyAmenity(string amenityId, string bundledWithLotId = null)
    {
        if (string.IsNullOrEmpty(amenityId)) return;
        ShopItemDef item = FindShopItem(false, amenityId);
        bool needsAm = GetAmenityStage(amenityId) == 0;
        bool needsBundled = !string.IsNullOrEmpty(bundledWithLotId) && GetLotStage(bundledWithLotId) < 1;
        if (!needsAm && !needsBundled) return;

        if (item != null)
        {
            if (GetCurrentLevelDef().level < item.requiredLevel) return;
            if (_cash < item.price) return;
            _cash -= item.price;
            AwardXp(item.xpReward);
        }

        if (needsAm)
        {
            StartTrackedCoroutine("amenity:" + amenityId, RunAmenityBuild(amenityId, item != null ? item.displayName : amenityId));
        }
        if (needsBundled)
        {
            ShopItemDef lotItem = FindShopItem(true, bundledWithLotId);
            StartTrackedCoroutine("lot:" + bundledWithLotId, RunLotBuild(bundledWithLotId, lotItem != null ? lotItem.displayName : bundledWithLotId));
        }
    }

    private IEnumerator RunAmenityBuild(string amenityId, string label)
    {
        if (TryGetAmenityCenter(amenityId, out Vector3 c))
        {
            RegisterTimer("amenity:" + amenityId, label, new Vector3(c.x, 4.8f, c.z), 4.5f);
        }
        _amenityStages[amenityId] = 1;
        ApplyAllVisibility();
        yield return new WaitForSeconds(1.5f);
        _amenityStages[amenityId] = 2;
        ApplyAllVisibility();
        yield return new WaitForSeconds(1.5f);
        _amenityStages[amenityId] = 3;
        ApplyAllVisibility();
        yield return new WaitForSeconds(1.5f);
        _amenityStages[amenityId] = 4;
        RemoveTimer("amenity:" + amenityId);
        ApplyAllVisibility();
        _activeCoroutines.Remove("amenity:" + amenityId);
    }

    private void ReplaceVisitorAtSlot(int slotIdx)
    {
        if (slotIdx < 0 || slotIdx >= _activeVisitorIndices.Count || Visitors.Length == 0) return;
        int nextIdx = _visitorCursor % Visitors.Length;
        _visitorCursor++;
        for (int step = 0; step < Visitors.Length; step++)
        {
            int cand = (nextIdx + step) % Visitors.Length;
            if (!_activeVisitorIndices.Contains(cand))
            {
                nextIdx = cand;
                break;
            }
        }
        _activeVisitorIndices[slotIdx] = nextIdx;
    }

    private void RecordTouristClaimStep()
    {
        _touristClaimsCount++;
        _consecutiveTouristClaims++;
        if (_consecutiveTouristClaims >= 3)
        {
            _touristClaimCooldownEndTime = Time.time + 15.0f;
            _consecutiveTouristClaims = 0;
        }
    }

    public void ResolveVisitor(int slotIdx, bool gaslight)
    {
        if (Time.time < _touristClaimCooldownEndTime) return;
        if (slotIdx < 0 || slotIdx >= _activeVisitorIndices.Count) return;
        int visIdx = _activeVisitorIndices[slotIdx];
        if (visIdx < 0 || visIdx >= Visitors.Length) return;

        RecordTouristClaimStep();

        VisitorDef v = Visitors[visIdx];
        int builtLots = CountBuiltLots();
        bool hasProof = !string.IsNullOrEmpty(v.proofLotId) && GetLotStage(v.proofLotId) == 4;

        if (!gaslight)
        {
            int odds = ComputeProofOdds(v.baseProofOdds, hasProof);
            if (UnityEngine.Random.Range(0f, 100f) < odds)
            {
                int cashGain = hasProof ? v.baseProofCash + 85 : v.baseProofCash;
                int beliefGain = hasProof ? v.baseProofBelief + 3 : v.baseProofBelief;
                int baseXp = hasProof ? 42 : 28;
                _cash += cashGain;
                int xpGain = AwardXp(baseXp);
                _belief = Mathf.Min(100, _belief + beliefGain);
                _proofWins++;
                _lastOutcomeFailed = false;
                _lastOutcomeTitle = v.name + " (Proved)  +$" + cashGain + "  |  +" + beliefGain + "%  |  +" + xpGain + " XP";
                _lastOutcomeBody = v.proofReply;
            }
            else
            {
                int loss = _belief > 0 ? 1 : 0;
                int xpGain = AwardXp(6);
                _belief = Mathf.Max(0, _belief - 1);
                _lastOutcomeFailed = true;
                _lastOutcomeTitle = v.name + " (Town Blinked Out)  $0  |  -" + loss + "%  |  +" + xpGain + " XP";
                _lastOutcomeBody = v.proofFailReply;
            }
        }
        else
        {
            int odds = ComputeGaslightOdds(v.baseGaslightOdds);
            if (UnityEngine.Random.Range(0f, 100f) < odds)
            {
                int cashGain = v.baseGaslightCash + Mathf.Min(280, builtLots * 12);
                int beliefGain = v.baseGaslightBelief;
                _cash += cashGain;
                int xpGain = AwardXp(58);
                _belief = Mathf.Min(100, _belief + beliefGain);
                _gaslightWins++;
                _lastOutcomeFailed = false;
                _lastOutcomeTitle = v.name + " (Gaslit!)  +$" + cashGain.ToString("N0") + "  |  +" + beliefGain + "%  |  +" + xpGain + " XP";
                _lastOutcomeBody = v.gaslightSuccessReply;
            }
            else
            {
                int loss = Mathf.Min(4, _belief);
                int xpGain = AwardXp(8);
                _belief = Mathf.Max(0, _belief - 4);
                _lastOutcomeFailed = true;
                _lastOutcomeTitle = v.name + " (Caught Blinking)  $0  |  -" + loss + "%  |  +" + xpGain + " XP";
                _lastOutcomeBody = v.gaslightFailReply;
            }
        }

        ReplaceVisitorAtSlot(slotIdx);
    }

    public void IgnoreVisitor(int slotIdx)
    {
        if (Time.time < _touristClaimCooldownEndTime) return;
        if (slotIdx < 0 || slotIdx >= _activeVisitorIndices.Count) return;
        int visIdx = _activeVisitorIndices[slotIdx];
        if (visIdx < 0 || visIdx >= Visitors.Length) return;

        RecordTouristClaimStep();

        VisitorDef v = Visitors[visIdx];
        int dip = UnityEngine.Random.Range(1, 5);
        int loss = Mathf.Min(dip, _belief);
        int xpGain = AwardXp(6);
        _belief = Mathf.Max(0, _belief - dip);
        _lastOutcomeFailed = true;
        _lastOutcomeTitle = v.name + " (Claim Ignored)  $0  |  -" + loss + "%  |  +" + xpGain + " XP";
        _lastOutcomeBody = "You ignored " + v.name + ". Public belief dipped (-" + loss + "%).";
        ReplaceVisitorAtSlot(slotIdx);
    }

    public void RefreshVisitors()
    {
        if (Time.time < _touristClaimCooldownEndTime) return;
        if (Visitors.Length == 0) return;
        int start = _visitorCursor % Visitors.Length;
        _activeVisitorIndices.Clear();
        for (int i = 0; i < 3; i++)
        {
            _activeVisitorIndices.Add((start + i) % Visitors.Length);
        }
        _visitorCursor += 3;
    }

    public void RunCampaign(CampaignDef camp)
    {
        if (camp == null) return;
        if (camp.requiresCityHall && _cityHallStage < 4) return;
        if (camp.requiresInnerRoad && GetRoadStage("road_square_loop") < 4) return;
        if (camp.minBuiltLots > 0 && CountBuiltLots() < camp.minBuiltLots) return;
        if (GetCampaignCooldownRemaining(camp.id) > 0f) return;
        _campaignReadyTime[camp.id] = Time.time + camp.cooldownSec;

        if (!camp.isGaslight)
        {
            int odds = ComputeProofCampaignOdds(camp.baseOdds);
            if (UnityEngine.Random.Range(0f, 100f) < odds)
            {
                _cash += camp.cashReward;
                int xpGain = AwardXp(camp.xpReward);
                _belief = Mathf.Min(100, _belief + camp.beliefReward);
                _proofWins++;
                _lastOutcomeFailed = false;
                _lastOutcomeTitle = camp.title + "  +$" + camp.cashReward.ToString("N0") + "  |  +" + camp.beliefReward + "%  |  +" + xpGain + " XP";
                _lastOutcomeBody = camp.successLine;
            }
            else
            {
                int loss = _belief > 0 ? 1 : 0;
                int xpGain = AwardXp(6);
                _belief = Mathf.Max(0, _belief - 1);
                _lastOutcomeFailed = true;
                _lastOutcomeTitle = camp.title + " (Vanished)  $0  |  -" + loss + "%  |  +" + xpGain + " XP";
                _lastOutcomeBody = camp.failLine;
            }
        }
        else
        {
            int odds = ComputeGaslightOdds(camp.baseOdds);
            if (UnityEngine.Random.Range(0f, 100f) < odds)
            {
                _cash += camp.cashReward;
                int xpGain = AwardXp(camp.xpReward);
                _belief = Mathf.Min(100, _belief + camp.beliefReward);
                _gaslightWins++;
                _lastOutcomeFailed = false;
                _lastOutcomeTitle = camp.title + " (Jackpot!)  +$" + camp.cashReward.ToString("N0") + "  |  +" + camp.beliefReward + "%  |  +" + xpGain + " XP";
                _lastOutcomeBody = camp.successLine;
            }
            else
            {
                int loss = Mathf.Min(4, _belief);
                int xpGain = AwardXp(8);
                _belief = Mathf.Max(0, _belief - 4);
                _lastOutcomeFailed = true;
                _lastOutcomeTitle = camp.title + " (Backfired)  $0  |  -" + loss + "%  |  +" + xpGain + " XP";
                _lastOutcomeBody = camp.failLine;
            }
        }
    }

    private void StartTrackedCoroutine(string key, IEnumerator routine)
    {
        if (_activeCoroutines.TryGetValue(key, out Coroutine existing) && existing != null)
        {
            StopCoroutine(existing);
        }
        _activeCoroutines[key] = StartCoroutine(routine);
    }

    public void FocusWorldPoint(Vector3 worldPoint, float distance = 30f)
    {
        _orbitPivot = worldPoint;
        _camLookAt = worldPoint;
        Vector3 dir = new Vector3(0.62f, 0.56f, 0.62f).normalized;
        _camTargetPos = worldPoint + dir * Mathf.Clamp(distance, 12f, 160f);
        _camTransitionActive = true;
    }

    private bool IsPointerOverUI(Vector2 screenPos)
    {
        if (_ui == null) _ui = GetComponent<TownGameUI>();
        return _ui != null && _ui.IsPointerOverUI(screenPos);
    }

    private bool IsTextInputFocused()
    {
        if (_ui == null) _ui = GetComponent<TownGameUI>();
        return _ui != null && _ui.IsTextInputFocused;
    }

    private void Update()
    {
        if (_inMainMenu)
        {
            UpdateCameraTransitionOnly();
            return;
        }
        if (!IsTextInputFocused())
        {
            HandleHotkeys();
            UpdateCamera();
        }
        else
        {
            UpdateCameraTransitionOnly();
        }
    }

    private void HandleHotkeys()
    {
        bool toggleShop = false;
        bool toggleBoard = false;
        bool esc = false;
#if ENABLE_INPUT_SYSTEM
        Keyboard kb = Keyboard.current;
        if (kb != null)
        {
            toggleShop = kb.bKey.wasPressedThisFrame;
            toggleBoard = kb.tKey.wasPressedThisFrame;
            esc = kb.escapeKey.wasPressedThisFrame;
        }
#else
        toggleShop = Input.GetKeyDown(KeyCode.B);
        toggleBoard = Input.GetKeyDown(KeyCode.T);
        esc = Input.GetKeyDown(KeyCode.Escape);
#endif
        if (_tutorialStep != 0)
        {
            if (toggleShop) ToggleShop();
            if (toggleBoard) ToggleBoard();
        }
        if (esc)
        {
            if (_shopOpen) _shopOpen = false;
            else if (_boardOpen) SetBoardOpen(false);
            else _inMainMenu = true;
        }
    }

    private void UpdateCameraTransitionOnly()
    {
        Camera cam = Camera.main;
        if (cam == null || !_camTransitionActive) return;
        float t = 1f - Mathf.Exp(-6.5f * Time.deltaTime);
        cam.transform.position = Vector3.Lerp(cam.transform.position, _camTargetPos, t);
        Vector3 toLook = _camLookAt - cam.transform.position;
        if (toLook.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(toLook, Vector3.up);
            cam.transform.rotation = Quaternion.Slerp(cam.transform.rotation, targetRot, t);
        }
        if (Vector3.Distance(cam.transform.position, _camTargetPos) < 0.2f)
        {
            _camTransitionActive = false;
        }
    }

    private void UpdateCamera()
    {
        Camera cam = Camera.main;
        if (cam == null) return;

        if (enableCameraControls)
        {
            bool rightDown = false;
            bool rightHeld = false;
            Vector2 pointerPos = Vector2.zero;
            float scroll = 0f;
            float moveX = 0f;
            float moveZ = 0f;
#if ENABLE_INPUT_SYSTEM
            Mouse mouse = Mouse.current;
            if (mouse != null)
            {
                rightDown = mouse.rightButton.wasPressedThisFrame;
                rightHeld = mouse.rightButton.isPressed;
                pointerPos = mouse.position.ReadValue();
                scroll = Mathf.Clamp(mouse.scroll.ReadValue().y * 0.008f, -3f, 3f);
            }
            Keyboard kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) moveX -= 1f;
                if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) moveX += 1f;
                if (kb.sKey.isPressed || kb.downArrowKey.isPressed) moveZ -= 1f;
                if (kb.wKey.isPressed || kb.upArrowKey.isPressed) moveZ += 1f;
            }
#else
            rightDown = Input.GetMouseButtonDown(1);
            rightHeld = Input.GetMouseButton(1);
            pointerPos = Input.mousePosition;
            scroll = Mathf.Clamp(Input.mouseScrollDelta.y, -3f, 3f);
            moveX = Input.GetAxisRaw("Horizontal");
            moveZ = Input.GetAxisRaw("Vertical");
#endif
            bool overUI = IsPointerOverUI(pointerPos);
            if (rightDown && !overUI)
            {
                _isDraggingOrbit = true;
                _lastPointerPos = pointerPos;
                _camTransitionActive = false;
            }
            if (!rightHeld) _isDraggingOrbit = false;

            if (_isDraggingOrbit)
            {
                Vector2 delta = pointerPos - _lastPointerPos;
                _lastPointerPos = pointerPos;
                cam.transform.RotateAround(_orbitPivot, Vector3.up, delta.x * 0.25f);
                Vector3 beforePitchPos = cam.transform.position;
                Quaternion beforePitchRot = cam.transform.rotation;
                cam.transform.RotateAround(_orbitPivot, cam.transform.right, -delta.y * 0.22f);
                Vector3 afterOffset = cam.transform.position - _orbitPivot;
                float polarAngle = afterOffset.sqrMagnitude > 0.0001f ? Vector3.Angle(Vector3.up, afterOffset) : 45f;
                if (polarAngle < 12f || polarAngle > 82f || cam.transform.position.y < 3.5f)
                {
                    cam.transform.position = beforePitchPos;
                    cam.transform.rotation = beforePitchRot;
                }
                cam.transform.LookAt(_orbitPivot);
            }

            if (!overUI && Mathf.Abs(scroll) > 0.001f)
            {
                _camTransitionActive = false;
                Vector3 offset = cam.transform.position - _orbitPivot;
                if (offset.sqrMagnitude > 0.0001f)
                {
                    float dist = Mathf.Clamp(offset.magnitude * (1f - scroll * 0.12f), 8f, 240f);
                    cam.transform.position = _orbitPivot + offset.normalized * dist;
                }
            }

            if (Mathf.Abs(moveX) > 0.01f || Mathf.Abs(moveZ) > 0.01f)
            {
                _camTransitionActive = false;
                Vector3 fwd = Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up);
                Vector3 right = Vector3.ProjectOnPlane(cam.transform.right, Vector3.up);
                if (fwd.sqrMagnitude > 0.0001f) fwd.Normalize();
                if (right.sqrMagnitude > 0.0001f) right.Normalize();
                Vector3 pan = fwd * moveZ + right * moveX;
                if (pan.sqrMagnitude > 0.0001f)
                {
                    Vector3 shift = pan.normalized * (36f * Time.deltaTime);
                    cam.transform.position += shift;
                    _orbitPivot += shift;
                }
            }
        }

        UpdateCameraTransitionOnly();
    }
}
