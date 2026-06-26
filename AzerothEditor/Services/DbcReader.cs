using System.IO;
using System.Text;

namespace AzerothEditor.Services;

public class DbcHeader
{
    public uint Magic;
    public uint RecordCount;
    public uint FieldCount;
    public uint RecordSize;
    public uint StringBlockSize;
    
    public bool IsValid => Magic == 0x43424457; // 'WDBC'
}

public class DbcReader
{
    private readonly string _dbcPath;
    private DbcHeader _header = new();
    private byte[] _data = Array.Empty<byte>();
    private byte[] _stringBlock = Array.Empty<byte>();
    private int _dataStart;
    
    public DbcReader(string dbcPath)
    {
        _dbcPath = dbcPath;
    }
    
    public bool Load()
    {
        if (!File.Exists(_dbcPath))
            return false;
        
        try
        {
            using var fs = new FileStream(_dbcPath, FileMode.Open, FileAccess.Read);
            using var br = new BinaryReader(fs);
            
            _header.Magic = br.ReadUInt32();
            _header.RecordCount = br.ReadUInt32();
            _header.FieldCount = br.ReadUInt32();
            _header.RecordSize = br.ReadUInt32();
            _header.StringBlockSize = br.ReadUInt32();
            
            if (!_header.IsValid)
                return false;
            
            _dataStart = (int)fs.Position;
            _data = br.ReadBytes((int)(_header.RecordCount * _header.RecordSize));
            _stringBlock = br.ReadBytes((int)_header.StringBlockSize);
            
            return true;
        }
        catch
        {
            return false;
        }
    }
    
    public int RecordCount => (int)_header.RecordCount;
    public int FieldCount => (int)_header.FieldCount;
    
    public uint GetUInt32(int recordIndex, int fieldIndex)
    {
        if (recordIndex < 0 || recordIndex >= _header.RecordCount)
            return 0;
        if (fieldIndex < 0 || fieldIndex >= _header.FieldCount)
            return 0;
        
        int offset = recordIndex * (int)_header.RecordSize + fieldIndex * 4;
        if (offset + 4 > _data.Length)
            return 0;
        
        return BitConverter.ToUInt32(_data, offset);
    }
    
    public int GetInt32(int recordIndex, int fieldIndex)
    {
        if (recordIndex < 0 || recordIndex >= _header.RecordCount)
            return 0;
        if (fieldIndex < 0 || fieldIndex >= _header.FieldCount)
            return 0;
        
        int offset = recordIndex * (int)_header.RecordSize + fieldIndex * 4;
        if (offset + 4 > _data.Length)
            return 0;
        
        return BitConverter.ToInt32(_data, offset);
    }
    
    public float GetFloat(int recordIndex, int fieldIndex)
    {
        if (recordIndex < 0 || recordIndex >= _header.RecordCount)
            return 0;
        if (fieldIndex < 0 || fieldIndex >= _header.FieldCount)
            return 0;
        
        int offset = recordIndex * (int)_header.RecordSize + fieldIndex * 4;
        if (offset + 4 > _data.Length)
            return 0;
        
        return BitConverter.ToSingle(_data, offset);
    }
    
    public string GetString(int recordIndex, int fieldIndex)
    {
        if (recordIndex < 0 || recordIndex >= _header.RecordCount)
            return "";
        if (fieldIndex < 0 || fieldIndex >= _header.FieldCount)
            return "";
        
        int offset = recordIndex * (int)_header.RecordSize + fieldIndex * 4;
        if (offset + 4 > _data.Length)
            return "";
        
        int stringOffset = BitConverter.ToInt32(_data, offset);
        if (stringOffset < 0 || stringOffset >= _stringBlock.Length)
            return "";
        
        int end = stringOffset;
        while (end < _stringBlock.Length && _stringBlock[end] != 0)
            end++;
        
        if (end <= stringOffset)
            return "";
        
        return Encoding.UTF8.GetString(_stringBlock, stringOffset, end - stringOffset);
    }
    
    public string GetLocalizedString(int recordIndex, int fieldIndex, int localeIndex = 0)
    {
        int actualFieldIndex = fieldIndex + localeIndex;
        return GetString(recordIndex, actualFieldIndex);
    }
}

