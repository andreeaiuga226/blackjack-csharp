# Object-Oriented Blackjack (C#) ♠️

A modular Blackjack game developed in C# using Visual Studio 2022.
This project was designed specifically to demonstrate Object-Oriented Programming (OOP) principles, moving away from procedural code to a structured class-based architecture.

 🏗 Architecture & Class Structure

The core of the application is built around four main classes that interact to manage the game state:

1.  `Carte` (Card)**
    * Represents the atomic unit of the game.
    * Encapsulates properties for the Suit (Simbol) and Value (Numar).

2.  `GrupCarti` (CardGroup)**
    * A base class acting as a container for collections of cards.
    * Implements methods for adding/removing cards, adhering to the **DRY (Don't Repeat Yourself)** principle.

3.  `Pachet` (Deck)**
    * *Inherits from `GrupCarti`.*
    * Responsible for generating the full 52-card deck.
    * Includes a custom shuffling algorithm (randomization logic).

4.  `Mana` (Hand)**
    * *Inherits from `GrupCarti`.*
    * Represents the cards held by a player or the dealer.
    * Contains specific logic for calculating the score dynamically (handling the Ace value as 1 or 11).

###  How It Works
* The game initializes a `Pachet`, shuffles it, and deals cards to instances of `Mana` (Player and Dealer).
* The game loop handles user input for "Hit" or "Stand".
* Win/Loss logic compares the final scores calculated by the `Mana` class.

 Built With
* **Language:** C#
* **IDE:** Visual Studio 2022
* **Framework:** .NET
* **Concepts:** Inheritance, Encapsulation, Polymorphism.
