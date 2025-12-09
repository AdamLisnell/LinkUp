# Link uPP

A cross-platform social meetup management application built with .NET MAUI for organizing gatherings with friends.

![.NET MAUI](https://img.shields.io/badge/.NET%20MAUI-9.0-512BD4?style=flat&logo=dotnet)
![C#](https://img.shields.io/badge/C%23-11-239120?style=flat&logo=csharp)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=flat&logo=microsoftsqlserver)

## About

**Link uPP** (Swedish: "meet up") is a social coordination application developed as part of the "Design of Information Systems" course (SYSB24) at **Lunds University**, Sweden. The name "Kompisen" (Swedish for "the buddy/friend") reflects the app's core purpose of bringing people together.

The application helps users plan and manage social gatherings by coordinating friends, locations, events, and meeting times in one intuitive interface.

### Team

**C# Sharks** - VT25 SYSB24 ProgDesign Course Project

## Features

### Core Functionality

- **Meeting Management**: Create, edit, and manage social gatherings
  - Schedule meetings with date and time
  - Associate locations with meetings
  - Track attendees and events
  - View upcoming meetings at a glance

- **Friend Contacts**: Maintain a list of friends with contact information
  - Add friends with name, description, and city
  - Link friends to specific meetings
  - Track friend participation

- **Event Types**: Define and manage different types of activities
  - Create event categories
  - Associate multiple events with meetings
  - Link companies as event hosts

- **Location Management**: Store and reuse meeting venues
  - Save location details (name, address, city)
  - Quick selection for new meetings

### User Interface

- **Dashboard**: Quick overview of the next 8 upcoming meetings
- **List Views**: Paginated lists for meetings, friends, and events (10 items per page)
- **Detail Pages**: Comprehensive forms for creating and editing entities
- **Responsive Design**: Cross-platform UI that works on mobile and desktop

## Technology Stack

### Framework & Runtime
- **.NET 9.0 / .NET 8.0**
- **.NET MAUI** - Multi-platform App UI framework
- **C# 11+** with modern language features

### Key Libraries
- **CommunityToolkit.Mvvm** (v8.4.0) - MVVM implementation with commands and observables
- **Entity Framework Core** (v9.0.2) - ORM and database access
- **SQL Server** - Relational database
- **Microsoft.Extensions.Configuration** - Configuration management

### Architecture
- **MVVM Pattern** - Clean separation of concerns
- **Dependency Injection** - Service-based architecture
- **Repository Pattern** - Data access abstraction
- **Soft Delete Pattern** - Data retention with IsActive flags

## Project Structure

```
Informatics.MauiKompisen/
├── Contexts/              # Entity Framework DbContext
├── Interfaces/            # Service contracts
├── Models/                # Domain entities and junction tables
├── Services/              # Business logic layer
├── ViewModels/            # MVVM ViewModels with commands
├── Pages/                 # XAML views and code-behind
├── Resources/             # Icons, fonts, images, styles
├── Platforms/             # Platform-specific code
├── App.xaml               # Application entry point
├── AppShell.xaml          # Shell navigation structure
└── MauiProgram.cs         # DI container configuration
```

## Database Schema

### Main Entities
- **Meeting** - Social gatherings with date, time, and location
- **Friend** - Contact information for attendees
- **Event** - Activity types that can be associated with meetings
- **MeetingLocation** - Venue details for meetings
- **Company** - Organizations that host events

### Relationships
- Meeting ↔ Friend (Many-to-Many via `MeetingFriend`)
- Meeting ↔ Event (Many-to-Many via `MeetingEvent`)
- Event ↔ Company (Many-to-Many via `Hosts`)
- Meeting → MeetingLocation (Many-to-One)

All entities include soft delete support with `IsActive`, `DeletedDate`, and `DeletedBy` fields.

## Getting Started

### Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) or [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) (v17.8+) with .NET MAUI workload
- SQL Server (LocalDB, Express, or full version)

### Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/yourusername/link-upp.git
   cd link-upp
   ```

2. **Configure Database**

   Update the connection string in `appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=Kompis_Appen;Trusted_Connection=True;"
     }
   }
   ```

3. **Create Database**

   Open Package Manager Console in Visual Studio:
   ```powershell
   Add-Migration InitialCreate
   Update-Database
   ```

4. **Run the Application**

   - Open `Informatics.MauiKompisen.sln` in Visual Studio 2022
   - Select your target platform (Windows, Android, iOS, macOS)
   - Press F5 or click "Run"

### Platform-Specific Setup

#### Windows
- Requires Windows 10 version 1809 (build 17763) or higher
- Enable Developer Mode in Windows Settings

#### macOS
- Requires macOS 13 or later
- Xcode Command Line Tools installed

#### Android
- Android SDK 21 (Lollipop) or higher
- Android emulator or physical device

#### iOS
- Requires macOS with Xcode 14 or later
- iOS 11 or higher

## Usage

### Creating a Meeting

1. Navigate to the **Home** page
2. Click **"Skapa möte"** (Create Meeting)
3. Fill in meeting details:
   - Meeting name
   - Date and time
   - Select or create a location
   - Add friends who will attend
   - Associate events/activities
4. Save the meeting

### Managing Friends

1. Go to **Friends** page
2. Click **"+"** to add a new friend
3. Enter friend details (name, description, city)
4. Friends can now be added to meetings

### Viewing Upcoming Meetings

The **Home** dashboard displays the next 8 upcoming meetings, showing:
- Meeting name
- Date and time
- Quick access to meeting details

## Development

### Key Design Patterns

- **MVVM Architecture**: Separation of UI (Views), business logic (ViewModels), and data (Models)
- **Async/Await**: All database operations use asynchronous patterns
- **Command Pattern**: RelayCommand and AsyncRelayCommand for user actions
- **Eager Loading**: Using EF Core's `Include()` and `ThenInclude()` for related data
- **Observable Collections**: Reactive UI updates with `ObservableCollection<T>`

### Service Layer

All data access goes through service interfaces:
- `IFriendService` - Friend operations
- `IMeetingService` - Meeting operations
- `IEventService` - Event operations
- `IMeetingLocationService` - Location operations
- `IndexService` - Dashboard data

Services are registered in `MauiProgram.cs` with appropriate lifetimes (Scoped for data services, Singleton for list ViewModels).

## Academic Context

This project was developed as part of the **Design of Information Systems** course (SYSB24) at **Lunds University** (Lund University), Faculty of Engineering, Sweden. The project demonstrates:

- Full-stack cross-platform application development
- Database design and normalization
- Modern software architecture patterns
- Entity Framework Core and LINQ
- MVVM pattern implementation
- User interface design principles
- Cross-platform mobile development with .NET MAUI

## License

This is an academic project developed for educational purposes at Lunds University.

## Acknowledgments

- **Lunds University** - Course instruction and guidance
- **Microsoft** - .NET MAUI framework and documentation
- **.NET Community Toolkit** - MVVM helpers and utilities

---

**Course**: Design of Information Systems (SYSB24)
**Institution**: Lunds University, Sweden
**Term**: VT25 (Spring 2025)
**Team**: C# Sharks
