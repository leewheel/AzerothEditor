using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using AzerothEditor.SmartScript.Models;

namespace AzerothEditor.SmartScript
{
    public class SmartScriptModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        private int entryOrGuid;
        private int sourceType;
        private string name = "";

        public int EntryOrGuid { get => entryOrGuid; set { if (entryOrGuid != value) { entryOrGuid = value; OnPropertyChanged(); OnPropertyChanged(nameof(DisplayName)); } } }
        public int SourceType { get => sourceType; set { if (sourceType != value) { sourceType = value; OnPropertyChanged(); OnPropertyChanged(nameof(SourceTypeName)); } } }
        public string Name { get => name; set { if (name != value) { name = value; OnPropertyChanged(); OnPropertyChanged(nameof(DisplayName)); } } }

        public ObservableCollection<SmartEvent> Events { get; } = new();

        public string SourceTypeName => sourceType switch { 0 => "Creature", 1 => "GameObject", 2 => "AreaTrigger", _ => $"Type{sourceType}" };
        public string DisplayName => string.IsNullOrEmpty(name) ? $"[{entryOrGuid}] {SourceTypeName}" : $"[{entryOrGuid}] {name}";

        public SmartScriptModel()
        {
            Events.CollectionChanged += Events_CollectionChanged;
        }

        private void Events_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
        {
            if (e.Action == NotifyCollectionChangedAction.Add && e.NewItems != null)
            {
                foreach (SmartEvent ev in e.NewItems)
                    ev.Parent = this;
            }
        }

        public IEnumerable<SmartAction> AllActions => Events.SelectMany(e => e.Actions);
        public IEnumerable<SmartCondition> AllConditions => Events.SelectMany(e => e.Conditions);

        public SmartEvent? FindEventById(int id) => Events.FirstOrDefault(e => e.Id == id);

        public void AddEvent(SmartEvent ev) { ev.Parent = this; Events.Add(ev); }
        public void InsertEvent(int index, SmartEvent ev) { ev.Parent = this; Events.Insert(index, ev); }
        public void RemoveEvent(SmartEvent ev) { Events.Remove(ev); }

        protected void OnPropertyChanged([CallerMemberName] string? name = null) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
