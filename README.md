# ✈️ Airplane Seating System

A Windows desktop application that lets airline staff **book seats for passengers on a 174-seat aircraft**. Group bookings are seated together automatically, and the full seating chart can be saved and reloaded.

![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.7.2-512BD4?logo=dotnet&logoColor=white)
![Windows Forms](https://img.shields.io/badge/UI-Windows%20Forms-0078D6?logo=windows&logoColor=white)
![Visual Studio](https://img.shields.io/badge/IDE-Visual%20Studio%202022-5C2D91?logo=visualstudio&logoColor=white)

![Main window of the Airplane Seating System](docs/screenshots/main-window.png)

---

## At a glance (for recruiters)

| | |
|---|---|
| **What it is** | A seat-booking tool for a passenger plane with First Class and Economy cabins |
| **Who uses it** | Check-in or booking staff |
| **Main problem solved** | Seating families and groups next to each other without overbooking |
| **Type** | Desktop application (Windows) |
| **Language / Framework** | C#, .NET Framework 4.7.2, Windows Forms |
| **Skills shown** | Object-oriented design, search algorithm for seating, LINQ, input validation, file saving and loading, desktop UI design |

---

## Features

- **Two cabin classes.** First Class has 24 seats (6 rows, layout `A B | C D`). Economy has 150 seats (25 rows, layout `A B C | D E F`).
- **Group booking with smart seating**
  - First Class: 1–2 passengers per booking. Economy: 1–3 passengers per booking.
  - The system first looks for seats **side by side in the same row and on the same side of the aisle**.
  - If no such block is free, it falls back to the next available seats so the booking still succeeds.
- **Live seating chart.** A table shows every seat with its number, class, row, column, status and passenger name.
- **Sorting.** The chart can be sorted by seat number, passenger name or booking status.
- **Occupancy statistics.** The app shows a live count of booked and free seats in each cabin.
- **Save and load.** The whole seating plan is saved to a file and reloaded automatically the next time the app starts.
- **Safety checks**
  - Required passenger names are checked before booking.
  - Group sizes are limited per cabin.
  - The app asks for confirmation before clearing all bookings, loading over current data, or exiting.

## Screenshots

**Booking a family of three in Economy.** Assigned seats appear at the top of the chart, with occupancy shown below it.

![Booking form and seating chart](docs/screenshots/main-window.png)

**Passenger list sorted alphabetically by name**

![Seating chart sorted by passenger name](docs/screenshots/sorted-by-passenger.png)

## How it works

```
 ┌────────────┐   uses   ┌──────────────┐   holds 174   ┌────────┐
 │  MainForm  │ ───────▶ │   Airplane   │ ────────────▶ │  Seat  │
 │  (UI layer)│          │ (booking     │               │ (data) │
 └────────────┘          │  logic)      │               └────────┘
                         └──────────────┘
                                │ save / load
                                ▼
                       airplane_data.dat
```

- **`Seat`** stores one seat: its number, class, row and column, whether it is booked, the passenger name, and a group ID that links passengers travelling together.
- **`Airplane`** creates the seat map, validates booking requests, runs the seat-finding algorithm, sorts the seat list, calculates statistics, and saves and loads data.
- **`MainForm`** is the Windows Forms interface. It collects input, shows results and handles errors.

## Getting started

### Requirements
- Windows 10 or 11
- [Visual Studio 2019/2022](https://visualstudio.microsoft.com/) with the **.NET desktop development** workload, or MSBuild with .NET Framework 4.7.2

### Run in Visual Studio
1. Clone the repository:
   ```bash
   git clone https://github.com/MalikNazeer1/AirplaneSeatingSystem.git
   ```
2. Open `AirplaneSeatingSystem.sln`.
3. Press **F5** to build and run.

### Build from the command line
```bash
msbuild AirplaneSeatingSystem.sln -p:Configuration=Release
AirplaneSeatingSystem\bin\Release\AirplaneSeatingSystem.exe
```

## Using the app
1. Choose a **Class** (First or Economy) and the **Number of Passengers**.
2. Enter each passenger's name and click **Assign Seats**. A message confirms which seats were given.
3. Use **Sort By** to reorder the seating chart.
4. Click **Save Data** to keep the bookings. They are restored automatically the next time the app starts.

## Project structure

```
AirplaneSeatingSystem/
├── AirplaneSeatingSystem.sln          # Visual Studio solution
└── AirplaneSeatingSystem/
    ├── Program.cs                     # Application entry point
    ├── MainForm.cs                    # UI event handling
    ├── MainForm.Designer.cs           # UI layout
    ├── Airplane.cs                    # Seat map, booking algorithm, statistics, persistence
    ├── Seat.cs                        # Seat data model
    └── Properties/                    # Assembly info and resources
```

## Possible improvements
- Show a visual seat map with clickable seats.
- Allow cancelling or changing a single booking.
- Replace `BinaryFormatter` with JSON storage, which is safer and is the recommended approach in newer .NET versions.
