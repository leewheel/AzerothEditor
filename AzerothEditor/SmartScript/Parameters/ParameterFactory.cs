using System;
using System.Collections.Generic;

namespace AzerothEditor.SmartScript.Parameters
{
    public class ParameterFactory
    {
        private static ParameterFactory? _instance;
        public static ParameterFactory Instance => _instance ??= new ParameterFactory();
        
        private readonly Dictionary<string, Func<IParameter<long>>> _longParameters = new();
        
        public ParameterFactory()
        {
            RegisterLong("UnusedParameter", () => UnusedParameter.Instance);
            RegisterLong("FloatParameter", () => FloatParameter.Instance);
            RegisterLong("SpellParameter", () => SpellParameter.Instance);
            RegisterLong("CreatureTextParameter", () => CreatureTextParameter.Instance);
            RegisterLong("CreatureParameter", () => CreatureParameter.Instance);
            RegisterLong("ItemParameter", () => ItemParameter.Instance);
            RegisterLong("QuestParameter", () => QuestParameter.Instance);
            RegisterLong("AreaParameter", () => AreaParameter.Instance);
            RegisterLong("EmoteParameter", () => EmoteParameter.Instance);
            RegisterLong("EmoteOneShotParameter", () => EmoteParameter.Instance);
            RegisterLong("SkillParameter", () => SkillParameter.Instance);
            RegisterLong("AchievementParameter", () => AchievementParameter.Instance);
            RegisterLong("Parameter", () => UnusedParameter.Instance);
        }
        
        public void RegisterLong(string name, Func<IParameter<long>> factory)
        {
            _longParameters[name] = factory;
        }
        
        public bool IsRegisteredLong(string name)
        {
            return _longParameters.ContainsKey(name);
        }
        
        public IParameter<long> CreateLong(string name)
        {
            if (_longParameters.TryGetValue(name, out var factory))
                return factory();
            return UnusedParameter.Instance;
        }
    }
}
