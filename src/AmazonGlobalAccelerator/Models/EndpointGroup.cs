using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Extensions;
using AmazonGlobalAccelerator.Core.Models;
using AmazonGlobalAccelerator.Models.Enums;

namespace AmazonGlobalAccelerator.Models;

public record EndpointGroup
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the endpoint group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndpointGroupArn")]
    public string? EndpointGroupArn { get; init; }

    /// <summary>
    /// The Amazon Web Services Region where the endpoint group is located.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndpointGroupRegion")]
    public string? EndpointGroupRegion { get; init; }

    /// <summary>
    /// The list of endpoint objects.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndpointDescriptions")]
    public IReadOnlyList<EndpointDescription>? EndpointDescriptions { get; init; }

    /// <summary>
    /// The percentage of traffic to send to an Amazon Web Services Region. Additional traffic is distributed to other endpoint groups for this listener. Use this action to increase (dial up) or decrease (dial down) traffic to a specific Region. The percentage is applied to the traffic that would otherwise have been routed to the Region based on optimal routing. The default value is 100.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TrafficDialPercentage")]
    public double? TrafficDialPercentage { get; init; }

    /// <summary>
    /// The port that Global Accelerator uses to perform health checks on endpoints that are part of this endpoint group. The default port is the port for the listener that this endpoint group is associated with. If the listener port is a list, Global Accelerator uses the first specified port in the list of ports.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HealthCheckPort")]
    public int? HealthCheckPort { get; init; }

    /// <summary>
    /// The protocol that Global Accelerator uses to perform health checks on endpoints that are part of this endpoint group. The default value is TCP.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HealthCheckProtocol")]
    public HealthCheckProtocolEndpointGroup? HealthCheckProtocol { get; init; }

    /// <summary>
    /// If the protocol is HTTP/S, then this value provides the ping path that Global Accelerator uses for the destination on the endpoints for health checks. The default is slash (/).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HealthCheckPath")]
    public string? HealthCheckPath { get; init; }

    /// <summary>
    /// The time—10 seconds or 30 seconds—between health checks for each endpoint. The default value is 30.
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
    /// Allows you to override the destination ports used to route traffic to an endpoint. Using a port override lets you map a list of external destination ports (that your users send traffic to) to a list of internal destination ports that you want an application endpoint to receive traffic on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PortOverrides")]
    public IReadOnlyList<PortOverride>? PortOverrides { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EndpointGroup? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EndpointGroupArn.ValueEquals(other.EndpointGroupArn)
            && EndpointGroupRegion.ValueEquals(other.EndpointGroupRegion)
            && EndpointDescriptions.ValueEquals(other.EndpointDescriptions)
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
        hash.AddValue(EndpointGroupRegion);
        hash.AddValue(EndpointDescriptions);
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
