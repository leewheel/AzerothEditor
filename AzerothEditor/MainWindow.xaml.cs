﻿﻿﻿﻿﻿using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Linq;
using AzerothEditor.Views;
using AzerothEditor.Services;
using System.Collections.Generic;

namespace AzerothEditor;

public partial class MainWindow : Window
{
    private readonly Dictionary<string, UserControl> _controlCache = new();
    public QuestPreviewWindow? QuestPreviewWindow { get; private set; }
    public SmartAiPreviewWindow? SmartAiPreviewWindow { get; private set; }
    
    public MainWindow()
    {
        LoggerService.Info("MainWindow 构造函数开始执行...");
        
        try
        {
            LoggerService.Info("调用 InitializeComponent...");
            InitializeComponent();
            LoggerService.Info("InitializeComponent 执行完成");
            
            LoggerService.Info("初始化任务预览窗口...");
            QuestPreviewWindow = new QuestPreviewWindow();
            QuestPreviewWindow.SetMainWindow(this);
            
            LoggerService.Info("初始化SmartAI预览窗口...");
            SmartAiPreviewWindow = new SmartAiPreviewWindow();
            SmartAiPreviewWindow.SetMainWindow(this);
            
            LoggerService.Info("调用 UpdateConnectionStatus...");
            UpdateConnectionStatus();
            LoggerService.Info("UpdateConnectionStatus 执行完成");
            
            LoggerService.Info("显示欢迎页面...");
            MainContent.Content = GetOrCreateControl("Welcome");
            
            LoggerService.Info("MainWindow 构造函数执行完成！");
        }
        catch (Exception ex)
        {
            LoggerService.Error("MainWindow 构造函数执行失败", ex);
            throw;
        }
    }
    
    private UserControl GetOrCreateControl(string tag)
    {
        if (_controlCache.TryGetValue(tag, out var control))
        {
            return control;
        }
        
        control = tag switch
        {
            "Welcome" => new WelcomeControl(),
            "Connection" => new ConnectionControl(),
            "Creature" => new CreatureControl(),
            "GameObject" => new GameObjectControl(),
            "Item" => new ItemControl(),
            "Quest" => new QuestControl(),
            "SmartAI" => new SmartAiControl(),
            "Conditions" => new ConditionsControl(),
            "ReferenceLoot" => new ReferenceLootControl(),
            "SpellLoot" => new SpellLootControl(),
            "FishingLoot" => new FishingLootControl(),
            "MailLoot" => new MailLootControl(),
            "BroadcastText" => new BroadcastTextControl(),
            "NpcText" => new NpcTextControl(),
            "PageText" => new PageTextControl(),
            "GossipMenu" => new GossipMenuControl(),
            "Spell" => new SpellControl(),
            "GameTele" => new GameTeleControl(),
            "Trainer" => new TrainerControl(),
            "Sql" => new SqlEditorControl(""),
            _ => new WelcomeControl()
        };
        
        _controlCache[tag] = control;
        return control;
    }

    private void TitleBar_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (e.ButtonState == MouseButtonState.Pressed)
        {
            DragMove();
        }
    }

    private void MinimizeButton_Click(object sender, RoutedEventArgs e)
    {
        WindowState = WindowState.Minimized;
    }

    private void MaximizeButton_Click(object sender, RoutedEventArgs e)
    {
        if (WindowState == WindowState.Maximized)
        {
            WindowState = WindowState.Normal;
        }
        else
        {
            WindowState = WindowState.Maximized;
        }
    }

    private async void CloseButton_Click(object sender, RoutedEventArgs e)
    {
        if (QuestPreviewWindow != null)
        {
            QuestPreviewWindow.ForceClose();
        }
        if (SmartAiPreviewWindow != null)
        {
            SmartAiPreviewWindow.ForceClose();
        }
        
        try
        {
            await DatabaseService.DisconnectAsync();
        }
        catch { }
        
        Application.Current.Shutdown();
        System.Diagnostics.Process.GetCurrentProcess().Kill();
    }

    private void AboutButton_Click(object sender, RoutedEventArgs e)
    {
        var aboutWindow = new AboutWindow
        {
            Owner = this
        };
        aboutWindow.ShowDialog();
    }

    private void BtnConnection_Click(object sender, RoutedEventArgs e)
    {
        LoggerService.Info("点击数据库连接按钮...");
        var control = GetOrCreateControl("Connection");
        if (control is ConnectionControl connectionControl)
        {
            connectionControl.ConnectionSuccess -= OnConnectionSuccess;
            connectionControl.ConnectionSuccess += OnConnectionSuccess;
        }
        MainContent.Content = control;
        UpdateButtonHighlight("Connection");
    }

    private void OnConnectionSuccess(object? sender, EventArgs e)
    {
        LoggerService.Info("数据库连接成功，启用所有编辑器按钮...");
        UpdateConnectionStatus();
        EnableEditorButtons();
    }

    private void BtnEditor_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button button && button.Tag is string tag)
        {
            LoggerService.Info($"点击编辑器按钮: {tag}");
            UpdateButtonHighlight(tag);
            MainContent.Content = GetOrCreateControl(tag);
        }
    }

    private void UpdateButtonHighlight(string activeTag)
    {
        var allButtons = new[]
        {
            btnConnection, btnCreature, btnGameObject, btnItem, btnQuest, btnSmartAI,
            btnConditions, btnReferenceLoot, btnSpellLoot, btnFishingLoot, btnMailLoot,
            btnBroadcastText, btnNpcText, btnPageText, btnGossipMenu, btnSpell,
            btnGameTele, btnTrainer, btnSql
        };

        var normalStyle = FindResource("SciFiButton") as Style;
        var selectedStyle = FindResource("SciFiButtonSelected") as Style;

        foreach (var button in allButtons)
        {
            if (button != null)
            {
                button.Style = normalStyle;
            }
        }

        var activeButton = allButtons.FirstOrDefault(b => b != null && b.Tag?.ToString() == activeTag);
        if (activeButton != null)
        {
            activeButton.Style = selectedStyle;
        }
    }

    private void UpdateConnectionStatus()
    {
        if (DatabaseService.IsConnected)
        {
            txtStatus.Text = "已连接";
            txtStatus.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Green);
        }
        else
        {
            txtStatus.Text = "未连接";
            txtStatus.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Orange);
        }
    }

    private void EnableEditorButtons()
    {
        btnCreature.IsEnabled = true;
        btnGameObject.IsEnabled = true;
        btnItem.IsEnabled = true;
        btnQuest.IsEnabled = true;
        btnSmartAI.IsEnabled = true;
        btnConditions.IsEnabled = true;
        btnReferenceLoot.IsEnabled = true;
        btnSpellLoot.IsEnabled = true;
        btnFishingLoot.IsEnabled = true;
        btnMailLoot.IsEnabled = true;
        btnBroadcastText.IsEnabled = true;
        btnNpcText.IsEnabled = true;
        btnPageText.IsEnabled = true;
        btnGossipMenu.IsEnabled = true;
        btnSpell.IsEnabled = true;
        btnGameTele.IsEnabled = true;
        btnTrainer.IsEnabled = true;
        btnSql.IsEnabled = true;
    }
}
