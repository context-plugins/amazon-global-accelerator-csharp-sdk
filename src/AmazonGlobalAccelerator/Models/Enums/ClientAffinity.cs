using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

/// <summary>
/// Client affinity lets you direct all requests from a user to the same endpoint, if you have stateful applications, regardless of the port and protocol of the client request. Client affinity gives you control over whether to always route each client to the same specific endpoint. Global Accelerator uses a consistent-flow hashing algorithm to choose the optimal endpoint for a connection. If client affinity is NONE, Global Accelerator uses the "five-tuple" (5-tuple) properties—source IP address, source port, destination IP address, destination port, and protocol—to select the hash value, and then
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ClientAffinity>))]
public sealed class ClientAffinity : OpenStringEnum<ClientAffinity>
{
    private ClientAffinity(string value) : base(value)
    {
    }

    public static readonly ClientAffinity None = new("NONE");

    public static readonly ClientAffinity SourceIp = new("SOURCE_IP");

    public TResult Match<TResult>(Func<TResult> onNone, Func<TResult> onSourceIp, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == None => onNone(),
            _ when this == SourceIp => onSourceIp(),
            _ => otherwise(Value)
        };

    public void Match(Action onNone, Action onSourceIp, Action<string> otherwise)
    {
        if (this == None) onNone();
        else if (this == SourceIp) onSourceIp();
        else otherwise(Value);
    }
}
