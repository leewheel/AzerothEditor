namespace AzerothEditor.Models;

public class CreatureTemplate
{
    public int Entry { get; set; }
    public int DifficultyEntry1 { get; set; }
    public int DifficultyEntry2 { get; set; }
    public int DifficultyEntry3 { get; set; }
    public int KillCredit1 { get; set; }
    public int KillCredit2 { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Subname { get; set; } = string.Empty;
    public string IconName { get; set; } = string.Empty;
    public int GossipMenuId { get; set; }
    public int MinLevel { get; set; } = 1;
    public int MaxLevel { get; set; } = 1;
    public int Exp { get; set; }
    public int Faction { get; set; }
    public int NpcFlag { get; set; }
    public float SpeedWalk { get; set; } = 1;
    public float SpeedRun { get; set; } = 1.14286f;
    public float SpeedSwim { get; set; } = 1;
    public float SpeedFlight { get; set; } = 1;
    public float DetectionRange { get; set; } = 1;
    public float Scale { get; set; } = 1;
    public int Rank { get; set; }
    public int DmgSchool { get; set; }
    public float DamageModifier { get; set; } = 1;
    public int BaseAttackTime { get; set; }
    public int RangeAttackTime { get; set; }
    public int BaseVariance { get; set; }
    public int RangeVariance { get; set; }
    public int UnitClass { get; set; } = 1;
    public int UnitFlags { get; set; }
    public int UnitFlags2 { get; set; }
    public int DynamicFlags { get; set; }
    public int Family { get; set; }
    public int Type { get; set; }
    public int TypeFlags { get; set; }
    public int LootId { get; set; }
    public int PickpocketLoot { get; set; }
    public int SkinLoot { get; set; }
    public int PetSpellDataId { get; set; }
    public int VehicleId { get; set; }
    public int MinGold { get; set; }
    public int MaxGold { get; set; }
    public string AiName { get; set; } = string.Empty;
    public int MovementType { get; set; }
    public float HoverHeight { get; set; } = 1;
    public float HealthModifier { get; set; } = 1;
    public float ManaModifier { get; set; } = 1;
    public float ArmorModifier { get; set; } = 1;
    public float ExperienceModifier { get; set; } = 1;
    public int RacialLeader { get; set; }
    public int MovementId { get; set; }
    public int RegenHealth { get; set; } = 1;
    public int MechanicImmuneMask { get; set; }
    public int SpellSchoolImmuneMask { get; set; }
    public int FlagsExtra { get; set; }
    public string ScriptName { get; set; } = string.Empty;
    public int VerifiedBuild { get; set; }
}
