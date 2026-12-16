using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace NeeView
{
    /// <summary>
    /// A window to pick which file extensions are associated with this WaterView.
    /// Checked ones are (re-)registered with the current executable path, unchecked ones that were registered are removed.
    /// </summary>
    public static class FileAssociationDialog
    {
        private static readonly (FileAssociationCategory Category, string Title)[] _groups =
        {
            (FileAssociationCategory.Image, "이미지"),
            (FileAssociationCategory.Archive, "압축파일 · 만화"),
            (FileAssociationCategory.Media, "동영상 · 음악"),
        };

        private static readonly string[] _commonExtensions =
        {
            ".jpg", ".jpeg", ".png", ".webp", ".gif", ".bmp",
            ".zip", ".rar", ".7z", ".cbz", ".cbr", ".cb7", ".pdf",
            ".mp4", ".mkv", ".mp3",
        };

        public static void Show(Window? owner)
        {
            var items = FileAssociationCollectionFactory.Create()
                .Where(e => e.Category != FileAssociationCategory.ForNeeView)
                .Select(e => (Association: e, WasEnabled: e.IsEnabled, Box: new CheckBox { Content = e.Extension, IsChecked = e.IsEnabled, Margin = new Thickness(0, 2, 14, 2), MinWidth = 64 }))
                .ToList();

            var list = new StackPanel { Margin = new Thickness(12, 4, 12, 8) };
            void AddGroup(string title, IEnumerable<CheckBox> boxes)
            {
                var wrap = new WrapPanel();
                foreach (var box in boxes) wrap.Children.Add(box);
                if (wrap.Children.Count == 0) return;

                list.Children.Add(new TextBlock { Text = title, FontWeight = FontWeights.Bold, Margin = new Thickness(0, 10, 0, 4) });
                list.Children.Add(wrap);
            }

            // 자주 쓰는 확장자는 맨 위에 따로 모으고, 나머지는 분류별로 둔다
            var common = _commonExtensions
                .Select(ext => items.FirstOrDefault(i => i.Association.Extension == ext))
                .Where(i => i.Association is not null)
                .ToList();
            AddGroup("자주 쓰는 확장자", common.Select(i => i.Box));

            foreach (var (category, title) in _groups)
            {
                AddGroup(title, items.Where(i => i.Association.Category == category && !common.Contains(i)).Select(i => i.Box));
            }

            var hint = new TextBlock
            {
                Text = "물뷰로 열 확장자를 고르세요. 체크한 확장자는 지금 위치의 물뷰로 (다시) 등록되고, 체크를 끄면 등록이 해제됩니다. 폴더를 옮겼다면 그대로 확인을 누르면 경로가 갱신됩니다.",
                TextWrapping = TextWrapping.Wrap,
                Margin = new Thickness(12, 10, 12, 0),
            };

            var padding = new Thickness(14, 3, 14, 3);
            var all = new Button { Content = "전체 선택", MinWidth = 80, Padding = padding, Margin = new Thickness(0, 0, 8, 0) };
            var none = new Button { Content = "전체 해제", MinWidth = 80, Padding = padding, Margin = new Thickness(0, 0, 24, 0) };
            var ok = new Button { Content = "확인", MinWidth = 70, Padding = padding, IsDefault = true, Margin = new Thickness(0, 0, 8, 0) };
            var cancel = new Button { Content = "취소", MinWidth = 70, Padding = padding, IsCancel = true };

            var buttons = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Right, Margin = new Thickness(12, 4, 12, 12) };
            buttons.Children.Add(all);
            buttons.Children.Add(none);
            buttons.Children.Add(ok);
            buttons.Children.Add(cancel);

            var scroll = new ScrollViewer { VerticalScrollBarVisibility = ScrollBarVisibility.Auto, Content = list };

            var root = new DockPanel();
            DockPanel.SetDock(hint, Dock.Top);
            DockPanel.SetDock(buttons, Dock.Bottom);
            root.Children.Add(hint);
            root.Children.Add(buttons);
            root.Children.Add(scroll);

            var window = new Window
            {
                Title = "파일 확장자 연결",
                Width = 520,
                Height = 480,
                Owner = owner,
                WindowStartupLocation = owner is null ? WindowStartupLocation.CenterScreen : WindowStartupLocation.CenterOwner,
                ShowInTaskbar = false,
                Content = root,
            };
            window.SetResourceReference(Window.BackgroundProperty, "Panel.Background");
            window.SetResourceReference(Window.ForegroundProperty, "Window.Foreground");

            all.Click += (s, e) => items.ForEach(i => i.Box.IsChecked = true);
            none.Click += (s, e) => items.ForEach(i => i.Box.IsChecked = false);
            ok.Click += (s, e) => window.DialogResult = true;

            if (window.ShowDialog() != true) return;

            Apply(owner, items.Select(i => (i.Association, i.WasEnabled, Checked: i.Box.IsChecked == true)).ToList());
        }

        private static void Apply(Window? owner, List<(FileAssociation Association, bool WasEnabled, bool Checked)> items)
        {
            int registered = 0, removed = 0, failed = 0;

            Mouse.OverrideCursor = Cursors.Wait;
            try
            {
                foreach (var (association, wasEnabled, isChecked) in items)
                {
                    try
                    {
                        if (isChecked)
                        {
                            association.ForceAssociate();
                            registered++;
                        }
                        else if (wasEnabled)
                        {
                            association.IsEnabled = false;
                            removed++;
                        }
                    }
                    catch (Exception ex)
                    {
                        Debug.WriteLine(ex.Message);
                        failed++;
                    }
                }

                if (registered + removed > 0)
                {
                    FileAssociationTools.RefreshShellIcons();
                }
            }
            finally
            {
                Mouse.OverrideCursor = null;
            }

            var message = $"등록 {registered}개, 해제 {removed}개" + (failed > 0 ? $", 실패 {failed}개" : "") + "입니다.";
            if (registered > 0)
            {
                message += "\n\n아직 기본 앱이 물뷰가 아닌 확장자는 Windows 의 '연결 프로그램'(우클릭 > 연결 프로그램 > 다른 앱 선택)에서 물뷰를 한 번 고르면 됩니다.";
            }
            MessageBox.Show(owner, message, "파일 확장자 연결", MessageBoxButton.OK, failed == 0 ? MessageBoxImage.Information : MessageBoxImage.Warning);
        }
    }
}
