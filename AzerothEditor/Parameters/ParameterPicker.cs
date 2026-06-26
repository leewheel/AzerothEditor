using System.Collections.ObjectModel;
using System.Windows;
using AzerothEditor.Services;
using AzerothEditor.Views;

namespace AzerothEditor.Parameters;

public enum ParameterType
{
    Spell,
    Item,
    Creature,
    Quest,
    Area,
    Emote,
    Map,
    Faction,
    Skill,
    Achievement,
    CreatureText,
    BroadcastText,
    GameEvent,
    GossipMenu,
    Sound,
    Generic
}

public class ParameterValue
{
    public uint Id { get; set; }
    public string Name { get; set; } = "";
    public string NameCn { get; set; } = "";
    public string DisplayName => !string.IsNullOrEmpty(NameCn) ? NameCn : Name;
    public string? Extra { get; set; }
}

public static class ParameterPicker
{
    public static uint? PickSpell(uint? currentValue = null)
    {
        if (!DbcStore.IsLoaded)
        {
            MessageBox.Show("DBC数据未加载，无法选择技能。", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
            return null;
        }
        
        var items = DbcStore.Spells.Values
            .Where(s => !string.IsNullOrEmpty(s.Name))
            .Select(s => new 
            {
                Id = s.Id,
                Name = s.Name,
                NameCn = s.NameCn,
                DisplayName = s.DisplayName,
                School = s.SchoolMask
            })
            .OrderBy(s => s.Id)
            .ToList();
        
        var columns = new List<TableColumn>
        {
            new TableColumn { Header = "ID", BindingPath = "Id", Width = 80 },
            new TableColumn { Header = "名称 (中)", BindingPath = "DisplayName", Width = 250 },
            new TableColumn { Header = "名称 (英)", BindingPath = "Name", Width = 250 }
        };
        
        var result = TablePickerWindow.Pick("选择技能", items, columns);
        return result?.GetType().GetProperty("Id")?.GetValue(result) as uint?;
    }
    
    public static uint? PickItem(uint? currentValue = null)
    {
        if (!DbcStore.IsLoaded)
        {
            MessageBox.Show("DBC数据未加载，无法选择物品。", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
            return null;
        }
        
        var items = DbcStore.Items.Values
            .Where(i => !string.IsNullOrEmpty(i.Name))
            .Select(i => new 
            {
                Id = i.Id,
                Name = i.Name,
                NameCn = i.NameCn,
                DisplayName = i.DisplayName,
                Quality = i.Quality,
                ItemLevel = i.ItemLevel
            })
            .OrderBy(i => i.Id)
            .ToList();
        
        var columns = new List<TableColumn>
        {
            new TableColumn { Header = "ID", BindingPath = "Id", Width = 80 },
            new TableColumn { Header = "名称 (中)", BindingPath = "DisplayName", Width = 250 },
            new TableColumn { Header = "名称 (英)", BindingPath = "Name", Width = 250 },
            new TableColumn { Header = "物品等级", BindingPath = "ItemLevel", Width = 80 }
        };
        
        var result = TablePickerWindow.Pick("选择物品", items, columns);
        return result?.GetType().GetProperty("Id")?.GetValue(result) as uint?;
    }
    
    public static uint? PickArea(uint? currentValue = null)
    {
        if (!DbcStore.IsLoaded)
        {
            MessageBox.Show("DBC数据未加载，无法选择区域。", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
            return null;
        }
        
        var items = DbcStore.Areas.Values
            .Where(a => !string.IsNullOrEmpty(a.Name))
            .Select(a => new 
            {
                Id = a.Id,
                Name = a.Name,
                NameCn = a.NameCn,
                DisplayName = a.DisplayName,
                MapId = a.MapId,
                Level = a.AreaLevel
            })
            .OrderBy(a => a.Id)
            .ToList();
        
        var columns = new List<TableColumn>
        {
            new TableColumn { Header = "ID", BindingPath = "Id", Width = 80 },
            new TableColumn { Header = "名称 (中)", BindingPath = "DisplayName", Width = 200 },
            new TableColumn { Header = "名称 (英)", BindingPath = "Name", Width = 200 },
            new TableColumn { Header = "地图ID", BindingPath = "MapId", Width = 80 }
        };
        
        var result = TablePickerWindow.Pick("选择区域", items, columns);
        return result?.GetType().GetProperty("Id")?.GetValue(result) as uint?;
    }
    
    public static uint? PickEmote(uint? currentValue = null)
    {
        if (!DbcStore.IsLoaded)
        {
            MessageBox.Show("DBC数据未加载，无法选择表情。", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
            return null;
        }
        
        var items = DbcStore.Emotes.Values
            .Select(e => new 
            {
                Id = e.Id,
                Name = e.Name
            })
            .OrderBy(e => e.Id)
            .ToList();
        
        var columns = new List<TableColumn>
        {
            new TableColumn { Header = "ID", BindingPath = "Id", Width = 80 },
            new TableColumn { Header = "名称", BindingPath = "Name", Width = 300 }
        };
        
        var result = TablePickerWindow.Pick("选择表情", items, columns);
        return result?.GetType().GetProperty("Id")?.GetValue(result) as uint?;
    }
    
    public static uint? PickMap(uint? currentValue = null)
    {
        if (!DbcStore.IsLoaded)
        {
            MessageBox.Show("DBC数据未加载，无法选择地图。", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
            return null;
        }
        
        var items = DbcStore.Maps.Values
            .Where(m => !string.IsNullOrEmpty(m.Name))
            .Select(m => new 
            {
                Id = m.Id,
                Name = m.Name,
                NameCn = m.NameCn,
                DisplayName = m.DisplayName,
                Type = m.MapType
            })
            .OrderBy(m => m.Id)
            .ToList();
        
        var columns = new List<TableColumn>
        {
            new TableColumn { Header = "ID", BindingPath = "Id", Width = 80 },
            new TableColumn { Header = "名称 (中)", BindingPath = "DisplayName", Width = 200 },
            new TableColumn { Header = "名称 (英)", BindingPath = "Name", Width = 200 },
            new TableColumn { Header = "类型", BindingPath = "Type", Width = 80 }
        };
        
        var result = TablePickerWindow.Pick("选择地图", items, columns);
        return result?.GetType().GetProperty("Id")?.GetValue(result) as uint?;
    }
    
    public static uint? PickFaction(uint? currentValue = null)
    {
        if (!DbcStore.IsLoaded)
        {
            MessageBox.Show("DBC数据未加载，无法选择阵营。", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
            return null;
        }
        
        var items = DbcStore.Factions.Values
            .Where(f => !string.IsNullOrEmpty(f.Name))
            .Select(f => new 
            {
                Id = f.Id,
                Name = f.Name,
                NameCn = f.NameCn,
                DisplayName = f.DisplayName
            })
            .OrderBy(f => f.Id)
            .ToList();
        
        var columns = new List<TableColumn>
        {
            new TableColumn { Header = "ID", BindingPath = "Id", Width = 80 },
            new TableColumn { Header = "名称 (中)", BindingPath = "DisplayName", Width = 200 },
            new TableColumn { Header = "名称 (英)", BindingPath = "Name", Width = 200 }
        };
        
        var result = TablePickerWindow.Pick("选择阵营", items, columns);
        return result?.GetType().GetProperty("Id")?.GetValue(result) as uint?;
    }
    
    public static uint? PickSkill(uint? currentValue = null)
    {
        if (!DbcStore.IsLoaded)
        {
            MessageBox.Show("DBC数据未加载，无法选择技能线。", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
            return null;
        }
        
        var items = DbcStore.SkillLines.Values
            .Where(s => !string.IsNullOrEmpty(s.Name))
            .Select(s => new 
            {
                Id = s.Id,
                Name = s.Name,
                NameCn = s.NameCn,
                DisplayName = s.DisplayName,
                Category = s.Category
            })
            .OrderBy(s => s.Id)
            .ToList();
        
        var columns = new List<TableColumn>
        {
            new TableColumn { Header = "ID", BindingPath = "Id", Width = 80 },
            new TableColumn { Header = "名称 (中)", BindingPath = "DisplayName", Width = 200 },
            new TableColumn { Header = "名称 (英)", BindingPath = "Name", Width = 200 },
            new TableColumn { Header = "分类", BindingPath = "Category", Width = 80 }
        };
        
        var result = TablePickerWindow.Pick("选择技能线", items, columns);
        return result?.GetType().GetProperty("Id")?.GetValue(result) as uint?;
    }
    
    public static uint? PickAchievement(uint? currentValue = null)
    {
        if (!DbcStore.IsLoaded)
        {
            MessageBox.Show("DBC数据未加载，无法选择成就。", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
            return null;
        }
        
        var items = DbcStore.Achievements.Values
            .Where(a => !string.IsNullOrEmpty(a.Name))
            .Select(a => new 
            {
                Id = a.Id,
                Name = a.Name,
                NameCn = a.NameCn,
                DisplayName = a.DisplayName,
                Category = a.Category
            })
            .OrderBy(a => a.Id)
            .ToList();
        
        var columns = new List<TableColumn>
        {
            new TableColumn { Header = "ID", BindingPath = "Id", Width = 80 },
            new TableColumn { Header = "名称 (中)", BindingPath = "DisplayName", Width = 250 },
            new TableColumn { Header = "名称 (英)", BindingPath = "Name", Width = 250 },
            new TableColumn { Header = "分类", BindingPath = "Category", Width = 80 }
        };
        
        var result = TablePickerWindow.Pick("选择成就", items, columns);
        return result?.GetType().GetProperty("Id")?.GetValue(result) as uint?;
    }
    
    public static async Task<uint?> PickCreatureAsync(uint? currentValue = null)
    {
        if (!DatabaseService.IsConnected)
        {
            MessageBox.Show("数据库未连接，无法选择生物。", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
            return null;
        }
        
        if (!GameDataService.Instance.IsCreaturesLoaded)
        {
            await GameDataService.Instance.LoadCreaturesAsync();
        }
        
        var items = GameDataService.Instance.Creatures
            .Where(c => !string.IsNullOrEmpty(c.Name))
            .Select(c => new 
            {
                Entry = c.Entry,
                Name = c.Name,
                NameCn = c.NameCn,
                DisplayName = !string.IsNullOrEmpty(c.NameCn) ? c.NameCn : c.Name,
                LevelMin = c.LevelMin,
                LevelMax = c.LevelMax
            })
            .OrderBy(c => c.Entry)
            .ToList();
        
        var columns = new List<TableColumn>
        {
            new TableColumn { Header = "Entry", BindingPath = "Entry", Width = 80 },
            new TableColumn { Header = "名称 (中)", BindingPath = "DisplayName", Width = 200 },
            new TableColumn { Header = "名称 (英)", BindingPath = "Name", Width = 200 },
            new TableColumn { Header = "等级", BindingPath = "LevelMin", Width = 80 }
        };
        
        var result = TablePickerWindow.Pick("选择生物", items, columns);
        return result?.GetType().GetProperty("Entry")?.GetValue(result) as uint?;
    }
    
    public static async Task<uint?> PickQuestAsync(uint? currentValue = null)
    {
        if (!DatabaseService.IsConnected)
        {
            MessageBox.Show("数据库未连接，无法选择任务。", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
            return null;
        }
        
        if (!GameDataService.Instance.IsQuestsLoaded)
        {
            await GameDataService.Instance.LoadQuestsAsync();
        }
        
        var items = GameDataService.Instance.Quests
            .Where(q => !string.IsNullOrEmpty(q.Title))
            .Select(q => new 
            {
                Id = q.Id,
                Title = q.Title,
                TitleCn = q.TitleCn,
                DisplayName = !string.IsNullOrEmpty(q.TitleCn) ? q.TitleCn : q.Title,
                Level = q.Level,
                MinLevel = q.MinLevel
            })
            .OrderBy(q => q.Id)
            .ToList();
        
        var columns = new List<TableColumn>
        {
            new TableColumn { Header = "ID", BindingPath = "Id", Width = 80 },
            new TableColumn { Header = "标题 (中)", BindingPath = "DisplayName", Width = 250 },
            new TableColumn { Header = "标题 (英)", BindingPath = "Title", Width = 250 },
            new TableColumn { Header = "等级", BindingPath = "Level", Width = 80 }
        };
        
        var result = TablePickerWindow.Pick("选择任务", items, columns);
        return result?.GetType().GetProperty("Id")?.GetValue(result) as uint?;
    }
    
    public static async Task<uint?> PickCreatureTextGroupAsync(uint creatureId, uint? currentValue = null)
    {
        if (!DatabaseService.IsConnected)
        {
            MessageBox.Show("数据库未连接，无法选择生物文本。", "提示", MessageBoxButton.OK, MessageBoxImage.Warning);
            return null;
        }
        
        await GameDataService.Instance.LoadCreatureTextsAsync(creatureId);
        
        if (!GameDataService.Instance.CreatureTexts.TryGetValue(creatureId, out var texts) || texts.Count == 0)
        {
            MessageBox.Show($"生物 {creatureId} 没有文本数据。", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
            return null;
        }
        
        var groups = texts.GroupBy(t => t.GroupId)
            .Select(g => 
            {
                var textPreviews = g.Take(3).Select(t => 
                {
                    var text = !string.IsNullOrEmpty(t.TextCn) ? t.TextCn : t.Text;
                    if (text.Length > 50)
                        text = text.Substring(0, 50) + "...";
                    return text;
                });
                return new 
                {
                    GroupId = g.Key,
                    TextPreview = string.Join(" | ", textPreviews),
                    Count = g.Count()
                };
            })
            .OrderBy(g => g.GroupId)
            .ToList();
        
        var columns = new List<TableColumn>
        {
            new TableColumn { Header = "Group ID", BindingPath = "GroupId", Width = 80 },
            new TableColumn { Header = "文本预览", BindingPath = "TextPreview", Width = 500 },
            new TableColumn { Header = "数量", BindingPath = "Count", Width = 60 }
        };
        
        var result = TablePickerWindow.Pick("选择生物文本组", groups, columns);
        return result?.GetType().GetProperty("GroupId")?.GetValue(result) as uint?;
    }
    
    public static string GetSpellName(uint id)
    {
        if (DbcStore.IsLoaded && DbcStore.Spells.TryGetValue(id, out var spell))
            return spell.DisplayName;
        return id.ToString();
    }
    
    public static string GetItemName(uint id)
    {
        if (DbcStore.IsLoaded && DbcStore.Items.TryGetValue(id, out var item))
            return item.DisplayName;
        return id.ToString();
    }
    
    public static string GetAreaName(uint id)
    {
        if (DbcStore.IsLoaded && DbcStore.Areas.TryGetValue(id, out var area))
            return area.DisplayName;
        return id.ToString();
    }
    
    public static string GetEmoteName(uint id)
    {
        if (DbcStore.IsLoaded && DbcStore.Emotes.TryGetValue(id, out var emote))
            return emote.Name;
        return id.ToString();
    }
    
    public static string GetMapName(uint id)
    {
        if (DbcStore.IsLoaded && DbcStore.Maps.TryGetValue(id, out var map))
            return map.DisplayName;
        return id.ToString();
    }
}
