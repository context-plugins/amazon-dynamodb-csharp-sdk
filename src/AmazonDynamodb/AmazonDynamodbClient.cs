using System.Net.Http;
using AmazonDynamodb.Api;
using AmazonDynamodb.Core;
using AmazonDynamodb.Core.Configuration;
using AmazonDynamodb.Core.Logging;
using AmazonDynamodb.Core.Models;

namespace AmazonDynamodb;

/// <summary>
/// Generated from AWS's published Smithy model for Amazon DynamoDB. 8 operation(s).
/// </summary>
public sealed class AmazonDynamodbClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonDynamodbClient(HttpClient httpClient, AmazonDynamodbClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonDynamodbClient/2012-08-10 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2012-08-10"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_DYNAMODB_LOG"),
            "AmazonDynamodbClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public Backups Backups => field ??= new Backups(_rawClient, _server, _auth);

    public Batch Batch => field ??= new Batch(_rawClient, _server, _auth);

    public BulkOperation BulkOperation => field ??= new BulkOperation(_rawClient, _server, _auth);

    public ClusterApi ClusterApi => field ??= new ClusterApi(_rawClient, _server, _auth);

    public ContributorInsights ContributorInsights => field ??= new ContributorInsights(_rawClient, _server, _auth);

    public ExportsImports ExportsImports => field ??= new ExportsImports(_rawClient, _server, _auth);

    public GlobalTables GlobalTables => field ??= new GlobalTables(_rawClient, _server, _auth);

    public Items Items => field ??= new Items(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public ParameterGroupApi ParameterGroupApi => field ??= new ParameterGroupApi(_rawClient, _server, _auth);

    public Queries Queries => field ??= new Queries(_rawClient, _server, _auth);

    public ResourcePolicies ResourcePolicies => field ??= new ResourcePolicies(_rawClient, _server, _auth);

    public StreamsKinesis StreamsKinesis => field ??= new StreamsKinesis(_rawClient, _server, _auth);

    public SubnetGroupApi SubnetGroupApi => field ??= new SubnetGroupApi(_rawClient, _server, _auth);

    public Tables Tables => field ??= new Tables(_rawClient, _server, _auth);

    public Tags Tags => field ??= new Tags(_rawClient, _server, _auth);

    public Transactions Transactions => field ??= new Transactions(_rawClient, _server, _auth);

    public Ttl Ttl => field ??= new Ttl(_rawClient, _server, _auth);
}
