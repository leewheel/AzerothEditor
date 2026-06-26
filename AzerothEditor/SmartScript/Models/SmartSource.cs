using System;
using AzerothEditor.SmartScript.Data;
using SmartFormat;

namespace AzerothEditor.SmartScript.Models
{
    public class SmartSource : SmartBaseElement
    {
        private SmartAction? parent;

        public SmartSource(int id) : base(id, 4, 0, 0)
        {
            var sourceData = SmartDataManager.Instance.GetById(SmartType.SmartSource, id);
            if (sourceData != null)
            {
                ReadableHint = sourceData.Description;
                if (sourceData.DescriptionRules != null)
                {
                    DescriptionRules = new System.Collections.Generic.List<DescriptionRule>();
                    foreach (var ruleData in sourceData.DescriptionRules)
                    {
                        DescriptionRules.Add(new DescriptionRule(ruleData));
                    }
                }
            }
        }

        public SmartAction? Parent
        {
            get => parent;
            set { parent = value; }
        }

        public override SmartScriptModel? Script => Parent?.Script;
        public override SmartType SmartType => SmartType.SmartSource;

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
                var cnName = SmartDataManager.Instance.GetCnReadableName(SmartType.SmartSource, Id);
                return string.IsNullOrEmpty(cnName) ? $"Source {Id}" : cnName;
            }
            
            try
            {
                var result = Smart.Format(readable, new
                {
                    pram1 = GetParameterText(0),
                    pram2 = GetParameterText(1),
                    pram3 = GetParameterText(2),
                    pram4 = GetParameterText(3),
                    pram1value = GetParameter(0),
                    pram2value = GetParameter(1),
                    pram3value = GetParameter(2),
                    pram4value = GetParameter(3)
                });
                return result;
            }
            catch (Exception)
            {
                return $"Source {Id}";
            }
        }

        public SmartSource Copy()
        {
            var copy = new SmartSource(Id) { ReadableHint = ReadableHint };
            for (int i = 0; i < ParametersCount; i++) copy.SetParameter(i, GetParameter(i));
            return copy;
        }
    }
}
