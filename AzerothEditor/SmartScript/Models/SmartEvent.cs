using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using AzerothEditor.SmartScript.Data;

namespace AzerothEditor.SmartScript.Models
{
    public class SmartEvent : SmartBaseElement
    {
        private bool isSelected;
        private int chance = 100;
        private int phases;
        private int flags;
        private int timerId;
        private int cooldownMin;
        private int cooldownMax;

        public SmartScriptModel? Parent { get; set; }
        public ObservableCollection<SmartAction> Actions { get; } = new();
        public ObservableCollection<SmartCondition> Conditions { get; } = new();

        public SmartEvent(int id) : base(id, 6, 0, 0) { }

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

        public int TimerId
        {
            get => timerId;
            set { if (timerId != value) { timerId = value; OnPropertyChanged(); OnPropertyChanged(nameof(TimerIdNumber)); InvalidateReadable(); } }
        }

        public long TimerIdNumber => timerId;

        public int CooldownMin
        {
            get => cooldownMin;
            set { if (cooldownMin != value) { cooldownMin = value; OnPropertyChanged(); InvalidateReadable(); } }
        }

        public int CooldownMax
        {
            get => cooldownMax;
            set { if (cooldownMax != value) { cooldownMax = value; OnPropertyChanged(); InvalidateReadable(); } }
        }

        public override SmartScriptModel? Script => Parent;
        public override SmartType SmartType => SmartType.SmartEvent;

        protected override string GenerateReadable()
        {
            var data = SmartDataManager.Instance.GetById(SmartType.SmartEvent, Id);
            if (data == null) return $"Event {Id}";
            var readable = data.Description;
            if (DescriptionRules != null)
            {
                foreach (var rule in DescriptionRules)
                    if (!string.IsNullOrEmpty(rule.Description)) { readable = rule.Description; break; }
            }
            return FormatReadable(readable);
        }

        public SmartEvent Copy()
        {
            var copy = new SmartEvent(Id) { ReadableHint = ReadableHint, Chance = Chance, Phases = Phases, Flags = Flags, TimerId = TimerId, CooldownMin = CooldownMin, CooldownMax = CooldownMax };
            for (int i = 0; i < ParametersCount; i++) copy.SetParameter(i, GetParameter(i));
            foreach (var action in Actions) copy.Actions.Add(action.Copy());
            foreach (var cond in Conditions) copy.Conditions.Add(cond.Copy());
            return copy;
        }
    }
}
