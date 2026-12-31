# SceneRelay

SceneRelay is a self-hosted project for viewing and interacting with
Blender scenes from native iOS and Android apps. The goal is to let
users preview scenes, stream the live viewport and control the camera
while keeping the original Blender project on their workstation.

## Project status

SceneRelay is in early development. The repository contains the
initial architecture decisions and application directories. There are
no runnable applications yet.

## Architecture

The planned backend runs on the same workstation as Blender. It
coordinates communication between the Blender add-on and connected
mobile apps. Blender remains the authoritative source of scene data.

```mermaid
flowchart TB
    subgraph Workstation
        Blender[Blender]
        Addon[Blender Add-on]
        Server[ASP.NET Core Server]

        Blender <--> Addon
        Addon <--> Server
    end

    Server <--> iOS[iOS Viewer]
    Server <--> Android[Android Viewer]
```

Each application will have its own build, tests and release cycle.
The applications will share communication contracts and compatibility
test fixtures.

## Planned technology stack

| Component | Technology |
|---|---|
| Backend | C#, .NET 10, ASP.NET Core |
| Blender add-on | Python, Blender Python API |
| iOS viewer | Swift, UIKit, Swift Concurrency |
| Android viewer | Kotlin, Jetpack Compose, Kotlin Coroutines |
| Real-time communication | WebSockets (proposed) |

## Repository structure

```text
scene-relay/
├── apps/
│   ├── android/        Native Android application
│   ├── blender-addon/  Blender integration
│   ├── ios/            Native iOS application
│   └── server/         ASP.NET Core backend
├── docs/
│   └── adr/            Architecture Decision Records
├── scripts/            Development and automation scripts
└── .github/            GitHub configuration and CI/CD workflows
```

## Planned features

- Local network discovery and secure session pairing
- Real-time scene metadata updates and still previews
- Live viewport streaming with hardware-accelerated video decoding
- Camera synchronization and interactive viewport controls

## Architectural decisions

The [Architecture Decision Records](docs/adr/) document significant
design choices, alternatives and trade-offs.

## Development principles

- Build and test each native application independently.
- Introduce automated tests alongside each feature.
- Define communication contracts explicitly and preserve compatibility
  as the protocol evolves.
- Keep users in control of their infrastructure and scene data.

## License

SceneRelay is distributed under the [MIT License](LICENSE).
