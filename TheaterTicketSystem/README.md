# 🎭 Theater Ticket System

A Windows desktop application built with **VB.NET (.NET Framework 4.7.2)** and **PostgreSQL**, simulating a theater ticket sales system with three core features: performance management, ticket booking, and seat assignment via a visual seat map.

---

## 📋 Table of Contents

- [Features](#features)
- [Database Design](#database-design)
- [System Requirements](#system-requirements)
- [How to Run](#how-to-run)
- [PostgreSQL Connection](#postgresql-connection)
- [Screenshots](#screenshots)
- [Assumptions & Limitations](#assumptions--limitations)

---

## Features

### Feature 1 – Performance Management (`FrmPerformanceMaster`)

- Displays the list of performances in a **DataGridView**
- **Add / Edit / Delete** performances (with confirmation popup on delete)
- Each performance stores: play name, start time, and duration (minutes)
- **Search** by play name or time range

### Feature 2 – Ticket Booking (`FrmBooking`)

- Select a performance via **ComboBox** (supports name search)
- Enter customer name, choose **seat type**, and specify ticket quantity
- Seat types and unit prices:
  | Seat Type | Unit Price |
  |-----------|-----------|
  | Normal | 50,000 VND |
  | VIP | 100,000 VND |
  | Couple | 120,000 VND |
- **Total price is calculated automatically** when seat type or quantity changes
- Saves the booking record to the `bookings` table

### Feature 3 – Seat Assignment (`FrmSeatAssignment`)

- Select a booking by **Booking ID**
- Displays a **10×10 seat map** (rows A–J, columns 1–10) using Buttons
- Seat states are color-coded:
  - 🟥 **Red** – already assigned to another booking; cannot be selected
  - 🟦 **Blue** – currently selected for this booking
  - ⬜ **White** – available; can be selected
- A maximum of **N seats** may be selected (N = ticket quantity in the booking); a warning is shown if exceeded
- Already-selected seats can be **deselected**
- Click **[Save]** to write the seat assignments to the `seat_assignments` table
- Displays the list of seats already assigned to the selected booking

---

## Database Design

```
performances
├── performance_id   SERIAL PK
├── play_name        VARCHAR(200)
├── start_time       TIMESTAMP
├── duration_minutes INT
└── created_at       TIMESTAMP

bookings
├── booking_id       SERIAL PK
├── performance_id   INT FK → performances
├── customer_name    VARCHAR(200)
├── seat_type        VARCHAR(50)
├── ticket_quantity  INT
├── total_price      NUMERIC(10,2)
└── created_at       TIMESTAMP

seat_assignments
├── seat_assignment_id  SERIAL PK
├── booking_id          INT FK → bookings
├── performance_id      INT FK → performances
├── seat_row            CHAR(1)       -- A–J
└── seat_number         INT           -- 1–10
     UNIQUE (performance_id, seat_row, seat_number)
```

**Constraint:** The combination `(performance_id, seat_row, seat_number)` is unique, preventing duplicate seat assignments across different bookings for the same performance.

---

## System Requirements

| Component | Version |
|-----------|---------|
| Windows | 10 / 11 |
| .NET Framework | 4.7.2+ |
| Visual Studio | 2019 / 2022 (with VB.NET WinForms workload) |
| PostgreSQL | 14+ (or via Docker) |
| Docker Desktop *(optional)* | 20+ |

### NuGet Package

- `Npgsql` 6.0.13 — .NET data provider for PostgreSQL

---

## How to Run

### Step 1 – Start PostgreSQL

**Option A – Using Docker (recommended):**

```bash
cd TheaterTicketSystem
docker-compose up -d
```

Docker will automatically:
- Create a PostgreSQL 16 container with database `theater_db`
- Execute `script/init.sql` to create tables and seed sample data
- Expose port `5432` on the host machine

Verify the container is healthy:

```bash
docker-compose ps
# theater_postgres   Up (healthy)
```

**Option B – Using a local PostgreSQL installation:**

```bash
psql -U postgres
```

```sql
CREATE USER theater_user WITH PASSWORD 'theater_pass';
CREATE DATABASE theater_db OWNER theater_user;
\q
```

```bash
psql -U theater_user -d theater_db -f script/init.sql
```

---

### Step 2 – Open and Run the Application

1. Open `TheaterTicketSystem.slnx` in **Visual Studio**
2. Build the solution: `Ctrl + Shift + B`
3. Press `F5` to run

---

## PostgreSQL Connection

The connection string is defined in `TheaterTicketSystem/DbHelper.vb`:

```vb
Private Shared connString As String =
    "Host=localhost;Port=5432;Username=theater_user;Password=theater_pass;Database=theater_db"
```

To change the connection parameters (host, port, credentials, or database name), edit the `connString` value in `DbHelper.vb` and rebuild the application.

| Parameter | Default Value |
|-----------|--------------|
| Host | `localhost` |
| Port | `5432` |
| Username | `theater_user` |
| Password | `theater_pass` |
| Database | `theater_db` |

---

## Screenshots

### Main Form

![Main Form](images/MainForm.png)

---

### Performance Management

![Performance Management](images/PerformanceForm.png)

---

### Ticket Booking

![Booking Form](images/BookingForm.png)

---

### Seat Assignment

![Seat Assignment](images/SeatAssignmentForm.png)

---

## Assumptions & Limitations

- **Fixed 10×10 seat map** (100 seats): rows A–J, columns 1–10. Dynamic row/column configuration is not supported.
- **Seat prices are hard-coded** in the application (Normal: 50k, VIP: 100k, Couple: 120k); there is no price management screen.
- **The connection string** is stored directly in source code (`DbHelper.vb`) rather than in an external configuration file.
- The application runs on **Windows only** (WinForms).
- There is no **user authentication or role management** (login/logout).
- Deleting a performance will cascade-delete all related bookings and seat assignments (`ON DELETE CASCADE`).
- Seat assignments for a booking are written in one operation; to change seats, the existing assignments must be deleted and re-saved.
