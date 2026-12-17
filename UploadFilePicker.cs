using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Controls;
using System.Windows.Media;
using System.Collections.Generic;
using WinForms = System.Windows.Forms;

namespace YouTubeClient
{
    internal static class UploadFilePicker
    {
        static readonly string[] VideoExtensions = { ".mp4", ".mkv", ".webm", ".mov", ".avi", ".m4v", ".mpeg", ".mpg", ".mpeg4", ".wmv", ".flv", ".3gp", ".3gpp", ".mts", ".m2ts" };

        public static string VideoFilter(string label)
        {
            var patterns = Array.ConvertAll(VideoExtensions, extension => "*" + extension);
            return (String.IsNullOrWhiteSpace(label) ? "Video files" : label) + "|" + String.Join(";", patterns);
        }

        public static bool IsSupportedVideo(string path)
        {
            if (String.IsNullOrWhiteSpace(path) || !File.Exists(path)) return false;
            string extension = Path.GetExtension(path);
            return Array.Exists(VideoExtensions, item => String.Equals(item, extension, StringComparison.OrdinalIgnoreCase));
        }

        public static Task<string> OpenAsync(Window owner, string title, string filter)
        {
            var completion = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
            IntPtr ownerHandle = IntPtr.Zero;
            try
            {
                if (owner != null)
                {
                    if (!owner.Dispatcher.CheckAccess()) throw new InvalidOperationException("O seletor deve ser aberto pela janela do aplicativo.");
                    ownerHandle = new WindowInteropHelper(owner).Handle;
                }
            }
            catch (Exception error)
            {
                completion.TrySetException(error);
                return completion.Task;
            }

            try
            {
                var thread = new Thread(() =>
                {
                    try
                    {
                        using (var picker = new WinForms.OpenFileDialog
                        {
                            Title = title ?? String.Empty,
                            Filter = filter ?? VideoFilter("Video files"),
                            CheckFileExists = true,
                            Multiselect = false,
                            AutoUpgradeEnabled = false
                        })
                        {
                            WinForms.DialogResult result = ownerHandle == IntPtr.Zero
                                ? picker.ShowDialog()
                                : picker.ShowDialog(new UploadPickerOwner(ownerHandle));
                            completion.TrySetResult(result == WinForms.DialogResult.OK ? picker.FileName : null);
                        }
                    }
                    catch (Exception error)
                    {
                        completion.TrySetException(error);
                    }
                });
                thread.Name = "InfinityTube upload file picker";
                thread.IsBackground = true;
                thread.SetApartmentState(ApartmentState.STA);
                thread.Start();
            }
            catch (Exception error)
            {
                completion.TrySetException(error);
            }
            return completion.Task;
        }

        public static void EnableVideoDrop(UIElement target, Action<string> accept)
        {
            if (target == null || accept == null) return;
            SetDropTargets(target, new HashSet<DependencyObject>());
            var framework = target as FrameworkElement;
            if (framework != null) framework.Loaded += (sender, args) => SetDropTargets(target, new HashSet<DependencyObject>());
            DragEventHandler updateEffect = (sender, args) =>
            {
                string path;
                args.Effects = TryGetVideo(args.Data, out path) ? System.Windows.DragDropEffects.Copy : System.Windows.DragDropEffects.None;
                args.Handled = true;
            };
            target.PreviewDragEnter += updateEffect;
            target.PreviewDragOver += updateEffect;
            target.PreviewDrop += (sender, args) =>
            {
                string path;
                bool valid = TryGetVideo(args.Data, out path);
                args.Effects = valid ? System.Windows.DragDropEffects.Copy : System.Windows.DragDropEffects.None;
                args.Handled = true;
                if (valid) accept(path);
            };
        }

        static void SetDropTargets(DependencyObject node, HashSet<DependencyObject> seen)
        {
            if (node == null || !seen.Add(node)) return;
            var element = node as UIElement;
            if (element != null) element.AllowDrop = true;
            try
            {
                if (node is Visual)
                    for (int i = 0; i < VisualTreeHelper.GetChildrenCount(node); i++)
                        SetDropTargets(VisualTreeHelper.GetChild(node, i), seen);
            }
            catch { }
            try
            {
                foreach (object child in LogicalTreeHelper.GetChildren(node))
                    SetDropTargets(child as DependencyObject, seen);
            }
            catch { }
        }

        static bool TryGetVideo(System.Windows.IDataObject data, out string path)
        {
            path = null;
            if (data == null) return false;
            try
            {
                if (!data.GetDataPresent(System.Windows.DataFormats.FileDrop, true)) return false;
                var files = data.GetData(System.Windows.DataFormats.FileDrop, true) as string[];
                if (files == null) return false;
                foreach (string candidate in files)
                {
                    if (IsSupportedVideo(candidate))
                    {
                        path = candidate;
                        return true;
                    }
                }
            }
            catch { }
            return false;
        }
    }


}
