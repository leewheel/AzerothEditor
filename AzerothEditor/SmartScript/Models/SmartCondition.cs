using System;
using AzerothEditor.SmartScript.Data;

namespace AzerothEditor.SmartScript.Models
{
    public class SmartCondition : SmartBaseElement
    {
        private bool isSelected;
        private SmartEvent? parent;
        private int conditionType;
        private int conditionTarget;
        private int conditionValue1;
        private int conditionValue2;
        private int conditionValue3;
        private string comment = "";

        public SmartCondition(int type) : base(type, 3, 0, 0)
        {
            conditionType = type;
        }

        public SmartEvent? Parent
        {
            get => parent;
            set { parent = value; }
        }

        public bool IsSelected
        {
            get => isSelected;
            set { if (isSelected != value) { isSelected = value; OnPropertyChanged(); } }
        }

        public int ConditionType { get => conditionType; set { conditionType = value; InvalidateReadable(); } }
        public int ConditionTarget { get => conditionTarget; set { conditionTarget = value; InvalidateReadable(); } }
        public int ConditionValue1 { get => conditionValue1; set { conditionValue1 = value; InvalidateReadable(); } }
        public int ConditionValue2 { get => conditionValue2; set { conditionValue2 = value; InvalidateReadable(); } }
        public int ConditionValue3 { get => conditionValue3; set { conditionValue3 = value; InvalidateReadable(); } }
        public string Comment { get => comment; set { comment = value; OnPropertyChanged(); } }

        public override SmartScriptModel? Script => Parent?.Script;
        public override SmartType SmartType => SmartType.SmartEvent;

        protected override string GenerateReadable()
        {
            return $"Condition {conditionType}: {conditionValue1}, {conditionValue2}, {conditionValue3}";
        }

        public SmartCondition Copy()
        {
            var copy = new SmartCondition(conditionType) { ConditionTarget = conditionTarget, ConditionValue1 = conditionValue1, ConditionValue2 = conditionValue2, ConditionValue3 = conditionValue3, Comment = comment };
            return copy;
        }
    }
}
