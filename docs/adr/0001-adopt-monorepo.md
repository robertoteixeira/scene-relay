# ADR-0001: Adopt a Monorepo

## Date

2026-12-29

## Status

Accepted

## Context

SceneRelay consists of three primary components:

- A self-hosted backend server.
- A cross-platform scene viewer.
- A Blender add-on.

Each component has its own technology stack, dependencies,
build process and runtime environment.

The components communicate through shared contracts and
participate in the same scene synchronization workflow.

Changes to these contracts may require coordinated updates
across multiple components.

The project requires a repository structure that simplifies
development, testing, documentation and maintenance while
preserving the independence of each component.

## Decision

Adopt a monorepo architecture containing all SceneRelay
applications, documentation and development tooling.

Each application will reside in its own directory under
the apps directory.

- apps/server
- apps/viewer
- apps/blender-addon

Each application will maintain its own dependencies,
configuration, build process and test suite.

Documentation, development scripts and CI/CD workflows
will be maintained at the repository level.

Applications may be versioned, built and released
independently.

Dedicated monorepo management tooling will be evaluated
if project complexity justifies its adoption.

## Alternatives Considered

### Polyrepo

Maintain a separate Git repository for each application.

This approach provides stronger repository-level isolation,
independent access control and separate development histories.

However, it increases the coordination required for changes
that affect multiple applications, shared contracts and
documentation.

### Hybrid Repository Structure

Maintain the backend and viewer in a shared repository
while managing the Blender add-on separately.

This approach would allow the Blender integration to evolve
independently while keeping the client and server together.

It would also introduce additional coordination overhead
for changes involving the Blender integration.

## Consequences

### Positive

- Atomic source changes across multiple applications.
- Centralized documentation and architectural decisions.
- Simplified developer onboarding.
- Unified issue tracking and pull request management.
- Consistent repository-wide development conventions.
- Independent application builds and releases remain possible.

### Negative

- Repository size may increase over time.
- CI/CD workflows require selective execution.
- Repository-level permissions apply across applications.
- Changes require discipline to preserve component boundaries.
- Independent releases require explicit version management.
- Backward compatibility must still be maintained between
  deployed components.

## References

- [Monorepo Tools](https://monorepo.tools/)
