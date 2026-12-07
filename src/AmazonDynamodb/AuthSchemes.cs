using AmazonDynamodb.Core;
using AmazonDynamodb.Core.Authentication;
using AmazonDynamodb.Core.Authentication.ApiKey;

namespace AmazonDynamodb;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonDynamodbClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_DYNAMODB_SIGV4"));
    }
}
