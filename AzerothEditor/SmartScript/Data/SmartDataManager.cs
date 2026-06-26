using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using AzerothEditor.Services;
using AzerothEditor.SmartScript.Models;

namespace AzerothEditor.SmartScript.Data
{
    public enum SmartType { SmartEvent = 0, SmartAction = 1, SmartTarget = 2, SmartSource = 5 }

    public class SmartCnTranslation
    {
        [JsonPropertyName("name_readable")]
        public string NameReadable { get; set; } = "";
        
        [JsonPropertyName("name_en")]
        public string NameEn { get; set; } = "";
        
        [JsonPropertyName("description")]
        public string Description { get; set; } = "";
    }

    public class SmartCnTranslations
    {
        [JsonPropertyName("events")]
        public Dictionary<string, SmartCnTranslation> Events { get; set; } = new();
        
        [JsonPropertyName("actions")]
        public Dictionary<string, SmartCnTranslation> Actions { get; set; } = new();
        
        [JsonPropertyName("targets")]
        public Dictionary<string, SmartCnTranslation> Targets { get; set; } = new();
        
        [JsonPropertyName("sourceTypes")]
        public Dictionary<string, string> SourceTypes { get; set; } = new();
    }

    public class SmartDataManager
    {
        private static SmartDataManager? _instance;
        public static SmartDataManager Instance => _instance ??= new SmartDataManager();

        private readonly Dictionary<SmartType, Dictionary<int, SmartGenericJsonData>> _idData = new();
        private readonly Dictionary<SmartType, Dictionary<string, SmartGenericJsonData>> _nameData = new();
        private readonly Dictionary<SmartType, List<SmartGroupsJsonData>> _groups = new();
        private SmartCnTranslations? _cnTranslations;
        private bool _isLoaded = false;
        
        private List<SmartGenericJsonData>? _cachedEvents;
        private List<SmartGenericJsonData>? _cachedActions;
        private List<SmartGenericJsonData>? _cachedTargets;

        public IReadOnlyList<SmartGenericJsonData> Events
        {
            get
            {
                if (_cachedEvents == null && _idData.TryGetValue(SmartType.SmartEvent, out var d))
                    _cachedEvents = d.Values.ToList();
                return _cachedEvents ?? new List<SmartGenericJsonData>();
            }
        }
        
        public IReadOnlyList<SmartGenericJsonData> Actions
        {
            get
            {
                if (_cachedActions == null && _idData.TryGetValue(SmartType.SmartAction, out var d))
                    _cachedActions = d.Values.ToList();
                return _cachedActions ?? new List<SmartGenericJsonData>();
            }
        }
        
        public IReadOnlyList<SmartGenericJsonData> Targets
        {
            get
            {
                if (_cachedTargets == null && _idData.TryGetValue(SmartType.SmartTarget, out var d))
                    _cachedTargets = d.Values.ToList();
                return _cachedTargets ?? new List<SmartGenericJsonData>();
            }
        }
        
        public IReadOnlyList<SmartGenericJsonData> Sources => _idData.TryGetValue(SmartType.SmartSource, out var d) ? d.Values.ToList() : new List<SmartGenericJsonData>();
        public IReadOnlyList<SmartGroupsJsonData> EventGroups => _groups.TryGetValue(SmartType.SmartEvent, out var g) ? g : new List<SmartGroupsJsonData>();
        public IReadOnlyList<SmartGroupsJsonData> ActionGroups => _groups.TryGetValue(SmartType.SmartAction, out var g) ? g : new List<SmartGroupsJsonData>();
        public IReadOnlyList<SmartGroupsJsonData> TargetGroups => _groups.TryGetValue(SmartType.SmartTarget, out var g) ? g : new List<SmartGroupsJsonData>();

