using System.Collections.Generic;
using AzerothEditor.Services;
using AzerothEditor.SmartScript.Models;

namespace AzerothEditor.SmartScript.Parameters
{
    public class UnusedParameter : IParameter<long>
    {
        public static UnusedParameter Instance { get; } = new UnusedParameter();
        public string? Prefix => null;
        public bool HasItems => false;
        public Dictionary<long, SelectOption>? Items => null;
        public string ToString(long value) => value.ToString();
    }

    public class FloatParameter : IParameter<long>
    {
        public static FloatParameter Instance { get; } = new FloatParameter();
        public string? Prefix => null;
        public bool HasItems => false;
        public Dictionary<long, SelectOption>? Items => null;
        public string ToString(long value) => (value / 1000.0f).ToString("F1");
    }

    public class SpellParameter : IParameter<long>
    {
        public static SpellParameter Instance { get; } = new SpellParameter();
        public string? Prefix => null;
        public bool HasItems => false;
        public Dictionary<long, SelectOption>? Items => null;
        
        public string ToString(long value)
        {
            if (value <= 0)
                return value.ToString();
            
            var spell = GameDataService.Instance.GetSpell((uint)value);
            if (spell != null)
            {
                var name = !string.IsNullOrEmpty(spell.NameCn) ? spell.NameCn : spell.Name;
                if (!string.IsNullOrEmpty(name))
                    return $"{name} ({value})";
            }
            
            var dbcSpell = DbcStore.GetSpell((uint)value);
            if (dbcSpell != null && !string.IsNullOrEmpty(dbcSpell.DisplayName))
                return $"{dbcSpell.DisplayName} ({value})";
            
            return $"Spell {value}";
        }
    }

    public class CreatureTextParameter : IContextualParameter<long, SmartBaseElement>
    {
        public static CreatureTextParameter Instance { get; } = new CreatureTextParameter();
        public string? Prefix => null;
        public bool HasItems => false;
        public Dictionary<long, SelectOption>? Items => null;
        
        public string ToString(long value)
        {
            return value.ToString();
        }
        
        public string ToString(long value, SmartBaseElement context)
        {
            if (value < 0)
                return value.ToString();
            
            var entry = GetEntryFromContext(context);
            if (entry <= 0)
                return $"组 {value}";
            
            if (!GameDataService.Instance.CreatureTexts.TryGetValue((uint)entry, out var texts))
            {
                return $"组 {value}";
            }
            
            if (texts == null || texts.Count == 0)
                return $"组 {value}";
            
            var groupTexts = texts.Where(t => t.GroupId == (uint)value).ToList();
            if (groupTexts.Count == 0)
                return $"组 {value}";
            
            var firstText = groupTexts.First();
            var finalText = !string.IsNullOrEmpty(firstText.TextCn) ? firstText.TextCn : firstText.Text;
            
            if (!string.IsNullOrWhiteSpace(finalText))
            {
                if (finalText.Length > 40)
                    finalText = finalText.Substring(0, 40) + "...";
                var countStr = groupTexts.Count > 1 ? $" (共{groupTexts.Count}条)" : "";
                return $"\"{finalText}\"{countStr}";
            }
            
            return $"组 {value}";
        }
        
        private static long GetEntryFromContext(SmartBaseElement context)
        {
            if (context == null)
                return 0;
            
            var script = context.Script;
            if (script == null)
                return 0;
            
            var entry = script.EntryOrGuid;
            
            if (context is SmartAction action)
            {
                if (action.Source.Id == 1)
                {
                    return entry > 0 ? entry : 0;
                }
            }
            
            return entry > 0 ? entry : 0;
        }
    }

    public class CreatureParameter : IParameter<long>
    {
        public static CreatureParameter Instance { get; } = new CreatureParameter();
        public string? Prefix => null;
        public bool HasItems => false;
        public Dictionary<long, SelectOption>? Items => null;
        