public static class DbcStore
{
    private static string? _dbcPath;
    private static bool _loaded = false;
    
    public static Dictionary<uint, SpellDbcEntry> Spells { get; } = new();
    public static Dictionary<uint, AreaDbcEntry> Areas { get; } = new();
    public static Dictionary<uint, ItemDbcEntry> Items { get; } = new();
    public static Dictionary<uint, EmoteDbcEntry> Emotes { get; } = new();
    public static Dictionary<uint, MapDbcEntry> Maps { get; } = new();
    public static Dictionary<uint, FactionDbcEntry> Factions { get; } = new();
    public static Dictionary<uint, SkillLineEntry> SkillLines { get; } = new();
    public static Dictionary<uint, AchievementEntry> Achievements { get; } = new();
    public static Dictionary<uint, QuestInfoEntry> QuestInfo { get; } = new();
    
    public static bool IsLoaded => _loaded;
    
    public static void SetDbcPath(string path)
    {
        _dbcPath = path;
    }
    
    public static void LoadAll()
    {
        if (string.IsNullOrEmpty(_dbcPath) || !Directory.Exists(_dbcPath))
        {
            System.Diagnostics.Debug.WriteLine($"DBC path not found: {_dbcPath}");
            return;
        }
        
        LoadSpells();
        LoadAreas();
        LoadItems();
        LoadEmotes();
        LoadMaps();
        LoadFactions();
        LoadSkillLines();
        LoadAchievements();
        LoadQuestInfo();
        
        _loaded = true;
        System.Diagnostics.Debug.WriteLine($"DBC loaded: {Spells.Count} spells, {Areas.Count} areas, {Items.Count} items");
    }
    
