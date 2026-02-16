using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using AzerothEditor.SmartScript.Data;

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

        private readonly long[] parameters;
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
            parameters = new long[paramCount];
            floatParameters = new float[floatParamCount];
            stringParameters = new string[stringParamCount];
            for (int i = 0; i < stringParamCount; i++) stringParameters[i] = "";
        }

        public long GetParameter(int index) => parameters[index];
        public void SetParameter(int index, long value) { parameters[index] = value; InvalidateReadable(); }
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
            OnPropertyChanged(nameof(Readable));
            OnChanged?.Invoke();
        }

        protected void OnPropertyChanged([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        protected string FormatReadable(string template)
        {
            if (string.IsNullOrEmpty(template)) return $"Unknown {SmartType}({Id})";
            var result = template;
            for (int i = 0; i < ParametersCount; i++)
            {
                result = result.Replace($"{{pram{i + 1}}}", $"[p]{GetParameter(i)}[/p]");
                result = result.Replace($"{{pram{i + 1}value}}", GetParameter(i).ToString());
            }
            for (int i = 0; i < FloatParametersCount; i++)
            {
                result = result.Replace($"{{fpram{i + 1}}}", $"[p]{GetFloatParameter(i)}[/p]");
                result = result.Replace($"{{fpram{i + 1}value}}", GetFloatParameter(i).ToString("F2"));
            }
            for (int i = 0; i < StringParametersCount; i++)
            {
                result = result.Replace($"{{spram{i + 1}}}", $"[p]{GetStringParameter(i)}[/p]");
                result = result.Replace($"{{spram{i + 1}value}}", GetStringParameter(i));
            }
            result = Regex.Replace(result, @"\{[a-zA-Z0-9_]+\}", "");
            return result;
        }
    }

    public class DescriptionRule
    {
        public string Description { get; set; } = "";
        public string? Condition { get; set; }
    }
}
