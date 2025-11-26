using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Reactive;
using System.Reactive.Linq;
using System.Threading.Tasks;
using Avalonia;
using MessageBox.Avalonia;
using MessageBox.Avalonia.DTO;
using MessageBox.Avalonia.Enums;
using ReactiveUI;
using XmindToExcelTool.Models;
using XmindToExcelTool.Services;

namespace XmindToExcelTool.ViewModels
{
    /// <summary>
    /// 主窗口视图模型
    /// </summary>
    public class MainViewModel : ViewModelBase
    {
        private readonly IConfigService _configService;
        private readonly XmindParserService _xmindParserService;
        private readonly ExcelGeneratorService _excelGeneratorService;
        
        private string _selectedXmindFile;
        private string _configFilePath = "config.yaml";
        private ObservableCollection<FieldViewModel> _fields = new ObservableCollection<FieldViewModel>();
        private bool _isLoading;
        private string _statusMessage;

        /// <summary>
        /// 选中的XMind文件路径
        /// </summary>
        public string SelectedXmindFile
        {
            get => _selectedXmindFile;
            set => this.RaiseAndSetIfChanged(ref _selectedXmindFile, value);
        }

        /// <summary>
        /// 配置文件路径
        /// </summary>
        public string ConfigFilePath
        {
            get => _configFilePath;
            set => this.RaiseAndSetIfChanged(ref _configFilePath, value);
        }

        /// <summary>
        /// 字段视图模型集合
        /// </summary>
        public ObservableCollection<FieldViewModel> Fields
        {
            get => _fields;
            set => this.RaiseAndSetIfChanged(ref _fields, value);
        }

        /// <summary>
        /// 是否正在加载
        /// </summary>
        public bool IsLoading
        {
            get => _isLoading;
            set => this.RaiseAndSetIfChanged(ref _isLoading, value);
        }

        /// <summary>
        /// 状态消息
        /// </summary>
        public string StatusMessage
        {
            get => _statusMessage;
            set => this.RaiseAndSetIfChanged(ref _statusMessage, value);
        }

        /// <summary>
        /// 加载配置命令
        /// </summary>
        public ReactiveCommand<Unit, Unit> LoadConfigCommand { get; }

        /// <summary>
        /// 选择XMind文件命令
        /// </summary>
        public ReactiveCommand<Unit, Unit> SelectXmindFileCommand { get; }

        /// <summary>
        /// 生成Excel命令
        /// </summary>
        public ReactiveCommand<Unit, Unit> GenerateExcelCommand { get; }

        public MainViewModel()
        {
            _configService = new ConfigService();
            _xmindParserService = new XmindParserService();
            _excelGeneratorService = new ExcelGeneratorService();

            // 初始化命令
            LoadConfigCommand = ReactiveCommand.CreateFromTask(LoadConfigAsync);
            SelectXmindFileCommand = ReactiveCommand.CreateFromTask(SelectXmindFileAsync);
            
            // 只有当选中了XMind文件且没有在加载时才能生成Excel
            var canGenerateExcel = this.WhenAnyValue(
                x => x.SelectedXmindFile,
                x => x.IsLoading,
                (file, loading) => !string.IsNullOrEmpty(file) && !loading);
            
            GenerateExcelCommand = ReactiveCommand.CreateFromTask(GenerateExcelAsync, canGenerateExcel);

            // 初始化时尝试加载配置
            LoadConfigAsync().ConfigureAwait(false);
        }

