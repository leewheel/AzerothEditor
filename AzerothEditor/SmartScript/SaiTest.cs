using System;
using AzerothEditor.SmartScript.Data;
using AzerothEditor.SmartScript.Models;

namespace AzerothEditor.SmartScript
{
    public static class SaiTest
    {
        public static void RunTest()
        {
            Console.WriteLine("=== SAI Test Start ===");
            
            SmartDataManager.Instance.Load();
            Console.WriteLine($"SmartDataManager loaded");
            
            var eventData = SmartDataManager.Instance.GetById(SmartType.SmartEvent, 0);
            Console.WriteLine($"Event 0 data: {(eventData != null ? "found" : "null")}");
            if (eventData != null)
            {
                Console.WriteLine($"  Name: {eventData.Name}");
                Console.WriteLine($"  NameReadable: {eventData.NameReadable}");
                Console.WriteLine($"  Description: {eventData.Description}");
                Console.WriteLine($"  DescriptionRules: {(eventData.DescriptionRules != null ? eventData.DescriptionRules.Count : 0)}");
            }
            
            var evt = new SmartEvent(0);
            Console.WriteLine($"SmartEvent created");
            Console.WriteLine($"  Id: {evt.Id}");
            Console.WriteLine($"  ReadableHint: {evt.ReadableHint}");
            Console.WriteLine($"  DescriptionRules: {(evt.DescriptionRules != null ? evt.DescriptionRules.Count : 0)}");
            Console.WriteLine($"  Readable: {evt.Readable}");
            
            evt.SetParameter(0, 5000);
            evt.SetParameter(1, 5000);
            evt.SetParameter(2, 5000);
            evt.SetParameter(3, 5000);
            Console.WriteLine($"After setting params:");
            Console.WriteLine($"  Readable: {evt.Readable}");
            
            Console.WriteLine("=== SAI Test End ===");
        }
    }
}
