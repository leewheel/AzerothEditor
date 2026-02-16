using System;
using AzerothEditor.SmartScript.Data;

namespace AzerothEditor.SmartScript.Models
{
    public class SmartSource : SmartBaseElement
    {
        private SmartAction? parent;

        public SmartSource(int id) : base(id, 4, 0, 0) { }

        public SmartAction? Parent
        {
            get => parent;
            set { parent = value; }
        }

        public override SmartScriptModel? Script => Parent?.Script;
        public override SmartType SmartType => SmartType.SmartSource;

        protected override string GenerateReadable()
        {
            var data = SmartDataManager.Instance.GetById(SmartType.SmartSource, Id);
            if (data == null) return $"Source {Id}";
            var readable = data.Description;
            if (DescriptionRules != null)
            {
                foreach (var rule in DescriptionRules)
                    if (!string.IsNullOrEmpty(rule.Description)) { readable = rule.Description; break; }
            }
            return FormatReadable(readable);
        }

        public SmartSource Copy()
        {
            var copy = new SmartSource(Id) { ReadableHint = ReadableHint };
            for (int i = 0; i < ParametersCount; i++) copy.SetParameter(i, GetParameter(i));
            return copy;
        }
    }
}
