using System.Collections.Specialized;

namespace SPX.UI.Services
{
    public interface IRecentFilesService
    {
        List<RecentFileInfo> GetRecentFiles();
        void AddRecentFile(string filePath);
        void ClearRecentFiles();
    }
}
