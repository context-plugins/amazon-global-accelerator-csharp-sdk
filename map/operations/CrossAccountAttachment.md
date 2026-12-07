<!-- Generated file — do not edit; regenerated with the SDK. -->

# CrossAccountAttachment — operations

Accessor: `client.CrossAccountAttachment` · Source: `src/AmazonGlobalAccelerator/Api/CrossAccountAttachment.cs` · 5 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### CreateCrossAccountAttachment

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCrossAccountAttachment(CreateCrossAccountAttachmentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateCrossAccountAttachmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCrossAccountAttachmentOperationRequest` | `src/AmazonGlobalAccelerator/Requests/CrossAccountAttachment/CreateCrossAccountAttachmentOperationRequest.cs` |
| `XAmzTargetAwsGlobalAcceleratorCrossAccountAttachmentApi` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetAwsGlobalAcceleratorCrossAccountAttachmentApi.cs` |
| `CreateCrossAccountAttachmentError` | `src/AmazonGlobalAccelerator/Errors/CreateCrossAccountAttachmentError.cs` |

### DeleteCrossAccountAttachment

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCrossAccountAttachment(DeleteCrossAccountAttachmentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteCrossAccountAttachmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCrossAccountAttachmentOperationRequest` | `src/AmazonGlobalAccelerator/Requests/CrossAccountAttachment/DeleteCrossAccountAttachmentOperationRequest.cs` |
| `XAmzTargetDeleteCrossAccountAttachment` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetDeleteCrossAccountAttachment.cs` |
| `DeleteCrossAccountAttachmentError` | `src/AmazonGlobalAccelerator/Errors/DeleteCrossAccountAttachmentError.cs` |

### DescribeCrossAccountAttachment

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCrossAccountAttachment(DescribeCrossAccountAttachmentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeCrossAccountAttachmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeCrossAccountAttachmentOperationRequest` | `src/AmazonGlobalAccelerator/Requests/CrossAccountAttachment/DescribeCrossAccountAttachmentOperationRequest.cs` |
| `XAmzTargetDescribeCrossAccountAttachment` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetDescribeCrossAccountAttachment.cs` |
| `DescribeCrossAccountAttachmentError` | `src/AmazonGlobalAccelerator/Errors/DescribeCrossAccountAttachmentError.cs` |

### ListCrossAccountAttachments

- **Auth**: `options.Sigv4`
- **Signature**: `ListCrossAccountAttachments(ListCrossAccountAttachmentsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListCrossAccountAttachmentsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCrossAccountAttachmentsOperationRequest` | `src/AmazonGlobalAccelerator/Requests/CrossAccountAttachment/ListCrossAccountAttachmentsOperationRequest.cs` |
| `XAmzTargetListCrossAccountAttachments` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetListCrossAccountAttachments.cs` |
| `ListCrossAccountAttachmentsError` | `src/AmazonGlobalAccelerator/Errors/ListCrossAccountAttachmentsError.cs` |

### UpdateCrossAccountAttachment

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCrossAccountAttachment(UpdateCrossAccountAttachmentOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateCrossAccountAttachmentError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCrossAccountAttachmentOperationRequest` | `src/AmazonGlobalAccelerator/Requests/CrossAccountAttachment/UpdateCrossAccountAttachmentOperationRequest.cs` |
| `XAmzTargetUpdateCrossAccountAttachment` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetUpdateCrossAccountAttachment.cs` |
| `UpdateCrossAccountAttachmentError` | `src/AmazonGlobalAccelerator/Errors/UpdateCrossAccountAttachmentError.cs` |

