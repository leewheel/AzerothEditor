using AzerothEditor.SmartScript.Data;
using AzerothEditor.Views;

namespace AzerothEditor.Parameters;

public static class SmartTypePickerHelper
{
    public static int? PickEvent()
    {
        var items = SmartDataManager.Instance.GetAllWithType(SmartType.SmartEvent);
        var pickerItems = items.Select(i => new SmartTypeItem
        {
            Id = i.Id,
            Name = i.Name,
            NameCn = i.NameCn,
            Description = i.Description,
            DescriptionCn = i.DescriptionCn
        });
        
        return SmartTypePickerWindow.Pick("选择事件类型 (Event)", pickerItems);
    }
    
    public static int? PickAction()
    {
        var items = SmartDataManager.Instance.GetAllWithType(SmartType.SmartAction);
        var pickerItems = items.Select(i => new SmartTypeItem
        {
            Id = i.Id,
            Name = i.Name,
            NameCn = i.NameCn,
            Description = i.Description,
            DescriptionCn = i.DescriptionCn
        });
        
        return SmartTypePickerWindow.Pick("选择动作类型 (Action)", pickerItems);
    }
    
    public static int? PickTarget()
    {
        var items = SmartDataManager.Instance.GetAllWithType(SmartType.SmartTarget);
        var pickerItems = items.Select(i => new SmartTypeItem
        {
            Id = i.Id,
            Name = i.Name,
            NameCn = i.NameCn,
            Description = i.Description,
            DescriptionCn = i.DescriptionCn
        });
        
        return SmartTypePickerWindow.Pick("选择目标类型 (Target)", pickerItems);
    }
    
    public static int? PickSource()
    {
        var items = SmartDataManager.Instance.GetAllWithType(SmartType.SmartSource);
        var pickerItems = items.Select(i => new SmartTypeItem
        {
            Id = i.Id,
            Name = i.Name,
            NameCn = i.NameCn,
            Description = i.Description,
            DescriptionCn = i.DescriptionCn
        });
        
        return SmartTypePickerWindow.Pick("选择来源类型 (Source)", pickerItems);
    }
}
