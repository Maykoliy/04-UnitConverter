# 04 — Unit Converter

Converts between Celsius/Fahrenheit and kilometers/miles based on a menu choice.

## What you learn here (new)
- **Methods** — your own reusable functions with **parameters** and a **return value**
- **Expression-bodied methods** — the short `=> expression` form
- **`switch` expression** — returns a value directly (different from the `switch` statement in Project 2)
- **The discard `_`** — the catch-all/default case in a switch expression

## How it works
1. The user picks a conversion and enters a value.
2. A `switch` expression calls the matching method and builds the result text.
3. Each formula lives in its own small method, keeping `Main` clean.

## Run it
```bash
dotnet run
```

## Note
On a Turkish system the decimal separator may be a comma (`3,5`). Whole numbers always work.
