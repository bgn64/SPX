using SPX.Core;

namespace SPX.UI.Services;

/// <summary>
/// Factory for creating IEtlFile instances with specific file paths.
/// </summary>
public interface IEtlFileFactory
{
    /// <summary>
    /// Creates an IEtlFile instance for the specified ETL file path.
    /// </summary>
    /// <param name="filePath">Path to the ETL file.</param>
    /// <returns>A new IEtlFile instance.</returns>
    IEtlFile Create(string filePath);
}
