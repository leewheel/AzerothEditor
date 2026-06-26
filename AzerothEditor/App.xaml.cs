using System.Windows;
using System.Windows.Threading;
using System.IO;
using AzerothEditor.Services;
using AzerothEditor.SmartScript.Data;
using AzerothEditor.SmartScript;
using AzerothEditor.Helpers;

namespace AzerothEditor;

public partial class App : Application
{
    public App()
    {
        ObfuscationHelper.Protect();
        
        try
        {
            var logDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs");
            if (!Directory.Exists(logDir))
            {
                Directory.CreateDirectory(logDir);
            }
            var logPath = Path.Combine(logDir, $"AzerothEditor_{DateTime.Now:yyyyMMdd}.log");
            var initMsg = $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] [INFO] ========================================\n";
            initMsg += $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] [INFO] 艾泽拉斯编辑器 - App构造函数执行\n";
            initMsg += $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}] [INFO] 当前目录: {AppDomain.CurrentDomain.BaseDirectory}\n";
            File.WriteAllText(logPath, initMsg);
        }
        catch
        {
        }
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        try
        {
            LoggerService.Info("========================================");
            LoggerService.Info("艾泽拉斯编辑器启动中...");
            LoggerService.Info($"当前目录: {AppDomain.CurrentDomain.BaseDirectory}");
            LoggerService.Info($"日志目录: {Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "logs")}");
            
            LoggerService.Info("正在初始化 SmartDataManager...");
            SmartDataManager.Instance.Load();
            LoggerService.Info("SmartDataManager 初始化完成");
            
            var dbcPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "DBCFiles");
            if (Directory.Exists(dbcPath))
            {
                LoggerService.Info($"正在加载DBC文件: {dbcPath}");
                DbcStore.SetDbcPath(dbcPath);
                DbcStore.LoadAll();
                LoggerService.Info($"DBC加载完成: {DbcStore.Spells.Count} 技能, {DbcStore.Areas.Count} 区域, {DbcStore.Items.Count} 物品");
            }
            else
            {
                LoggerService.Warn($"DBC目录不存在: {dbcPath}");
            }
            
            LoggerService.Info("=== 运行SAI测试 ===");
            try
            {
                var eventData = SmartDataManager.Instance.GetById(SmartType.SmartEvent, 0);
                LoggerService.Info($"Event 0 data: {(eventData != null ? "found" : "null")}");
                if (eventData != null)
                {
                    LoggerService.Info($"  Name: {eventData.Name}");
                    LoggerService.Info($"  NameReadable: {eventData.NameReadable}");
                    LoggerService.Info($"  Description: {eventData.Description}");
                }
                
                var evt = new SmartScript.Models.SmartEvent(0);
                LoggerService.Info($"SmartEvent(0) created");
                LoggerService.Info($"  ReadableHint: {evt.ReadableHint}");
                LoggerService.Info($"  Readable: {evt.Readable}");
                
                evt.SetParameter(0, 5000);
                evt.SetParameter(1, 5000);
                evt.SetParameter(2, 5000);
                evt.SetParameter(3, 5000);
                LoggerService.Info($"After setting params, Readable: {evt.Readable}");
            }
            catch (Exception ex)
            {
                LoggerService.Error($"SAI测试失败: {ex.Message}");
            }
            LoggerService.Info("=== SAI测试结束 ===");
            
            base.OnStartup(e);
            LoggerService.Info("App.OnStartup 基类调用完成");
            
            DispatcherUnhandledException += App_DispatcherUnhandledException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;
            
            LoggerService.Info("事件监听器已注册");
            LoggerService.Info("准备显示主窗口...");
            
            var mainWindow = new MainWindow();
            mainWindow.Show();
            LoggerService.Info("主窗口已显示！");
        }
        catch (Exception ex)
        {
            LoggerService.Error("启动过程发生异常", ex);
            MessageBox.Show($"启动失败: {ex.Message}\n\n详细信息已记录到日志文件。", 
                "启动错误", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void App_DispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        LoggerService.Error("UI线程未处理异常", e.Exception);
        e.Handled = true;
    }

    private void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
    {
        if (e.ExceptionObject is Exception ex)
        {
            LoggerService.Error("应用程序域未处理异常", ex);
        }
    }

    protected override void OnExit(ExitEventArgs e)
    {
        LoggerService.Info("应用程序正在退出...");
        
        try
        {
            DatabaseService.DisconnectAsync().Wait();
        }
        catch { }
        
        try
        {
            DatabaseService.ForceGc();
        }
        catch { }
        
        Current.Shutdown();
        System.Environment.Exit(0);
        
        base.OnExit(e);
    }
}

