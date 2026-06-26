using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using AzerothEditor.SmartScript.Data;
using AzerothEditor.SmartScript.Parameters;
using SmartFormat;

namespace AzerothEditor.SmartScript.Models
{
    public abstract class SmartBaseElement : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;
        public event Action OnChanged = delegate { };

        public abstract SmartScriptModel? Script { get; }
        public abstract SmartType SmartType { get; }
        public int Id { get; set; }
        public string? ReadableHint { get; set; }
        public List<DescriptionRule>? DescriptionRules { get; set; }
        public int ParametersCount { get; }
        public int FloatParametersCount { get; }
        public int StringParametersCount { get; }

        private readonly ParameterValueHolder<long>[] parameters;
        private readonly float[] floatParameters;
        private readonly string[] stringParameters;
        private bool readableDirty = true;
        private string readableCache = "";

        protected SmartBaseElement(int id, int paramCount, int floatParamCount, int stringParamCount)
        {
            Id = id;
            ParametersCount = paramCount;
            FloatParametersCount = floatParamCount;
            StringParametersCount = stringParamCount;
            parameters = new ParameterValueHolder<long>[paramCount];
            for (int i = 0; i < paramCount; i++)
            {
                parameters[i] = new ParameterValueHolder<long>(UnusedParameter.Instance, 0);
            }
            floatParameters = new float[floatParamCount];
            stringParameters = new string[stringParamCount];
            for (int i = 0; i < stringParamCount; i++) stringParameters[i] = "";
        }

        public ParameterValueHolder<long> GetParameterHolder(int index) => parameters[index];
        
        public long GetParameter(int index) => parameters[index].Value;
        public void SetParameter(int index, long value) 
        { 
            parameters[index].Value = value;
            InvalidateReadable(); 
        }
        
        public void SetParameterType(int index, string typeName)
        {
            var parameter = ParameterFactory.Instance.CreateLong(typeName);
            parameters[index].Parameter = parameter;
        }
        
        public float GetFloatParameter(int index) => floatParameters[index];
        public void SetFloatParameter(int index, float value) { floatParameters[index] = value; InvalidateReadable(); }
        public string GetStringParameter(int index) => stringParameters[index];
        public void SetStringParameter(int index, string value) { stringParameters[index] = value ?? ""; InvalidateReadable(); }

        protected abstract string GenerateReadable();

        public string Readable
        {
            get
            {
                if (readableDirty) { readableCache = GenerateReadable(); readableDirty = false; }
                return readableCache;
            }
        }

        public virtual void InvalidateReadable()
        {
            readableDirty = true;
            foreach (var p in parameters)
                p.RefreshString();
            OnPropertyChanged(nameof(Readable));
            OnChanged?.Invoke();
        }

        protected void OnPropertyChanged([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        protected string GetParameterText(int index)
        {
            if (index < 0 || index >= ParametersCount)
                return "0";
            return parameters[index].ToString(this);
        }
    }

    public class DescriptionRule
    {
        public string Description { get; set; } = "";
        public string? Condition { get; set; }
        
        public DescriptionRule() { }
        
        public DescriptionRule(SmartDescriptionRulesJsonData data)
        {
            Description = data.Description ?? "";
            Condition = data.Condition;
        }
        
        public bool Matches(SmartBaseElement element)
        {
            if (string.IsNullOrEmpty(Condition))
                return false;
            
            var parts = Condition.Split(new[] { "&&", "||" }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var part in parts)
            {
                var trimmed = part.Trim();
                if (trimmed.StartsWith("!"))
                {
                    var inner = trimmed.Substring(1).Trim();
                    if (EvaluateCondition(element, inner)) return false;
                }
                else
                {
                    if (!EvaluateCondition(element, trimmed)) return false;
                }
            }
            return true;
        }
        
        private bool EvaluateCondition(SmartBaseElement element, string condition)
        {
            var match = Regex.Match(condition, @"(\w+)\.(\w+)\((\d+)\)\s*(==|!=|>=|<=|>|<)\s*(?:(\w+)\.(\w+)\((\d+)\)|(\d+))");
            if (!match.Success) return false;
            
            var leftObj = match.Groups[1].Value;
            var leftProp = match.Groups[2].Value;
            var leftIdx = int.Parse(match.Groups[3].Value) - 1;
            var op = match.Groups[4].Value;
            
            var rightObj = match.Groups[5].Success ? match.Groups[5].Value : null;
            var rightProp = match.Groups[6].Success ? match.Groups[6].Value : null;
            var rightIdx = match.Groups[7].Success ? int.Parse(match.Groups[7].Value) - 1 : -1;
            var rightIsNumber = match.Groups[8].Success;
            var rightNumber = rightIsNumber ? long.Parse(match.Groups[8].Value) : 0;
            
            long leftValue = 0;
            long rightValue = 0;
            
            if (leftObj == "event" && leftProp == "param")
            {
                if (element is SmartEvent evt && leftIdx >= 0 && leftIdx < evt.ParametersCount)
                    leftValue = evt.GetParameter(leftIdx);
            }
            else if (leftObj == "action" && leftProp == "param")
            {
                if (element is SmartAction action && leftIdx >= 0 && leftIdx < action.ParametersCount)
                    leftValue = action.GetParameter(leftIdx);
            }
            else if (leftObj == "target" && leftProp == "param")
            {
                if (element is SmartAction action && leftIdx >= 0 && leftIdx < action.Target.ParametersCount)
                    leftValue = action.Target.GetParameter(leftIdx);
            }
            else if (leftObj == "script" && leftProp == "source_type")
            {
                leftValue = element.Script?.SourceType ?? 0;
            }
            
            if (rightIsNumber)
            {
                rightValue = rightNumber;
            }
            else if (rightObj != null && rightProp == "param" && rightIdx >= 0)
            {
                if (rightObj == "event" && element is SmartEvent evt && rightIdx < evt.ParametersCount)
                    rightValue = evt.GetParameter(rightIdx);
                else if (rightObj == "action" && element is SmartAction act && rightIdx < act.ParametersCount)
                    rightValue = act.GetParameter(rightIdx);
                else if (rightObj == "target" && element is SmartAction act2 && rightIdx < act2.Target.ParametersCount)
                    rightValue = act2.Target.GetParameter(rightIdx);
            }
            else if (long.TryParse(match.Groups[5].Value, out var val))
            {
                rightValue = val;
            }
            
            return op switch
            {
                "==" => leftValue == rightValue,
                "!=" => leftValue != rightValue,
                ">=" => leftValue >= rightValue,
                "<=" => leftValue <= rightValue,
                ">" => leftValue > rightValue,
                "<" => leftValue < rightValue,
                _ => false
            };
        }
    }
}
