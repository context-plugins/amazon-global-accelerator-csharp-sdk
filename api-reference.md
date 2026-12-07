# Reference

Every operation below is shown in its throwing form. On an error status it throws `ApiException<TError>` — the status code, headers, content type and the operation's error type, `RawError` (the raw body) when the spec declares none — and where an operation offers an `…AsResult` sibling, that sibling returns `ApiResult<TResponse, TError>` instead. A request that produces no usable response surfaces as `SdkConnectionException` or `SdkTimeoutException`, a body that does not match the documented response type as `ResponseDeserializationException`, and a required credential that is not configured, or one that cannot be applied, as `AuthSchemeException`; all of them derive from `SdkException` and name the failed call. See [README → Error Handling](README.md#error-handling).

Every operation also takes an optional `RequestOptions`, after its request record when it has one. It changes the timeout, the number of retries, the headers, the log level or the hooks for that one call. See [README → Per-request options](README.md#per-request-options).

> Source: [AmazonGlobalAcceleratorClient](src/AmazonGlobalAccelerator/AmazonGlobalAcceleratorClient.cs)

## AwsGlobalAccelerator

> Source: [AwsGlobalAccelerator](src/AmazonGlobalAccelerator/Api/AwsGlobalAccelerator.cs)

<details>
<summary><code>Task AddCustomRoutingEndpoints(AddCustomRoutingEndpointsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Associate a virtual private cloud (VPC) subnet endpoint with your custom routing accelerator. The listener port range must be large enough to support the number of IP addresses that can be specified in your subnet. The number of ports required is: subnet size times the number of ports per destination EC2 instances. For example, a subnet defined as /24 requires a listener port range of at least 255 ports. Note: You must have enough remaining listener ports available to map to the subnet ports, or the call will fail with a LimitExceededException. By default, all destinations in a subnet in a custom routing accelerator cannot receive traffic. To enable all destinations to receive traffic, or to specify individual port mappings that can receive traffic, see the AllowCustomRoutingTraffic operation.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.AddCustomRoutingEndpoints(new AddCustomRoutingEndpointsOperationRequest
    {
        XAmzTarget = XAmzTarget.GlobalAcceleratorV20180706AddCustomRoutingEndpoints,
    });
}
catch (ApiException<AddCustomRoutingEndpointsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddCustomRoutingEndpointsOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/AddCustomRoutingEndpointsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[AddCustomRoutingEndpointsError](src/AmazonGlobalAccelerator/Errors/AddCustomRoutingEndpointsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AddEndpoints(AddEndpointsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Add endpoints to an endpoint group. The AddEndpoints API operation is the recommended option for adding endpoints. The alternative options are to add endpoints when you create an endpoint group (with the CreateEndpointGroup API) or when you update an endpoint group (with the UpdateEndpointGroup API). There are two advantages to using AddEndpoints to add endpoints in Global Accelerator: It's faster, because Global Accelerator only has to resolve the new endpoints that you're adding, rather than resolving new and existing endpoints. It's more convenient, because you don't need to specify the current endpoints that are already in the endpoint group, in addition to the new endpoints that you want to add. For information about endpoint types and requirements for endpoints that you can add to Global Accelerator, see Endpoints for standard accelerators in the Global Accelerator Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.AddEndpoints(new AddEndpointsOperationRequest
    {
        XAmzTarget = XAmzTargetAddEndpoints.GlobalAcceleratorV20180706AddEndpoints,
    });
}
catch (ApiException<AddEndpointsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AddEndpointsOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/AddEndpointsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[AddEndpointsError](src/AmazonGlobalAccelerator/Errors/AddEndpointsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AdvertiseByoipCidr(AdvertiseByoipCidrOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Advertises an IPv4 address range that is provisioned for use with your Amazon Web Services resources through bring your own IP addresses (BYOIP). It can take a few minutes before traffic to the specified addresses starts routing to Amazon Web Services because of propagation delays. To stop advertising the BYOIP address range, use WithdrawByoipCidr. For more information, see Bring your own IP addresses (BYOIP) in the Global Accelerator Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.AdvertiseByoipCidr(new AdvertiseByoipCidrOperationRequest
    {
        XAmzTarget = XAmzTargetAdvertiseByoipCidr.GlobalAcceleratorV20180706AdvertiseByoipCidr,
    });
}
catch (ApiException<AdvertiseByoipCidrError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdvertiseByoipCidrOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/AdvertiseByoipCidrOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[AdvertiseByoipCidrError](src/AmazonGlobalAccelerator/Errors/AdvertiseByoipCidrError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AllowCustomRoutingTraffic(AllowCustomRoutingTrafficOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Specify the Amazon EC2 instance (destination) IP addresses and ports for a VPC subnet endpoint that can receive traffic for a custom routing accelerator. You can allow traffic to all destinations in the subnet endpoint, or allow traffic to a specified list of destination IP addresses and ports in the subnet. Note that you cannot specify IP addresses or ports outside of the range that you configured for the endpoint group. After you make changes, you can verify that the updates are complete by checking the status of your accelerator: the status changes from IN_PROGRESS to DEPLOYED.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.AllowCustomRoutingTraffic(new AllowCustomRoutingTrafficOperationRequest
    {
        XAmzTarget = XAmzTargetAllowCustomRoutingTraffic.GlobalAcceleratorV20180706AllowCustomRoutingTraffic,
    });
}
catch (ApiException<AllowCustomRoutingTrafficError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AllowCustomRoutingTrafficOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/AllowCustomRoutingTrafficOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[AllowCustomRoutingTrafficError](src/AmazonGlobalAccelerator/Errors/AllowCustomRoutingTrafficError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateAccelerator(CreateAcceleratorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create an accelerator. An accelerator includes one or more listeners that process inbound connections and direct traffic to one or more endpoint groups, each of which includes endpoints, such as Network Load Balancers. Global Accelerator is a global service that supports endpoints in multiple Amazon Web Services Regions but you must specify the US West (Oregon) Region to create, update, or otherwise work with accelerators. That is, for example, specify --region us-west-2 on Amazon Web Services CLI commands.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.CreateAccelerator(new CreateAcceleratorOperationRequest
    {
        XAmzTarget = XAmzTargetCreateAccelerator.GlobalAcceleratorV20180706CreateAccelerator,
    });
}
catch (ApiException<CreateAcceleratorError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateAcceleratorOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/CreateAcceleratorOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[CreateAcceleratorError](src/AmazonGlobalAccelerator/Errors/CreateAcceleratorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateCustomRoutingAccelerator(CreateCustomRoutingAcceleratorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a custom routing accelerator. A custom routing accelerator directs traffic to one of possibly thousands of Amazon EC2 instance destinations running in a single or multiple virtual private clouds (VPC) subnet endpoints. Be aware that, by default, all destination EC2 instances in a VPC subnet endpoint cannot receive traffic. To enable all destinations to receive traffic, or to specify individual port mappings that can receive traffic, see the AllowCustomRoutingTraffic operation. Global Accelerator is a global service that supports endpoints in multiple Amazon Web Services Regions but you must specify the US West (Oregon) Region to create, update, or otherwise work with accelerators. That is, for example, specify --region us-west-2 on Amazon Web Services CLI commands.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.CreateCustomRoutingAccelerator(new CreateCustomRoutingAcceleratorOperationRequest
    {
        XAmzTarget = XAmzTargetCreateCustomRoutingAccelerator.GlobalAcceleratorV20180706CreateCustomRoutingAccelerator,
    });
}
catch (ApiException<CreateCustomRoutingAcceleratorError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCustomRoutingAcceleratorOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/CreateCustomRoutingAcceleratorOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[CreateCustomRoutingAcceleratorError](src/AmazonGlobalAccelerator/Errors/CreateCustomRoutingAcceleratorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateCustomRoutingEndpointGroup(CreateCustomRoutingEndpointGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create an endpoint group for the specified listener for a custom routing accelerator. An endpoint group is a collection of endpoints in one Amazon Web Services Region.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.CreateCustomRoutingEndpointGroup(
        new CreateCustomRoutingEndpointGroupOperationRequest
        {
            XAmzTarget = XAmzTargetCreateCustomRoutingEndpointGroup.GlobalAcceleratorV20180706CreateCustomRoutingEndpointGroup,
        });
}
catch (ApiException<CreateCustomRoutingEndpointGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCustomRoutingEndpointGroupOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/CreateCustomRoutingEndpointGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[CreateCustomRoutingEndpointGroupError](src/AmazonGlobalAccelerator/Errors/CreateCustomRoutingEndpointGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateCustomRoutingListener(CreateCustomRoutingListenerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a listener to process inbound connections from clients to a custom routing accelerator. Connections arrive to assigned static IP addresses on the port range that you specify.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.CreateCustomRoutingListener(new CreateCustomRoutingListenerOperationRequest
    {
        XAmzTarget = XAmzTargetCreateCustomRoutingListener.GlobalAcceleratorV20180706CreateCustomRoutingListener,
    });
}
catch (ApiException<CreateCustomRoutingListenerError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCustomRoutingListenerOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/CreateCustomRoutingListenerOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[CreateCustomRoutingListenerError](src/AmazonGlobalAccelerator/Errors/CreateCustomRoutingListenerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateEndpointGroup(CreateEndpointGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create an endpoint group for the specified listener. An endpoint group is a collection of endpoints in one Amazon Web Services Region. A resource must be valid and active when you add it as an endpoint. For more information about endpoint types and requirements for endpoints that you can add to Global Accelerator, see Endpoints for standard accelerators in the Global Accelerator Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.CreateEndpointGroup(new CreateEndpointGroupOperationRequest
    {
        XAmzTarget = XAmzTargetCreateEndpointGroup.GlobalAcceleratorV20180706CreateEndpointGroup,
    });
}
catch (ApiException<CreateEndpointGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateEndpointGroupOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/CreateEndpointGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[CreateEndpointGroupError](src/AmazonGlobalAccelerator/Errors/CreateEndpointGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task CreateListener(CreateListenerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a listener to process inbound connections from clients to an accelerator. Connections arrive to assigned static IP addresses on a port, port range, or list of port ranges that you specify.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.CreateListener(new CreateListenerOperationRequest
    {
        XAmzTarget = XAmzTargetCreateListener.GlobalAcceleratorV20180706CreateListener,
    });
}
catch (ApiException<CreateListenerError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateListenerOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/CreateListenerOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[CreateListenerError](src/AmazonGlobalAccelerator/Errors/CreateListenerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteAccelerator(DeleteAcceleratorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete an accelerator. Before you can delete an accelerator, you must disable it and remove all dependent resources (listeners and endpoint groups). To disable the accelerator, update the accelerator to set Enabled to false. When you create an accelerator, by default, Global Accelerator provides you with a set of two static IP addresses. Alternatively, you can bring your own IP address ranges to Global Accelerator and assign IP addresses from those ranges. The IP addresses are assigned to your accelerator for as long as it exists, even if you disable the accelerator and it no longer accepts or routes traffic. However, when you delete an accelerator, you lose the static IP addresses that are assigned to the accelerator, so you can no longer route traffic by using them. As a best practice, ensure that you have permissions in place to avoid inadvertently deleting accelerators. You can use IAM policies with Global Accelerator to limit the users who have permissions to delete an accelerator. For more information, see Identity and access management in the Global Accelerator Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.DeleteAccelerator(new DeleteAcceleratorOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteAccelerator.GlobalAcceleratorV20180706DeleteAccelerator,
    });
}
catch (ApiException<DeleteAcceleratorError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteAcceleratorOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/DeleteAcceleratorOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[DeleteAcceleratorError](src/AmazonGlobalAccelerator/Errors/DeleteAcceleratorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteCustomRoutingAccelerator(DeleteCustomRoutingAcceleratorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete a custom routing accelerator. Before you can delete an accelerator, you must disable it and remove all dependent resources (listeners and endpoint groups). To disable the accelerator, update the accelerator to set Enabled to false. When you create a custom routing accelerator, by default, Global Accelerator provides you with a set of two static IP addresses. The IP addresses are assigned to your accelerator for as long as it exists, even if you disable the accelerator and it no longer accepts or routes traffic. However, when you delete an accelerator, you lose the static IP addresses that are assigned to the accelerator, so you can no longer route traffic by using them. As a best practice, ensure that you have permissions in place to avoid inadvertently deleting accelerators. You can use IAM policies with Global Accelerator to limit the users who have permissions to delete an accelerator. For more information, see Identity and access management in the Global Accelerator Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.DeleteCustomRoutingAccelerator(new DeleteCustomRoutingAcceleratorOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteCustomRoutingAccelerator.GlobalAcceleratorV20180706DeleteCustomRoutingAccelerator,
    });
}
catch (ApiException<DeleteCustomRoutingAcceleratorError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCustomRoutingAcceleratorOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/DeleteCustomRoutingAcceleratorOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[DeleteCustomRoutingAcceleratorError](src/AmazonGlobalAccelerator/Errors/DeleteCustomRoutingAcceleratorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteCustomRoutingEndpointGroup(DeleteCustomRoutingEndpointGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete an endpoint group from a listener for a custom routing accelerator.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.DeleteCustomRoutingEndpointGroup(
        new DeleteCustomRoutingEndpointGroupOperationRequest
        {
            XAmzTarget = XAmzTargetDeleteCustomRoutingEndpointGroup.GlobalAcceleratorV20180706DeleteCustomRoutingEndpointGroup,
        });
}
catch (ApiException<DeleteCustomRoutingEndpointGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCustomRoutingEndpointGroupOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/DeleteCustomRoutingEndpointGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[DeleteCustomRoutingEndpointGroupError](src/AmazonGlobalAccelerator/Errors/DeleteCustomRoutingEndpointGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteCustomRoutingListener(DeleteCustomRoutingListenerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete a listener for a custom routing accelerator.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.DeleteCustomRoutingListener(new DeleteCustomRoutingListenerOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteCustomRoutingListener.GlobalAcceleratorV20180706DeleteCustomRoutingListener,
    });
}
catch (ApiException<DeleteCustomRoutingListenerError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCustomRoutingListenerOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/DeleteCustomRoutingListenerOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[DeleteCustomRoutingListenerError](src/AmazonGlobalAccelerator/Errors/DeleteCustomRoutingListenerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteEndpointGroup(DeleteEndpointGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete an endpoint group from a listener.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.DeleteEndpointGroup(new DeleteEndpointGroupOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteEndpointGroup.GlobalAcceleratorV20180706DeleteEndpointGroup,
    });
}
catch (ApiException<DeleteEndpointGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteEndpointGroupOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/DeleteEndpointGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[DeleteEndpointGroupError](src/AmazonGlobalAccelerator/Errors/DeleteEndpointGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteListener(DeleteListenerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete a listener from an accelerator.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.DeleteListener(new DeleteListenerOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteListener.GlobalAcceleratorV20180706DeleteListener,
    });
}
catch (ApiException<DeleteListenerError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteListenerOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/DeleteListenerOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[DeleteListenerError](src/AmazonGlobalAccelerator/Errors/DeleteListenerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DenyCustomRoutingTraffic(DenyCustomRoutingTrafficOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Specify the Amazon EC2 instance (destination) IP addresses and ports for a VPC subnet endpoint that cannot receive traffic for a custom routing accelerator. You can deny traffic to all destinations in the VPC endpoint, or deny traffic to a specified list of destination IP addresses and ports. Note that you cannot specify IP addresses or ports outside of the range that you configured for the endpoint group. After you make changes, you can verify that the updates are complete by checking the status of your accelerator: the status changes from IN_PROGRESS to DEPLOYED.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.DenyCustomRoutingTraffic(new DenyCustomRoutingTrafficOperationRequest
    {
        XAmzTarget = XAmzTargetDenyCustomRoutingTraffic.GlobalAcceleratorV20180706DenyCustomRoutingTraffic,
    });
}
catch (ApiException<DenyCustomRoutingTrafficError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DenyCustomRoutingTrafficOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/DenyCustomRoutingTrafficOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[DenyCustomRoutingTrafficError](src/AmazonGlobalAccelerator/Errors/DenyCustomRoutingTrafficError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeprovisionByoipCidr(DeprovisionByoipCidrOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Releases the specified address range that you provisioned to use with your Amazon Web Services resources through bring your own IP addresses (BYOIP) and deletes the corresponding address pool. Before you can release an address range, you must stop advertising it by using WithdrawByoipCidr and you must not have any accelerators that are using static IP addresses allocated from its address range. For more information, see Bring your own IP addresses (BYOIP) in the Global Accelerator Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.DeprovisionByoipCidr(new DeprovisionByoipCidrOperationRequest
    {
        XAmzTarget = XAmzTargetDeprovisionByoipCidr.GlobalAcceleratorV20180706DeprovisionByoipCidr,
    });
}
catch (ApiException<DeprovisionByoipCidrError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeprovisionByoipCidrOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/DeprovisionByoipCidrOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[DeprovisionByoipCidrError](src/AmazonGlobalAccelerator/Errors/DeprovisionByoipCidrError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeAccelerator(DescribeAcceleratorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describe an accelerator.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.DescribeAccelerator(new DescribeAcceleratorOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeAccelerator.GlobalAcceleratorV20180706DescribeAccelerator,
    });
}
catch (ApiException<DescribeAcceleratorError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAcceleratorOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/DescribeAcceleratorOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[DescribeAcceleratorError](src/AmazonGlobalAccelerator/Errors/DescribeAcceleratorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeAcceleratorAttributes(DescribeAcceleratorAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describe the attributes of an accelerator.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.DescribeAcceleratorAttributes(new DescribeAcceleratorAttributesOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeAcceleratorAttributes.GlobalAcceleratorV20180706DescribeAcceleratorAttributes,
    });
}
catch (ApiException<DescribeAcceleratorAttributesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeAcceleratorAttributesOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/DescribeAcceleratorAttributesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[DescribeAcceleratorAttributesError](src/AmazonGlobalAccelerator/Errors/DescribeAcceleratorAttributesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeCustomRoutingAccelerator(DescribeCustomRoutingAcceleratorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describe a custom routing accelerator.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.DescribeCustomRoutingAccelerator(
        new DescribeCustomRoutingAcceleratorOperationRequest
        {
            XAmzTarget = XAmzTargetDescribeCustomRoutingAccelerator.GlobalAcceleratorV20180706DescribeCustomRoutingAccelerator,
        });
}
catch (ApiException<DescribeCustomRoutingAcceleratorError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeCustomRoutingAcceleratorOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/DescribeCustomRoutingAcceleratorOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[DescribeCustomRoutingAcceleratorError](src/AmazonGlobalAccelerator/Errors/DescribeCustomRoutingAcceleratorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeCustomRoutingAcceleratorAttributes(DescribeCustomRoutingAcceleratorAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describe the attributes of a custom routing accelerator.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.DescribeCustomRoutingAcceleratorAttributes(
        new DescribeCustomRoutingAcceleratorAttributesOperationRequest
        {
            XAmzTarget = XAmzTargetDescribeCustomRoutingAcceleratorAttributes.GlobalAcceleratorV20180706DescribeCustomRoutingAcceleratorAttributes,
        });
}
catch (ApiException<DescribeCustomRoutingAcceleratorAttributesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeCustomRoutingAcceleratorAttributesOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/DescribeCustomRoutingAcceleratorAttributesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[DescribeCustomRoutingAcceleratorAttributesError](src/AmazonGlobalAccelerator/Errors/DescribeCustomRoutingAcceleratorAttributesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeCustomRoutingEndpointGroup(DescribeCustomRoutingEndpointGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describe an endpoint group for a custom routing accelerator.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.DescribeCustomRoutingEndpointGroup(
        new DescribeCustomRoutingEndpointGroupOperationRequest
        {
            XAmzTarget = XAmzTargetDescribeCustomRoutingEndpointGroup.GlobalAcceleratorV20180706DescribeCustomRoutingEndpointGroup,
        });
}
catch (ApiException<DescribeCustomRoutingEndpointGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeCustomRoutingEndpointGroupOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/DescribeCustomRoutingEndpointGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[DescribeCustomRoutingEndpointGroupError](src/AmazonGlobalAccelerator/Errors/DescribeCustomRoutingEndpointGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeCustomRoutingListener(DescribeCustomRoutingListenerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

The description of a listener for a custom routing accelerator.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.DescribeCustomRoutingListener(new DescribeCustomRoutingListenerOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeCustomRoutingListener.GlobalAcceleratorV20180706DescribeCustomRoutingListener,
    });
}
catch (ApiException<DescribeCustomRoutingListenerError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeCustomRoutingListenerOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/DescribeCustomRoutingListenerOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[DescribeCustomRoutingListenerError](src/AmazonGlobalAccelerator/Errors/DescribeCustomRoutingListenerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeEndpointGroup(DescribeEndpointGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describe an endpoint group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.DescribeEndpointGroup(new DescribeEndpointGroupOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeEndpointGroup.GlobalAcceleratorV20180706DescribeEndpointGroup,
    });
}
catch (ApiException<DescribeEndpointGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeEndpointGroupOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/DescribeEndpointGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[DescribeEndpointGroupError](src/AmazonGlobalAccelerator/Errors/DescribeEndpointGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeListener(DescribeListenerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Describe a listener.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.DescribeListener(new DescribeListenerOperationRequest
    {
        XAmzTarget = XAmzTargetDescribeListener.GlobalAcceleratorV20180706DescribeListener,
    });
}
catch (ApiException<DescribeListenerError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeListenerOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/DescribeListenerOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[DescribeListenerError](src/AmazonGlobalAccelerator/Errors/DescribeListenerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListAccelerators(ListAcceleratorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the accelerators for an Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.ListAccelerators(new ListAcceleratorsOperationRequest
    {
        XAmzTarget = XAmzTargetListAccelerators.GlobalAcceleratorV20180706ListAccelerators,
    });
}
catch (ApiException<ListAcceleratorsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListAcceleratorsOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/ListAcceleratorsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[ListAcceleratorsError](src/AmazonGlobalAccelerator/Errors/ListAcceleratorsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListByoipCidrs(ListByoipCidrsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Lists the IP address ranges that were specified in calls to ProvisionByoipCidr, including the current state and a history of state changes.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.ListByoipCidrs(new ListByoipCidrsOperationRequest
    {
        XAmzTarget = XAmzTargetListByoipCidrs.GlobalAcceleratorV20180706ListByoipCidrs,
    });
}
catch (ApiException<ListByoipCidrsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListByoipCidrsOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/ListByoipCidrsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[ListByoipCidrsError](src/AmazonGlobalAccelerator/Errors/ListByoipCidrsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListCustomRoutingAccelerators(ListCustomRoutingAcceleratorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the custom routing accelerators for an Amazon Web Services account.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.ListCustomRoutingAccelerators(new ListCustomRoutingAcceleratorsOperationRequest
    {
        XAmzTarget = XAmzTargetListCustomRoutingAccelerators.GlobalAcceleratorV20180706ListCustomRoutingAccelerators,
    });
}
catch (ApiException<ListCustomRoutingAcceleratorsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCustomRoutingAcceleratorsOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/ListCustomRoutingAcceleratorsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[ListCustomRoutingAcceleratorsError](src/AmazonGlobalAccelerator/Errors/ListCustomRoutingAcceleratorsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListCustomRoutingEndpointGroups(ListCustomRoutingEndpointGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the endpoint groups that are associated with a listener for a custom routing accelerator.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.ListCustomRoutingEndpointGroups(
        new ListCustomRoutingEndpointGroupsOperationRequest
        {
            XAmzTarget = XAmzTargetListCustomRoutingEndpointGroups.GlobalAcceleratorV20180706ListCustomRoutingEndpointGroups,
        });
}
catch (ApiException<ListCustomRoutingEndpointGroupsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCustomRoutingEndpointGroupsOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/ListCustomRoutingEndpointGroupsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[ListCustomRoutingEndpointGroupsError](src/AmazonGlobalAccelerator/Errors/ListCustomRoutingEndpointGroupsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListCustomRoutingListeners(ListCustomRoutingListenersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the listeners for a custom routing accelerator.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.ListCustomRoutingListeners(new ListCustomRoutingListenersOperationRequest
    {
        XAmzTarget = XAmzTargetListCustomRoutingListeners.GlobalAcceleratorV20180706ListCustomRoutingListeners,
    });
}
catch (ApiException<ListCustomRoutingListenersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCustomRoutingListenersOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/ListCustomRoutingListenersOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[ListCustomRoutingListenersError](src/AmazonGlobalAccelerator/Errors/ListCustomRoutingListenersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListCustomRoutingPortMappings(ListCustomRoutingPortMappingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provides a complete mapping from the public accelerator IP address and port to destination EC2 instance IP addresses and ports in the virtual public cloud (VPC) subnet endpoint for a custom routing accelerator. For each subnet endpoint that you add, Global Accelerator creates a new static port mapping for the accelerator. The port mappings don't change after Global Accelerator generates them, so you can retrieve and cache the full mapping on your servers. If you remove a subnet from your accelerator, Global Accelerator removes (reclaims) the port mappings. If you add a subnet to your accelerator, Global Accelerator creates new port mappings (the existing ones don't change). If you add or remove EC2 instances in your subnet, the port mappings don't change, because the mappings are created when you add the subnet to Global Accelerator. The mappings also include a flag for each destination denoting which destination IP addresses and ports are allowed or denied traffic.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.ListCustomRoutingPortMappings(new ListCustomRoutingPortMappingsOperationRequest
    {
        XAmzTarget = XAmzTargetListCustomRoutingPortMappings.GlobalAcceleratorV20180706ListCustomRoutingPortMappings,
    });
}
catch (ApiException<ListCustomRoutingPortMappingsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCustomRoutingPortMappingsOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/ListCustomRoutingPortMappingsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[ListCustomRoutingPortMappingsError](src/AmazonGlobalAccelerator/Errors/ListCustomRoutingPortMappingsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListCustomRoutingPortMappingsByDestination(ListCustomRoutingPortMappingsByDestinationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the port mappings for a specific EC2 instance (destination) in a VPC subnet endpoint. The response is the mappings for one destination IP address. This is useful when your subnet endpoint has mappings that span multiple custom routing accelerators in your account, or for scenarios where you only want to list the port mappings for a specific destination instance.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.ListCustomRoutingPortMappingsByDestination(
        new ListCustomRoutingPortMappingsByDestinationOperationRequest
        {
            XAmzTarget = XAmzTargetListCustomRoutingPortMappingsByDestination.GlobalAcceleratorV20180706ListCustomRoutingPortMappingsByDestination,
        });
}
catch (ApiException<ListCustomRoutingPortMappingsByDestinationError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCustomRoutingPortMappingsByDestinationOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/ListCustomRoutingPortMappingsByDestinationOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[ListCustomRoutingPortMappingsByDestinationError](src/AmazonGlobalAccelerator/Errors/ListCustomRoutingPortMappingsByDestinationError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListEndpointGroups(ListEndpointGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the endpoint groups that are associated with a listener.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.ListEndpointGroups(new ListEndpointGroupsOperationRequest
    {
        XAmzTarget = XAmzTargetListEndpointGroups.GlobalAcceleratorV20180706ListEndpointGroups,
    });
}
catch (ApiException<ListEndpointGroupsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListEndpointGroupsOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/ListEndpointGroupsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[ListEndpointGroupsError](src/AmazonGlobalAccelerator/Errors/ListEndpointGroupsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListListeners(ListListenersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the listeners for an accelerator.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.ListListeners(new ListListenersOperationRequest
    {
        XAmzTarget = XAmzTargetListListeners.GlobalAcceleratorV20180706ListListeners,
    });
}
catch (ApiException<ListListenersError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListListenersOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/ListListenersOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[ListListenersError](src/AmazonGlobalAccelerator/Errors/ListListenersError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List all tags for an accelerator. For more information, see Tagging in Global Accelerator in the Global Accelerator Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.ListTagsForResource(new ListTagsForResourceOperationRequest
    {
        XAmzTarget = XAmzTargetListTagsForResource.GlobalAcceleratorV20180706ListTagsForResource,
    });
}
catch (ApiException<ListTagsForResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListTagsForResourceOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/ListTagsForResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[ListTagsForResourceError](src/AmazonGlobalAccelerator/Errors/ListTagsForResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ProvisionByoipCidr(ProvisionByoipCidrOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provisions an IP address range to use with your Amazon Web Services resources through bring your own IP addresses (BYOIP) and creates a corresponding address pool. After the address range is provisioned, it is ready to be advertised using AdvertiseByoipCidr. For more information, see Bring your own IP addresses (BYOIP) in the Global Accelerator Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.ProvisionByoipCidr(new ProvisionByoipCidrOperationRequest
    {
        XAmzTarget = XAmzTargetProvisionByoipCidr.GlobalAcceleratorV20180706ProvisionByoipCidr,
    });
}
catch (ApiException<ProvisionByoipCidrError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ProvisionByoipCidrOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/ProvisionByoipCidrOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[ProvisionByoipCidrError](src/AmazonGlobalAccelerator/Errors/ProvisionByoipCidrError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveCustomRoutingEndpoints(RemoveCustomRoutingEndpointsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove endpoints from a custom routing accelerator.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.RemoveCustomRoutingEndpoints(new RemoveCustomRoutingEndpointsOperationRequest
    {
        XAmzTarget = XAmzTargetRemoveCustomRoutingEndpoints.GlobalAcceleratorV20180706RemoveCustomRoutingEndpoints,
    });
}
catch (ApiException<RemoveCustomRoutingEndpointsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveCustomRoutingEndpointsOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/RemoveCustomRoutingEndpointsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[RemoveCustomRoutingEndpointsError](src/AmazonGlobalAccelerator/Errors/RemoveCustomRoutingEndpointsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task RemoveEndpoints(RemoveEndpointsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove endpoints from an endpoint group. The RemoveEndpoints API operation is the recommended option for removing endpoints. The alternative is to remove endpoints by updating an endpoint group by using the UpdateEndpointGroup API operation. There are two advantages to using AddEndpoints to remove endpoints instead: It's more convenient, because you only need to specify the endpoints that you want to remove. With the UpdateEndpointGroup API operation, you must specify all of the endpoints in the endpoint group except the ones that you want to remove from the group. It's faster, because Global Accelerator doesn't need to resolve any endpoints. With the UpdateEndpointGroup API operation, Global Accelerator must resolve all of the endpoints that remain in the group.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.RemoveEndpoints(new RemoveEndpointsOperationRequest
    {
        XAmzTarget = XAmzTargetRemoveEndpoints.GlobalAcceleratorV20180706RemoveEndpoints,
    });
}
catch (ApiException<RemoveEndpointsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[RemoveEndpointsOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/RemoveEndpointsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[RemoveEndpointsError](src/AmazonGlobalAccelerator/Errors/RemoveEndpointsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Add tags to an accelerator resource. For more information, see Tagging in Global Accelerator in the Global Accelerator Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.TagResource(new TagResourceOperationRequest
    {
        XAmzTarget = XAmzTargetTagResource.GlobalAcceleratorV20180706TagResource,
    });
}
catch (ApiException<TagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[TagResourceOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/TagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[TagResourceError](src/AmazonGlobalAccelerator/Errors/TagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Remove tags from a Global Accelerator resource. When you specify a tag key, the action removes both that key and its associated value. The operation succeeds even if you attempt to remove tags from an accelerator that was already removed. For more information, see Tagging in Global Accelerator in the Global Accelerator Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.UntagResource(new UntagResourceOperationRequest
    {
        XAmzTarget = XAmzTargetUntagResource.GlobalAcceleratorV20180706UntagResource,
    });
}
catch (ApiException<UntagResourceError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UntagResourceOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/UntagResourceOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[UntagResourceError](src/AmazonGlobalAccelerator/Errors/UntagResourceError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateAccelerator(UpdateAcceleratorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an accelerator to make changes, such as the following: Change the name of the accelerator. Disable the accelerator so that it no longer accepts or routes traffic, or so that you can delete it. Enable the accelerator, if it is disabled. Change the IP address type to dual-stack if it is IPv4, or change the IP address type to IPv4 if it's dual-stack. Be aware that static IP addresses remain assigned to your accelerator for as long as it exists, even if you disable the accelerator and it no longer accepts or routes traffic. However, when you delete the accelerator, you lose the static IP addresses that are assigned to it, so you can no longer route traffic by using them. Global Accelerator is a global service that supports endpoints in multiple Amazon Web Services Regions but you must specify the US West (Oregon) Region to create, update, or otherwise work with accelerators. That is, for example, specify --region us-west-2 on Amazon Web Services CLI commands.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.UpdateAccelerator(new UpdateAcceleratorOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateAccelerator.GlobalAcceleratorV20180706UpdateAccelerator,
    });
}
catch (ApiException<UpdateAcceleratorError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAcceleratorOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/UpdateAcceleratorOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[UpdateAcceleratorError](src/AmazonGlobalAccelerator/Errors/UpdateAcceleratorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateAcceleratorAttributes(UpdateAcceleratorAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update the attributes for an accelerator.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.UpdateAcceleratorAttributes(new UpdateAcceleratorAttributesOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateAcceleratorAttributes.GlobalAcceleratorV20180706UpdateAcceleratorAttributes,
    });
}
catch (ApiException<UpdateAcceleratorAttributesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateAcceleratorAttributesOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/UpdateAcceleratorAttributesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[UpdateAcceleratorAttributesError](src/AmazonGlobalAccelerator/Errors/UpdateAcceleratorAttributesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateCustomRoutingAccelerator(UpdateCustomRoutingAcceleratorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update a custom routing accelerator.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.UpdateCustomRoutingAccelerator(new UpdateCustomRoutingAcceleratorOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateCustomRoutingAccelerator.GlobalAcceleratorV20180706UpdateCustomRoutingAccelerator,
    });
}
catch (ApiException<UpdateCustomRoutingAcceleratorError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateCustomRoutingAcceleratorOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/UpdateCustomRoutingAcceleratorOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[UpdateCustomRoutingAcceleratorError](src/AmazonGlobalAccelerator/Errors/UpdateCustomRoutingAcceleratorError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateCustomRoutingAcceleratorAttributes(UpdateCustomRoutingAcceleratorAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update the attributes for a custom routing accelerator.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.UpdateCustomRoutingAcceleratorAttributes(
        new UpdateCustomRoutingAcceleratorAttributesOperationRequest
        {
            XAmzTarget = XAmzTargetUpdateCustomRoutingAcceleratorAttributes.GlobalAcceleratorV20180706UpdateCustomRoutingAcceleratorAttributes,
        });
}
catch (ApiException<UpdateCustomRoutingAcceleratorAttributesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateCustomRoutingAcceleratorAttributesOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/UpdateCustomRoutingAcceleratorAttributesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[UpdateCustomRoutingAcceleratorAttributesError](src/AmazonGlobalAccelerator/Errors/UpdateCustomRoutingAcceleratorAttributesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateCustomRoutingListener(UpdateCustomRoutingListenerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update a listener for a custom routing accelerator.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.UpdateCustomRoutingListener(new UpdateCustomRoutingListenerOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateCustomRoutingListener.GlobalAcceleratorV20180706UpdateCustomRoutingListener,
    });
}
catch (ApiException<UpdateCustomRoutingListenerError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateCustomRoutingListenerOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/UpdateCustomRoutingListenerOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[UpdateCustomRoutingListenerError](src/AmazonGlobalAccelerator/Errors/UpdateCustomRoutingListenerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateEndpointGroup(UpdateEndpointGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update an endpoint group. A resource must be valid and active when you add it as an endpoint.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.UpdateEndpointGroup(new UpdateEndpointGroupOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateEndpointGroup.GlobalAcceleratorV20180706UpdateEndpointGroup,
    });
}
catch (ApiException<UpdateEndpointGroupError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateEndpointGroupOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/UpdateEndpointGroupOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[UpdateEndpointGroupError](src/AmazonGlobalAccelerator/Errors/UpdateEndpointGroupError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateListener(UpdateListenerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update a listener.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.UpdateListener(new UpdateListenerOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateListener.GlobalAcceleratorV20180706UpdateListener,
    });
}
catch (ApiException<UpdateListenerError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateListenerOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/UpdateListenerOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[UpdateListenerError](src/AmazonGlobalAccelerator/Errors/UpdateListenerError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task WithdrawByoipCidr(WithdrawByoipCidrOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops advertising an address range that is provisioned as an address pool. You can perform this operation at most once every 10 seconds, even if you specify different address ranges each time. It can take a few minutes before traffic to the specified addresses stops routing to Amazon Web Services because of propagation delays. For more information, see Bring your own IP addresses (BYOIP) in the Global Accelerator Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.AwsGlobalAccelerator.WithdrawByoipCidr(new WithdrawByoipCidrOperationRequest
    {
        XAmzTarget = XAmzTargetWithdrawByoipCidr.GlobalAcceleratorV20180706WithdrawByoipCidr,
    });
}
catch (ApiException<WithdrawByoipCidrError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[WithdrawByoipCidrOperationRequest](src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/WithdrawByoipCidrOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[WithdrawByoipCidrError](src/AmazonGlobalAccelerator/Errors/WithdrawByoipCidrError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## CrossAccountAttachment

> Source: [CrossAccountAttachment](src/AmazonGlobalAccelerator/Api/CrossAccountAttachment.cs)

<details>
<summary><code>Task CreateCrossAccountAttachment(CreateCrossAccountAttachmentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Create a cross-account attachment in Global Accelerator. You create a cross-account attachment to specify the principals who have permission to work with resources in accelerators in their own account. You specify, in the same attachment, the resources that are shared. A principal can be an Amazon Web Services account number or the Amazon Resource Name (ARN) for an accelerator. For account numbers that are listed as principals, to work with a resource listed in the attachment, you must sign in to an account specified as a principal. Then, you can work with resources that are listed, with any of your accelerators. If an accelerator ARN is listed in the cross-account attachment as a principal, anyone with permission to make updates to the accelerator can work with resources that are listed in the attachment. Specify each principal and resource separately. To specify two CIDR address pools, list them individually under Resources, and so on. For a command line operation, for example, you might use a statement like the following: "Resources": [{"Cidr": "169.254.60.0/24"},{"Cidr": "169.254.59.0/24"}] For more information, see Working with cross-account attachments and resources in Global

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CrossAccountAttachment.CreateCrossAccountAttachment(new CreateCrossAccountAttachmentOperationRequest
    {
        XAmzTarget = XAmzTargetAwsGlobalAcceleratorCrossAccountAttachmentApi.GlobalAcceleratorV20180706CreateCrossAccountAttachment,
    });
}
catch (ApiException<CreateCrossAccountAttachmentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[CreateCrossAccountAttachmentOperationRequest](src/AmazonGlobalAccelerator/Requests/CrossAccountAttachment/CreateCrossAccountAttachmentOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[CreateCrossAccountAttachmentError](src/AmazonGlobalAccelerator/Errors/CreateCrossAccountAttachmentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeleteCrossAccountAttachment(DeleteCrossAccountAttachmentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Delete a cross-account attachment. When you delete an attachment, Global Accelerator revokes the permission to use the resources in the attachment from all principals in the list of principals. Global Accelerator revokes the permission for specific resources. For more information, see Working with cross-account attachments and resources in Global Accelerator in the Global Accelerator Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CrossAccountAttachment.DeleteCrossAccountAttachment(new DeleteCrossAccountAttachmentOperationRequest
    {
        XAmzTarget = XAmzTargetDeleteCrossAccountAttachment.GlobalAcceleratorV20180706DeleteCrossAccountAttachment,
    });
}
catch (ApiException<DeleteCrossAccountAttachmentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeleteCrossAccountAttachmentOperationRequest](src/AmazonGlobalAccelerator/Requests/CrossAccountAttachment/DeleteCrossAccountAttachmentOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[DeleteCrossAccountAttachmentError](src/AmazonGlobalAccelerator/Errors/DeleteCrossAccountAttachmentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DescribeCrossAccountAttachment(DescribeCrossAccountAttachmentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Gets configuration information about a cross-account attachment.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CrossAccountAttachment.DescribeCrossAccountAttachment(
        new DescribeCrossAccountAttachmentOperationRequest
        {
            XAmzTarget = XAmzTargetDescribeCrossAccountAttachment.GlobalAcceleratorV20180706DescribeCrossAccountAttachment,
        });
}
catch (ApiException<DescribeCrossAccountAttachmentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DescribeCrossAccountAttachmentOperationRequest](src/AmazonGlobalAccelerator/Requests/CrossAccountAttachment/DescribeCrossAccountAttachmentOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[DescribeCrossAccountAttachmentError](src/AmazonGlobalAccelerator/Errors/DescribeCrossAccountAttachmentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListCrossAccountAttachments(ListCrossAccountAttachmentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the cross-account attachments that have been created in Global Accelerator.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CrossAccountAttachment.ListCrossAccountAttachments(new ListCrossAccountAttachmentsOperationRequest
    {
        XAmzTarget = XAmzTargetListCrossAccountAttachments.GlobalAcceleratorV20180706ListCrossAccountAttachments,
    });
}
catch (ApiException<ListCrossAccountAttachmentsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCrossAccountAttachmentsOperationRequest](src/AmazonGlobalAccelerator/Requests/CrossAccountAttachment/ListCrossAccountAttachmentsOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[ListCrossAccountAttachmentsError](src/AmazonGlobalAccelerator/Errors/ListCrossAccountAttachmentsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task UpdateCrossAccountAttachment(UpdateCrossAccountAttachmentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Update a cross-account attachment to add or remove principals or resources. When you update an attachment to remove a principal (account ID or accelerator) or a resource, Global Accelerator revokes the permission for specific resources. For more information, see Working with cross-account attachments and resources in Global Accelerator in the Global Accelerator Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.CrossAccountAttachment.UpdateCrossAccountAttachment(new UpdateCrossAccountAttachmentOperationRequest
    {
        XAmzTarget = XAmzTargetUpdateCrossAccountAttachment.GlobalAcceleratorV20180706UpdateCrossAccountAttachment,
    });
}
catch (ApiException<UpdateCrossAccountAttachmentError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[UpdateCrossAccountAttachmentOperationRequest](src/AmazonGlobalAccelerator/Requests/CrossAccountAttachment/UpdateCrossAccountAttachmentOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[UpdateCrossAccountAttachmentError](src/AmazonGlobalAccelerator/Errors/UpdateCrossAccountAttachmentError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

## Operations

> Source: [Operations](src/AmazonGlobalAccelerator/Api/Operations.cs)

<details>
<summary><code>Task AdvertiseByoipCidr2(AdvertiseByoipCidr2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Advertises an IPv4 address range that is provisioned for use with your Amazon Web Services resources through bring your own IP addresses (BYOIP). It can take a few minutes before traffic to the specified addresses starts routing to Amazon Web Services because of propagation delays. To stop advertising the BYOIP address range, use WithdrawByoipCidr. For more information, see Bring your own IP addresses (BYOIP) in the Global Accelerator Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AdvertiseByoipCidr2(new AdvertiseByoipCidr2Request
    {
        XAmzTarget = XAmzTargetAdvertiseByoipCidr.GlobalAcceleratorV20180706AdvertiseByoipCidr,
    });
}
catch (ApiException<AdvertiseByoipCidr2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AdvertiseByoipCidr2Request](src/AmazonGlobalAccelerator/Requests/Operations/AdvertiseByoipCidr2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[AdvertiseByoipCidr2Error](src/AmazonGlobalAccelerator/Errors/AdvertiseByoipCidr2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task AllowCustomRoutingTraffic2(AllowCustomRoutingTraffic2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Specify the Amazon EC2 instance (destination) IP addresses and ports for a VPC subnet endpoint that can receive traffic for a custom routing accelerator. You can allow traffic to all destinations in the subnet endpoint, or allow traffic to a specified list of destination IP addresses and ports in the subnet. Note that you cannot specify IP addresses or ports outside of the range that you configured for the endpoint group. After you make changes, you can verify that the updates are complete by checking the status of your accelerator: the status changes from IN_PROGRESS to DEPLOYED.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.AllowCustomRoutingTraffic2(new AllowCustomRoutingTraffic2Request
    {
        XAmzTarget = XAmzTargetAllowCustomRoutingTraffic.GlobalAcceleratorV20180706AllowCustomRoutingTraffic,
    });
}
catch (ApiException<AllowCustomRoutingTraffic2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[AllowCustomRoutingTraffic2Request](src/AmazonGlobalAccelerator/Requests/Operations/AllowCustomRoutingTraffic2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[AllowCustomRoutingTraffic2Error](src/AmazonGlobalAccelerator/Errors/AllowCustomRoutingTraffic2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DenyCustomRoutingTraffic2(DenyCustomRoutingTraffic2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Specify the Amazon EC2 instance (destination) IP addresses and ports for a VPC subnet endpoint that cannot receive traffic for a custom routing accelerator. You can deny traffic to all destinations in the VPC endpoint, or deny traffic to a specified list of destination IP addresses and ports. Note that you cannot specify IP addresses or ports outside of the range that you configured for the endpoint group. After you make changes, you can verify that the updates are complete by checking the status of your accelerator: the status changes from IN_PROGRESS to DEPLOYED.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DenyCustomRoutingTraffic2(new DenyCustomRoutingTraffic2Request
    {
        XAmzTarget = XAmzTargetDenyCustomRoutingTraffic.GlobalAcceleratorV20180706DenyCustomRoutingTraffic,
    });
}
catch (ApiException<DenyCustomRoutingTraffic2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DenyCustomRoutingTraffic2Request](src/AmazonGlobalAccelerator/Requests/Operations/DenyCustomRoutingTraffic2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[DenyCustomRoutingTraffic2Error](src/AmazonGlobalAccelerator/Errors/DenyCustomRoutingTraffic2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task DeprovisionByoipCidr2(DeprovisionByoipCidr2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Releases the specified address range that you provisioned to use with your Amazon Web Services resources through bring your own IP addresses (BYOIP) and deletes the corresponding address pool. Before you can release an address range, you must stop advertising it by using WithdrawByoipCidr and you must not have any accelerators that are using static IP addresses allocated from its address range. For more information, see Bring your own IP addresses (BYOIP) in the Global Accelerator Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.DeprovisionByoipCidr2(new DeprovisionByoipCidr2Request
    {
        XAmzTarget = XAmzTargetDeprovisionByoipCidr.GlobalAcceleratorV20180706DeprovisionByoipCidr,
    });
}
catch (ApiException<DeprovisionByoipCidr2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[DeprovisionByoipCidr2Request](src/AmazonGlobalAccelerator/Requests/Operations/DeprovisionByoipCidr2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[DeprovisionByoipCidr2Error](src/AmazonGlobalAccelerator/Errors/DeprovisionByoipCidr2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListCrossAccountResourceAccounts(ListCrossAccountResourceAccountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the accounts that have cross-account resources. For more information, see Working with cross-account attachments and resources in Global Accelerator in the Global Accelerator Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListCrossAccountResourceAccounts(new ListCrossAccountResourceAccountsRequest
    {
        XAmzTarget = XAmzTargetListCrossAccountResourceAccounts.GlobalAcceleratorV20180706ListCrossAccountResourceAccounts,
    });
}
catch (ApiException<ListCrossAccountResourceAccountsError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCrossAccountResourceAccountsRequest](src/AmazonGlobalAccelerator/Requests/Operations/ListCrossAccountResourceAccountsRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[ListCrossAccountResourceAccountsError](src/AmazonGlobalAccelerator/Errors/ListCrossAccountResourceAccountsError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ListCrossAccountResources(ListCrossAccountResourcesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

List the cross-account resources available to work with.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ListCrossAccountResources(new ListCrossAccountResourcesOperationRequest
    {
        XAmzTarget = XAmzTargetListCrossAccountResources.GlobalAcceleratorV20180706ListCrossAccountResources,
    });
}
catch (ApiException<ListCrossAccountResourcesError> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ListCrossAccountResourcesOperationRequest](src/AmazonGlobalAccelerator/Requests/Operations/ListCrossAccountResourcesOperationRequest.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[ListCrossAccountResourcesError](src/AmazonGlobalAccelerator/Errors/ListCrossAccountResourcesError.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task ProvisionByoipCidr2(ProvisionByoipCidr2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Provisions an IP address range to use with your Amazon Web Services resources through bring your own IP addresses (BYOIP) and creates a corresponding address pool. After the address range is provisioned, it is ready to be advertised using AdvertiseByoipCidr. For more information, see Bring your own IP addresses (BYOIP) in the Global Accelerator Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.ProvisionByoipCidr2(new ProvisionByoipCidr2Request
    {
        XAmzTarget = XAmzTargetProvisionByoipCidr.GlobalAcceleratorV20180706ProvisionByoipCidr,
    });
}
catch (ApiException<ProvisionByoipCidr2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[ProvisionByoipCidr2Request](src/AmazonGlobalAccelerator/Requests/Operations/ProvisionByoipCidr2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[ProvisionByoipCidr2Error](src/AmazonGlobalAccelerator/Errors/ProvisionByoipCidr2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

<details>
<summary><code>Task WithdrawByoipCidr2(WithdrawByoipCidr2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default);</code></summary>

<dl>
<dd>

### Description

<dl>
<dd>

Stops advertising an address range that is provisioned as an address pool. You can perform this operation at most once every 10 seconds, even if you specify different address ranges each time. It can take a few minutes before traffic to the specified addresses stops routing to Amazon Web Services because of propagation delays. For more information, see Bring your own IP addresses (BYOIP) in the Global Accelerator Developer Guide.

</dd>
</dl>

### Usage

<dl>
<dd>

```csharp
try
{
    await client.Operations.WithdrawByoipCidr2(new WithdrawByoipCidr2Request
    {
        XAmzTarget = XAmzTargetWithdrawByoipCidr.GlobalAcceleratorV20180706WithdrawByoipCidr,
    });
}
catch (ApiException<WithdrawByoipCidr2Error> ex)
{
    if (ex.Error.TryGetNoContent(out var error))
    {
        // TODO: Handle 'error' of type RawError
    }
}
```

</dd>
</dl>

### Request

<dl>
<dd>

<code>[WithdrawByoipCidr2Request](src/AmazonGlobalAccelerator/Requests/Operations/WithdrawByoipCidr2Request.cs)</code>

</dd>
</dl>

### Response

<dl>
<dd>

**OnSuccess**: No content

**OnError**: <code>[ApiException](src/AmazonGlobalAccelerator/Core/Exceptions/ApiException.cs)&lt;[WithdrawByoipCidr2Error](src/AmazonGlobalAccelerator/Errors/WithdrawByoipCidr2Error.cs)&gt;</code>

</dd>
</dl>

</dd>
</dl>

</details>