    private static void LoadSpells()
    {
        var path = Path.Combine(_dbcPath!, "Spell.dbc");
        if (!File.Exists(path)) return;
        
        var reader = new DbcReader(path);
        if (!reader.Load()) return;
        
        Spells.Clear();
        for (int i = 0; i < reader.RecordCount; i++)
        {
            var entry = new SpellDbcEntry
            {
                Id = reader.GetUInt32(i, 0),
                Category = reader.GetUInt32(i, 1),
                Dispel = reader.GetUInt32(i, 2),
                Mechanic = reader.GetUInt32(i, 3),
                Attributes = reader.GetUInt32(i, 4),
                AttributesEx = reader.GetUInt32(i, 5),
                AttributesEx2 = reader.GetUInt32(i, 6),
                AttributesEx3 = reader.GetUInt32(i, 7),
                AttributesEx4 = reader.GetUInt32(i, 8),
                AttributesEx5 = reader.GetUInt32(i, 9),
                AttributesEx6 = reader.GetUInt32(i, 10),
                AttributesEx7 = reader.GetUInt32(i, 11),
                ShapeshiftMask = reader.GetUInt32(i, 12),
                ShapeshiftExclude = reader.GetUInt32(i, 13),
                Targets = reader.GetUInt32(i, 14),
                TargetCreatureType = reader.GetUInt32(i, 15),
                RequiresSpellFocus = reader.GetUInt32(i, 16),
                FacingCasterFlags = reader.GetUInt32(i, 17),
                CasterAuraState = reader.GetUInt32(i, 18),
                TargetAuraState = reader.GetUInt32(i, 19),
                ExcludeCasterAuraState = reader.GetUInt32(i, 20),
                ExcludeTargetAuraState = reader.GetUInt32(i, 21),
                CasterAuraSpell = reader.GetUInt32(i, 22),
                TargetAuraSpell = reader.GetUInt32(i, 23),
                ExcludeCasterAuraSpell = reader.GetUInt32(i, 24),
                ExcludeTargetAuraSpell = reader.GetUInt32(i, 25),
                CastingTimeIndex = reader.GetUInt32(i, 26),
                RecoveryTime = reader.GetUInt32(i, 27),
                CategoryRecoveryTime = reader.GetUInt32(i, 28),
                InterruptFlags = reader.GetUInt32(i, 29),
                AuraInterruptFlags = reader.GetUInt32(i, 30),
                ChannelInterruptFlags = reader.GetUInt32(i, 31),
                ProcTypeMask = reader.GetUInt32(i, 32),
                ProcChance = reader.GetUInt32(i, 33),
                ProcCharges = reader.GetUInt32(i, 34),
                MaxLevel = reader.GetUInt32(i, 35),
                BaseLevel = reader.GetUInt32(i, 36),
                SpellLevel = reader.GetUInt32(i, 37),
                DurationIndex = reader.GetUInt32(i, 38),
                PowerType = reader.GetUInt32(i, 39),
                ManaCost = reader.GetUInt32(i, 40),
                ManaCostPerlevel = reader.GetUInt32(i, 41),
                ManaPerSecond = reader.GetUInt32(i, 42),
                ManaPerSecondPerLevel = reader.GetUInt32(i, 43),
                RangeIndex = reader.GetUInt32(i, 44),
                Speed = reader.GetFloat(i, 45),
                StackAmount = reader.GetUInt32(i, 46),
                Totem = new uint[] { reader.GetUInt32(i, 47), reader.GetUInt32(i, 48) },
                Reagent = new int[] { reader.GetInt32(i, 49), reader.GetInt32(i, 50), reader.GetInt32(i, 51), 
                    reader.GetInt32(i, 52), reader.GetInt32(i, 53), reader.GetInt32(i, 54), 
                    reader.GetInt32(i, 55), reader.GetInt32(i, 56) },
                ReagentCount = new int[] { reader.GetInt32(i, 57), reader.GetInt32(i, 58), reader.GetInt32(i, 59),
                    reader.GetInt32(i, 60), reader.GetInt32(i, 61), reader.GetInt32(i, 62),
                    reader.GetInt32(i, 63), reader.GetInt32(i, 64) },
                EquippedItemClass = reader.GetInt32(i, 65),
                EquippedItemSubClassMask = reader.GetInt32(i, 66),
                EquippedItemInventoryTypeMask = reader.GetInt32(i, 67),
                Effect = new uint[] { reader.GetUInt32(i, 68), reader.GetUInt32(i, 69), reader.GetUInt32(i, 70) },
                EffectDieSides = new int[] { reader.GetInt32(i, 71), reader.GetInt32(i, 72), reader.GetInt32(i, 73) },
                EffectBaseDice = new uint[] { reader.GetUInt32(i, 74), reader.GetUInt32(i, 75), reader.GetUInt32(i, 76) },
                EffectDicePerLevel = new float[] { reader.GetFloat(i, 77), reader.GetFloat(i, 78), reader.GetFloat(i, 79) },
                EffectRealPointsPerLevel = new float[] { reader.GetFloat(i, 80), reader.GetFloat(i, 81), reader.GetFloat(i, 82) },
                EffectBasePoints = new int[] { reader.GetInt32(i, 83), reader.GetInt32(i, 84), reader.GetInt32(i, 85) },
                EffectMechanic = new uint[] { reader.GetUInt32(i, 86), reader.GetUInt32(i, 87), reader.GetUInt32(i, 88) },
                EffectImplicitTargetA = new uint[] { reader.GetUInt32(i, 89), reader.GetUInt32(i, 90), reader.GetUInt32(i, 91) },
                EffectImplicitTargetB = new uint[] { reader.GetUInt32(i, 92), reader.GetUInt32(i, 93), reader.GetUInt32(i, 94) },
                EffectRadiusIndex = new uint[] { reader.GetUInt32(i, 95), reader.GetUInt32(i, 96), reader.GetUInt32(i, 97) },
                EffectApplyAuraName = new uint[] { reader.GetUInt32(i, 98), reader.GetUInt32(i, 99), reader.GetUInt32(i, 100) },
                EffectAmplitude = new uint[] { reader.GetUInt32(i, 101), reader.GetUInt32(i, 102), reader.GetUInt32(i, 103) },
                EffectMultipleValue = new float[] { reader.GetFloat(i, 104), reader.GetFloat(i, 105), reader.GetFloat(i, 106) },
                EffectChainTarget = new uint[] { reader.GetUInt32(i, 107), reader.GetUInt32(i, 108), reader.GetUInt32(i, 109) },
                EffectItemType = new uint[] { reader.GetUInt32(i, 110), reader.GetUInt32(i, 111), reader.GetUInt32(i, 112) },
                EffectMiscValue = new int[] { reader.GetInt32(i, 113), reader.GetInt32(i, 114), reader.GetInt32(i, 115) },
                EffectMiscValueB = new int[] { reader.GetInt32(i, 116), reader.GetInt32(i, 117), reader.GetInt32(i, 118) },
                EffectTriggerSpell = new uint[] { reader.GetUInt32(i, 119), reader.GetUInt32(i, 120), reader.GetUInt32(i, 121) },
                EffectPointsPerCombo = new float[] { reader.GetFloat(i, 122), reader.GetFloat(i, 123), reader.GetFloat(i, 124) },
                EffectSpellClassMaskA = new uint[] { reader.GetUInt32(i, 125), reader.GetUInt32(i, 126), reader.GetUInt32(i, 127) },
                EffectSpellClassMaskB = new uint[] { reader.GetUInt32(i, 128), reader.GetUInt32(i, 129), reader.GetUInt32(i, 130) },
                EffectSpellClassMaskC = new uint[] { reader.GetUInt32(i, 131), reader.GetUInt32(i, 132), reader.GetUInt32(i, 133) },
                SpellVisual = new uint[] { reader.GetUInt32(i, 134), reader.GetUInt32(i, 135) },
                SpellIconID = reader.GetUInt32(i, 136),
                ActiveIconID = reader.GetUInt32(i, 137),
                SpellPriority = reader.GetUInt32(i, 138),
                Name = reader.GetString(i, 140),
                NameCn = reader.GetString(i, 140),
                Rank = reader.GetLocalizedString(i, 147, 0),
                Description = reader.GetLocalizedString(i, 155, 0),
                ToolTip = reader.GetLocalizedString(i, 163, 0),
                ManaCostPercentage = reader.GetUInt32(i, 171),
                StartRecoveryCategory = reader.GetUInt32(i, 172),
                StartRecoveryTime = reader.GetUInt32(i, 173),
                MaxTargetLevel = reader.GetUInt32(i, 174),
                SpellFamilyName = reader.GetUInt32(i, 175),
                SpellFamilyFlags = new uint[] { reader.GetUInt32(i, 176), reader.GetUInt32(i, 177), reader.GetUInt32(i, 178) },
                MaxAffectedTargets = reader.GetUInt32(i, 179),
                DmgClass = reader.GetUInt32(i, 180),
                PreventionType = reader.GetUInt32(i, 181),
                StanceBarOrder = reader.GetInt32(i, 182),
                DmgMultiplier = new float[] { reader.GetFloat(i, 183), reader.GetFloat(i, 184), reader.GetFloat(i, 185) },
                MinFactionId = reader.GetUInt32(i, 186),
                MinReputation = reader.GetUInt32(i, 187),
                RequiredAuraVision = reader.GetUInt32(i, 188),
                TotemCategory = new uint[] { reader.GetUInt32(i, 189), reader.GetUInt32(i, 190) },
                AreaGroupId = reader.GetInt32(i, 191),
                SchoolMask = reader.GetUInt32(i, 192),
                RuneCostID = reader.GetUInt32(i, 193),
                PowerDisplayId = reader.GetUInt32(i, 194),
                EffectBonusMultiplier = new float[] { reader.GetFloat(i, 195), reader.GetFloat(i, 196), reader.GetFloat(i, 197) },
                SpellDescriptionVariable = reader.GetUInt32(i, 198),
                SpellDifficultyId = reader.GetUInt32(i, 199)
            };
            
            if (!Spells.ContainsKey(entry.Id))
                Spells[entry.Id] = entry;
        }
    }
    
