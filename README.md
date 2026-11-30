
# Skills International – Student Management System

A desktop-based Student Management System developed using C# Windows Forms and Microsoft SQL Server as an academic project for the Programming with C# module.

## Project Overview

The Skills International Student Management System is designed to manage student information and registration records for Skills International School.

The application provides a user-friendly graphical interface that allows authorized users to register students, manage existing records, view student details, and monitor student statistics.

## Technologies Used

- **Programming Language:** C#
- **Framework:** .NET Framework 4.7.2
- **User Interface:** Windows Forms
- **Database:** Microsoft SQL Server
- **Database Management Tool:** SQL Server Management Studio (SSMS)
- **Development Environment:** Visual Studio 2022

## Main Features

### 1. User Login
- Provides a login interface for system access.
- Validates user credentials against the login database.
- Includes input validation and login controls.

### 2. Dashboard
- Provides a central navigation interface.
- Allows users to access the main application modules.
- Includes logout and exit options.

### 3. Student Registration
- Register new student details.
- View and retrieve existing student information.
- Update student records.
- Delete student records with confirmation.

### 4. Student List
- Displays registered student records in a DataGridView.
- Allows users to view all students.
- Provides filtering options to view male and female students separately.

### 5. Student Statistics
- Displays the total number of registered students.
- Shows the number of male students.
- Shows the number of female students.

## Database Structure

The application uses Microsoft SQL Server for storing and managing information.

The main database tables include:

| Table | Description |
|---|---|
| `Login_Table` | Stores login information used by the application. |
| `Registration_Table` | Stores student registration details. |

Student registration information includes:

- Registration Number
- First Name and Last Name
- Date of Birth
- Gender
- Address
- Email
- Mobile and Home Phone Numbers
- Parent Name
- NIC
- Contact Number

## Application Screenshots

Screenshots of the application will be added below.

<!-- Add your actual screenshots here -->

### Welcome Screen
<!-- ![Welcome Screen](Screenshots/welcome.png) -->

### Login Screen
<!-- ![Login Screen](Screenshots/login.png) -->

### Dashboard
<!-- ![Dashboard](Screenshots/dashboard.png) -->

### Student Registration
<!-- ![Student Registration](Screenshots/registration.png) -->

### Student List
<!-- ![Student List](Screenshots/student-list.png) -->

### Statistics
<!-- ![Statistics](Screenshots/statistics.png) -->

## Project Structure

The repository contains the C# source code, Windows Forms components, application configuration, and related database files.

Key source files include:

- `Program.cs` – Application entry point.
- `welcome.cs` – Welcome screen.
- `Login.cs` – Login functionality.
- `Dashboard.cs` – Main application dashboard.
- `Registration.cs` – Student registration and record management.
- `StudentsLists.cs` – Student records display and filtering.
- `Statistics.cs` – Student statistics.

## Running the Project

This is a Windows Forms desktop application and requires a compatible Windows development/runtime environment.

To build and run the project, the following software and configuration are required:

1. Visual Studio 2022 with the .NET Framework 4.7.2 targeting tools.
2. Microsoft SQL Server or a compatible SQL Server instance.
3. SQL Server database setup using the project's database schema.
4. A valid database connection configuration.

Open the solution file in Visual Studio, configure the database connection, and build the project.

**Note:** The application was originally developed using Visual Studio 2022 and SQL Server. It has not yet been re-tested in the current development environment. Database configuration may need to be adjusted before running it on another computer.

## Project Information

| Detail | Description |
|---|---|
| Project Name | Skills International Student Management System |
| Project Type | Desktop Application |
| Academic Module | Programming with C# |
| Qualification | Assured Diploma in Information Technology |
| Institution | ESOFT Metro Campus |
| Submission Date | 08 January 2025 |

## Learning Outcomes

Through this project, I gained practical experience in:

- Developing desktop applications using C#.
- Designing graphical user interfaces with Windows Forms.
- Connecting a C# application to Microsoft SQL Server.
- Performing database operations.
- Implementing CRUD functionality.
- Displaying and filtering database records.
- Generating basic statistics from stored data.

## Project Status

**Completed Academic Project**

Developed as part of the Assured Diploma in Information Technology.

---

Developed by **Wathsala Umasha Indeevari**
