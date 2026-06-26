using System.Collections.ObjectModel;
using AzerothEditor.Models;

namespace AzerothEditor.Services;

public class GameDataItem
{
    public uint Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string NameCn { get; set; } = string.Empty;
    public string? Extra { get; set; }
    public string? Icon { get; set; }
}

public class SpellEntry
{
    public uint Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string NameCn { get; set; } = string.Empty;
    public string Aura { get; set; } = string.Empty;
    public string Targets { get; set; } = string.Empty;
    public int School { get; set; }
    public int Category { get; set; }
}

public class CreatureEntry
{
    public uint Entry { get; set; }
    public string Name { get; set; } = string.Empty;
    public string NameCn { get; set; } = string.Empty;
    public int LevelMin { get; set; }
    public int LevelMax { get; set; }
    public uint Faction { get; set; }
}

public class ItemEntry
{
    public uint Entry { get; set; }
    public string Name { get; set; } = string.Empty;
    public string NameCn { get; set; } = string.Empty;
    public int Quality { get; set; }
    public int ItemLevel { get; set; }
    public int RequiredLevel { get; set; }
}

public class QuestEntry
{
    public uint Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string TitleCn { get; set; } = string.Empty;
    public int Level { get; set; }
    public int MinLevel { get; set; }
}

public class AreaEntry
{
    public uint Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string NameCn { get; set; } = string.Empty;
    public int AreaType { get; set; }
    public int MapId { get; set; }
}

public class CreatureTextEntry
{
    public uint CreatureId { get; set; }
    public uint GroupId { get; set; }
    public uint Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public string TextCn { get; set; } = string.Empty;
    public int Type { get; set; }
    public int Language { get; set; }
    public float Probability { get; set; }
    public int Emote { get; set; }
    public int Duration { get; set; }
    public int Sound { get; set; }
    public uint BroadcastTextId { get; set; }
}

public class BroadcastTextEntry
{
    public uint Id { get; set; }
    public string Text { get; set; } = string.Empty;
    public string TextCn { get; set; } = string.Empty;
    public int Language { get; set; }
    public int Emote { get; set; }
    public int Emote2 { get; set; }
    public int Emote3 { get; set; }
    public int Emote4 { get; set; }
    public int Emote5 { get; set; }
    public uint Sound { get; set; }
    public uint Sound2 { get; set; }
}

public class GameDataService
{
    private static GameDataService? _instance;
    public static GameDataService Instance => _instance ??= new GameDataService();

    public ObservableCollection<SpellEntry> Spells { get; } = new();
    public ObservableCollection<CreatureEntry> Creatures { get; } = new();
    public ObservableCollection<ItemEntry> Items { get; } = new();
    public ObservableCollection<QuestEntry> Quests { get; } = new();
    public ObservableCollection<AreaEntry> Areas { get; } = new();
    public Dictionary<uint, List<CreatureTextEntry>> CreatureTexts { get; } = new();
    public Dictionary<uint, BroadcastTextEntry> BroadcastTexts { get; } = new();

    public bool IsSpellsLoaded => Spells.Count > 0;
    public bool IsCreaturesLoaded => Creatures.Count > 0;
    public bool IsItemsLoaded => Items.Count > 0;
    public bool IsQuestsLoaded => Quests.Count > 0;
    public bool IsAreasLoaded => Areas.Count > 0;

