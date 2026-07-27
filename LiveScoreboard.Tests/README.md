# Live Football World Cup Scoreboard

## Overview

This project is a simple in-memory Live Football World Cup Scoreboard library developed in C# using .NET 8.

The scoreboard supports:

- Starting a new match
- Updating match scores
- Finishing a match
- Displaying a summary of matches in progress

The summary is ordered according to the specification:

1. Total score (highest first)
2. If total scores are equal, the most recently started match appears first.

## Additional Feature

An additional method, `GetHighestScoringMatch()`, has been implemented. It returns the highest-scoring match currently in progress. If multiple matches have the same total score, the most recently started match is returned.

## Design Decisions

- The solution uses an in-memory `List<Match>` to store active matches.
- Interfaces are used to separate the contract from the implementation.
- Validation is included to prevent invalid match creation and score updates.
- Match data is encapsulated within the `Match` model, with scores updated through a dedicated method.

## Assumptions

- A team cannot participate in more than one match at the same time.
- Team names are compared without case sensitivity.
- Scores cannot be negative.
- Finishing a match removes it from the scoreboard.
- If a requested match does not exist, an exception is thrown.

## Running the Project

Restore packages:

```bash
dotnet restore
```

Build the solution:

```bash
dotnet build
```

Run the tests:

```bash
dotnet test
```

## Project Structure

```
LiveScoreboard
│
├── Models
├── Interfaces
├── Services
└── LiveScoreboard.Tests
```

## Testing

The solution includes unit tests covering:

- Starting a match
- Invalid team validation
- Duplicate matches
- Score updates
- Finishing matches
- Summary ordering
- Highest scoring match retrieval

All tests pass successfully.