    private static void LoadAreas()
    {
        var path = Path.Combine(_dbcPath!, "AreaTable.dbc");
        if (!File.Exists(path)) return;
        
        var reader = new DbcReader(path);
        if (!reader.Load()) return;
        
        Areas.Clear();
        for (int i = 0; i < reader.RecordCount; i++)
        {
            var entry = new AreaDbcEntry
            {
                Id = reader.GetUInt32(i, 0),
                MapId = reader.GetUInt32(i, 1),
                ZoneId = reader.GetUInt32(i, 2),
                ExploreFlag = reader.GetUInt32(i, 3),
                Flags = reader.GetUInt32(i, 4),
                AreaLevel = reader.GetUInt32(i, 5),
                Name = reader.GetLocalizedString(i, 6, 0),
                NameCn = reader.GetLocalizedString(i, 6, 4)
            };
            
            if (!Areas.ContainsKey(entry.Id))
                Areas[entry.Id] = entry;
        }
    }
    
    private static void LoadItems()
    {
        var path = Path.Combine(_dbcPath!, "Item.dbc");
        if (!File.Exists(path)) return;
        
        var reader = new DbcReader(path);
        if (!reader.Load()) return;
        
        Items.Clear();
        for (int i = 0; i < reader.RecordCount; i++)
        {
            var entry = new ItemDbcEntry
            {
                Id = reader.GetUInt32(i, 0),
                ClassId = reader.GetUInt32(i, 1),
                SubClassId = reader.GetUInt32(i, 2),
                Name = reader.GetLocalizedString(i, 4, 0),
                NameCn = reader.GetLocalizedString(i, 4, 4),
                DisplayId = reader.GetUInt32(i, 12),
                Quality = reader.GetUInt32(i, 13),
                Flags = reader.GetUInt32(i, 14),
                BuyPrice = reader.GetUInt32(i, 17),
                SellPrice = reader.GetUInt32(i, 18),
                InventoryType = reader.GetUInt32(i, 19),
                AllowableClass = reader.GetInt32(i, 20),
                AllowableRace = reader.GetInt32(i, 21),
                ItemLevel = reader.GetUInt32(i, 22),
                RequiredLevel = reader.GetUInt32(i, 23)
            };
            
            if (!Items.ContainsKey(entry.Id))
                Items[entry.Id] = entry;
        }
    }
    