    public async Task LoadSpellsAsync()
    {
        if (!DatabaseService.IsConnected) return;

        try
        {
            var dt = await DatabaseService.ExecuteQueryAsync(@"
                SELECT ID, Name_Lang_enUS, Name_Lang_deDE
                FROM spell_dbc
                WHERE ID IS NOT NULL
                ORDER BY ID
            ");

            Spells.Clear();
            foreach (System.Data.DataRow row in dt.Rows)
            {
                var spell = new SpellEntry
                {
                    Id = Convert.ToUInt32(row["ID"]),
                    Name = row["Name_Lang_enUS"]?.ToString() ?? "",
                    NameCn = row["Name_Lang_deDE"]?.ToString() ?? "",
                    Aura = "",
                    Targets = "",
                    School = 0,
                    Category = 0
                };
                Spells.Add(spell);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"LoadSpellsAsync error: {ex.Message}");
        }
    }

    public async Task LoadCreaturesAsync()
    {
        if (!DatabaseService.IsConnected) return;

        try
        {
            var dt = await DatabaseService.ExecuteQueryAsync(@"
                SELECT ct.entry, ct.name, ctl.Name as NameCn, ct.minlevel, ct.maxlevel, ct.faction
                FROM creature_template ct
                LEFT JOIN creature_template_locale ctl ON ct.entry = ctl.entry AND ctl.locale = 'zhCN'
                ORDER BY ct.entry
            ");

            Creatures.Clear();
            foreach (System.Data.DataRow row in dt.Rows)
            {
                var creature = new CreatureEntry
                {
                    Entry = Convert.ToUInt32(row["entry"]),
                    Name = row["name"]?.ToString() ?? "",
                    NameCn = row["NameCn"]?.ToString() ?? "",
                    LevelMin = Convert.ToInt32(row["minlevel"]),
                    LevelMax = Convert.ToInt32(row["maxlevel"]),
                    Faction = Convert.ToUInt32(row["faction"])
                };
                Creatures.Add(creature);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"LoadCreaturesAsync error: {ex.Message}");
        }
    }

    public async Task LoadItemsAsync()
    {
        if (!DatabaseService.IsConnected) return;

        try
        {
            var dt = await DatabaseService.ExecuteQueryAsync(@"
                SELECT it.entry, it.name, itl.Name as NameCn, it.Quality, it.ItemLevel, it.RequiredLevel
                FROM item_template it
                LEFT JOIN item_template_locale itl ON it.entry = itl.entry AND itl.locale = 'zhCN'
                ORDER BY it.entry
            ");

            Items.Clear();
            foreach (System.Data.DataRow row in dt.Rows)
            {
                var item = new ItemEntry
                {
                    Entry = Convert.ToUInt32(row["entry"]),
                    Name = row["name"]?.ToString() ?? "",
                    NameCn = row["NameCn"]?.ToString() ?? "",
                    Quality = Convert.ToInt32(row["Quality"]),
                    ItemLevel = Convert.ToInt32(row["ItemLevel"]),
                    RequiredLevel = Convert.ToInt32(row["RequiredLevel"])
                };
                Items.Add(item);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"LoadItemsAsync error: {ex.Message}");
        }
    }

    public async Task LoadQuestsAsync()
    {
        if (!DatabaseService.IsConnected) return;

        try
        {
            var dt = await DatabaseService.ExecuteQueryAsync(@"
                SELECT qt.ID, qt.LogTitle, qtl.LogTitle as TitleCn, qt.QuestLevel, qt.MinLevel
                FROM quest_template qt
                LEFT JOIN quest_template_locale qtl ON qt.ID = qtl.ID AND qtl.locale = 'zhCN'
                ORDER BY qt.ID
            ");

            Quests.Clear();
            foreach (System.Data.DataRow row in dt.Rows)
            {
                var quest = new QuestEntry
                {
                    Id = Convert.ToUInt32(row["ID"]),
                    Title = row["LogTitle"]?.ToString() ?? "",
                    TitleCn = row["TitleCn"]?.ToString() ?? "",
                    Level = Convert.ToInt32(row["QuestLevel"]),
                    MinLevel = Convert.ToInt32(row["MinLevel"])
                };
                Quests.Add(quest);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"LoadQuestsAsync error: {ex.Message}");
        }
    }

    public async Task LoadAreasAsync()
    {
        if (!DatabaseService.IsConnected) return;

        try
        {
            var dt = await DatabaseService.ExecuteQueryAsync(@"
                SELECT a.ID, a.AreaName, al.AreaName as NameCn, a.AreaType, a.MapID
                FROM area a
                LEFT JOIN area_locale al ON a.ID = al.ID AND al.locale = 'zhCN'
                ORDER BY a.ID
            ");

            Areas.Clear();
            foreach (System.Data.DataRow row in dt.Rows)
            {
                var area = new AreaEntry
                {
                    Id = Convert.ToUInt32(row["ID"]),
                    Name = row["AreaName"]?.ToString() ?? "",
                    NameCn = row["NameCn"]?.ToString() ?? "",
                    AreaType = Convert.ToInt32(row["AreaType"]),
                    MapId = Convert.ToInt32(row["MapID"])
                };
                Areas.Add(area);
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"LoadAreasAsync error: {ex.Message}");
        }
    }

    public async Task LoadCreatureTextsAsync(uint creatureId)
    {
        if (!DatabaseService.IsConnected) return;
        if (CreatureTexts.ContainsKey(creatureId)) return;

        try
        {
            var dt = await DatabaseService.ExecuteQueryAsync(@"
                SELECT ct.CreatureId, ct.GroupId, ct.ID, ct.Text, ctl.Text as TextCn, ct.Type, ct.Language, ct.Probability, ct.Emote, ct.Duration, ct.Sound, ct.BroadcastTextId
                FROM creature_text ct
                LEFT JOIN creature_text_locale ctl ON ct.CreatureId = ctl.CreatureId AND ct.GroupId = ctl.GroupId AND ct.ID = ctl.ID AND ctl.locale = 'zhCN'
                WHERE ct.CreatureId = @creatureId
                ORDER BY ct.GroupId, ct.ID
            ", new MySql.Data.MySqlClient.MySqlParameter("@creatureId", creatureId));

            var texts = new List<CreatureTextEntry>();
            foreach (System.Data.DataRow row in dt.Rows)
            {
                var text = new CreatureTextEntry
                {
                    CreatureId = Convert.ToUInt32(row["CreatureId"]),
                    GroupId = Convert.ToUInt32(row["GroupId"]),
                    Id = Convert.ToUInt32(row["ID"]),
                    Text = row["Text"]?.ToString() ?? "",
                    TextCn = row["TextCn"]?.ToString() ?? "",
                    Type = Convert.ToInt32(row["Type"]),
                    Language = Convert.ToInt32(row["Language"]),
                    Probability = Convert.ToSingle(row["Probability"]),
                    Emote = Convert.ToInt32(row["Emote"]),
                    Duration = Convert.ToInt32(row["Duration"]),
                    Sound = Convert.ToInt32(row["Sound"]),
                    BroadcastTextId = Convert.ToUInt32(row["BroadcastTextId"])
                };
                texts.Add(text);
            }
            CreatureTexts[creatureId] = texts;
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"LoadCreatureTextsAsync error: {ex.Message}");
            CreatureTexts[creatureId] = new List<CreatureTextEntry>();
        }
    }

    public async Task LoadAllAsync()
    {
        await Task.WhenAll(
            LoadSpellsAsync(),
            LoadCreaturesAsync(),
            LoadItemsAsync(),
            LoadQuestsAsync(),
            LoadAreasAsync()
        );
    }

    public CreatureEntry? GetCreature(uint entry)
    {
        foreach (var c in Creatures)
        {
            if (c.Entry == entry) return c;
        }
        return null;
    }

    public SpellEntry? GetSpell(uint id)
    {
        foreach (var s in Spells)
        {
            if (s.Id == id) return s;
        }
        return null;
    }

    public string GetSpellName(int id)
    {
        var spell = GetSpell((uint)id);
        if (spell == null) return "";
        return string.IsNullOrEmpty(spell.NameCn) ? spell.Name : spell.NameCn;
    }

    public ItemEntry? GetItem(uint entry)
    {
        foreach (var i in Items)
        {
            if (i.Entry == entry) return i;
        }
        return null;
    }

    public QuestEntry? GetQuest(uint id)
    {
        foreach (var q in Quests)
        {
            if (q.Id == id) return q;
        }
        return null;
    }

    public AreaEntry? GetArea(uint id)
    {
        foreach (var a in Areas)
        {
            if (a.Id == id) return a;
        }
        return null;
    }
    
    public BroadcastTextEntry? GetBroadcastText(uint id)
    {
        if (BroadcastTexts.TryGetValue(id, out var entry))
            return entry;
        return null;
    }
    
    public async Task LoadBroadcastTextAsync(uint id)
    {
        if (!DatabaseService.IsConnected || BroadcastTexts.ContainsKey(id)) return;
        
        try
        {
            var dt = await DatabaseService.ExecuteQueryAsync(@"
                SELECT bt.ID, bt.Text_lang, btl.Text as TextCn, bt.LanguageID, bt.EmoteID1, bt.EmoteID2, bt.EmoteID3, bt.EmoteID4, bt.EmoteID5, bt.SoundID, bt.SoundID2
                FROM broadcast_text bt
                LEFT JOIN broadcast_text_locale btl ON bt.ID = btl.ID AND btl.locale = 'zhCN'
                WHERE bt.ID = @id
            ", new MySql.Data.MySqlClient.MySqlParameter("@id", id));
            
            if (dt.Rows.Count > 0)
            {
                var row = dt.Rows[0];
                var entry = new BroadcastTextEntry
                {
                    Id = id,
                    Text = row["Text_lang"]?.ToString() ?? "",
                    TextCn = row["TextCn"]?.ToString() ?? "",
                    Language = row["LanguageID"] != DBNull.Value ? Convert.ToInt32(row["LanguageID"]) : 0,
                    Emote = row["EmoteID1"] != DBNull.Value ? Convert.ToInt32(row["EmoteID1"]) : 0,
                    Emote2 = row["EmoteID2"] != DBNull.Value ? Convert.ToInt32(row["EmoteID2"]) : 0,
                    Emote3 = row["EmoteID3"] != DBNull.Value ? Convert.ToInt32(row["EmoteID3"]) : 0,
                    Emote4 = row["EmoteID4"] != DBNull.Value ? Convert.ToInt32(row["EmoteID4"]) : 0,
                    Emote5 = row["EmoteID5"] != DBNull.Value ? Convert.ToInt32(row["EmoteID5"]) : 0,
                    Sound = row["SoundID"] != DBNull.Value ? Convert.ToUInt32(row["SoundID"]) : 0,
                    Sound2 = row["SoundID2"] != DBNull.Value ? Convert.ToUInt32(row["SoundID2"]) : 0
                };
                BroadcastTexts[id] = entry;
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"LoadBroadcastTextAsync error: {ex.Message}");
        }
    }
    
    public async Task LoadBroadcastTextsForCreatureAsync(uint creatureId)
    {
        if (!DatabaseService.IsConnected) return;
        
        try
        {
            var dt = await DatabaseService.ExecuteQueryAsync(@"
                SELECT DISTINCT ct.BroadcastTextId, bt.ID, bt.Text_lang, btl.Text as TextCn
                FROM creature_text ct
                LEFT JOIN broadcast_text bt ON ct.BroadcastTextId = bt.ID
                LEFT JOIN broadcast_text_locale btl ON bt.ID = btl.ID AND btl.locale = 'zhCN'
                WHERE ct.CreatureId = @creatureId AND ct.BroadcastTextId > 0
            ", new MySql.Data.MySqlClient.MySqlParameter("@creatureId", creatureId));
            
            foreach (System.Data.DataRow row in dt.Rows)
            {
                var id = Convert.ToUInt32(row["BroadcastTextId"]);
                if (!BroadcastTexts.ContainsKey(id))
                {
                    var entry = new BroadcastTextEntry
                    {
                        Id = id,
                        Text = row["Text_lang"]?.ToString() ?? "",
                        TextCn = row["TextCn"]?.ToString() ?? ""
                    };
                    BroadcastTexts[id] = entry;
                }
            }
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"LoadBroadcastTextsForCreatureAsync error: {ex.Message}");
        }
    }
}
