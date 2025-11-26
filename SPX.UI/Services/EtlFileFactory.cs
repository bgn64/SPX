using SPX.Core;
using SPX.UI.Services;

namespace SPX.UI.Services;

/// <summary>
/// Factory implementation for creating EtlFile instances.
/// </summary>
public class EtlFileFactory : IEtlFileFactory
{
    /// <summary>
    /// Creates an IEtlFile instance for the specified ETL file path.
    /// </summary>
    /// <param name="filePath">Path to the ETL file.</param>
    /// <returns>A new IEtlFile instance.</returns>
    public IEtlFile Create(string filePath)
    {
        return new EtlFile(filePath);
    }
}
