using System.Windows.Controls;
using AzerothEditor.Models;
using AzerothEditor.Services;
using MySql.Data.MySqlClient;
using System.Data;
using System.Collections.ObjectModel;

namespace AzerothEditor.Views;

public partial class CreatureControl : UserControl, IDisposable
{
    private ObservableCollection<CreatureTemplate> _creatures = new();
    private CreatureTemplate? _currentCreature;
    private CreatureTemplateLocale? _currentCreatureLocale;
    private bool _disposed;
    private int _currentPage = 1;
    private int _totalCount = 0;
    private const int PageSize = 200;
    private bool _isLoading = false;
    private LootPreviewWindow? _lootWindow;

    public CreatureControl()
    {
        InitializeComponent();
        lstCreatures.ItemsSource = _creatures;
    }
    
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }
    
    protected virtual void Dispose(bool disposing)
    {
        if (_disposed) return;
        
        if (disposing)
        {
            _creatures.Clear();
            _currentCreature = null;
            _currentCreatureLocale = null;
        }
        
        _disposed = true;
    }
    
    ~CreatureControl()
    {
        Dispose(false);
    }

    private async void BtnNew_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        _currentCreature = new CreatureTemplate
        {
            Entry = 9000000,
            MinLevel = 1,
            MaxLevel = 1,
            SpeedWalk = 1,
            SpeedRun = 1.14286f,
            SpeedSwim = 1,
            SpeedFlight = 1,
            DetectionRange = 1,
            Scale = 1,
            DamageModifier = 1,
            UnitClass = 1,
            HoverHeight = 1,
            HealthModifier = 1,
            ManaModifier = 1,
            ArmorModifier = 1,
            ExperienceModifier = 1,
            RegenHealth = 1
        };
        _currentCreatureLocale = new CreatureTemplateLocale
        {
            Entry = 9000000,
            Locale = "zhCN",
            Name = string.Empty,
            Title = string.Empty,
            VerifiedBuild = string.Empty
        };
        LoadCreatureToUI(_currentCreature, _currentCreatureLocale);
    }

    private async void BtnSearch_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        _currentPage = 1;
        await LoadCreaturesAsync();
    }
    
    private async void BtnLoadMore_Click(object sender, System.Windows.RoutedEventArgs e)
    {
    }
    
    private async void BtnPrevPage_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentPage > 1)
        {
            _currentPage--;
            await LoadCreaturesAsync();
        }
    }
    
    private async void BtnNextPage_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        _currentPage++;
        await LoadCreaturesAsync();
    }

    private async System.Threading.Tasks.Task LoadCreaturesAsync()
    {
        if (_isLoading) return;
        
        try
        {
            _isLoading = true;
            _creatures.Clear();
            var searchText = txtSearch.Text.Trim();
            var offset = (_currentPage - 1) * PageSize;
            string query;
            string countQuery;
            
            if (string.IsNullOrEmpty(searchText))
            {
                countQuery = "SELECT COUNT(*) FROM creature_template";
                query = $"SELECT entry, name, subname FROM creature_template LIMIT {PageSize} OFFSET {offset}";
            }
            else
            {
                countQuery = "SELECT COUNT(*) FROM creature_template WHERE entry LIKE @search OR name LIKE @search OR subname LIKE @search";
                query = $"SELECT entry, name, subname FROM creature_template WHERE entry LIKE @search OR name LIKE @search OR subname LIKE @search LIMIT {PageSize} OFFSET {offset}";
            }

            var parameters = string.IsNullOrEmpty(searchText) ? Array.Empty<MySqlParameter>() : new[]
            {
                new MySqlParameter("@search", $"%{searchText}%")
            };

            var countResult = await DatabaseService.ExecuteScalarAsync(countQuery, parameters);
            _totalCount = Convert.ToInt32(countResult);
            
            var dt = await DatabaseService.ExecuteQueryAsync(query, parameters);
            
            foreach (DataRow row in dt.Rows)
            {
                var creature = new CreatureTemplate
                {
                    Entry = Convert.ToInt32(row["entry"]),
                    Name = row["name"].ToString() ?? string.Empty,
                    Subname = row["subname"].ToString() ?? string.Empty
                };
                _creatures.Add(creature);
            }
            
            var totalPages = (_totalCount + PageSize - 1) / PageSize;
            txtPageInfo.Text = $"第 {_currentPage}/{totalPages} 页";
            btnPrevPage.IsEnabled = _currentPage > 1;
            btnNextPage.IsEnabled = _currentPage < totalPages;
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show($"加载生物列表失败: {ex.Message}", "错误", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
        }
        finally
        {
            _isLoading = false;
        }
    }

    private async void lstCreatures_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (lstCreatures.SelectedItem is CreatureTemplate selectedCreature)
        {
            await LoadCreatureDetailsAsync(selectedCreature.Entry);
        }
    }

    private async System.Threading.Tasks.Task LoadCreatureDetailsAsync(int entry)
    {
        try
        {
            var query = "SELECT * FROM creature_template WHERE entry = @entry";
            var parameters = new[]
            {
                new MySqlParameter("@entry", entry)
            };

            var dt = await DatabaseService.ExecuteQueryAsync(query, parameters);
            
            if (dt.Rows.Count > 0)
            {
                var row = dt.Rows[0];
                _currentCreature = new CreatureTemplate
                {
                    Entry = Convert.ToInt32(row["entry"]),
                    DifficultyEntry1 = Convert.ToInt32(row["difficulty_entry_1"]),
                    DifficultyEntry2 = Convert.ToInt32(row["difficulty_entry_2"]),
                    DifficultyEntry3 = Convert.ToInt32(row["difficulty_entry_3"]),
                    KillCredit1 = Convert.ToInt32(row["KillCredit1"]),
                    KillCredit2 = Convert.ToInt32(row["KillCredit2"]),
                    Name = row["name"].ToString() ?? string.Empty,
                    Subname = row["subname"].ToString() ?? string.Empty,
                    IconName = row["IconName"].ToString() ?? string.Empty,
                    GossipMenuId = Convert.ToInt32(row["gossip_menu_id"]),
                    MinLevel = Convert.ToInt32(row["minlevel"]),
                    MaxLevel = Convert.ToInt32(row["maxlevel"]),
                    Exp = Convert.ToInt32(row["exp"]),
                    Faction = Convert.ToInt32(row["faction"]),
                    NpcFlag = Convert.ToInt32(row["npcflag"]),
                    SpeedWalk = Convert.ToSingle(row["speed_walk"]),
                    SpeedRun = Convert.ToSingle(row["speed_run"]),
                    SpeedSwim = Convert.ToSingle(row["speed_swim"]),
                    SpeedFlight = Convert.ToSingle(row["speed_flight"]),
                    DetectionRange = Convert.ToSingle(row["detection_range"]),
                    Scale = Convert.ToSingle(row["scale"]),
                    Rank = Convert.ToInt32(row["rank"]),
                    DmgSchool = Convert.ToInt32(row["dmgschool"]),
                    DamageModifier = Convert.ToSingle(row["DamageModifier"]),
                    BaseAttackTime = Convert.ToInt32(row["BaseAttackTime"]),
                    RangeAttackTime = Convert.ToInt32(row["RangeAttackTime"]),
                    BaseVariance = Convert.ToInt32(row["BaseVariance"]),
                    RangeVariance = Convert.ToInt32(row["RangeVariance"]),
                    UnitClass = Convert.ToInt32(row["unit_class"]),
                    UnitFlags = Convert.ToInt32(row["unit_flags"]),
                    UnitFlags2 = Convert.ToInt32(row["unit_flags2"]),
                    DynamicFlags = Convert.ToInt32(row["dynamicflags"]),
                    Family = Convert.ToInt32(row["family"]),
                    Type = Convert.ToInt32(row["type"]),
                    TypeFlags = Convert.ToInt32(row["type_flags"]),
                    LootId = Convert.ToInt32(row["lootid"]),
                    PickpocketLoot = Convert.ToInt32(row["pickpocketloot"]),
                    SkinLoot = Convert.ToInt32(row["skinloot"]),
                    PetSpellDataId = Convert.ToInt32(row["PetSpellDataId"]),
                    VehicleId = Convert.ToInt32(row["VehicleId"]),
                    MinGold = Convert.ToInt32(row["mingold"]),
                    MaxGold = Convert.ToInt32(row["maxgold"]),
                    AiName = row["AIName"].ToString() ?? string.Empty,
                    MovementType = Convert.ToInt32(row["MovementType"]),
                    HoverHeight = Convert.ToSingle(row["HoverHeight"]),
                    HealthModifier = Convert.ToSingle(row["HealthModifier"]),
                    ManaModifier = Convert.ToSingle(row["ManaModifier"]),
                    ArmorModifier = Convert.ToSingle(row["ArmorModifier"]),
                    ExperienceModifier = Convert.ToSingle(row["ExperienceModifier"]),
                    RacialLeader = Convert.ToInt32(row["RacialLeader"]),
                    MovementId = Convert.ToInt32(row["movementId"]),
                    RegenHealth = Convert.ToInt32(row["RegenHealth"]),
                    MechanicImmuneMask = Convert.ToInt32(row["mechanic_immune_mask"]),
                    SpellSchoolImmuneMask = Convert.ToInt32(row["spell_school_immune_mask"]),
                    FlagsExtra = Convert.ToInt32(row["flags_extra"]),
                    ScriptName = row["ScriptName"].ToString() ?? string.Empty,
                    VerifiedBuild = Convert.ToInt32(row["VerifiedBuild"])
                };

                await LoadCreatureLocaleAsync(entry);
                LoadCreatureToUI(_currentCreature, _currentCreatureLocale);
            }
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show($"加载生物详情失败: {ex.Message}", "错误", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
        }
    }

    private async System.Threading.Tasks.Task LoadCreatureLocaleAsync(int entry)
    {
        try
        {
            var query = "SELECT * FROM creature_template_locale WHERE entry = @entry AND locale = @locale";
            var parameters = new[]
            {
                new MySqlParameter("@entry", entry),
                new MySqlParameter("@locale", "zhCN")
            };

            var dt = await DatabaseService.ExecuteQueryAsync(query, parameters);
            
            if (dt.Rows.Count > 0)
            {
                var row = dt.Rows[0];
                _currentCreatureLocale = new CreatureTemplateLocale
                {
                    Entry = Convert.ToInt32(row["entry"]),
                    Locale = row["locale"].ToString() ?? string.Empty,
                    Name = row["Name"].ToString() ?? string.Empty,
                    Title = row["Title"].ToString() ?? string.Empty,
                    VerifiedBuild = row["VerifiedBuild"].ToString() ?? string.Empty
                };
            }
            else
            {
                _currentCreatureLocale = new CreatureTemplateLocale
                {
                    Entry = entry,
                    Locale = "zhCN",
                    Name = string.Empty,
                    Title = string.Empty,
                    VerifiedBuild = string.Empty
                };
            }
        }
        catch (Exception ex)
        {
            _currentCreatureLocale = new CreatureTemplateLocale
            {
                Entry = entry,
                Locale = "zhCN",
                Name = string.Empty,
                Title = string.Empty,
                VerifiedBuild = string.Empty
            };
        }
    }

    private void LoadCreatureToUI(CreatureTemplate creature, CreatureTemplateLocale? creatureLocale = null)
    {
        txtEntry.Text = creature.Entry.ToString();
        txtName.Text = creature.Name;
        txtNameLocale.Text = creatureLocale?.Name ?? string.Empty;
        txtSubName.Text = creature.Subname;
        txtTitleLocale.Text = creatureLocale?.Title ?? string.Empty;
        txtGossipMenuId.Text = creature.GossipMenuId.ToString();
        txtIconName.Text = creature.IconName;
        txtMinLevel.Text = creature.MinLevel.ToString();
        txtMaxLevel.Text = creature.MaxLevel.ToString();
        txtFaction.Text = creature.Faction.ToString();
        txtNpcFlag.Text = creature.NpcFlag.ToString();
        txtRank.Text = creature.Rank.ToString();
        txtUnitClass.Text = creature.UnitClass.ToString();
        txtFamily.Text = creature.Family.ToString();
        txtType.Text = creature.Type.ToString();
        txtTypeFlags.Text = creature.TypeFlags.ToString();
        txtLootId.Text = creature.LootId.ToString();
        txtPickpocketLoot.Text = creature.PickpocketLoot.ToString();
        txtScale.Text = creature.Scale.ToString();
        txtSpeedWalk.Text = creature.SpeedWalk.ToString();
        txtSpeedRun.Text = creature.SpeedRun.ToString();
        txtSpeedSwim.Text = creature.SpeedSwim.ToString();
        txtSpeedFlight.Text = creature.SpeedFlight.ToString();
        txtDetectionRange.Text = creature.DetectionRange.ToString();
        txtHoverHeight.Text = creature.HoverHeight.ToString();
        txtHealthModifier.Text = creature.HealthModifier.ToString();
        txtManaModifier.Text = creature.ManaModifier.ToString();
        txtArmorModifier.Text = creature.ArmorModifier.ToString();
        txtExperienceModifier.Text = creature.ExperienceModifier.ToString();
        txtUnitFlags.Text = creature.UnitFlags.ToString();
        txtUnitFlags2.Text = creature.UnitFlags2.ToString();
        txtDynamicFlags.Text = creature.DynamicFlags.ToString();
        txtDmgSchool.Text = creature.DmgSchool.ToString();
        txtDamageModifier.Text = creature.DamageModifier.ToString();
        txtBaseAttackTime.Text = creature.BaseAttackTime.ToString();
        txtRangeAttackTime.Text = creature.RangeAttackTime.ToString();
        txtBaseVariance.Text = creature.BaseVariance.ToString();
        txtRangeVariance.Text = creature.RangeVariance.ToString();
        txtMechanicImmuneMask.Text = creature.MechanicImmuneMask.ToString();
        txtSpellSchoolImmuneMask.Text = creature.SpellSchoolImmuneMask.ToString();
        txtFlagsExtra.Text = creature.FlagsExtra.ToString();
        txtSkinLoot.Text = creature.SkinLoot.ToString();
        txtMinGold.Text = creature.MinGold.ToString();
        txtMaxGold.Text = creature.MaxGold.ToString();
        txtAiName.Text = creature.AiName;
        txtMovementType.Text = creature.MovementType.ToString();
        txtMovementId.Text = creature.MovementId.ToString();
        txtPetSpellDataId.Text = creature.PetSpellDataId.ToString();
        txtVehicleId.Text = creature.VehicleId.ToString();
        txtScriptName.Text = creature.ScriptName;
        txtExp.Text = creature.Exp.ToString();
        txtRegenHealth.Text = creature.RegenHealth.ToString();
        txtRacialLeader.Text = creature.RacialLeader.ToString();
        txtVerifiedBuild.Text = creature.VerifiedBuild.ToString();
    }

    private async void BtnSave_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentCreature == null)
        {
            System.Windows.MessageBox.Show("请先选择或新建一个生物", "提示", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            return;
        }

        try
        {
            SaveCreatureFromUI();
            
            var checkQuery = "SELECT entry FROM creature_template WHERE entry = @entry";
            var checkParams = new[] { new MySqlParameter("@entry", _currentCreature.Entry) };
            var checkDt = await DatabaseService.ExecuteQueryAsync(checkQuery, checkParams);

            string query;
            if (checkDt.Rows.Count > 0)
            {
                query = @"UPDATE creature_template SET 
                    difficulty_entry_1 = @difficulty_entry_1,
                    difficulty_entry_2 = @difficulty_entry_2,
                    difficulty_entry_3 = @difficulty_entry_3,
                    KillCredit1 = @KillCredit1,
                    KillCredit2 = @KillCredit2,
                    name = @name,
                    subname = @subname,
                    IconName = @IconName,
                    gossip_menu_id = @gossip_menu_id,
                    minlevel = @minlevel,
                    maxlevel = @maxlevel,
                    exp = @exp,
                    faction = @faction,
                    npcflag = @npcflag,
                    speed_walk = @speed_walk,
                    speed_run = @speed_run,
                    speed_swim = @speed_swim,
                    speed_flight = @speed_flight,
                    detection_range = @detection_range,
                    scale = @scale,
                    `rank` = @rank,
                    dmgschool = @dmgschool,
                    DamageModifier = @DamageModifier,
                    BaseAttackTime = @BaseAttackTime,
                    RangeAttackTime = @RangeAttackTime,
                    BaseVariance = @BaseVariance,
                    RangeVariance = @RangeVariance,
                    unit_class = @unit_class,
                    unit_flags = @unit_flags,
                    unit_flags2 = @unit_flags2,
                    dynamicflags = @dynamicflags,
                    family = @family,
                    type = @type,
                    type_flags = @type_flags,
                    lootid = @lootid,
                    pickpocketloot = @pickpocketloot,
                    skinloot = @skinloot,
                    PetSpellDataId = @PetSpellDataId,
                    VehicleId = @VehicleId,
                    mingold = @mingold,
                    maxgold = @maxgold,
                    AIName = @AIName,
                    MovementType = @MovementType,
                    HoverHeight = @HoverHeight,
                    HealthModifier = @HealthModifier,
                    ManaModifier = @ManaModifier,
                    ArmorModifier = @ArmorModifier,
                    ExperienceModifier = @ExperienceModifier,
                    RacialLeader = @RacialLeader,
                    movementId = @movementId,
                    RegenHealth = @RegenHealth,
                    mechanic_immune_mask = @mechanic_immune_mask,
                    spell_school_immune_mask = @spell_school_immune_mask,
                    flags_extra = @flags_extra,
                    ScriptName = @ScriptName,
                    VerifiedBuild = @VerifiedBuild
                    WHERE entry = @entry";
            }
            else
            {
                query = @"INSERT INTO creature_template (
                    entry, difficulty_entry_1, difficulty_entry_2, difficulty_entry_3,
                    KillCredit1, KillCredit2, name, subname, IconName, gossip_menu_id,
                    minlevel, maxlevel, exp, faction, npcflag, speed_walk, speed_run,
                    speed_swim, speed_flight, detection_range, scale, `rank`, dmgschool,
                    DamageModifier, BaseAttackTime, RangeAttackTime, BaseVariance,
                    RangeVariance, unit_class, unit_flags, unit_flags2, dynamicflags,
                    family, type, type_flags, lootid, pickpocketloot, skinloot,
                    PetSpellDataId, VehicleId, mingold, maxgold, AIName, MovementType,
                    HoverHeight, HealthModifier, ManaModifier, ArmorModifier,
                    ExperienceModifier, RacialLeader, movementId, RegenHealth,
                    mechanic_immune_mask, spell_school_immune_mask, flags_extra,
                    ScriptName, VerifiedBuild
                ) VALUES (
                    @entry, @difficulty_entry_1, @difficulty_entry_2, @difficulty_entry_3,
                    @KillCredit1, @KillCredit2, @name, @subname, @IconName, @gossip_menu_id,
                    @minlevel, @maxlevel, @exp, @faction, @npcflag, @speed_walk, @speed_run,
                    @speed_swim, @speed_flight, @detection_range, @scale, @rank, @dmgschool,
                    @DamageModifier, @BaseAttackTime, @RangeAttackTime, @BaseVariance,
                    @RangeVariance, @unit_class, @unit_flags, @unit_flags2, @dynamicflags,
                    @family, @type, @type_flags, @lootid, @pickpocketloot, @skinloot,
                    @PetSpellDataId, @VehicleId, @mingold, @maxgold, @AIName, @MovementType,
                    @HoverHeight, @HealthModifier, @ManaModifier, @ArmorModifier,
                    @ExperienceModifier, @RacialLeader, @movementId, @RegenHealth,
                    @mechanic_immune_mask, @spell_school_immune_mask, @flags_extra,
                    @ScriptName, @VerifiedBuild
                )";
            }

            var parameters = new[]
            {
                new MySqlParameter("@entry", _currentCreature.Entry),
                new MySqlParameter("@difficulty_entry_1", _currentCreature.DifficultyEntry1),
                new MySqlParameter("@difficulty_entry_2", _currentCreature.DifficultyEntry2),
                new MySqlParameter("@difficulty_entry_3", _currentCreature.DifficultyEntry3),
                new MySqlParameter("@KillCredit1", _currentCreature.KillCredit1),
                new MySqlParameter("@KillCredit2", _currentCreature.KillCredit2),
                new MySqlParameter("@name", _currentCreature.Name),
                new MySqlParameter("@subname", _currentCreature.Subname),
                new MySqlParameter("@IconName", _currentCreature.IconName),
                new MySqlParameter("@gossip_menu_id", _currentCreature.GossipMenuId),
                new MySqlParameter("@minlevel", _currentCreature.MinLevel),
                new MySqlParameter("@maxlevel", _currentCreature.MaxLevel),
                new MySqlParameter("@exp", _currentCreature.Exp),
                new MySqlParameter("@faction", _currentCreature.Faction),
                new MySqlParameter("@npcflag", _currentCreature.NpcFlag),
                new MySqlParameter("@speed_walk", _currentCreature.SpeedWalk),
                new MySqlParameter("@speed_run", _currentCreature.SpeedRun),
                new MySqlParameter("@speed_swim", _currentCreature.SpeedSwim),
                new MySqlParameter("@speed_flight", _currentCreature.SpeedFlight),
                new MySqlParameter("@detection_range", _currentCreature.DetectionRange),
                new MySqlParameter("@scale", _currentCreature.Scale),
                new MySqlParameter("@rank", _currentCreature.Rank),
                new MySqlParameter("@dmgschool", _currentCreature.DmgSchool),
                new MySqlParameter("@DamageModifier", _currentCreature.DamageModifier),
                new MySqlParameter("@BaseAttackTime", _currentCreature.BaseAttackTime),
                new MySqlParameter("@RangeAttackTime", _currentCreature.RangeAttackTime),
                new MySqlParameter("@BaseVariance", _currentCreature.BaseVariance),
                new MySqlParameter("@RangeVariance", _currentCreature.RangeVariance),
                new MySqlParameter("@unit_class", _currentCreature.UnitClass),
                new MySqlParameter("@unit_flags", _currentCreature.UnitFlags),
                new MySqlParameter("@unit_flags2", _currentCreature.UnitFlags2),
                new MySqlParameter("@dynamicflags", _currentCreature.DynamicFlags),
                new MySqlParameter("@family", _currentCreature.Family),
                new MySqlParameter("@type", _currentCreature.Type),
                new MySqlParameter("@type_flags", _currentCreature.TypeFlags),
                new MySqlParameter("@lootid", _currentCreature.LootId),
                new MySqlParameter("@pickpocketloot", _currentCreature.PickpocketLoot),
                new MySqlParameter("@skinloot", _currentCreature.SkinLoot),
                new MySqlParameter("@PetSpellDataId", _currentCreature.PetSpellDataId),
                new MySqlParameter("@VehicleId", _currentCreature.VehicleId),
                new MySqlParameter("@mingold", _currentCreature.MinGold),
                new MySqlParameter("@maxgold", _currentCreature.MaxGold),
                new MySqlParameter("@AIName", _currentCreature.AiName),
                new MySqlParameter("@MovementType", _currentCreature.MovementType),
                new MySqlParameter("@HoverHeight", _currentCreature.HoverHeight),
                new MySqlParameter("@HealthModifier", _currentCreature.HealthModifier),
                new MySqlParameter("@ManaModifier", _currentCreature.ManaModifier),
                new MySqlParameter("@ArmorModifier", _currentCreature.ArmorModifier),
                new MySqlParameter("@ExperienceModifier", _currentCreature.ExperienceModifier),
                new MySqlParameter("@RacialLeader", _currentCreature.RacialLeader),
                new MySqlParameter("@movementId", _currentCreature.MovementId),
                new MySqlParameter("@RegenHealth", _currentCreature.RegenHealth),
                new MySqlParameter("@mechanic_immune_mask", _currentCreature.MechanicImmuneMask),
                new MySqlParameter("@spell_school_immune_mask", _currentCreature.SpellSchoolImmuneMask),
                new MySqlParameter("@flags_extra", _currentCreature.FlagsExtra),
                new MySqlParameter("@ScriptName", _currentCreature.ScriptName),
                new MySqlParameter("@VerifiedBuild", _currentCreature.VerifiedBuild)
            };

            await DatabaseService.ExecuteNonQueryAsync(query, parameters);
            
            if (_currentCreatureLocale != null)
            {
                await SaveCreatureLocaleAsync();
            }
            
            System.Windows.MessageBox.Show("保存成功！", "提示", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show($"保存失败: {ex.Message}", "错误", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
        }
    }

    private async System.Threading.Tasks.Task SaveCreatureLocaleAsync()
    {
        if (_currentCreatureLocale == null) return;

        var checkQuery = "SELECT entry FROM creature_template_locale WHERE entry = @entry AND locale = @locale";
        var checkParams = new[]
        {
            new MySqlParameter("@entry", _currentCreatureLocale.Entry),
            new MySqlParameter("@locale", "zhCN")
        };
        var checkDt = await DatabaseService.ExecuteQueryAsync(checkQuery, checkParams);

        string query;
        if (checkDt.Rows.Count > 0)
        {
            query = @"UPDATE creature_template_locale SET 
                Name = @Name,
                Title = @Title,
                VerifiedBuild = @VerifiedBuild
                WHERE entry = @entry AND locale = @locale";
        }
        else
        {
            query = @"INSERT INTO creature_template_locale (entry, locale, Name, Title, VerifiedBuild) 
                VALUES (@entry, @locale, @Name, @Title, @VerifiedBuild)";
        }

        var parameters = new[]
        {
            new MySqlParameter("@entry", _currentCreatureLocale.Entry),
            new MySqlParameter("@locale", "zhCN"),
            new MySqlParameter("@Name", _currentCreatureLocale.Name),
            new MySqlParameter("@Title", _currentCreatureLocale.Title),
            new MySqlParameter("@VerifiedBuild", _currentCreatureLocale.VerifiedBuild)
        };

        await DatabaseService.ExecuteNonQueryAsync(query, parameters);
    }

    private void SaveCreatureFromUI()
    {
        if (_currentCreature == null) return;

        _currentCreature.Entry = int.TryParse(txtEntry.Text, out var entry) ? entry : 0;
        _currentCreature.Name = txtName.Text;
        _currentCreature.Subname = txtSubName.Text;
        _currentCreature.GossipMenuId = int.TryParse(txtGossipMenuId.Text, out var gossipMenuId) ? gossipMenuId : 0;
        _currentCreature.IconName = txtIconName.Text;
        _currentCreature.MinLevel = int.TryParse(txtMinLevel.Text, out var minLevel) ? minLevel : 1;
        _currentCreature.MaxLevel = int.TryParse(txtMaxLevel.Text, out var maxLevel) ? maxLevel : 1;
        _currentCreature.Faction = int.TryParse(txtFaction.Text, out var faction) ? faction : 0;
        _currentCreature.NpcFlag = int.TryParse(txtNpcFlag.Text, out var npcFlag) ? npcFlag : 0;
        _currentCreature.Rank = int.TryParse(txtRank.Text, out var rank) ? rank : 0;
        _currentCreature.UnitClass = int.TryParse(txtUnitClass.Text, out var unitClass) ? unitClass : 1;
        _currentCreature.Family = int.TryParse(txtFamily.Text, out var family) ? family : 0;
        _currentCreature.Type = int.TryParse(txtType.Text, out var type) ? type : 0;
        _currentCreature.TypeFlags = int.TryParse(txtTypeFlags.Text, out var typeFlags) ? typeFlags : 0;
        _currentCreature.LootId = int.TryParse(txtLootId.Text, out var lootId) ? lootId : 0;
        _currentCreature.PickpocketLoot = int.TryParse(txtPickpocketLoot.Text, out var pickpocketLoot) ? pickpocketLoot : 0;
        _currentCreature.Scale = float.TryParse(txtScale.Text, out var scale) ? scale : 1;
        _currentCreature.SpeedWalk = float.TryParse(txtSpeedWalk.Text, out var speedWalk) ? speedWalk : 1;
        _currentCreature.SpeedRun = float.TryParse(txtSpeedRun.Text, out var speedRun) ? speedRun : 1.14286f;
        _currentCreature.SpeedSwim = float.TryParse(txtSpeedSwim.Text, out var speedSwim) ? speedSwim : 1;
        _currentCreature.SpeedFlight = float.TryParse(txtSpeedFlight.Text, out var speedFlight) ? speedFlight : 1;
        _currentCreature.DetectionRange = float.TryParse(txtDetectionRange.Text, out var detectionRange) ? detectionRange : 1;
        _currentCreature.HoverHeight = float.TryParse(txtHoverHeight.Text, out var hoverHeight) ? hoverHeight : 1;
        _currentCreature.HealthModifier = float.TryParse(txtHealthModifier.Text, out var healthModifier) ? healthModifier : 1;
        _currentCreature.ManaModifier = float.TryParse(txtManaModifier.Text, out var manaModifier) ? manaModifier : 1;
        _currentCreature.ArmorModifier = float.TryParse(txtArmorModifier.Text, out var armorModifier) ? armorModifier : 1;
        _currentCreature.ExperienceModifier = float.TryParse(txtExperienceModifier.Text, out var experienceModifier) ? experienceModifier : 1;
        _currentCreature.UnitFlags = int.TryParse(txtUnitFlags.Text, out var unitFlags) ? unitFlags : 0;
        _currentCreature.UnitFlags2 = int.TryParse(txtUnitFlags2.Text, out var unitFlags2) ? unitFlags2 : 0;
        _currentCreature.DynamicFlags = int.TryParse(txtDynamicFlags.Text, out var dynamicFlags) ? dynamicFlags : 0;
        _currentCreature.DmgSchool = int.TryParse(txtDmgSchool.Text, out var dmgSchool) ? dmgSchool : 0;
        _currentCreature.DamageModifier = float.TryParse(txtDamageModifier.Text, out var damageModifier) ? damageModifier : 1;
        _currentCreature.BaseAttackTime = int.TryParse(txtBaseAttackTime.Text, out var baseAttackTime) ? baseAttackTime : 0;
        _currentCreature.RangeAttackTime = int.TryParse(txtRangeAttackTime.Text, out var rangeAttackTime) ? rangeAttackTime : 0;
        _currentCreature.BaseVariance = int.TryParse(txtBaseVariance.Text, out var baseVariance) ? baseVariance : 0;
        _currentCreature.RangeVariance = int.TryParse(txtRangeVariance.Text, out var rangeVariance) ? rangeVariance : 0;
        _currentCreature.MechanicImmuneMask = int.TryParse(txtMechanicImmuneMask.Text, out var mechanicImmuneMask) ? mechanicImmuneMask : 0;
        _currentCreature.SpellSchoolImmuneMask = int.TryParse(txtSpellSchoolImmuneMask.Text, out var spellSchoolImmuneMask) ? spellSchoolImmuneMask : 0;
        _currentCreature.FlagsExtra = int.TryParse(txtFlagsExtra.Text, out var flagsExtra) ? flagsExtra : 0;
        _currentCreature.SkinLoot = int.TryParse(txtSkinLoot.Text, out var skinLoot) ? skinLoot : 0;
        _currentCreature.MinGold = int.TryParse(txtMinGold.Text, out var minGold) ? minGold : 0;
        _currentCreature.MaxGold = int.TryParse(txtMaxGold.Text, out var maxGold) ? maxGold : 0;
        _currentCreature.AiName = txtAiName.Text;
        _currentCreature.MovementType = int.TryParse(txtMovementType.Text, out var movementType) ? movementType : 0;
        _currentCreature.MovementId = int.TryParse(txtMovementId.Text, out var movementId) ? movementId : 0;
        _currentCreature.PetSpellDataId = int.TryParse(txtPetSpellDataId.Text, out var petSpellDataId) ? petSpellDataId : 0;
        _currentCreature.VehicleId = int.TryParse(txtVehicleId.Text, out var vehicleId) ? vehicleId : 0;
        _currentCreature.ScriptName = txtScriptName.Text;
        _currentCreature.Exp = int.TryParse(txtExp.Text, out var exp) ? exp : 0;
        _currentCreature.RegenHealth = int.TryParse(txtRegenHealth.Text, out var regenHealth) ? regenHealth : 1;
        _currentCreature.RacialLeader = int.TryParse(txtRacialLeader.Text, out var racialLeader) ? racialLeader : 0;
        _currentCreature.VerifiedBuild = int.TryParse(txtVerifiedBuild.Text, out var verifiedBuild) ? verifiedBuild : 0;

        if (_currentCreatureLocale != null)
        {
            _currentCreatureLocale.Entry = _currentCreature.Entry;
            _currentCreatureLocale.Name = txtNameLocale.Text;
            _currentCreatureLocale.Title = txtTitleLocale.Text;
        }
    }

    private void BtnGenerateSql_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentCreature == null)
        {
            System.Windows.MessageBox.Show("请先选择或新建一个生物", "提示", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            return;
        }

        SaveCreatureFromUI();
        
        var sql = $@"-- 生物模板 SQL
UPDATE creature_template SET 
    name = '{_currentCreature.Name.Replace("'", "''")}',
    subname = '{_currentCreature.Subname.Replace("'", "''")}',
    minlevel = {_currentCreature.MinLevel},
    maxlevel = {_currentCreature.MaxLevel},
    faction = {_currentCreature.Faction}
WHERE entry = {_currentCreature.Entry};

";
        
        var parentWindow = System.Windows.Window.GetWindow(this);
        if (parentWindow is MainWindow mainWindow)
        {
            mainWindow.MainContent.Content = new SqlEditorControl(sql);
        }
    }

    private void BtnLootQuery_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (_currentCreature == null)
        {
            System.Windows.MessageBox.Show("请先选择一个生物", "提示", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            return;
        }
        
        if (_lootWindow == null || !_lootWindow.IsLoaded)
        {
            _lootWindow = new LootPreviewWindow(_currentCreature.Entry, LootPreviewWindow.LootType.Creature);
            _lootWindow.Closed += (s, args) => _lootWindow = null;
        }
        _lootWindow.Show();
        _lootWindow.Activate();
    }
}
