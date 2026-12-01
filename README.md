# PLP-Tycoon

A browser version of the card game **Tycoon**, written in C# with Blazor WebAssembly.
You play against three bots. The goal is to get rid of your cards first.

## Gameplay

**Cards:** standard 52-card deck, 13 cards per player.
Strength from lowest to highest: 3, 4, 5, 6, 7, 8, 9, 10, J, Q, K, A, 2. Suits (Hearts, Diamonds, Spades, Clubs) don't matter.

**A turn**
- In round 1, the player holding the 3♦ starts. In later rounds, the previous Beggar starts.
- The leading player plays 1–4 cards of the same rank (single, pair, triple or four of a kind).
- The next players must play the **same number** of cards with a **higher rank**, or pass.
- When everyone else has passed, the pile is cleared and the last player to play leads again.
- **Revolution:** playing four of a kind reverses card strength (3 becomes strongest, 2 weakest) until the end of the round or until another revolution.

**Titles and points**
The order in which players get rid of their cards decides their title:

| Title  | Points |
|--------|--------|
| Tycoon | 3      |
| Rich   | 2      |
| Poor   | 1      |
| Beggar | 0      |

**Card exchange** (before rounds 2 and 3)
- The Beggar gives their 2 best cards to the Tycoon, who gives back 2 cards of their choice.
- The Poor gives their best card to the Rich, who gives back 1 card of their choice.

**Bankruptcy:** if the Tycoon doesn't finish first in the next round, they immediately drop out and become the Beggar.

After 3 rounds, the player with the most points wins. On a tie, the better title in the last round wins.

## Requirements

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

## Getting started

```bash
git clone https://github.com/<your-username>/PLP-Tycoon.git
cd PLP-Tycoon
```

### Run the game

```bash
dotnet run --project src/Tycoon.Web
```

Open the URL shown in the terminal (e.g. `http://localhost:5000`) and go to `/game`.

### Run the tests

```bash
dotnet test
```

## Project structure

```
src/
  Tycoon.Core/      game logic, no UI
    Domain/         cards, deck, hand, plays, titles
    Rules/          move validation, move generation, scoring, card order
    Players/        player interface, bot strategy, bot and human players
    Game/           rounds, card exchange, full game engine, game state
  Tycoon.Web/       Blazor WebAssembly frontend (Pages/Game.razor)
tests/
  Tycoon.Tests/     xUnit tests for every part of Tycoon.Core,
                    including stress tests that simulate hundreds of bot-only games
```

The game logic doesn't depend on the UI, so it can be tested without a browser.

## License

MIT, see [LICENSE](LICENSE).
