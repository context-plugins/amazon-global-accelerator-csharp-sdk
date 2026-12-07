using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Extensions;
using AmazonGlobalAccelerator.Core.Models;
using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Models;

public record CreateListenerRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of your accelerator.
    /// </summary>
    [JsonPropertyName("AcceleratorArn")]
    public required string AcceleratorArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The list of port ranges to support for connections from clients to your accelerator.
    /// </summary>
    [JsonPropertyName("PortRanges")]
    public required IReadOnlyList<PortRange> PortRanges
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The protocol for connections from clients to your accelerator.
    /// </summary>
    [JsonPropertyName("Protocol")]
    public required ProtocolCreateListenerRequest Protocol
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// Client affinity lets you direct all requests from a user to the same endpoint, if you have stateful applications, regardless of the port and protocol of the client request. Client affinity gives you control over whether to always route each client to the same specific endpoint. Global Accelerator uses a consistent-flow hashing algorithm to choose the optimal endpoint for a connection. If client affinity is NONE, Global Accelerator uses the "five-tuple" (5-tuple) properties—source IP address, source port, destination IP address, destination port, and protocol—to select the hash value, and then
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientAffinity")]
    public ClientAffinity? ClientAffinity { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier that you provide to ensure the idempotency—that is, the uniqueness—of the request.
    /// </summary>
    [JsonPropertyName("IdempotencyToken")]
    public required string IdempotencyToken
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateListenerRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AcceleratorArn.ValueEquals(other.AcceleratorArn)
            && PortRanges.ValueEquals(other.PortRanges)
            && Protocol.ValueEquals(other.Protocol)
            && ClientAffinity.ValueEquals(other.ClientAffinity)
            && IdempotencyToken.ValueEquals(other.IdempotencyToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AcceleratorArn);
        hash.AddValue(PortRanges);
        hash.AddValue(Protocol);
        hash.AddValue(ClientAffinity);
        hash.AddValue(IdempotencyToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
