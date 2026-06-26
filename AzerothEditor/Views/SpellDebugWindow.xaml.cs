using System.Data;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using AzerothEditor.Services;

namespace AzerothEditor.Views
{
    public partial class SpellDebugWindow : Window
    {
        private static readonly string[] SpellFieldNames = new string[]
        {
            "Id", "Category", "Dispel", "Mechanic", "Attributes", "AttributesEx", "AttributesEx2", "AttributesEx3",
            "AttributesEx4", "AttributesEx5", "AttributesEx6", "AttributesEx7", "ShapeshiftMask", "ShapeshiftExclude",
            "Targets", "TargetCreatureType", "RequiresSpellFocus", "FacingCasterFlags", "CasterAuraState",
            "TargetAuraState", "CasterAuraStateNot", "TargetAuraStateNot", "CasterAuraSpell", "TargetAuraSpell",
            "ExcludeCasterAuraSpell", "ExcludeTargetAuraSpell", "CastingTimeIndex", "RecoveryTime", "CategoryRecoveryTime",
            "InterruptFlags", "AuraInterruptFlags", "ChannelInterruptFlags", "ProcFlags", "ProcChance", "ProcCharges",
            "MaxLevel", "BaseLevel", "SpellLevel", "DurationIndex", "PowerType", "ManaCost", "ManaCostPerLevel",
            "ManaPerSecond", "ManaPerSecondPerLevel", "RangeIndex", "Speed", "StackAmount", "Totem1", "Totem2",
            "Reagent1", "Reagent2", "Reagent3", "Reagent4", "Reagent5", "Reagent6", "Reagent7", "Reagent8",
            "ReagentCount1", "ReagentCount2", "ReagentCount3", "ReagentCount4", "ReagentCount5", "ReagentCount6",
            "ReagentCount7", "ReagentCount8", "EquippedItemClass", "EquippedItemSubClassMask", "EquippedItemInventoryTypeMask",
            "Effect1", "Effect2", "Effect3", "EffectDieSides1", "EffectDieSides2", "EffectDieSides3",
            "EffectBaseDice1", "EffectBaseDice2", "EffectBaseDice3", "EffectDicePerLevel1", "EffectDicePerLevel2",
            "EffectDicePerLevel3", "EffectRealPointsPerLevel1", "EffectRealPointsPerLevel2", "EffectRealPointsPerLevel3",
            "EffectBasePoints1", "EffectBasePoints2", "EffectBasePoints3", "EffectMechanic1", "EffectMechanic2",
            "EffectMechanic3", "EffectImplicitTargetA1", "EffectImplicitTargetA2", "EffectImplicitTargetA3",
            "EffectImplicitTargetB1", "EffectImplicitTargetB2", "EffectImplicitTargetB3", "EffectRadiusIndex1",
            "EffectRadiusIndex2", "EffectRadiusIndex3", "EffectApplyAuraName1", "EffectApplyAuraName2",
            "EffectApplyAuraName3", "EffectAmplitude1", "EffectAmplitude2", "EffectAmplitude3",
            "EffectMultipleValue1", "EffectMultipleValue2", "EffectMultipleValue3", "EffectChainTarget1",
            "EffectChainTarget2", "EffectChainTarget3", "EffectItemType1", "EffectItemType2", "EffectItemType3",
            "EffectMiscValue1", "EffectMiscValue2", "EffectMiscValue3", "EffectMiscValueB1", "EffectMiscValueB2",
            "EffectMiscValueB3", "EffectTriggerSpell1", "EffectTriggerSpell2", "EffectTriggerSpell3",
            "EffectPointsPerCombo1", "EffectPointsPerCombo2", "EffectPointsPerCombo3", "EffectSpellClassMaskA1",
            "EffectSpellClassMaskA2", "EffectSpellClassMaskA3", "EffectSpellClassMaskB1", "EffectSpellClassMaskB2",
            "EffectSpellClassMaskB3", "EffectSpellClassMaskC1", "EffectSpellClassMaskC2", "EffectSpellClassMaskC3",
            "SpellVisual1", "SpellVisual2", "SpellIconID", "ActiveIconID", "SpellPriority",
            "Name_Lang_enUS", "Name_Lang_enGB", "Name_Lang_koKR", "Name_Lang_frFR", "Name_Lang_deDE",
            "Name_Lang_enCN", "Name_Lang_enTW", "Name_Lang_esES", "Name_Lang_esMX", "Name_Lang_ruRU",
            "Name_Lang_ptPT", "Name_Lang_ptBR", "Name_Lang_itIT", "Name_Lang_Unk",
            "Rank_Lang_enUS", "Rank_Lang_enGB", "Rank_Lang_koKR", "Rank_Lang_frFR", "Rank_Lang_deDE",
            "Rank_Lang_enCN", "Rank_Lang_enTW", "Rank_Lang_esES", "Rank_Lang_esMX", "Rank_Lang_ruRU",
            "Rank_Lang_ptPT", "Rank_Lang_ptBR", "Rank_Lang_itIT", "Rank_Lang_Unk",
            "Description_Lang_enUS", "Description_Lang_enGB", "Description_Lang_koKR", "Description_Lang_frFR",
            "Description_Lang_deDE", "Description_Lang_enCN", "Description_Lang_enTW", "Description_Lang_esES",
            "Description_Lang_esMX", "Description_Lang_ruRU", "Description_Lang_ptPT", "Description_Lang_ptBR",
            "Description_Lang_itIT", "Description_Lang_Unk",
            "ToolTip_Lang_enUS", "ToolTip_Lang_enGB", "ToolTip_Lang_koKR", "ToolTip_Lang_frFR",
            "ToolTip_Lang_deDE", "ToolTip_Lang_enCN", "ToolTip_Lang_enTW", "ToolTip_Lang_esES",
            "ToolTip_Lang_esMX", "ToolTip_Lang_ruRU", "ToolTip_Lang_ptPT", "ToolTip_Lang_ptBR",
            "ToolTip_Lang_itIT", "ToolTip_Lang_Unk",
            "ManaCostPercentage", "StartRecoveryCategory", "StartRecoveryTime", "MaxTargetLevel",
            "SpellFamilyName", "SpellFamilyFlags1", "SpellFamilyFlags2", "SpellFamilyFlags3",
            "MaxAffectedTargets", "DmgClass", "PreventionType", "StanceBarOrder",
            "DmgMultiplier1", "DmgMultiplier2", "DmgMultiplier3", "MinFactionId", "MinReputation",
            "RequiredAuraVision", "TotemCategory1", "TotemCategory2", "AreaGroupId", "SchoolMask",
            "RuneCostID", "PowerDisplayId", "EffectBonusMultiplier1", "EffectBonusMultiplier2",
            "EffectBonusMultiplier3", "SpellDescriptionVariable", "SpellDifficultyId"
        };

