using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace AzerothEditor.SmartScript.Data
{
    [Flags]
    public enum SmartSourceTargetType
    {
        None = 0,
        Creature = 1,
        GameObject = 2,
        Player = 4,
        AreaTrigger = 8,
        Dummy = 16,
        Conversation = 32,
        BattlePet = 64,
        DynObj = 128,
        Position = 256,
        Aura = 512,
        Spell = 1024,
        Null = 2048,
        Self = 0x800000,
        Unit = Creature | Player,
        WorldObject = Unit | GameObject | AreaTrigger | Dummy | Conversation | DynObj
    }

    [Flags]
    public enum ActionFlags
    {
        None = 0,
        Await = 1,
        Async = 2,
        BeginAwait = 4,
        IncreaseIndent = 8,
        DecreaseIndent = 16,
        ConditionInParameter1 = 32,
        WaitAction = 64,
        NeedsAwait = 128,
        MustBeLast = 256,
        AwaitAction = 512,
        SynchronizeParam12 = 1024,
        SynchronizeParam34 = 2048,
    }

    public class SmartGenericJsonData
    {
        [JsonPropertyName("id")] public int Id { get; set; }
        [JsonPropertyName("name")] public string Name { get; set; } = "";
        [JsonPropertyName("name_readable")] public string NameReadable { get; set; } = "";
        [JsonPropertyName("help")] public string Help { get; set; } = "";
        [JsonPropertyName("deprecated")] public bool Deprecated { get; set; }
        [JsonPropertyName("parameters")] public List<SmartParameterJsonData>? Parameters { get; set; }
        [JsonPropertyName("fparameters")] public List<SmartFloatParameterJsonData>? FloatParameters { get; set; }
        [JsonPropertyName("sparameters")] public List<SmartStringParameterJsonData>? StringParameters { get; set; }
        [JsonPropertyName("description")] public string Description { get; set; } = "";
        [JsonPropertyName("types")] public SmartSourceTargetType RawTypes { get; set; }
        [JsonPropertyName("is_only_target")] public bool IsOnlyTarget { get; set; }
        [JsonPropertyName("sources")] public SmartSourceTargetType Sources { get; set; }
        [JsonPropertyName("tags")] public List<string>? Tags { get; set; }
        [JsonPropertyName("do_not_propose_target")] public bool DoNotProposeTarget { get; set; }
        [JsonPropertyName("target_types")] public SmartSourceTargetType TargetTypes { get; set; }
        [JsonPropertyName("implicit_source")] public string? ImplicitSource { get; set; }
        [JsonPropertyName("source_in_action")] public bool SourceStoreInAction { get; set; }
        [JsonPropertyName("uses_target_position")] public bool UsesTargetPosition { get; set; }
        [JsonPropertyName("target_is_source")] public bool TargetIsSource { get; set; }
        [JsonPropertyName("is_timed")] public bool IsTimed { get; set; }
        [JsonPropertyName("is_invoker")] public bool IsInvoker { get; set; }
        [JsonPropertyName("flags")] public ActionFlags Flags { get; set; }
        [JsonPropertyName("comment_field")] public string? CommentField { get; set; }
        [JsonPropertyName("replace_with_id")] public int? ReplaceWithId { get; set; }
        [JsonPropertyName("usable_with_script_types")] public int? UsableWithScriptTypes { get; set; }
        [JsonPropertyName("usable_with_event_types")] public List<int>? UsableWithEventTypes { get; set; }
        [JsonPropertyName("description_rules")] public List<SmartDescriptionRulesJsonData>? DescriptionRules { get; set; }
        [JsonPropertyName("rules")] public List<SmartRule>? Rules { get; set; }
        [JsonPropertyName("search_tags")] public string? SearchTags { get; set; }
        [JsonPropertyName("default_for")] public int? DefaultFor { get; set; }
        public bool HasParameters() => Parameters != null && Parameters.Count > 0;
    }

    public class SmartParameterJsonData
    {
        [JsonPropertyName("name")] public string Name { get; set; } = "";
        [JsonPropertyName("description")] public string Description { get; set; } = "";
        [JsonPropertyName("type")] public string Type { get; set; } = "Parameter";
        [JsonPropertyName("required")] public bool Required { get; set; }
        [JsonPropertyName("defaultVal")] public long DefaultVal { get; set; }
        [JsonPropertyName("enter_to_accept")] public bool EnterToAccept { get; set; }
        [JsonPropertyName("values")] public Dictionary<long, string>? Values { get; set; }
    }

    public class SmartFloatParameterJsonData
    {
        [JsonPropertyName("name")] public string Name { get; set; } = "";
        [JsonPropertyName("description")] public string Description { get; set; } = "";
        [JsonPropertyName("defaultVal")] public float DefaultVal { get; set; }
    }

    public class SmartStringParameterJsonData
    {
        [JsonPropertyName("name")] public string Name { get; set; } = "";
        [JsonPropertyName("description")] public string Description { get; set; } = "";
        [JsonPropertyName("defaultVal")] public string DefaultVal { get; set; } = "";
    }

    public class SmartDescriptionRulesJsonData
    {
        [JsonPropertyName("description")] public string Description { get; set; } = "";
        [JsonPropertyName("condition")] public string? Condition { get; set; }
    }

    public class SmartRule
    {
        [JsonPropertyName("rule")] public string Rule { get; set; } = "";
        [JsonPropertyName("description")] public string Description { get; set; } = "";
        [JsonPropertyName("level")] public string Level { get; set; } = "Info";
    }

    public class SmartGroupsJsonData
    {
        [JsonPropertyName("name")] public string Name { get; set; } = "";
        [JsonPropertyName("group_members")] public List<string> Members { get; set; } = new();
    }
}