        public void Load()
        {
            if (_isLoaded) return;
            try
            {
                var assembly = Assembly.GetExecutingAssembly();
                var names = assembly.GetManifestResourceNames();
                System.Diagnostics.Debug.WriteLine($"[SmartDataManager] Available resources: {string.Join(", ", names)}");
                LoggerService.Info($"[SmartDataManager] Available resources: {string.Join(", ", names)}");
                LoadData(assembly, "SmartData.events.json", SmartType.SmartEvent);
                LoadData(assembly, "SmartData.actions.json", SmartType.SmartAction);
                LoadData(assembly, "SmartData.targets.json", SmartType.SmartTarget);
                LoadGroups(assembly, "SmartData.events_groups.json", SmartType.SmartEvent);
                LoadGroups(assembly, "SmartData.actions_groups.json", SmartType.SmartAction);
                LoadGroups(assembly, "SmartData.targets_groups.json", SmartType.SmartTarget);
                LoadCnTranslations(assembly);
                LoadSources();
                _isLoaded = true;
                
                LoggerService.Info($"[SmartDataManager] Events count: {(_idData.TryGetValue(SmartType.SmartEvent, out var e) ? e.Count : 0)}");
                LoggerService.Info($"[SmartDataManager] Actions count: {(_idData.TryGetValue(SmartType.SmartAction, out var a) ? a.Count : 0)}");
                LoggerService.Info($"[SmartDataManager] Targets count: {(_idData.TryGetValue(SmartType.SmartTarget, out var t) ? t.Count : 0)}");
            }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Load error: {ex.Message}"); }
        }

        private void LoadCnTranslations(Assembly assembly)
        {
            try
            {
                var names = assembly.GetManifestResourceNames();
                System.Diagnostics.Debug.WriteLine($"Available resources: {string.Join(", ", names)}");
                var fullName = names.FirstOrDefault(n => n.EndsWith("SmartData.smart_scripts_cn.json")) ?? "";
                System.Diagnostics.Debug.WriteLine($"CN translation file: {fullName}");
                if (string.IsNullOrEmpty(fullName))
                {
                    System.Diagnostics.Debug.WriteLine("CN translation file not found!");
                    return;
                }
                using var stream = assembly.GetManifestResourceStream(fullName);
                if (stream == null)
                {
                    System.Diagnostics.Debug.WriteLine("CN translation stream is null!");
                    return;
                }
                using var reader = new StreamReader(stream);
                var json = reader.ReadToEnd();
                System.Diagnostics.Debug.WriteLine($"CN JSON length: {json.Length}");
                var options = new JsonSerializerOptions 
                { 
                    PropertyNameCaseInsensitive = true
                };
                _cnTranslations = JsonSerializer.Deserialize<SmartCnTranslations>(json, options);
                if (_cnTranslations != null)
                {
                    System.Diagnostics.Debug.WriteLine($"CN Events count: {_cnTranslations.Events.Count}");
                    System.Diagnostics.Debug.WriteLine($"CN Actions count: {_cnTranslations.Actions.Count}");
                    System.Diagnostics.Debug.WriteLine($"CN Targets count: {_cnTranslations.Targets.Count}");
                    if (_cnTranslations.Events.Count > 0)
                    {
                        var firstEvent = _cnTranslations.Events.First();
                        System.Diagnostics.Debug.WriteLine($"First event: {firstEvent.Key} = {firstEvent.Value.NameReadable}, NameEn = {firstEvent.Value.NameEn}");
                    }
                    if (_cnTranslations.Actions.Count > 0)
                    {
                        var action11 = _cnTranslations.Actions.TryGetValue("11", out var a11) ? a11 : null;
                        if (action11 != null)
                        {
                            System.Diagnostics.Debug.WriteLine($"Action 11: NameReadable={action11.NameReadable}, NameEn={action11.NameEn}");
                        }
                    }
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("CN translation deserialization failed!");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"LoadCnTranslations error: {ex.Message}");
            }
        }