        private async Task LoadConfigAsync()
        {
            try
            {
                IsLoading = true;
                StatusMessage = "正在加载配置...";

                if (!File.Exists(ConfigFilePath))
                {
                    // 创建默认配置
                    var defaultConfig = new ConfigFile
                    {
                        Fields = new List<FieldConfig>
                        {
                            new FieldConfig { Title = "优先级", Key = "Priority", DefaultValue = "P2", IsRequired = true },
                            new FieldConfig { Title = "编写人", Key = "Author", DefaultValue = Environment.UserName, IsRequired = true },
                            new FieldConfig { Title = "标签", Key = "Tags", DefaultValue = "", IsRequired = false }
                        }
                    };

                    await _configService.SaveConfigAsync(defaultConfig, ConfigFilePath);
                    StatusMessage = "配置文件不存在，已创建默认配置";
                }

                var config = await _configService.LoadConfigAsync(ConfigFilePath);
                
                // 清空现有字段
                Fields.Clear();
                
                // 添加配置中的字段
                foreach (var field in config.Fields)
                {
                    Fields.Add(new FieldViewModel(field.Title, field.Key, field.DefaultValue, field.IsRequired));
                }

                StatusMessage = "配置加载成功";
            }
            catch (Exception ex)
            {
                StatusMessage = $"加载配置失败: {ex.Message}";
                await ShowErrorMessageBox("配置加载错误", ex.Message);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task SelectXmindFileAsync()
        {
            try
            {
                IsLoading = true;
                StatusMessage = "正在选择文件...";

                var dialog = new Avalonia.Controls.OpenFileDialog
                {
                    Title = "选择XMind文件",
                    AllowMultiple = false,
                    Filters = new List<Avalonia.Controls.FileDialogFilter>
                    {
                        new Avalonia.Controls.FileDialogFilter { Name = "XMind文件", Extensions = new List<string> { "xmind" } },
                        new Avalonia.Controls.FileDialogFilter { Name = "所有文件", Extensions = new List<string> { "*" } }
                    }
                };

                var mainWindow = Application.Current.ApplicationLifetime as IClassicDesktopStyleApplicationLifetime;
                var result = await dialog.ShowAsync(mainWindow?.MainWindow);

                if (result != null && result.Length > 0)
                {
                    SelectedXmindFile = result[0];
                    StatusMessage = $"已选择文件: {Path.GetFileName(SelectedXmindFile)}";
                }
                else
                {
                    StatusMessage = "未选择文件";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"选择文件失败: {ex.Message}";
                await ShowErrorMessageBox("文件选择错误", ex.Message);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task GenerateExcelAsync()
        {
            try
            {
                if (string.IsNullOrEmpty(SelectedXmindFile))
                {
                    await ShowMessageBox("错误", "请先选择XMind文件");
                    return;
                }

                // 检查必填字段
                foreach (var field in Fields)
                {
                    if (field.IsRequired && string.IsNullOrEmpty(field.Value))
                    {
                        await ShowMessageBox("错误", $"必填字段 '{field.Title}' 不能为空");
                        return;
                    }
                }

                IsLoading = true;
                StatusMessage = "正在生成Excel测试案例...";

                // 解析XMind文件
                var testCases = await _xmindParserService.ParseXmindFileAsync(SelectedXmindFile);
                
                // 准备额外字段
                var additionalFields = new Dictionary<string, string>();
                foreach (var field in Fields)
                {
                    additionalFields[field.Title] = field.Value;
                }

                // 生成Excel文件
                var config = await _configService.LoadConfigAsync(ConfigFilePath);
                await _excelGeneratorService.GenerateExcelAsync(testCases, config.OutputPath, additionalFields);

                StatusMessage = $"Excel测试案例已生成: {config.OutputPath}";
                await ShowMessageBox("成功", $"Excel测试案例已生成:\n{config.OutputPath}");
            }
            catch (Exception ex)
            {
                StatusMessage = $"生成Excel失败: {ex.Message}";
                await ShowErrorMessageBox("Excel生成错误", ex.Message);
            }
            finally
            {
                IsLoading = false;
            }
        }

        private async Task ShowMessageBox(string title, string message)
        {
            var msgBox = MessageBoxManager.GetMessageBoxStandardWindow(new MessageBoxStandardParams
            {
                WindowTitle = title,
                ContentMessage = message,
                ButtonDefinitions = ButtonEnum.Ok,
                Icon = Icon.Info
            });

            await msgBox.Show();
        }

        private async Task ShowErrorMessageBox(string title, string message)
        {
            var msgBox = MessageBoxManager.GetMessageBoxStandardWindow(new MessageBoxStandardParams
            {
                WindowTitle = title,
                ContentMessage = message,
                ButtonDefinitions = ButtonEnum.Ok,
                Icon = Icon.Error
            });

            await msgBox.Show();
        }
    }
}    