using Microsoft.Win32;
using SPX.UI.Services;

namespace SPX.UI.WPF.Services
{
    public class FileDialogService : IFileDialogService
    {
        public string? OpenFileDialog(string filter, string title)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = filter,
                Title = title
            };

            return openFileDialog.ShowDialog() == true ? openFileDialog.FileName : null;
        }
    }
}
