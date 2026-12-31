# ADR-0004: Adopt Native Mobile Applications

## Date

2026-12-31

## Status

Accepted

## Context

SceneRelay originally planned a single React Native viewer.
The roadmap includes real-time communication, scene previews,
video decoding, interactive camera controls and potentially
hardware-accelerated rendering. These features require careful
management of memory, concurrency and graphics resources across
application lifecycle changes.

The project also aims to develop expertise in both native mobile
platforms. No viewer has been implemented, so we can change the
technology stack without porting existing application code.

## Decision

Build two independent native viewers in the existing monorepo.

### iOS

Use Swift, UIKit, programmatic views, Auto Layout, Swift Concurrency
and Swift Package Manager in `apps/ios`.

UIKit gives us explicit control over view lifecycles, layout and
gesture recognition. It also lets us integrate rendering surfaces
directly into the view hierarchy.

### Android

Use Kotlin, Jetpack Compose, Kotlin Coroutines and Flow, and Gradle
with Kotlin DSL in `apps/android`.

Compose gives us a declarative UI model and an opportunity to
compare how the two platforms manage state and lifecycle changes.

### Shared contracts

Each viewer will own its source code, dependencies, build configuration,
tests and release cycle. Both will use the same protocol specifications
and compatibility test fixtures. Initially, each viewer will
implement the client behavior independently.

This decision supersedes only the single `apps/viewer` layout in
[ADR-0001](0001-adopt-monorepo.md). The monorepo decision still applies.

We will evaluate rendering frameworks, video codecs and media
transports separately.

## Alternatives Considered

### React Native

React Native would let us share UI and application logic. Advanced
graphics and media features could require native modules, adding
integration and debugging work across language boundaries.

### Kotlin Multiplatform

Sharing networking and business logic could reduce duplication.
It would introduce cross-language interoperability and build
configuration work. We can revisit it if maintaining two independent
implementations becomes costly.

### SwiftUI

SwiftUI reduces boilerplate for common screens and can host UIKit
rendering surfaces. We chose UIKit to work directly with view and
rendering lifecycles. SwiftUI remains an option for individual screens.

## Consequences

### Positive

- Each viewer can use native graphics, media and lifecycle APIs directly.
- Each platform can build, test and release independently.
- Implementing the same behavior twice lets us compare concurrency models
  and identify platform-specific assumptions in the protocol.

### Negative

- We must maintain two build pipelines and test suites.
- Some client logic will be duplicated.
- Feature parity requires coordination and shared compatibility tests
  to detect differences in client behavior.

## References

- [ADR-0001: Adopt a Monorepo](0001-adopt-monorepo.md)
- [ADR-0002: Adopt a Self-Hosted Architecture](0002-adopt-self-hosted-architecture.md)
- [ADR-0003: Use ASP.NET Core for the Backend](0003-use-aspnet-core.md)
- [UIKit](https://developer.apple.com/documentation/uikit)
- [Jetpack Compose](https://developer.android.com/compose)
