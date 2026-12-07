using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Extensions;
using AmazonGlobalAccelerator.Core.Models;

namespace AmazonGlobalAccelerator.Models;

public record AllowCustomRoutingTrafficRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the endpoint group.
    /// </summary>
    [JsonPropertyName("EndpointGroupArn")]
    public required string EndpointGroupArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// An ID for the endpoint. For custom routing accelerators, this is the virtual private cloud (VPC) subnet ID.
    /// </summary>
    [JsonPropertyName("EndpointId")]
    public required string EndpointId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A list of specific Amazon EC2 instance IP addresses (destination addresses) in a subnet that you want to allow to receive traffic. The IP addresses must be a subset of the IP addresses that you specified for the endpoint group. DestinationAddresses is required if AllowAllTrafficToEndpoint is FALSE or is not specified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationAddresses")]
    public IReadOnlyList<string>? DestinationAddresses { get; init; }

    /// <summary>
    /// A list of specific Amazon EC2 instance ports (destination ports) that you want to allow to receive traffic.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DestinationPorts")]
    public IReadOnlyList<int>? DestinationPorts { get; init; }

    /// <summary>
    /// Indicates whether all destination IP addresses and ports for a specified VPC subnet endpoint can receive traffic from a custom routing accelerator. The value is TRUE or FALSE. When set to TRUE, all destinations in the custom routing VPC subnet can receive traffic. Note that you cannot specify destination IP addresses and ports when the value is set to TRUE. When set to FALSE (or not specified), you must specify a list of destination IP addresses that are allowed to receive traffic. A list of ports is optional. If you don't specify a list of ports, the ports that can accept traffic is the same
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowAllTrafficToEndpoint")]
    public bool? AllowAllTrafficToEndpoint { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AllowCustomRoutingTrafficRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EndpointGroupArn.ValueEquals(other.EndpointGroupArn)
            && EndpointId.ValueEquals(other.EndpointId)
            && DestinationAddresses.ValueEquals(other.DestinationAddresses)
            && DestinationPorts.ValueEquals(other.DestinationPorts)
            && AllowAllTrafficToEndpoint.ValueEquals(other.AllowAllTrafficToEndpoint)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EndpointGroupArn);
        hash.AddValue(EndpointId);
        hash.AddValue(DestinationAddresses);
        hash.AddValue(DestinationPorts);
        hash.AddValue(AllowAllTrafficToEndpoint);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
