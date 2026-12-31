# ADR-0002: Adopt a Self-Hosted Architecture

## Date

2026-12-29

## Status

Accepted

## Context

SceneRelay enables users to visualize Blender scenes remotely
from mobile devices and web browsers.

Blender projects may contain proprietary assets, large
textures, complex geometry and unpublished creative work.

The system must support frequent scene updates while
minimizing infrastructure costs and unnecessary external
data transfers.

Users should retain control over their projects and be able
to operate SceneRelay within a private network without
requiring a centralized SceneRelay service.

## Decision

Adopt a self-hosted client-server architecture.

The SceneRelay backend will initially run on the same
workstation as Blender.

The workstation will remain the authoritative source of
the original Blender project.

The Blender add-on will produce scene representations
suitable for distribution to connected viewers.

The backend will be responsible for:

- Scene artifact storage.
- Scene version management.
- Client connection management.
- Scene update notifications.
- Distribution of scene artifacts.
- Access control.

The viewer will be responsible for:

- Downloading scene artifacts.
- Interactive 3D rendering.
- Camera manipulation.
- User interaction.
- Local scene caching.

The initial viewer will provide read-only access to scenes.

Network connectivity will be configurable and independent
of any specific VPN or networking provider.

The application will support private network deployments
without requiring public internet exposure.

AI agents, MCP servers and remote development tools will
remain optional external integrations.

## Alternatives Considered

### Cloud-Hosted Architecture

Deploy the backend and scene storage to a centralized
cloud infrastructure.

This approach simplifies remote accessibility and allows
previously uploaded scenes to remain available when the
workstation is offline.

However, it introduces recurring infrastructure costs,
additional data transfers, external storage requirements
and operational responsibilities.

### Peer-to-Peer Architecture

Establish direct communication between the Blender
integration and viewer applications.

This approach could eliminate the dedicated application
backend.

However, it introduces additional complexity around
connection negotiation, synchronization, authentication,
network traversal and multi-client management.

### Hybrid Architecture

Maintain local scene processing while using cloud
infrastructure for authentication, connectivity or
temporary artifact storage.

This approach could simplify remote access while retaining
local processing capabilities.

It introduces external service dependencies that are
unnecessary for the initial scope.

## Consequences

### Positive

- Users retain control over their scene data.
- No mandatory cloud hosting costs.
- Local network operation is possible.
- No mandatory centralized SceneRelay account.
- Independent integration with AI development tools.
- Interactive rendering can occur locally on viewer devices.

### Negative

- The host workstation must remain available for updates.
- Remote access requires appropriate network configuration.
- Transfer performance depends on available bandwidth.
- Users are responsible for maintaining their installations.
- Viewer performance depends on device hardware.
- Resource consumption must be managed alongside Blender.
- Downloaded scene artifacts may be retained by clients.

## References

- [ADR-0001: Adopt a Monorepo](0001-adopt-monorepo.md)
- [Tailscale](https://tailscale.com/)
- [WireGuard](https://www.wireguard.com/)
- [WebRTC](https://webrtc.org/)
