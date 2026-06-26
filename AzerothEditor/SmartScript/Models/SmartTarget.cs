using System;
using AzerothEditor.SmartScript.Data;
using SmartFormat;

namespace AzerothEditor.SmartScript.Models
{
    public class SmartTarget : SmartBaseElement
    {
        private SmartAction? parent;
        private float x, y, z, o;

        public SmartTarget(int id) : base(id, 4, 0, 0)
        {
            var targetData = SmartDataManager.Instance.GetById(SmartType.SmartTarget, id);
            if (targetData != null)
            {
                var cnTranslation = SmartDataManager.Instance.GetCnTranslation(SmartType.SmartTarget, id);
                if (cnTranslation != null && !string.IsNullOrEmpty(cnTranslation.Description))
                {
                    ReadableHint = cnTranslation.Description;
                }
                else
                {
                    ReadableHint = targetData.Description;
                }
                
                if (targetData.DescriptionRules != null)
                {
                    DescriptionRules = new System.Collections.Generic.List<DescriptionRule>();
                    foreach (var ruleData in targetData.DescriptionRules)
                    {
                        DescriptionRules.Add(new DescriptionRule(ruleData));
                    }
                }
                
                if (targetData.Parameters != null)
                {
                    for (int i = 0; i < targetData.Parameters.Count && i < ParametersCount; i++)
                    {
                        var paramType = targetData.Parameters[i].Type;
                        SetParameterType(i, paramType);
                    }
                }
            }
        }

        public SmartAction? Parent
        {
            get => parent;
            set { parent = value; }
        }

        public float X { get => x; set { if (x != value) { x = value; InvalidateReadable(); } } }
        public float Y { get => y; set { if (y != value) { y = value; InvalidateReadable(); } } }
        public float Z { get => z; set { if (z != value) { z = value; InvalidateReadable(); } } }
        public float O { get => o; set { if (o != value) { o = value; InvalidateReadable(); } } }

        public override SmartScriptModel? Script => Parent?.Script;
        public override SmartType SmartType => SmartType.SmartTarget;

        public string GetCoords() => X != 0 || Y != 0 || Z != 0 ? $"{X:F2}, {Y:F2}, {Z:F2}" : "";
        public string GetPosition() => X != 0 || Y != 0 || Z != 0 || O != 0 ? $"({X:F2}, {Y:F2}, {Z:F2}, {O:F2})" : "";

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
                var cnName = SmartDataManager.Instance.GetCnReadableName(SmartType.SmartTarget, Id);
                return string.IsNullOrEmpty(cnName) ? $"Target {Id}" : cnName;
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
                    pram4value = GetParameter(3),
                    x = X.ToString(System.Globalization.CultureInfo.InvariantCulture),
                    y = Y.ToString(System.Globalization.CultureInfo.InvariantCulture),
                    z = Z.ToString(System.Globalization.CultureInfo.InvariantCulture),
                    o = O.ToString(System.Globalization.CultureInfo.InvariantCulture),
                    coords = GetCoords(),
                    position = GetPosition()
                });
                return result;
            }
            catch (Exception)
            {
                return $"Target {Id}";
            }
        }

        public SmartTarget Copy()
        {
            var copy = new SmartTarget(Id) { ReadableHint = ReadableHint, X = X, Y = Y, Z = Z, O = O };
            for (int i = 0; i < ParametersCount; i++) copy.SetParameter(i, GetParameter(i));
            return copy;
        }
    }
}