    private static void LoadEmotes()
    {
        var path = Path.Combine(_dbcPath!, "Emotes.dbc");
        if (!File.Exists(path)) return;
        
        var reader = new DbcReader(path);
        if (!reader.Load()) return;
        
        Emotes.Clear();
        for (int i = 0; i < reader.RecordCount; i++)
        {
            var entry = new EmoteDbcEntry
            {
                Id = reader.GetUInt32(i, 0),
                Name = reader.GetString(i, 1)
            };
            
            if (!Emotes.ContainsKey(entry.Id))
                Emotes[entry.Id] = entry;
        }
    }
    
    private static void LoadMaps()
    {
        var path = Path.Combine(_dbcPath!, "Map.dbc");
        if (!File.Exists(path)) return;
        
        var reader = new DbcReader(path);
        if (!reader.Load()) return;
        
        Maps.Clear();
        for (int i = 0; i < reader.RecordCount; i++)
        {
            var entry = new MapDbcEntry
            {
                Id = reader.GetUInt32(i, 0),
                MapType = reader.GetUInt32(i, 1),
                Name = reader.GetLocalizedString(i, 4, 0),
                NameCn = reader.GetLocalizedString(i, 4, 4)
            };
            
            if (!Maps.ContainsKey(entry.Id))
                Maps[entry.Id] = entry;
        }
    }
    
    private static void LoadFactions()
    {
        var path = Path.Combine(_dbcPath!, "Faction.dbc");
        if (!File.Exists(path)) return;
        
        var reader = new DbcReader(path);
        if (!reader.Load()) return;
        
        Factions.Clear();
        for (int i = 0; i < reader.RecordCount; i++)
        {
            var entry = new FactionDbcEntry
            {
                Id = reader.GetUInt32(i, 0),
                ReputationIndex = reader.GetInt32(i, 1),
                Name = reader.GetLocalizedString(i, 18, 0),
                NameCn = reader.GetLocalizedString(i, 18, 4)
            };
            
            if (!Factions.ContainsKey(entry.Id))
                Factions[entry.Id] = entry;
        }
    }
    
