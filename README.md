# Kanban App – Abschlussprojekt

Eine WPF/.NET-Kanban-Anwendung als Abschlussprojekt. Ziel: Aufgaben (Tickets) erfassen, priorisieren und per Drag & Drop zwischen Spalten (Backlog, In Progress, Done) bewegen – inkl. Persistenz.

## Features
- Board mit Spalten (konfigurierbar)
- Tickets mit Titel, Beschreibung, Priorität, Status
- Drag & Drop zwischen Spalten
- Suche/Filter
- Persistenz (lokal) – keine Secrets im Repo
- Saubere MVVM-Architektur (View, ViewModel, Models, Services)

## Tech-Stack
- **.NET** (.NET 9)
- **WPF** mit **XAML**
- MVVM 

## Setup & Run
Voraussetzung: **.NET SDK** installiert.

## Architektur
- **Views**: XAML-Views
- **ViewModels**: Präsentationslogik, Commands, Observable Properties
- **Models**: Ticket, Column, Board
- **Services**: Persistenz/Repository, ggf. IO
- **Resources**: Styles, Templates

## Mein Beitrag
- Projektplanung, Architektur (MVVM)
- Implementierung Drag & Drop, Persistenz
- Tests, Fehlerbehandlung, UI-Feinschliff

## Lizenz
MIT – siehe `LICENSE`.
