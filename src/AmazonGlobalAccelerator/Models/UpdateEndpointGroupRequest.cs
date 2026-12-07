using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Extensions;
using AmazonGlobalAccelerator.Core.Models;
using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Models;

public record UpdateEndpointGroupRequest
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
    /// The list of endpoint objects. A resource must be valid and active when you add it as an endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndpointConfigurations")]
    public IReadOnlyList<EndpointConfiguration>? EndpointConfigurations { get; init; }

    /// <summary>
    /// The percentage of traffic to send to an Amazon Web Services Region. Additional traffic is distributed to other endpoint groups for this listener. Use this action to increase (dial up) or decrease (dial down) traffic to a specific Region. The percentage is applied to the traffic that would otherwise have been routed to the Region based on optimal routing. The default value is 100.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrafficDialPercentage")]
    public double? TrafficDialPercentage { get; init; }

    /// <summary>
    /// The port that Global Accelerator uses to check the health of endpoints that are part of this endpoint group. The default port is the listener port that this endpoint group is associated with. If the listener port is a list of ports, Global Accelerator uses the first port in the list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HealthCheckPort")]
    public int? HealthCheckPort { get; init; }

    /// <summary>
    /// The protocol that Global Accelerator uses to check the health of endpoints that are part of this endpoint group. The default value is TCP.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HealthCheckProtocol")]
    public HealthCheckProtocol? HealthCheckProtocol { get; init; }

    /// <summary>
    /// If the protocol is HTTP/S, then this specifies the path that is the destination for health check targets. The default value is slash (/).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HealthCheckPath")]
    public string? HealthCheckPath { get; init; }

    /// <summary>
    /// The time—10 seconds or 30 seconds—between each health check for an endpoint. The default value is 30.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HealthCheckIntervalSeconds")]
    public int? HealthCheckIntervalSeconds { get; init; }

    /// <summary>
    /// The number of consecutive health checks required to set the state of a healthy endpoint to unhealthy, or to set an unhealthy endpoint to healthy. The default value is 3.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ThresholdCount")]
    public int? ThresholdCount { get; init; }

    /// <summary>
    /// Override specific listener ports used to route traffic to endpoints that are part of this endpoint group. For example, you can create a port override in which the listener receives user traffic on ports 80 and 443, but your accelerator routes that traffic to ports 1080 and 1443, respectively, on the endpoints. For more information, see Overriding listener ports in the Global Accelerator Developer Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PortOverrides")]
    public IReadOnlyList<PortOverride>? PortOverrides { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateEndpointGroupRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EndpointGroupArn.ValueEquals(other.EndpointGroupArn)
            && EndpointConfigurations.ValueEquals(other.EndpointConfigurations)
            && TrafficDialPercentage.ValueEquals(other.TrafficDialPercentage)
            && HealthCheckPort.ValueEquals(other.HealthCheckPort)
            && HealthCheckProtocol.ValueEquals(other.HealthCheckProtocol)
            && HealthCheckPath.ValueEquals(other.HealthCheckPath)
            && HealthCheckIntervalSeconds.ValueEquals(other.HealthCheckIntervalSeconds)
            && ThresholdCount.ValueEquals(other.ThresholdCount)
            && PortOverrides.ValueEquals(other.PortOverrides)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EndpointGroupArn);
        hash.AddValue(EndpointConfigurations);
        hash.AddValue(TrafficDialPercentage);
        hash.AddValue(HealthCheckPort);
        hash.AddValue(HealthCheckProtocol);
        hash.AddValue(HealthCheckPath);
        hash.AddValue(HealthCheckIntervalSeconds);
        hash.AddValue(ThresholdCount);
        hash.AddValue(PortOverrides);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