    private static void LoadSkillLines()
    {
        var path = Path.Combine(_dbcPath!, "SkillLine.dbc");
        if (!File.Exists(path)) return;
        
        var reader = new DbcReader(path);
        if (!reader.Load()) return;
        
        SkillLines.Clear();
        for (int i = 0; i < reader.RecordCount; i++)
        {
            var entry = new SkillLineEntry
            {
                Id = reader.GetUInt32(i, 0),
                Category = reader.GetUInt32(i, 1),
                Name = reader.GetLocalizedString(i, 2, 0),
                NameCn = reader.GetLocalizedString(i, 2, 4)
            };
            
            if (!SkillLines.ContainsKey(entry.Id))
                SkillLines[entry.Id] = entry;
        }
    }
    
    private static void LoadAchievements()
    {
        var path = Path.Combine(_dbcPath!, "Achievement.dbc");
        if (!File.Exists(path)) return;
        
        var reader = new DbcReader(path);
        if (!reader.Load()) return;
        
        Achievements.Clear();
        for (int i = 0; i < reader.RecordCount; i++)
        {
            var entry = new AchievementEntry
            {
                Id = reader.GetUInt32(i, 0),
                Category = reader.GetInt32(i, 1),
                Name = reader.GetLocalizedString(i, 4, 0),
                NameCn = reader.GetLocalizedString(i, 4, 4),
                Description = reader.GetLocalizedString(i, 12, 0)
            };
            
            if (!Achievements.ContainsKey(entry.Id))
                Achievements[entry.Id] = entry;
        }
    }
    
    private static void LoadQuestInfo()
    {
        var path = Path.Combine(_dbcPath!, "QuestInfo.dbc");
        if (!File.Exists(path)) return;
        
        var reader = new DbcReader(path);
        if (!reader.Load()) return;
        
        QuestInfo.Clear();
        for (int i = 0; i < reader.RecordCount; i++)
        {
            var entry = new QuestInfoEntry
            {
                Id = reader.GetUInt32(i, 0),
                Name = reader.GetLocalizedString(i, 1, 0),
                NameCn = reader.GetLocalizedString(i, 1, 4)
            };
            
            if (!QuestInfo.ContainsKey(entry.Id))
                QuestInfo[entry.Id] = entry;
        }
    }
    
    public static SpellDbcEntry? GetSpell(uint id)
    {
        return Spells.TryGetValue(id, out var entry) ? entry : null;
    }
    
    public static AreaDbcEntry? GetArea(uint id)
    {
        return Areas.TryGetValue(id, out var entry) ? entry : null;
    }
    
    public static ItemDbcEntry? GetItem(uint id)
    {
        return Items.TryGetValue(id, out var entry) ? entry : null;
    }
    
    public static EmoteDbcEntry? GetEmote(uint id)
    {
        return Emotes.TryGetValue(id, out var entry) ? entry : null;
    }
    
    public static MapDbcEntry? GetMap(uint id)
    {
        return Maps.TryGetValue(id, out var entry) ? entry : null;
    }
    
    public static FactionDbcEntry? GetFaction(uint id)
    {
        return Factions.TryGetValue(id, out var entry) ? entry : null;
    }
    
    public static SkillLineEntry? GetSkillLine(uint id)
    {
        return SkillLines.TryGetValue(id, out var entry) ? entry : null;
    }
    
    public static AchievementEntry? GetAchievement(uint id)
    {
        return Achievements.TryGetValue(id, out var entry) ? entry : null;
    }
}

