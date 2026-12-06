# Capability operations

Namespace: `Elements.Contemporaneus.ImageOperations`

Folder: [Capabilities](../Capabilities)

This page lists the capability operations that have a modular implementation, with their options. Every operation also receives the [common options](./CommonOptionKeys.md).

## AddCapabilitiesIO (operation 64)

Source: [Capabilities\AddCapabilitiesIO.vb](../Capabilities/AddCapabilitiesIO.vb)

Summary: Adds capabilities to the image being serviced.

Supports cancellation: **Yes**, before each capability and while DISM runs. Writes its own error level (one per capability).

Prerequisite and follow-up steps: none. When the user asks to save changes afterwards, the dialog queues a commit step (8) after this one, in the same group (`ProgressPanel.QueueOperation`).

| Constant | Key | Type | Set from (ProgressPanel) | Description |
|---|---|---|---|---|
| `OptionCapabilityIds` | `CapabilityIds` | `List(Of String)` | `capAdditionIds` (copied) | The identities of the capabilities to add |
| `OptionUseSource` | `UseSource` | `Boolean` | `capAdditionUseSource` | Use a source |
| `OptionSource` | `Source` | `String` | `capAdditionSource` | The source. Only used if it exists |
| `OptionLimitWindowsUpdateAccess` | `LimitWindowsUpdateAccess` | `Boolean` | `capAdditionLimitWUAccess` | Limit access to Windows Update when servicing the active installation |
| `OptionCommit` | `Commit` | `Boolean` | `capAdditionCommit` | Whether a commit step has been queued afterwards. Only used for logging |

Common options used: `DismProgram`, `BaseArgs`, `TargetImage`, `OnlineMgmt`, `MountString`.

## RemoveCapabilitiesIO (operation 68)

Source: [Capabilities\RemoveCapabilitiesIO.vb](../Capabilities/RemoveCapabilitiesIO.vb)

Summary: Removes capabilities from the image being serviced.

Supports cancellation: **Yes**, before each capability and while DISM runs. Writes its own error level (one per capability). Prerequisite and follow-up steps: none.

| Constant | Key | Type | Set from (ProgressPanel) | Description |
|---|---|---|---|---|
| `OptionCapabilityIds` | `CapabilityIds` | `List(Of String)` | `capRemovalIds` (copied) | The identities of the capabilities to remove |

Common options used: `DismProgram`, `BaseArgs`, `TargetImage`, `OnlineMgmt`, `MountString`.

Notes (both operations): when the information of a capability cannot be read with the DISM API, the legacy code stopped the whole operation; these modules log it and let DISM process the capability. `capAdditionIds` and `capRemovalIds` are now `List(Of String)`; their counts are worked out from the lists, and the "last ID" fields have been removed.
