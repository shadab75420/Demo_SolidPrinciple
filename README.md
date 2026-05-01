# SOLID Principles in C# – Demo Project

## Overview

This project demonstrates the SOLID principles using a C# Console Application. The purpose is to show how these principles help in building clean, maintainable, scalable, and loosely coupled software.

---

## SOLID Principles

### Single Responsibility Principle (SRP)

A class should have only one responsibility.

In this project:

* `UserService` handles user-related operations.
* `EmailService` handles email-related operations.

---

### Open/Closed Principle (OCP)

Software entities should be open for extension but closed for modification.

In this project:

* `Shape` is an abstract class.
* `Circle` and `Rectangle` extend `Shape`.
* `AreaCalculator` works with the base class without modification.

---

### Liskov Substitution Principle (LSP)

Derived classes should be replaceable with base classes without affecting correctness.

In this project:

* `Rectangle` and `Square` both extend `Shape`.
* Both can be used interchangeably without breaking behavior.

---

### Interface Segregation Principle (ISP)

Clients should not be forced to depend on methods they do not use.

In this project:

* `IWorkable` and `IEatable` are separate interfaces.
* `Human` implements both.
* `Robot` implements only `IWorkable`.

---

### Dependency Inversion Principle (DIP)

High-level modules should depend on abstractions, not concrete implementations.

In this project:

* `IDatabase` is an interface.
* `SqlDatabase` implements `IDatabase`.
* `OrderService` depends on `IDatabase` via constructor injection.

---

## Key Concepts Used

* Abstraction (abstract class and interfaces)
* Inheritance (derived classes)
* Polymorphism (method overriding and runtime binding)
* Encapsulation (private fields and methods)
* Dependency Injection (constructor injection)
* Loose Coupling (using interfaces)

---

## How to Run

1. Open the project in Microsoft Visual Studio.
2. Build the solution.
3. Run the program using `Ctrl + F5`.
4. Observe the output for each SOLID principle.

---

## Output Sections

The program demonstrates:

* SRP Demo
* OCP Demo
* LSP Demo
* ISP Demo
* DIP Demo

Each section prints relevant output to the console.

---

## Purpose

This project is designed for:

* Learning SOLID principles
* Academic presentations
* Interview preparation
* Understanding clean code practices
