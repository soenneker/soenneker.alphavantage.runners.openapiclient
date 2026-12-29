using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.AlphaVantage.Runners.OpenApiClient.Utils.Abstract;

public interface IFileOperationsUtil
{
    /// <summary>Converts the tool catalog, regenerates the Kiota client and builds it. An explicit output directory disables pushing.</summary>
    ValueTask Process(CancellationToken cancellationToken = default);
}