        public string ToString(long value)
        {
            if (value <= 0)
                return value.ToString();
            
            var creature = GameDataService.Instance.GetCreature((uint)value);
            if (creature != null)
            {
                var name = !string.IsNullOrEmpty(creature.NameCn) ? creature.NameCn : creature.Name;
                return $"{name} ({value})";
            }
            
            return $"Creature {value}";
        }
    }

    public class ItemParameter : IParameter<long>
    {
        public static ItemParameter Instance { get; } = new ItemParameter();
        public string? Prefix => null;
        public bool HasItems => false;
        public Dictionary<long, SelectOption>? Items => null;
        
        public string ToString(long value)
        {
            if (value <= 0)
                return value.ToString();
            
            var item = DbcStore.GetItem((uint)value);
            if (item != null && !string.IsNullOrEmpty(item.DisplayName))
                return $"{item.DisplayName} ({value})";
            
            return $"Item {value}";
        }
    }

    public class QuestParameter : IParameter<long>
    {
        public static QuestParameter Instance { get; } = new QuestParameter();
        public string? Prefix => null;
        public bool HasItems => false;
        public Dictionary<long, SelectOption>? Items => null;
        
        public string ToString(long value)
        {
            if (value <= 0)
                return value.ToString();
            
            var quest = GameDataService.Instance.GetQuest((uint)value);
            if (quest != null)
            {
                var title = !string.IsNullOrEmpty(quest.TitleCn) ? quest.TitleCn : quest.Title;
                return $"{title} ({value})";
            }
            
            return $"Quest {value}";
        }
    }

    public class AreaParameter : IParameter<long>
    {
        public static AreaParameter Instance { get; } = new AreaParameter();
        public string? Prefix => null;
        public bool HasItems => false;
        public Dictionary<long, SelectOption>? Items => null;
        
        public string ToString(long value)
        {
            if (value <= 0)
                return value.ToString();
            
            var area = DbcStore.GetArea((uint)value);
            if (area != null && !string.IsNullOrEmpty(area.DisplayName))
                return $"{area.DisplayName} ({value})";
            
            return $"Area {value}";
        }
    }

    public class EmoteParameter : IParameter<long>
    {
        public static EmoteParameter Instance { get; } = new EmoteParameter();
        public string? Prefix => null;
        public bool HasItems => false;
        public Dictionary<long, SelectOption>? Items => null;
        
        public string ToString(long value)
        {
            if (value <= 0)
                return value.ToString();
            
            var emote = DbcStore.GetEmote((uint)value);
            if (emote != null && !string.IsNullOrEmpty(emote.Name))
                return $"{emote.Name} ({value})";
            
            return $"Emote {value}";
        }
    }

    public class SkillParameter : IParameter<long>
    {
        public static SkillParameter Instance { get; } = new SkillParameter();
        public string? Prefix => null;
        public bool HasItems => false;
        public Dictionary<long, SelectOption>? Items => null;
        
        public string ToString(long value)
        {
            if (value <= 0)
                return value.ToString();
            
            var skill = DbcStore.GetSkillLine((uint)value);
            if (skill != null && !string.IsNullOrEmpty(skill.DisplayName))
                return $"{skill.DisplayName} ({value})";
            
            return $"Skill {value}";
        }
    }

    public class AchievementParameter : IParameter<long>
    {
        public static AchievementParameter Instance { get; } = new AchievementParameter();
        public string? Prefix => null;
        public bool HasItems => false;
        public Dictionary<long, SelectOption>? Items => null;
        
        public string ToString(long value)
        {
            if (value <= 0)
                return value.ToString();
            
            var achievement = DbcStore.GetAchievement((uint)value);
            if (achievement != null && !string.IsNullOrEmpty(achievement.DisplayName))
                return $"{achievement.DisplayName} ({value})";
            
            return $"Achievement {value}";
        }
    }
}
