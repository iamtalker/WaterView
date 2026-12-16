using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace NeeView
{
    /// <summary>
    /// A small settings window with the commonly used options.
    /// Everything else stays in the detailed settings window ("상세 설정...").
    /// </summary>
    public class QuickSettingsDialog : Window
    {
        private static QuickSettingsDialog? _current;

        private bool _isUpdating;

        private readonly ComboBox _theme = new();
        private readonly ComboBox _background = new();
        private readonly ComboBox _readOrder = new();
        private readonly ComboBox _pageMode = new();
        private readonly ComboBox _interval = new();
        private readonly CheckBox _menuBar = new() { Content = "상단 메뉴 막대를 항상 표시" };
        private readonly CheckBox _resume = new() { Content = "시작할 때 마지막에 보던 책을 이어서 열기" };
        private readonly CheckBox _multiBoot = new() { Content = "물뷰를 여러 개 실행할 수 있게 하기 (끄면 하나만 실행, 다음 실행부터 적용)" };
        private readonly CheckBox _autoUpdate = new() { Content = "시작할 때 새 버전 확인 (하루 한 번)" };
        private readonly CheckBox _explorer = new() { Content = "탐색기 우클릭 메뉴에 \"물뷰로 열기\" 등록" };
        private readonly TextBox _accessKey = new() { Width = 40, MaxLength = 1, HorizontalAlignment = HorizontalAlignment.Left };

        private readonly List<(string Label, ThemeSource Source)> _themeChoices = new();
        private readonly List<(string Label, Color? Color, BackgroundType? Type)> _colorItems = new();

        // 간단 설정에 보여 줄 테마와 배경색 (나머지는 상세 설정과 편집 창에서)
        private static readonly (string Label, ThemeType Type)[] _builtInThemes =
        {
            ("어두운 테마", ThemeType.Dark),
            ("밝은 테마", ThemeType.Light),
            ("시스템 설정 따르기", ThemeType.System),
        };

        private QuickSettingsDialog()
        {
            Title = "설정";
            Width = 480;
            SizeToContent = SizeToContent.Height;
            ResizeMode = ResizeMode.NoResize;
            ShowInTaskbar = false;
            SetResourceReference(BackgroundProperty, "Panel.Background");
            SetResourceReference(ForegroundProperty, "Window.Foreground");
            Owner = Application.Current.MainWindow;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;

            var grid = new Grid { Margin = new Thickness(16, 12, 16, 8) };
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
            grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            int row = 0;
            void AddRow(string label, UIElement control)
            {
                grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                var text = new TextBlock { Text = label, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 6, 8, 6) };
                Grid.SetRow(text, row);
                Grid.SetColumn(text, 0);
                grid.Children.Add(text);
                if (control is FrameworkElement fe) fe.Margin = new Thickness(0, 6, 0, 6);
                Grid.SetRow(control, row);
                Grid.SetColumn(control, 1);
                grid.Children.Add(control);
                row++;
            }
            void AddWide(UIElement control)
            {
                grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                if (control is FrameworkElement fe) fe.Margin = new Thickness(0, 6, 0, 6);
                Grid.SetRow(control, row);
                Grid.SetColumn(control, 0);
                Grid.SetColumnSpan(control, 2);
                grid.Children.Add(control);
                row++;
            }

            var editPadding = new Thickness(10, 2, 10, 2);
            UIElement WithEditButton(UIElement combo, out Button button)
            {
                var panel = new DockPanel();
                button = new Button { Content = "편집...", Padding = editPadding, Margin = new Thickness(6, 0, 0, 0) };
                DockPanel.SetDock(button, Dock.Right);
                panel.Children.Add(button);
                panel.Children.Add(combo);
                return panel;
            }

            AddRow("테마", WithEditButton(_theme, out var editTheme));
            AddRow("보기 배경 색", WithEditButton(_background, out var editBackground));
            AddRow("읽는 방향", _readOrder);
            AddRow("페이지 보기", _pageMode);
            AddRow("슬라이드쇼 간격", WithEditButton(_interval, out var editInterval));

            AddWide(_menuBar);
            AddWide(_resume);
            AddWide(_multiBoot);

            var updatePanel = new DockPanel();
            var checkNow = new Button { Content = "지금 확인", Padding = new Thickness(10, 2, 10, 2), Margin = new Thickness(6, 0, 0, 0) };
            DockPanel.SetDock(checkNow, Dock.Right);
            updatePanel.Children.Add(checkNow);
            updatePanel.Children.Add(_autoUpdate);
            AddWide(updatePanel);

            AddWide(_explorer);

            var keyPanel = new StackPanel { Orientation = Orientation.Horizontal };
            keyPanel.Children.Add(_accessKey);
            keyPanel.Children.Add(new TextBlock { Text = "  (우클릭 메뉴에서 이 키로 선택)", VerticalAlignment = VerticalAlignment.Center });
            AddRow("우클릭 메뉴 단축키", keyPanel);

            var associate = new Button { Content = "지금 위치로 등록", Padding = new Thickness(10, 2, 10, 2), HorizontalAlignment = HorizontalAlignment.Left };
            AddRow("파일 확장자 연결", associate);
            AddWide(new TextBlock
            {
                Text = "폴더를 옮긴 뒤에는 한 번 눌러 주세요. 지원하는 모든 확장자를 지금 위치의 물뷰로 다시 등록합니다. (이미 물뷰를 기본 앱으로 지정한 확장자는 그대로 이어집니다)",
                TextWrapping = TextWrapping.Wrap,
                Opacity = 0.7,
            });

            var detail = new Button { Content = "상세 설정...", Padding = new Thickness(14, 4, 14, 4), Margin = new Thickness(0, 0, 8, 0) };
            var book = new Button { Content = "책 소개", Padding = new Thickness(14, 4, 14, 4), Margin = new Thickness(0, 0, 8, 0) };
            var close = new Button { Content = "닫기", Padding = new Thickness(14, 4, 14, 4), IsDefault = true, IsCancel = true };
            var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(16, 4, 16, 14) };
            buttons.Children.Add(detail);
            buttons.Children.Add(book);
            buttons.Children.Add(close);

            var hint = new TextBlock
            {
                Text = "자주 쓰는 항목만 모았습니다. 나머지 모든 설정은 '상세 설정...'에서 바꿀 수 있습니다.",
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(16, 8, 16, 0),
                Opacity = 0.7,
            };

            var root = new DockPanel();
            DockPanel.SetDock(buttons, Dock.Bottom);
            DockPanel.SetDock(hint, Dock.Top);
            root.Children.Add(hint);
            root.Children.Add(buttons);
            root.Children.Add(grid);
            Content = root;

            _readOrder.Items.Add("왼쪽 → 오른쪽");
            _readOrder.Items.Add("오른쪽 → 왼쪽 (일본 만화)");
            _pageMode.Items.Add("한 쪽씩");
            _pageMode.Items.Add("두 쪽씩 (펼침)");

            // handlers
            _theme.SelectionChanged += (s, e) =>
            {
                if (_isUpdating || _theme.SelectedIndex < 0 || _theme.SelectedIndex >= _themeChoices.Count) return;
                var source = _themeChoices[_theme.SelectedIndex].Source;
                Config.Current.Theme.ThemeType = source;
                ThemeManager.Current.RefreshThemeColor();
            };
            editTheme.Click += (s, e) =>
            {
                CustomThemeList.ShowEditor(this);
                MainMenu.Current.Update();
                Refresh();
            };
            _background.SelectionChanged += (s, e) =>
            {
                if (_isUpdating || _background.SelectedIndex < 0) return;
                if (_background.SelectedIndex >= _colorItems.Count) return;
                var item = _colorItems[_background.SelectedIndex];
                if (item.Color is Color color)
                {
                    BackgroundPresetList.Apply(color);
                }
                else if (item.Type is BackgroundType type)
                {
                    Config.Current.Background.BackgroundType = type;
                }
            };
            editBackground.Click += (s, e) =>
            {
                BackgroundPresetList.ShowEditor(this);
                MainMenu.Current.Update();
                Refresh();
            };
            _readOrder.SelectionChanged += (s, e) =>
            {
                if (_isUpdating || _readOrder.SelectedIndex < 0) return;
                var order = _readOrder.SelectedIndex == 0 ? PageReadOrder.LeftToRight : PageReadOrder.RightToLeft;
                Config.Current.BookSettingDefault.BookReadOrder = order;
                BookSettings.Current.SetBookReadOrder(order);
            };
            _pageMode.SelectionChanged += (s, e) =>
            {
                if (_isUpdating || _pageMode.SelectedIndex < 0) return;
                var mode = _pageMode.SelectedIndex == 0 ? PageMode.SinglePage : PageMode.WidePage;
                Config.Current.BookSettingDefault.PageMode = mode;
                BookSettings.Current.SetPageMode(mode);
            };
            _interval.SelectionChanged += (s, e) =>
            {
                if (_isUpdating || _interval.SelectedItem is not string text) return;
                if (double.TryParse(text.TrimEnd('초'), NumberStyles.Float, CultureInfo.InvariantCulture, out var seconds))
                {
                    Config.Current.SlideShow.SlideShowInterval = seconds;
                }
            };
            editInterval.Click += (s, e) =>
            {
                if (SlideShowIntervalList.ShowEditor(this))
                {
                    MainMenu.Current.Update();
                    Refresh();
                }
            };
            _menuBar.Click += (s, e) =>
            {
                if (_isUpdating) return;
                Config.Current.MenuBar.IsHideMenu = _menuBar.IsChecked != true;
            };
            _resume.Click += (s, e) =>
            {
                if (_isUpdating) return;
                Config.Current.StartUp.IsOpenLastBook = _resume.IsChecked == true;
            };
            _multiBoot.Click += (s, e) =>
            {
                if (_isUpdating) return;
                Config.Current.StartUp.IsMultiBootEnabled = _multiBoot.IsChecked == true;
            };
            _autoUpdate.Click += (s, e) =>
            {
                if (_isUpdating) return;
                var settings = UpdateService.LoadSettings();
                settings.AutoCheck = _autoUpdate.IsChecked == true;
                UpdateService.SaveSettings(settings);
            };
            checkNow.Click += async (s, e) => await UpdateService.CheckNowAsync(this);
            _explorer.Click += (s, e) =>
            {
                if (_isUpdating) return;
                ExplorerContextMenu.Current.IsEnabled = _explorer.IsChecked == true;
                Refresh();
            };
            _accessKey.TextChanged += (s, e) =>
            {
                if (_isUpdating) return;
                var text = _accessKey.Text.Trim();
                if (text.Length == 1 && char.IsLetterOrDigit(text[0]))
                {
                    ExplorerContextMenu.Current.AccessKey = text;
                }
            };
            associate.Click += (s, e) =>
            {
                var (succeeded, failed) = FileAssociationTools.RegisterAll();
                var message = failed == 0
                    ? $"확장자 {succeeded}개를 지금 위치의 물뷰로 등록했습니다.\n\n아직 기본 앱이 물뷰가 아닌 확장자는 Windows 의 '연결 프로그램'(우클릭 > 연결 프로그램 > 다른 앱 선택)에서 물뷰를 한 번 고르면 됩니다."
                    : $"{succeeded}개 등록, {failed}개 실패했습니다.";
                MessageBox.Show(this, message, "파일 확장자 연결", MessageBoxButton.OK, failed == 0 ? MessageBoxImage.Information : MessageBoxImage.Warning);
            };
            detail.Click += (s, e) => MainWindowModel.Current.OpenSettingWindow();
            book.Click += (s, e) => ExternalProcess.Start(HelpBookCommand.BookUrl);
            close.Click += (s, e) => Close();

            Closed += (s, e) => _current = null;

            Refresh();
        }

        /// <summary>
        /// Shows the dialog, or activates the one that is already open.
        /// </summary>
        public static void ShowOrActivate()
        {
            if (_current is not null)
            {
                if (_current.WindowState == WindowState.Minimized) _current.WindowState = WindowState.Normal;
                _current.Activate();
                return;
            }

            _current = new QuickSettingsDialog();
            _current.Show();
        }

        private void Refresh()
        {
            _isUpdating = true;
            try
            {
                // themes: built-in + the user's own themes (the list is edited with the 편집 button)
                _themeChoices.Clear();
                foreach (var (label, type) in _builtInThemes)
                {
                    _themeChoices.Add((label, new ThemeSource(type)));
                }
                foreach (var custom in CustomThemeList.Load())
                {
                    _themeChoices.Add((custom.Name, new ThemeSource(ThemeType.Custom, custom.Name + ".json")));
                }
                var currentTheme = Config.Current.Theme.ThemeType;
                if (!_themeChoices.Any(e => e.Source.Equals(currentTheme)))
                {
                    // 현재 설정이 목록에 없으면 그대로 표시한다
                    _themeChoices.Add(("현재 테마", currentTheme));
                }
                _theme.Items.Clear();
                foreach (var choice in _themeChoices) _theme.Items.Add(choice.Label);
                _theme.SelectedIndex = _themeChoices.FindIndex(e => e.Source.Equals(currentTheme));

                // background: the saved preset list (edited with the 편집 button), plus the current state if it is not in it
                _colorItems.Clear();
                foreach (var preset in BackgroundPresetList.Load())
                {
                    _colorItems.Add((preset.Name, preset.Color, null));
                }

                int selectedColor = -1;
                var backgroundType = Config.Current.Background.BackgroundType;
                if (backgroundType == BackgroundType.Custom)
                {
                    var color = Config.Current.Background.CustomBackground.Color;
                    selectedColor = _colorItems.FindIndex(e => e.Color == color);
                    if (selectedColor < 0)
                    {
                        _colorItems.Add(("현재 색", color, null));
                        selectedColor = _colorItems.Count - 1;
                    }
                }
                else if (backgroundType == BackgroundType.Check)
                {
                    _colorItems.Add(("체크무늬", null, BackgroundType.Check));
                    selectedColor = _colorItems.Count - 1;
                }
                else if (backgroundType == BackgroundType.Auto)
                {
                    _colorItems.Add(("이미지에 맞춤(자동)", null, BackgroundType.Auto));
                    selectedColor = _colorItems.Count - 1;
                }

                _background.Items.Clear();
                foreach (var item in _colorItems) _background.Items.Add(item.Label);
                _background.SelectedIndex = selectedColor;

                _readOrder.SelectedIndex = BookSettings.Current.BookReadOrder == PageReadOrder.LeftToRight ? 0 : 1;
                _pageMode.SelectedIndex = BookSettings.Current.PageMode == PageMode.WidePage ? 1 : 0;

                _interval.Items.Clear();
                foreach (var seconds in SlideShowIntervalList.Load())
                {
                    _interval.Items.Add($"{seconds:0.#}초");
                }
                var current = $"{Config.Current.SlideShow.SlideShowInterval:0.#}초";
                if (!_interval.Items.Contains(current)) _interval.Items.Add(current);
                _interval.SelectedItem = current;

                _menuBar.IsChecked = !Config.Current.MenuBar.IsHideMenu;
                _resume.IsChecked = Config.Current.StartUp.IsOpenLastBook;
                _multiBoot.IsChecked = Config.Current.StartUp.IsMultiBootEnabled;
                _autoUpdate.IsChecked = UpdateService.LoadSettings().AutoCheck;
                _explorer.IsChecked = ExplorerContextMenu.Current.IsEnabled;
                _accessKey.Text = ExplorerContextMenu.Current.AccessKey;
                _accessKey.IsEnabled = _explorer.IsChecked == true;
            }
            finally
            {
                _isUpdating = false;
            }
        }
    }
}
