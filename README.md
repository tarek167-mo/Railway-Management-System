# Railway-Management-System
# 🚂 Railway Management System

A desktop application for managing railway bookings and schedules, built with **C# Windows Forms** and **Oracle Database** as a Software Engineering university project at **Ain Shams University**.

---

## 📋 Features

- **Ticket Booking** — Search for available trains by source and destination station, book seats, and get a unique booking reference (e.g. `RMS-202604291530`)
- **Booking Management** — Look up individual bookings by ID or view all bookings for a specific passenger
- **Schedule Management** — Browse and manage train schedules with departure/arrival times and available seats
- **Dynamic Reports** — Generate filtered reports using Crystal Reports:
  - Bookings report (filter by Passenger ID or view all)
  - Schedules report (filter by Station Name or view all)

---

## 🛠️ Tech Stack

| Layer | Technology |
|---|---|
| Language | C# (.NET Framework 4.7.2) |
| UI Framework | Windows Forms |
| Database | Oracle Database (ODP.NET) |
| Reporting | SAP Crystal Reports |
| IDE | Visual Studio |

---

## 🗄️ Database Schema

The system uses the following main tables:

- `Bookings` — stores booking records with reference numbers, seat count, total amount, and status
- `Train_Schedules` — stores schedule data including source/destination stations, departure/arrival times, ticket price, and available seats
- `Trains` — stores train details
- `Stations` — stores station information
- `Passengers` — stores passenger details

Key database features used:
- Oracle Sequences for auto-generating booking IDs (`seq_booking_id.NEXTVAL`)
- Stored Procedures (`sp_get_booking`, `sp_get_passenger_bookings`)
- Parameterized queries to prevent SQL injection

---

## 🚀 Getting Started

### Prerequisites

- Windows OS
- Visual Studio 2019 or later
- Oracle Database (with `scott/tiger` schema or equivalent)
- Oracle Data Access Components (ODAC) installed
- SAP Crystal Reports for Visual Studio

### Setup

1. **Clone the repository**
   ```bash
   git clone [https://github.com/your-username/railway-management-system.git]
   ```

2. **Set up the Oracle Database**
   - Run the SQL scripts from `rms-sql.docx` to create the required tables, sequences, and stored procedures
   - Update the connection string in `Form1.cs` if your Oracle credentials differ:
     ```csharp
     string ordb = "Data Source=orcl;User Id=scott;Password=tiger";
     ```

3. **Open the solution**
   - Open `Software_Engineering _Project.sln` in Visual Studio

4. **Build and Run**
   - Press `F5` or click **Start** to build and launch the application

---

## 📁 Project Structure

```
Software_Engineering _Project/
├── Form1.cs              # Main menu (navigation hub)
├── Form2.cs              # Crystal Report viewer
├── Form3.cs              # Additional form
├── Form4.cs              # Ticket booking & search
├── Form5.cs              # Schedule management
├── Form6.cs              # Login / additional functionality
├── BookingsReport.cs     # Bookings Crystal Report definition
├── SchedulesReport.cs    # Schedules Crystal Report definition
├── Resources/            # Application images and icons
└── Properties/           # App configuration and settings
```

---

## 👨‍💻 Author

**Mohamed Tarek**  
Computer Science Student — AI Track, Ain Shams University  
📧 mo.tarek.167@gmail.com  
🔗 [LinkedIn](https://www.linkedin.com/in/mohamed-tarek-37517b298/)

---

## 📄 License

This project was developed for academic purposes at Ain Shams University.
