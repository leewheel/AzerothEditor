using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using AzerothEditor.SmartScript.Data;
using AzerothEditor.SmartScript.Parameters;
using SmartFormat;

namespace AzerothEditor.SmartScript.Models
{
    public class SmartEvent : SmartBaseElement
    {
        private bool isSelected;
        private int lineId;
        private int chance = 100;
        private int phases;
        private int flags;

        public SmartScriptModel? Parent { get; set; }
        public ObservableCollection<SmartAction> Actions { get; } = new();
        public ObservableCollection<SmartCondition> Conditions { get; } = new();

        public SmartEvent(int eventTypeId) : base(eventTypeId, 6, 0, 0)
        {
            var eventData = SmartDataManager.Instance.GetById(SmartType.SmartEvent, eventTypeId);
            if (eventData != null)
            {
                var cnTranslation = SmartDataManager.Instance.GetCnTranslation(SmartType.SmartEvent, eventTypeId);
                if (cnTranslation != null && !string.IsNullOrEmpty(cnTranslation.Description))
                {
                    ReadableHint = cnTranslation.Description;
                }
                else
                {
                    ReadableHint = eventData.Description;
                }
                
                if (eventData.DescriptionRules != null)
                {
                    DescriptionRules = new List<DescriptionRule>();
                    foreach (var ruleData in eventData.DescriptionRules)
                    {
                        DescriptionRules.Add(new DescriptionRule(ruleData));
                    }
                }
                
                if (eventData.Parameters != null)
                {
                    for (int i = 0; i < eventData.Parameters.Count && i < ParametersCount; i++)
                    {
                        var paramType = eventData.Parameters[i].Type;
                        SetParameterType(i, paramType);
                    }
                }
            }
        }

        public int EventTypeId => Id;
        
        public int LineId
        {
            get => lineId;
            set { if (lineId != value) { lineId = value; OnPropertyChanged(); } }
        }

        public bool IsSelected
        {
            get => isSelected;
            set { if (isSelected != value) { isSelected = value; OnPropertyChanged(); } }
        }

        public int Chance
        {
            get => chance;
            set { if (chance != value) { chance = value; OnPropertyChanged(); OnPropertyChanged(nameof(ChanceString)); InvalidateReadable(); } }
        }

        public string? ChanceString => chance == 100 ? null : $"{chance}%";

        public int Phases
        {
            get => phases;
            set { if (phases != value) { phases = value; OnPropertyChanged(); InvalidateReadable(); } }
        }

        public int Flags
        {
            get => flags;
            set { if (flags != value) { flags = value; OnPropertyChanged(); InvalidateReadable(); } }
        }

        public override SmartScriptModel? Script => Parent;
        public override SmartType SmartType => SmartType.SmartEvent;

        protected override string GenerateReadable()
        {
            string? readable = ReadableHint;
            
            if (DescriptionRules != null && DescriptionRules.Count > 0)
            {
                foreach (var rule in DescriptionRules)
                {
                    if (rule.Matches(this))
                    {
                        readable = rule.Description;
                        break;
                    }
                }
            }
            
            if (string.IsNullOrEmpty(readable))
            {
                var cnName = SmartDataManager.Instance.GetCnReadableName(SmartType.SmartEvent, Id);
                return string.IsNullOrEmpty(cnName) ? $"Event {Id}" : cnName;
            }
            
            try
            {
                var result = Smart.Format(readable, new
                {
                    pram1 = GetParameterText(0),
                    pram2 = GetParameterText(1),
                    pram3 = GetParameterText(2),
                    pram4 = GetParameterText(3),
                    pram5 = GetParameterText(4),
                    pram6 = GetParameterText(5),
                    pram1value = GetParameter(0),
                    pram2value = GetParameter(1),
                    pram3value = GetParameter(2),
                    pram4value = GetParameter(3),
                    pram5value = GetParameter(4),
                    pram6value = GetParameter(5)
                });
                return result;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Smart.Format error: {ex.Message}");
                return $"Event {Id}";
            }
        }

        public SmartEvent Copy()
        {
            var copy = new SmartEvent(Id) { ReadableHint = ReadableHint, Chance = Chance, Phases = Phases, Flags = Flags, LineId = LineId };
            for (int i = 0; i < ParametersCount; i++) copy.SetParameter(i, GetParameter(i));
            foreach (var action in Actions) copy.Actions.Add(action.Copy());
            foreach (var cond in Conditions) copy.Conditions.Add(cond.Copy());
            return copy;
        }
    }
}
