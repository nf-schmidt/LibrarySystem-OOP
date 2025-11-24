# C# OOP Library System Exercise

This project is a C# console application designed to practice core Object-Oriented Programming (OOP) concepts.

## The Challenge
Starting with a pre-written `Program.cs` file (the client code), the goal was to architect a class hierarchy that would make the code run correctly without modifying the `Main` logic.

### Requirements
The system needed to model a Library with the following features:
1.  **Base Class (`LibraryItem`):** A generic item with a Title and Year.
2.  **Derived Classes:** Specific implementations for `Book` and `AudioBook`.
3.  **Automatic ID Generation:** Every item needed a unique ID starting at 5000, automatically assigned upon creation.
4.  **Global Tracking:** The system needed to track the total number of items instantiated.
5.  **Polymorphism:** A `CalculateLateFee` method that behaves differently depending on the object type (Books = $0.25/day, Audiobooks = $1.00/day).