        public SpellDebugWindow()
        {
            InitializeComponent();
            LoadSpellsFromDbc();
        }

        private void LoadSpellsFromDbc()
        {
            var dbcPath = Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, "DBCFiles", "Spell.dbc");
            txtSql.Text = $"读取文件: {dbcPath}";
            
            if (!File.Exists(dbcPath))
            {
                txtCount.Text = $"文件不存在: {dbcPath}";
                dgSpells.ItemsSource = null;
                return;
            }
            
            try
            {
                var reader = new DbcReader(dbcPath);
                if (!reader.Load())
                {
                    txtCount.Text = "DBC文件加载失败";
                    return;
                }
                
                txtCount.Text = $"共 {reader.RecordCount} 条记录, {reader.FieldCount} 字段";
                
                var dt = new DataTable();
                dt.Columns.Add("Index", typeof(int));
                
                for (int f = 0; f < reader.FieldCount; f++)
                {
                    string colName = f < SpellFieldNames.Length ? SpellFieldNames[f] : $"Field_{f}";
                    dt.Columns.Add(colName, typeof(string));
                }
                
                int limit = Math.Min(reader.RecordCount, 200);
                
                for (int i = 0; i < limit; i++)
                {
                    var row = dt.NewRow();
                    row["Index"] = i;
                    
                    for (int f = 0; f < reader.FieldCount; f++)
                    {
                        string val;
                        
                        string strVal = reader.GetString(i, f);
                        if (!string.IsNullOrEmpty(strVal) && strVal.Length > 0)
                        {
                            val = strVal.Replace("\n", "\\n").Replace("\r", "\\r");
                            if (val.Length > 100)
                                val = val.Substring(0, 100) + "...";
                        }
                        else
                        {
                            uint intVal = reader.GetUInt32(i, f);
                            if (intVal != 0)
                            {
                                float floatVal = reader.GetFloat(i, f);
                                if (floatVal != 0 && Math.Abs(floatVal - intVal) > 0.001f)
                                    val = $"{intVal} ({floatVal:F2})";
                                else
                                    val = intVal.ToString();
                            }
                            else
                            {
                                val = "0";
                            }
                        }
                        
                        string colName = f < SpellFieldNames.Length ? SpellFieldNames[f] : $"Field_{f}";
                        row[colName] = val;
                    }
                    
                    dt.Rows.Add(row);
                }
                
                dgSpells.AutoGenerateColumns = true;
                dgSpells.ItemsSource = dt.DefaultView;
            }
            catch (System.Exception ex)
            {
                txtCount.Text = $"读取失败: {ex.Message}";
            }
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadSpellsFromDbc();
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
