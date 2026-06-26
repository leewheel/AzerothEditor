using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using AzerothEditor.SmartScript.Data;
using AzerothEditor.SmartScript.Parameters;
using SmartFormat;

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
            
            var actionData = SmartDataManager.Instance.GetById(SmartType.SmartAction, id);
            if (actionData != null)
            {
                var cnTranslation = SmartDataManager.Instance.GetCnTranslation(SmartType.SmartAction, id);
                if (cnTranslation != null && !string.IsNullOrEmpty(cnTranslation.Description))
                {
                    ReadableHint = cnTranslation.Description;
                }
                else
                {
                    ReadableHint = actionData.Description;
                }
                
                if (actionData.DescriptionRules != null)
                {
                    DescriptionRules = new List<DescriptionRule>();
                    foreach (var ruleData in actionData.DescriptionRules)
                    {
                        DescriptionRules.Add(new DescriptionRule(ruleData));
                    }
                }
                
                if (actionData.Parameters != null)
                {
                    for (int i = 0; i < actionData.Parameters.Count && i < ParametersCount; i++)
                    {
                        var paramType = actionData.Parameters[i].Type;
                        SetParameterType(i, paramType);
                    }
                }
            }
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
                var cnName = SmartDataManager.Instance.GetCnReadableName(SmartType.SmartAction, Id);
                return string.IsNullOrEmpty(cnName) ? $"Action {Id}" : cnName;
            }
            
            try
            {
                var result = Smart.Format(readable, new
                {
                    target = Target.Readable,
                    source = Source.Readable,
                    targetcoords = $"({Target.X:F2}, {Target.Y:F2}, {Target.Z:F2})",
                    hascoords = Target.X != 0 || Target.Y != 0 || Target.Z != 0 || Target.O != 0,
                    target_position = $"({Target.X:F2}, {Target.Y:F2}, {Target.Z:F2})",
                    targetid = Target.Id,
                    sourceid = Source.Id,
                    pram1 = GetParameterText(0),
                    pram2 = GetParameterText(1),
                    pram3 = GetParameterText(2),
                    pram4 = GetParameterText(3),
                    pram5 = GetParameterText(4),
                    pram6 = GetParameterText(5),
                    pram7 = GetParameterText(6),
                    fpram1 = GetFloatParameter(0).ToString("F2", CultureInfo.InvariantCulture),
                    fpram2 = GetFloatParameter(1).ToString("F2", CultureInfo.InvariantCulture),
                    fpram1value = GetFloatParameter(0),
                    fpram2value = GetFloatParameter(1),
                    pram1value = GetParameter(0),
                    pram2value = GetParameter(1),
                    pram3value = GetParameter(2),
                    pram4value = GetParameter(3),
                    pram5value = GetParameter(4),
                    pram6value = GetParameter(5),
                    pram7value = GetParameter(6),
                    target_x = Target.X.ToString(CultureInfo.InvariantCulture),
                    target_y = Target.Y.ToString(CultureInfo.InvariantCulture),
                    target_z = Target.Z.ToString(CultureInfo.InvariantCulture),
                    target_o = Target.O.ToString(CultureInfo.InvariantCulture),
                    comment = Comment
                });
                return result;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Smart.Format error: {ex.Message}");
                return $"Action {Id}";
            }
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
