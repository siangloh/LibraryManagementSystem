# Library Management System

## Overview

The **Library Management System** is a desktop application built using **WPF (Windows Presentation Foundation)**, **C#**, and the **MVVM pattern**. It is designed to help librarians manage books, users, and borrowing records efficiently. The application supports features like book management, borrowing/returning books, and displaying information in a modern, card-style UI.

---

## Features

* **Book Management**

  * Add, edit, and delete books
  * Display books in a card-style interface with cover images
* **User Management**

  * Register and manage library users
  * Track borrowed books
* **Borrowing Records**

  * Record borrowing and returning events
  * Check if a user has unreturned books
* **Secure Login**

  * Password stored securely
  * Session timeout with inactivity warning
* **Modern UI**

  * Card-based display for books
  * Supports displaying book cover images
  * Responsive layout using WrapPanel

---

## Architecture

The application is structured following **MVVM (Model-View-ViewModel)** principles:

* **Model**

  * Contains data structures like `Book`, `BookImage`, `User`, `BorrowRecord`
  * Handles data persistence
* **ViewModel**

  * Handles application logic
  * Combines models for UI (e.g., `BookCardModel`)
  * Provides commands for UI actions
* **View**

  * XAML user interfaces
  * Uses `ItemsControl`, `ListBox`, or `DataGrid` to display data
  * Data binding connects Views to ViewModels

---

## Technology Stack

* **Language:** C#
* **UI Framework:** WPF
* **Architecture:** MVVM
* **Database:** (Your DB, e.g., SQL Server / SQLite / EF Core)
* **Tools:** Visual Studio, XAML, .NET Framework/.NET Core

---

## Installation

1. Clone the repository:

```bash
git clone https://github.com/yourusername/library-management-system.git
```

2. Open the solution file (`LibraryManagementSystem.sln`) in Visual Studio.
3. Restore NuGet packages if required.
4. Build the project and run.

---

## Usage

1. Launch the application.
2. Log in using your credentials.
3. Navigate to:

   * **Books** to add, edit, or delete books.
   * **Users** to manage library users.
   * **Borrowing Records** to track borrowed and returned books.
4. Upload book cover images for a richer card-style display.
5. Use the **Details** buttons on book cards to view more information.

---

## Future Enhancements

* Batch upload book covers
* Email notifications for overdue books
* Search and filter books by category or author
* Support multiple users with different roles (admin, librarian, member)