public class SpellDbcEntry
{
    public uint Id { get; set; }
    public uint Category { get; set; }
    public uint Dispel { get; set; }
    public uint Mechanic { get; set; }
    public uint Attributes { get; set; }
    public uint AttributesEx { get; set; }
    public uint AttributesEx2 { get; set; }
    public uint AttributesEx3 { get; set; }
    public uint AttributesEx4 { get; set; }
    public uint AttributesEx5 { get; set; }
    public uint AttributesEx6 { get; set; }
    public uint AttributesEx7 { get; set; }
    public uint ShapeshiftMask { get; set; }
    public uint ShapeshiftExclude { get; set; }
    public uint Targets { get; set; }
    public uint TargetCreatureType { get; set; }
    public uint RequiresSpellFocus { get; set; }
    public uint FacingCasterFlags { get; set; }
    public uint CasterAuraState { get; set; }
    public uint TargetAuraState { get; set; }
    public uint ExcludeCasterAuraState { get; set; }
    public uint ExcludeTargetAuraState { get; set; }
    public uint CasterAuraSpell { get; set; }
    public uint TargetAuraSpell { get; set; }
    public uint ExcludeCasterAuraSpell { get; set; }
    public uint ExcludeTargetAuraSpell { get; set; }
    public uint CastingTimeIndex { get; set; }
    public uint RecoveryTime { get; set; }
    public uint CategoryRecoveryTime { get; set; }
    public uint InterruptFlags { get; set; }
    public uint AuraInterruptFlags { get; set; }
    public uint ChannelInterruptFlags { get; set; }
    public uint ProcTypeMask { get; set; }
    public uint ProcChance { get; set; }
    public uint ProcCharges { get; set; }
    public uint MaxLevel { get; set; }
    public uint BaseLevel { get; set; }
    public uint SpellLevel { get; set; }
    public uint DurationIndex { get; set; }
    public uint PowerType { get; set; }
    public uint ManaCost { get; set; }
    public uint ManaCostPerlevel { get; set; }
    public uint ManaPerSecond { get; set; }
    public uint ManaPerSecondPerLevel { get; set; }
    public uint RangeIndex { get; set; }
    public float Speed { get; set; }
    public uint StackAmount { get; set; }
    public uint[] Totem { get; set; } = Array.Empty<uint>();
    public int[] Reagent { get; set; } = Array.Empty<int>();
    public int[] ReagentCount { get; set; } = Array.Empty<int>();
    public int EquippedItemClass { get; set; }
    public int EquippedItemSubClassMask { get; set; }
    public int EquippedItemInventoryTypeMask { get; set; }
    public uint[] Effect { get; set; } = Array.Empty<uint>();
    public int[] EffectDieSides { get; set; } = Array.Empty<int>();
    public uint[] EffectBaseDice { get; set; } = Array.Empty<uint>();
    public float[] EffectDicePerLevel { get; set; } = Array.Empty<float>();
    public float[] EffectRealPointsPerLevel { get; set; } = Array.Empty<float>();
    public int[] EffectBasePoints { get; set; } = Array.Empty<int>();
    public uint[] EffectMechanic { get; set; } = Array.Empty<uint>();
    public uint[] EffectImplicitTargetA { get; set; } = Array.Empty<uint>();
    public uint[] EffectImplicitTargetB { get; set; } = Array.Empty<uint>();
    public uint[] EffectRadiusIndex { get; set; } = Array.Empty<uint>();
    public uint[] EffectApplyAuraName { get; set; } = Array.Empty<uint>();
    public uint[] EffectAmplitude { get; set; } = Array.Empty<uint>();
    public float[] EffectMultipleValue { get; set; } = Array.Empty<float>();
    public uint[] EffectChainTarget { get; set; } = Array.Empty<uint>();
    public uint[] EffectItemType { get; set; } = Array.Empty<uint>();
    public int[] EffectMiscValue { get; set; } = Array.Empty<int>();
    public int[] EffectMiscValueB { get; set; } = Array.Empty<int>();
    public uint[] EffectTriggerSpell { get; set; } = Array.Empty<uint>();
    public float[] EffectPointsPerCombo { get; set; } = Array.Empty<float>();
    public uint[] EffectSpellClassMaskA { get; set; } = Array.Empty<uint>();
    public uint[] EffectSpellClassMaskB { get; set; } = Array.Empty<uint>();
    public uint[] EffectSpellClassMaskC { get; set; } = Array.Empty<uint>();
    public uint[] SpellVisual { get; set; } = Array.Empty<uint>();
    public uint SpellIconID { get; set; }
    public uint ActiveIconID { get; set; }
    public uint SpellPriority { get; set; }
    public string Name { get; set; } = "";
    public string NameCn { get; set; } = "";
    public string Rank { get; set; } = "";
    public string Description { get; set; } = "";
    public string ToolTip { get; set; } = "";
    public uint ManaCostPercentage { get; set; }
    public uint StartRecoveryCategory { get; set; }
    public uint StartRecoveryTime { get; set; }
    public uint MaxTargetLevel { get; set; }
    public uint SpellFamilyName { get; set; }
    public uint[] SpellFamilyFlags { get; set; } = Array.Empty<uint>();
    public uint MaxAffectedTargets { get; set; }
    public uint DmgClass { get; set; }
    public uint PreventionType { get; set; }
    public int StanceBarOrder { get; set; }
    public float[] DmgMultiplier { get; set; } = Array.Empty<float>();
    public uint MinFactionId { get; set; }
    public uint MinReputation { get; set; }
    public uint RequiredAuraVision { get; set; }
    public uint[] TotemCategory { get; set; } = Array.Empty<uint>();
    public int AreaGroupId { get; set; }
    public uint SchoolMask { get; set; }
    public uint RuneCostID { get; set; }
    public uint PowerDisplayId { get; set; }
    public float[] EffectBonusMultiplier { get; set; } = Array.Empty<float>();
    public uint SpellDescriptionVariable { get; set; }
    public uint SpellDifficultyId { get; set; }
    
