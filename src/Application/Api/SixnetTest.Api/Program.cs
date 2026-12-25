using NSwag.Generation.Processors;
using NSwag.Generation.Processors.Contexts;
using Serilog;
using Sixnet;
using Sixnet.Database.SqlServer;
using Sixnet.DependencyInjection;
using Sixnet.Development.Data;
using Sixnet.Diagnostics;
using Sixnet.Localization;
using Sixnet.Web;

SixnetWeb.Run(args, appOptions =>
{
    SixnetSwitches.TraceFramework();
    appOptions.ConfigureService(svc =>
    {
        svc.AddLogging(logBuilder =>
        {
            var serilog = new LoggerConfiguration()
            .ReadFrom.Configuration(SixnetApp.GetInstance<IConfiguration>())
            .CreateLogger();
            logBuilder.AddSerilog(serilog);
        });
    });
    // RSA
    appOptions.ConfigureRSA(rsaOptions =>
    {
        rsaOptions.PublicKey = "MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAyn4NefZat147M0qWo+L/AGHOXVQhSSBg0v8XpuYX05Z8TpLodzC+VZEADobcPpeZOI4kndmEQBViumH/QRv5V2Ld4qbxQ9fU5MUT2fcPNgcIdkaNqhSuktwGYUXVmjnqLnmMvJVZjJ8ADKkAHfdCitMAXoUGMqqiCwCyvtUHX8maOFGDo1lEY3IkUGXlK+rlMv33jru6MnpF96Fr+JKAQYfdau2DsQ5AUbA92Eh9HqO5FdY5hDdE6Q2CXktFo2OEdbz8Cg+I3S2GqKj8KsxNrNoTE4QQy4K/y6oQshOFeryAt2kFsHmta5M+WbmNHlokqCcyg/+PMYGqyny5MZaBEQIDAQAB";
        rsaOptions.PrivateKey = "MIIEowIBAAKCAQEAyn4NefZat147M0qWo+L/AGHOXVQhSSBg0v8XpuYX05Z8TpLodzC+VZEADobcPpeZOI4kndmEQBViumH/QRv5V2Ld4qbxQ9fU5MUT2fcPNgcIdkaNqhSuktwGYUXVmjnqLnmMvJVZjJ8ADKkAHfdCitMAXoUGMqqiCwCyvtUHX8maOFGDo1lEY3IkUGXlK+rlMv33jru6MnpF96Fr+JKAQYfdau2DsQ5AUbA92Eh9HqO5FdY5hDdE6Q2CXktFo2OEdbz8Cg+I3S2GqKj8KsxNrNoTE4QQy4K/y6oQshOFeryAt2kFsHmta5M+WbmNHlokqCcyg/+PMYGqyny5MZaBEQIDAQABAoIBAE2ZTtrNUOhygSdfzyjRBb4EvUvAwNzAPrq9LTg1dy4LvmlyHQoIMPijj60Be4e1Gu+0cU3YnLjeOS6J/YLbEIuvhK6mIVFJdfmRmNDvv/GJcnG5CfMC5/+5t+wxEfF/fkH/LLLcXSvphuBTJ4tURTjkMYEHY1+pSl4DD3zYMHJBJoo9Y6ejlyam6Cp0khHd1QXgdlfmtL6SytnaklojQbkQwVsB/oA4i82CuxMJgdBzw/QpFAPAjRqvTfpUC3x+zX0ROKeWO1y5XroMEQjotdSRx5LieBlbz7H/kHhBCsazfFHnOReMs87VBo0suJj818Q5JvMcPl/eHLE+cykWOA0CgYEA5FWUNPcJWg6bddKh8A7FqbyFBsclydeWkZCD31p9VgsUH4x72M/s2j+ckLng7raSXHKFZ0T8dI1z4Nwf+1HFV1Nnh8HHFyNODdkcXpgD6CNTd5aIt0tccr3MDg4rSTfZmRcAmHY+TY7enwrOtHQlUIlNr3V6FhVBBIOHoxpWGkcCgYEA4wbqYeBqtxaRe4BrGUjlMKk6qygvcMkPtDutoxNuBQj/BBywlZqs2bX8okP10BdiKJUdyvNQ3PGjeH7BEd0l/+s2YNX6hLdeP859xgUXSKWnD4+DMYEreoHXgJkwYcZId/90AY9YtOM7GJqwr9BYMOXE4Rsbn3SpogNIqmpfXecCgYAb4DrM0JAKt5fRJZrxlMwa8dIHxs5dOv293bfLz99XXtjhFSSVjqTq7DMwFBFa810g/jY9KlXr4M0R2a3p38zI4XzVPRoSQBQqaqQlBEgN0ipBglZEkmXB+FvuJ1qvgKsHHqDK/DyU+WlCX25m53savviGAECca5HZfDlV90QlxwKBgQC5wlbVb0LiPF0dqJ35OmQNxOp0UZU/u8RVvN7+qE9FX28Kdk8mmkEEgpwMSX9AnWF7w0d1YFGx9yXC2jQv4bvOAy+jXHJ3VXKQ0uymslOy5Zgka1D1mLNysfsbBj1IQ23YgfTxsdDrcWJRZ4Fa2ibPG7JUXlHjzxldr0It7ovJ0QKBgAzOvPqV1XpfUZ5OuEUXdiQPaJz36UKUL+Jr/hK7Ml/omZvbZO3OWWKypf3DyLPSUK1JnzCHaMDga2uJ+kP/NcS5k3wEPkJa3Xc/DnSvnDLXDluYfqvXIy9d7YE66ETk75MZ5yERFObZLPNyYCRpOt5LN7r06iLQfJFDUui+BbGg";
    });
    // Database
    appOptions.ConfigureData(dataOptions =>
    {
        dataOptions.AddDatabaseProvider(SixnetDatabaseType.SQLServer, new SixnetSqlServerProvider());
    });
    appOptions.RemoveTagFromSwaggerOperationId = false;
    // Local
    appOptions.ConfigureLocalization(localOptions => 
    {
        localOptions.ResourceSource = SixnetLocalizationResourceSource.Database;
    });
});