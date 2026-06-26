using System;
using System.Text.RegularExpressions;
using AzerothEditor.SmartScript.Data;
using AzerothEditor.SmartScript.Models;

namespace AzerothEditor.SmartScript.Validation
{
    public interface ISmartValidationContext
    {
        public long GetEventParameter(int index);
        public long GetActionParameter(int index);
        public long GetTargetParameter(int index);
        public long GetSourceParameter(int index);
        public long GetTargetType();
        public long GetEventFlags();
        public int SourceType { get; }
    }

    public class SmartValidationContext : ISmartValidationContext
    {
        private readonly SmartScriptModel? _script;
        private readonly SmartEvent? _event;
        private readonly SmartAction? _action;

        public SmartValidationContext(SmartScriptModel? script, SmartEvent? ev, SmartAction? action)
        {
            _script = script;
            _event = ev;
            _action = action;
        }

        public int SourceType => _script?.SourceType ?? 0;

        public long GetEventParameter(int index)
        {
            var value = _event?.GetParameter(index) ?? 0;
            System.Diagnostics.Debug.WriteLine($"[SmartValidationContext] GetEventParameter({index}) = {value}");
            return value;
        }

        public long GetActionParameter(int index)
        {
            return _action?.GetParameter(index) ?? 0;
        }

        public long GetTargetParameter(int index)
        {
            return _action?.Target.GetParameter(index) ?? 0;
        }

        public long GetSourceParameter(int index)
        {
            return _action?.Source.GetParameter(index) ?? 0;
        }

        public long GetTargetType()
        {
            return _action?.Target.Id ?? 0;
        }

        public long GetEventFlags()
        {
            return _event?.Flags ?? 0;
        }
    }

    public class DescriptionRule
    {
        public string Description { get; }
        private readonly string? _condition;
        private readonly Regex _eventParamRegex = new(@"event\.param\((\d+)\)");
        private readonly Regex _actionParamRegex = new(@"action\.param\((\d+)\)");
        private readonly Regex _targetParamRegex = new(@"target\.param\((\d+)\)");
        private readonly Regex _sourceTypeRegex = new(@"script\.source_type\s*==\s*(\d+)");
        private readonly Regex _targetTypeRegex = new(@"target\.type\s*==\s*(\d+)");
        private readonly Regex _eventFlagsRegex = new(@"event\.flags\s*(&|\|)\s*(\d+)");
        private readonly Regex _comparisonRegex = new(@"(\w+)\.(\w+)\(?(\d*)\)?\s*(==|!=|>=|<=|>|<)\s*(\w+)\.(\w+)\(?(\d*)\)?");
        private readonly Regex _simpleComparisonRegex = new(@"(\w+)\.(\w+)\(?(\d*)\)?\s*(==|!=|>=|<=|>|<)\s*(\d+)");

        public DescriptionRule(SmartDescriptionRulesJsonData data)
        {
            Description = data.Description;
            _condition = data.Condition;
        }

        public bool Matches(ISmartValidationContext context)
        {
            if (string.IsNullOrEmpty(_condition))
                return true;

            try
            {
                var condition = _condition;
                
                var andParts = condition.Split(new[] { "&&" }, StringSplitOptions.RemoveEmptyEntries);
                foreach (var part in andParts)
                {
                    if (!EvaluatePart(part.Trim(), context))
                        return false;
                }
                
                return true;
            }
            catch
            {
                return true;
            }
        }

        private bool EvaluatePart(string part, ISmartValidationContext context)
        {
            var orParts = part.Split(new[] { "||" }, StringSplitOptions.RemoveEmptyEntries);
            foreach (var orPart in orParts)
            {
                if (EvaluateSingleCondition(orPart.Trim(), context))
                    return true;
            }
            return orParts.Length == 0 || false;
        }

        private bool EvaluateSingleCondition(string condition, ISmartValidationContext context)
        {
            System.Diagnostics.Debug.WriteLine($"[DescriptionRule] EvaluateSingleCondition: {condition}");
            
            if (condition.StartsWith("!"))
            {
                return !EvaluateSingleCondition(condition.Substring(1), context);
            }

            var match = _comparisonRegex.Match(condition);
            System.Diagnostics.Debug.WriteLine($"[DescriptionRule] Regex match success: {match.Success}");
            if (match.Success)
            {
                var leftObj = match.Groups[1].Value;
                var leftProp = match.Groups[2].Value;
                var leftIdx = match.Groups[3].Value;
                var op = match.Groups[4].Value;
                var rightObj = match.Groups[5].Value;
                var rightProp = match.Groups[6].Value;
                var rightIdx = match.Groups[7].Value;

                var leftVal = GetValue(leftObj, leftProp, leftIdx, context);
                var rightVal = GetValue(rightObj, rightProp, rightIdx, context);

                System.Diagnostics.Debug.WriteLine($"[DescriptionRule] Condition: {condition}");
                System.Diagnostics.Debug.WriteLine($"[DescriptionRule] Left: {leftObj}.{leftProp}({leftIdx}) = {leftVal}");
                System.Diagnostics.Debug.WriteLine($"[DescriptionRule] Right: {rightObj}.{rightProp}({rightIdx}) = {rightVal}");
                System.Diagnostics.Debug.WriteLine($"[DescriptionRule] Op: {op}, Result: {CompareValues(leftVal, op, rightVal)}");

                return CompareValues(leftVal, op, rightVal);
            }

            match = _simpleComparisonRegex.Match(condition);
            if (match.Success)
            {
                var leftObj = match.Groups[1].Value;
                var leftProp = match.Groups[2].Value;
                var leftIdx = match.Groups[3].Value;
                var op = match.Groups[4].Value;
                var rightVal = long.Parse(match.Groups[5].Value);

                var leftVal = GetValue(leftObj, leftProp, leftIdx, context);

                return CompareValues(leftVal, op, rightVal);
            }

            match = _sourceTypeRegex.Match(condition);
            if (match.Success)
            {
                var expectedType = int.Parse(match.Groups[1].Value);
                return context.SourceType == expectedType;
            }

            return true;
        }

        private long GetValue(string obj, string prop, string idxStr, ISmartValidationContext context)
        {
            int idx = 0;
            if (!string.IsNullOrEmpty(idxStr) && int.TryParse(idxStr, out var parsedIdx))
                idx = parsedIdx;

            return (obj, prop) switch
            {
                ("event", "param") => context.GetEventParameter(idx - 1),
                ("action", "param") => context.GetActionParameter(idx - 1),
                ("target", "param") => context.GetTargetParameter(idx - 1),
                ("source", "param") => context.GetSourceParameter(idx - 1),
                ("target", "type") => context.GetTargetType(),
                ("event", "flags") => context.GetEventFlags(),
                ("script", "source_type") => context.SourceType,
                _ => 0
            };
        }

        private bool CompareValues(long left, string op, long right)
        {
            return op switch
            {
                "==" => left == right,
                "!=" => left != right,
                ">=" => left >= right,
                "<=" => left <= right,
                ">" => left > right,
                "<" => left < right,
                _ => true
            };
        }
    }
}