        private void LoadData(Assembly assembly, string resourceName, SmartType type)
        {
            var names = assembly.GetManifestResourceNames();
            LoggerService.Info($"[LoadData] Looking for: {resourceName}");
            var fullName = names.FirstOrDefault(n => n.EndsWith(resourceName)) ?? "";
            LoggerService.Info($"[LoadData] Found: {fullName}");
            if (string.IsNullOrEmpty(fullName))
            {
                LoggerService.Error($"[LoadData] Resource not found: {resourceName}");
                return;
            }
            using var stream = assembly.GetManifestResourceStream(fullName);
            if (stream == null)
            {
                LoggerService.Error($"[LoadData] Stream is null for: {fullName}");
                return;
            }
            using var reader = new StreamReader(stream);
            var json = reader.ReadToEnd();
            LoggerService.Info($"[LoadData] JSON length: {json.Length} for {resourceName}");
            try
            {
                var data = JsonSerializer.Deserialize<List<SmartGenericJsonData>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                LoggerService.Info($"[LoadData] Deserialized count: {(data != null ? data.Count : 0)} for {resourceName}");
                if (data == null)
                {
                    LoggerService.Error($"[LoadData] Deserialized data is null for {resourceName}");
                    return;
                }
                _idData[type] = new Dictionary<int, SmartGenericJsonData>();
                _nameData[type] = new Dictionary<string, SmartGenericJsonData>();
                foreach (var item in data)
                {
                    _idData[type][item.Id] = item;
                    _nameData[type][item.Name] = item;
                }
                LoggerService.Info($"[LoadData] Loaded {data.Count} items for {type}, first item Id={data.FirstOrDefault()?.Id}");
            }
            catch (Exception ex)
            {
                LoggerService.Error($"[LoadData] Deserialize error for {resourceName}: {ex.Message}");
            }
        }

        private void LoadGroups(Assembly assembly, string resourceName, SmartType type)
        {
            var names = assembly.GetManifestResourceNames();
            var fullName = names.FirstOrDefault(n => n.EndsWith(resourceName)) ?? "";
            if (string.IsNullOrEmpty(fullName)) return;
            using var stream = assembly.GetManifestResourceStream(fullName);
            if (stream == null) return;
            using var reader = new StreamReader(stream);
            var json = reader.ReadToEnd();
            var data = JsonSerializer.Deserialize<List<SmartGroupsJsonData>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            if (data != null) _groups[type] = data;
        }

        private void LoadSources()
        {
            if (!_idData.ContainsKey(SmartType.SmartTarget)) return;
            _idData[SmartType.SmartSource] = new Dictionary<int, SmartGenericJsonData>();
            _nameData[SmartType.SmartSource] = new Dictionary<string, SmartGenericJsonData>();
            foreach (var t in _idData[SmartType.SmartTarget].Values)
            {
                if (!t.IsOnlyTarget)
                {
                    _idData[SmartType.SmartSource][t.Id] = t;
                    _nameData[SmartType.SmartSource][t.Name] = t;
                }
            }
        }

        public SmartGenericJsonData? GetById(SmartType type, int id)
        {
            Load();
            return _idData.TryGetValue(type, out var d) && d.TryGetValue(id, out var data) ? data : null;
        }

        public SmartGenericJsonData? GetByName(SmartType type, string name)
        {
            Load();
            return _nameData.TryGetValue(type, out var d) && d.TryGetValue(name, out var data) ? data : null;
        }

        public string GetReadableName(SmartType type, int id)
        {
            var translation = GetCnTranslation(type, id);
            if (translation != null)
            {
                if (!string.IsNullOrEmpty(translation.NameReadable) && !string.IsNullOrEmpty(translation.NameEn))
                {
                    return $"{translation.NameReadable} ({translation.NameEn})";
                }
                if (!string.IsNullOrEmpty(translation.NameReadable))
                {
                    return translation.NameReadable;
                }
            }
            var data = GetById(type, id);
            if (data == null) return $"Unknown({id})";
            return string.IsNullOrEmpty(data.NameReadable) ? data.Name : data.NameReadable;
        }

