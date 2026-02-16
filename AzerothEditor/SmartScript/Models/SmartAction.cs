using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using AzerothEditor.SmartScript.Data;

namespace AzerothEditor.SmartScript.Models
{
    public class SmartAction : SmartBaseElement
    {
        private bool isSelected;
        private SmartEvent? parent;
        private SmartSource source;
        private SmartTarget target;
        private string comment = "";
        private int indent;

        public SmartAction(int id, SmartSource source, SmartTarget target) : base(id, 7, 2, 0)
        {
            this.source = source ?? throw new ArgumentNullException(nameof(source));
            this.target = target ?? throw new ArgumentNullException(nameof(target));
            this.source.Parent = this;
            this.target.Parent = this;
            this.source.OnChanged += () => InvalidateReadable();
            this.target.OnChanged += () => InvalidateReadable();
        }

        public SmartEvent? Parent
        {
            get => parent;
            set
            {
                if (parent != null) parent.PropertyChanged -= ParentPropertyChanged;
                parent = value;
                if (value != null) value.PropertyChanged += ParentPropertyChanged;
            }
        }

        private void ParentPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(SmartEvent.IsSelected)) OnPropertyChanged(nameof(IsSelected));
        }

        public bool IsSelected
        {
            get => isSelected || (parent?.IsSelected ?? false);
            set { if (isSelected != value) { isSelected = value; OnPropertyChanged(); } }
        }

        public int Indent
        {
            get => indent;
            set { if (indent != value) { indent = value; OnPropertyChanged(); } }
        }

        public string Comment
        {
            get => comment;
            set { if (comment != value) { comment = value; OnPropertyChanged(); InvalidateReadable(); } }
        }

        public SmartSource Source => source;
        public SmartTarget Target => target;
        public override SmartScriptModel? Script => Parent?.Script;
        public override SmartType SmartType => SmartType.SmartAction;

        protected override string GenerateReadable()
        {
            var data = SmartDataManager.Instance.GetById(SmartType.SmartAction, Id);
            if (data == null) return $"Action {Id}";
            var readable = data.Description;
            if (DescriptionRules != null)
            {
                foreach (var rule in DescriptionRules)
                    if (!string.IsNullOrEmpty(rule.Description)) { readable = rule.Description; break; }
            }
            readable = FormatReadable(readable);
            readable = readable.Replace("{target}", $"[s]{Target.Readable}[/s]");
            readable = readable.Replace("{source}", $"[s]{Source.Readable}[/s]");
            readable = readable.Replace("{target_x}", Target.X.ToString("F2"));
            readable = readable.Replace("{target_y}", Target.Y.ToString("F2"));
            readable = readable.Replace("{target_z}", Target.Z.ToString("F2"));
            readable = readable.Replace("{target_o}", Target.O.ToString("F2"));
            readable = readable.Replace("{comment}", Comment);
            return readable;
        }

        public SmartAction Copy()
        {
            var copy = new SmartAction(Id, source.Copy(), target.Copy()) { ReadableHint = ReadableHint, Comment = Comment, Indent = Indent };
            for (int i = 0; i < ParametersCount; i++) copy.SetParameter(i, GetParameter(i));
            for (int i = 0; i < FloatParametersCount; i++) copy.SetFloatParameter(i, GetFloatParameter(i));
            return copy;
        }
    }
}
