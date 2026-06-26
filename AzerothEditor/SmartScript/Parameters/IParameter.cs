using System.Collections.Generic;

namespace AzerothEditor.SmartScript.Parameters
{
    public interface IParameter
    {
        string? Prefix { get; }
        bool HasItems { get; }
    }

    public interface IParameter<T> : IParameter where T : notnull
    {
        string ToString(T value);
        Dictionary<T, SelectOption>? Items { get; }
    }

    public interface IContextualParameter<T, R> : IParameter<T> where T : notnull
    {
        string ToString(T value, R context);
    }

    public class SelectOption
    {
        public string Name { get; set; } = "";
        public string? Description { get; set; }
    }

    public class ParameterValueHolder<T> where T : notnull
    {
        private T value;
        private IParameter<T> parameter;
        private string? cachedString;
        private object? cachedContext;
        private bool hasContextualValue;

        public T Value
        {
            get => value;
            set
            {
                if (EqualityComparer<T>.Default.Equals(this.value, value))
                    return;
                this.value = value;
                cachedString = null;
                hasContextualValue = false;
            }
        }

        public IParameter<T> Parameter
        {
            get => parameter;
            set
            {
                parameter = value;
                cachedString = null;
                hasContextualValue = false;
            }
        }

        public string Name { get; set; } = "";
        public bool IsUsed { get; set; } = true;

        public ParameterValueHolder(IParameter<T> parameter, T value)
        {
            this.parameter = parameter;
            this.value = value;
        }

        public override string ToString()
        {
            if (cachedString != null && !hasContextualValue)
                return cachedString;
            
            cachedString = parameter.ToString(value);
            hasContextualValue = false;
            return cachedString;
        }

        public string ToString<R>(R context)
        {
            if (parameter is IContextualParameter<T, R> contextualParameter)
            {
                cachedString = contextualParameter.ToString(value, context);
                hasContextualValue = true;
                cachedContext = context;
                return cachedString;
            }
            return ToString();
        }

        public void RefreshString()
        {
            cachedString = null;
            hasContextualValue = false;
        }
    }
}
