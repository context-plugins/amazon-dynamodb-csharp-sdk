using System.Net.Http;

namespace AmazonDynamodb.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
