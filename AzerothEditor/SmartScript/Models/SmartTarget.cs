using System;
using AzerothEditor.SmartScript.Data;

namespace AzerothEditor.SmartScript.Models
{
    public class SmartTarget : SmartBaseElement
    {
        private SmartAction? parent;
        private float x, y, z, o;

        public SmartTarget(int id) : base(id, 4, 0, 0) { }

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
            var data = SmartDataManager.Instance.GetById(SmartType.SmartTarget, Id);
            if (data == null) return $"Target {Id}";
            var readable = data.Description;
            if (DescriptionRules != null)
            {
                foreach (var rule in DescriptionRules)
                    if (!string.IsNullOrEmpty(rule.Description)) { readable = rule.Description; break; }
            }
            readable = FormatReadable(readable);
            readable = readable.Replace("{target_x}", X.ToString("F2"));
            readable = readable.Replace("{target_y}", Y.ToString("F2"));
            readable = readable.Replace("{target_z}", Z.ToString("F2"));
            readable = readable.Replace("{target_o}", O.ToString("F2"));
            return readable;
        }

        public SmartTarget Copy()
        {
            var copy = new SmartTarget(Id) { ReadableHint = ReadableHint, X = X, Y = Y, Z = Z, O = O };
            for (int i = 0; i < ParametersCount; i++) copy.SetParameter(i, GetParameter(i));
            return copy;
        }
    }
}