    public string DisplayName => !string.IsNullOrEmpty(NameCn) ? NameCn : Name;
}

public class AreaDbcEntry
{
    public uint Id { get; set; }
    public uint MapId { get; set; }
    public uint ZoneId { get; set; }
    public uint ExploreFlag { get; set; }
    public uint Flags { get; set; }
    public uint AreaLevel { get; set; }
    public string Name { get; set; } = "";
    public string NameCn { get; set; } = "";
    
    public string DisplayName => !string.IsNullOrEmpty(NameCn) ? NameCn : Name;
}

public class ItemDbcEntry
{
    public uint Id { get; set; }
    public uint ClassId { get; set; }
    public uint SubClassId { get; set; }
    public string Name { get; set; } = "";
    public string NameCn { get; set; } = "";
    public uint DisplayId { get; set; }
    public uint Quality { get; set; }
    public uint Flags { get; set; }
    public uint BuyPrice { get; set; }
    public uint SellPrice { get; set; }
    public uint InventoryType { get; set; }
    public int AllowableClass { get; set; }
    public int AllowableRace { get; set; }
    public uint ItemLevel { get; set; }
    public uint RequiredLevel { get; set; }
    
    public string DisplayName => !string.IsNullOrEmpty(NameCn) ? NameCn : Name;
}

public class EmoteDbcEntry
{
    public uint Id { get; set; }
    public string Name { get; set; } = "";
}

public class MapDbcEntry
{
    public uint Id { get; set; }
    public uint MapType { get; set; }
    public string Name { get; set; } = "";
    public string NameCn { get; set; } = "";
    
    public string DisplayName => !string.IsNullOrEmpty(NameCn) ? NameCn : Name;
}

public class FactionDbcEntry
{
    public uint Id { get; set; }
    public int ReputationIndex { get; set; }
    public string Name { get; set; } = "";
    public string NameCn { get; set; } = "";
    
    public string DisplayName => !string.IsNullOrEmpty(NameCn) ? NameCn : Name;
}

public class SkillLineEntry
{
    public uint Id { get; set; }
    public uint Category { get; set; }
    public string Name { get; set; } = "";
    public string NameCn { get; set; } = "";
    
    public string DisplayName => !string.IsNullOrEmpty(NameCn) ? NameCn : Name;
}

public class AchievementEntry
{
    public uint Id { get; set; }
    public int Category { get; set; }
    public string Name { get; set; } = "";
    public string NameCn { get; set; } = "";
    public string Description { get; set; } = "";
    
    public string DisplayName => !string.IsNullOrEmpty(NameCn) ? NameCn : Name;
}

public class QuestInfoEntry
{
    public uint Id { get; set; }
    public string Name { get; set; } = "";
    public string NameCn { get; set; } = "";
    
    public string DisplayName => !string.IsNullOrEmpty(NameCn) ? NameCn : Name;
}
