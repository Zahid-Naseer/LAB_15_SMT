# Lab 15 - Observer Design Pattern

Zahid Bin Naseer (25-ST-072), 3rd Semester Software Engineering Technology, Section B
Punjab Tianjin University of Technology, Lahore
Course: Software Modeling Technologies (Lab) - Sir Umar Hayat

## Objective
To implement the Observer design pattern: when a study channel uploads a new lecture, all subscribed students are notified automatically.

## How to Run
1. Open this folder in Visual Studio, or open a terminal in this folder.
2. Run the project:
   ```
   dotnet run
   ```

## Files
- `IObserver.cs` - subscriber interface
- `StudyChannel.cs` - the subject that keeps subscribers and notifies them
- `StudentSubscriber.cs` - a concrete subscriber
- `Program.cs` - subscribes students and uploads lectures

## Expected Output
```
Observer Design Pattern
Ahmed subscribed to SMT Lab Channel.
Fatima subscribed to SMT Lab Channel.
Ali subscribed to SMT Lab Channel.

New lecture uploaded: Sequence Diagrams
Ahmed received notification: Sequence Diagrams
Fatima received notification: Sequence Diagrams
Ali received notification: Sequence Diagrams

Ali unsubscribed from SMT Lab Channel.

New lecture uploaded: Design Patterns
Ahmed received notification: Design Patterns
Fatima received notification: Design Patterns
```
