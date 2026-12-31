# ADR-0003: Use ASP.NET Core for the Backend

## Date

2026-12-29

## Status

Accepted

## Context

SceneRelay requires a self-hosted backend responsible for
coordinating scene distribution between Blender and
connected viewer applications.

The backend must support:

- HTTP APIs.
- Real-time client notifications.
- Asynchronous file operations.
- Background processing.
- Client connection management.
- Authentication and authorization.
- Structured logging and configuration.
- Cross-platform execution.
- Standalone application distribution.

The expected workload is primarily I/O-bound, involving
file operations, network communication and coordination
between application components.

The backend must remain suitable for execution on a
personal workstation alongside Blender.

## Decision

Use C# and ASP.NET Core targeting .NET 10 LTS as the
backend technology stack.

Use Kestrel as the embedded HTTP server.

The initial backend will be implemented as a modular
monolith with feature-oriented organization.

HTTP endpoints will be implemented using Minimal APIs,
with endpoint registration separated by feature.

The application will use the built-in .NET hosting
infrastructure for:

- Dependency injection.
- Configuration.
- Logging.
- Application lifecycle management.
- Background services.

Business logic will remain separate from HTTP endpoints,
transport mechanisms and infrastructure implementations.

External dependencies will be abstracted where doing so
improves testability or supports interchangeable
implementations.

The backend will initially consist of a single production
project with separate unit and integration test projects.

Additional architectural layers and projects will be
introduced when justified by application complexity.

The backend will support self-contained distribution
for supported operating systems and architectures.

The initial development platform will be macOS on
Apple Silicon.

## Alternatives Considered

### Node.js with TypeScript

Node.js provides an asynchronous execution model suitable
for network-intensive applications.

Using TypeScript would allow direct sharing of certain
types and contracts with the viewer application.

However, ASP.NET Core provides an integrated hosting,
dependency injection and background service model that
aligns with the project's requirements and existing
engineering experience.

### Python with FastAPI

Python provides a lightweight development experience
and would allow the backend and Blender add-on to share
a programming language.

However, the backend and Blender integration have
different runtime responsibilities.

ASP.NET Core was preferred for its static type system,
hosting infrastructure and distribution tooling.

### Microservices Architecture

Distributing backend responsibilities across independently
deployable services would provide greater deployment
and scaling flexibility.

The initial application does not require independent
service scaling.

Multiple services would increase installation,
configuration and operational complexity for users
running SceneRelay on personal workstations.

## Consequences

### Positive

- Strong static typing and compiler-assisted refactoring.
- Integrated dependency injection and configuration.
- Built-in support for asynchronous I/O.
- Integrated background service lifecycle management.
- Cross-platform execution.
- Self-contained deployment capabilities.
- Single-process backend distribution.
- Clear separation between application responsibilities.
- Established testing and diagnostic tooling.

### Negative

- The backend introduces a separate language ecosystem
  from the viewer and Blender add-on.
- Shared API contracts require explicit synchronization
  or automated code generation.
- Self-contained deployments increase distribution size.
- Platform-specific release artifacts must be maintained.
- Runtime security updates require republishing
  self-contained applications.
- A single-process architecture limits independent
  component scaling.
- Architectural boundaries require ongoing discipline.

## References

- [ADR-0001: Adopt a Monorepo](0001-adopt-monorepo.md)
- [ADR-0002: Adopt a Self-Hosted Architecture](0002-adopt-self-hosted-architecture.md)
- [ASP.NET Core](https://learn.microsoft.com/aspnet/core/)
- [Minimal APIs](https://learn.microsoft.com/aspnet/core/fundamentals/apis)
- [Kestrel](https://learn.microsoft.com/aspnet/core/fundamentals/servers/kestrel)
- [.NET Deployment](https://learn.microsoft.com/dotnet/core/deploying/)