        public string GetCnReadableName(SmartType type, int id)
        {
            if (_cnTranslations == null) return "";
            var dict = type switch
            {
                SmartType.SmartEvent => _cnTranslations.Events,
                SmartType.SmartAction => _cnTranslations.Actions,
                SmartType.SmartTarget => _cnTranslations.Targets,
                _ => null
            };
            if (dict == null) return "";
            return dict.TryGetValue(id.ToString(), out var t) ? t.NameReadable : "";
        }
        
        public string GetEnName(SmartType type, int id)
        {
            if (_cnTranslations == null) return "";
            var dict = type switch
            {
                SmartType.SmartEvent => _cnTranslations.Events,
                SmartType.SmartAction => _cnTranslations.Actions,
                SmartType.SmartTarget => _cnTranslations.Targets,
                _ => null
            };
            if (dict == null) return "";
            return dict.TryGetValue(id.ToString(), out var t) ? t.NameEn : "";
        }

        public string GetCnDescription(SmartType type, int id)
        {
            if (_cnTranslations == null) return "";
            var dict = type switch
            {
                SmartType.SmartEvent => _cnTranslations.Events,
                SmartType.SmartAction => _cnTranslations.Actions,
                SmartType.SmartTarget => _cnTranslations.Targets,
                _ => null
            };
            if (dict == null) return "";
            return dict.TryGetValue(id.ToString(), out var t) ? t.Description : "";
        }
        
        public SmartCnTranslation? GetCnTranslation(SmartType type, int id)
        {
            if (_cnTranslations == null) return null;
            var dict = type switch
            {
                SmartType.SmartEvent => _cnTranslations.Events,
                SmartType.SmartAction => _cnTranslations.Actions,
                SmartType.SmartTarget => _cnTranslations.Targets,
                _ => null
            };
            if (dict == null) return null;
            return dict.TryGetValue(id.ToString(), out var t) ? t : null;
        }

        public string GetSourceTypeCnName(int sourceType)
        {
            if (_cnTranslations == null) return sourceType.ToString();
            return _cnTranslations.SourceTypes.TryGetValue(sourceType.ToString(), out var name) ? name : sourceType.ToString();
        }

        public string GetDescription(SmartType type, int id)
        {
            var data = GetById(type, id);
            return data?.Description ?? "";
        }

        public string GetHelp(SmartType type, int id)
        {
            var data = GetById(type, id);
            return data?.Help ?? "";
        }

        public List<SmartGenericJsonData> GetByGroup(SmartType type, string groupName)
        {
            Load();
            var result = new List<SmartGenericJsonData>();
            if (!_groups.TryGetValue(type, out var groups)) return result;
            var group = groups.FirstOrDefault(g => g.Name == groupName);
            if (group == null) return result;
            foreach (var member in group.Members)
            {
                var data = GetByName(type, member);
                if (data != null) result.Add(data);
            }
            return result;
        }
        
        public List<(int Id, string Name, string NameCn, string NameEn, string Description, string DescriptionCn)> GetAllWithType(SmartType type)
        {
            Load();
            var result = new List<(int, string, string, string, string, string)>();
            if (!_idData.TryGetValue(type, out var dict)) return result;
            
            foreach (var kvp in dict.OrderBy(x => x.Key))
            {
                var id = kvp.Key;
                var data = kvp.Value;
                var name = string.IsNullOrEmpty(data.NameReadable) ? data.Name : data.NameReadable;
                var nameCn = GetCnReadableName(type, id);
                var nameEn = GetEnName(type, id);
                var desc = data.Description ?? "";
                var descCn = GetCnDescription(type, id);
                result.Add((id, name, nameCn, nameEn, desc, descCn));
            }
            
            return result;
        }
    }
}
