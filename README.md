# Text Analyzer (F#)

A desktop application built with **F#** and **Windows Forms** that analyzes text and shows useful statistics about it. Developed as part of the PL-3 course project.

## Features

- **Input:** type or paste text directly in the GUI, or load a `.txt` file.
- **Counting:** number of words, sentences, and paragraphs.
- **Word frequency:** frequency of every word, plus the most frequently used words.
- **Readability:** average sentence length.

## Project Structure

| File | Responsibility |
|---|---|
| `tokenizer.fs` | Splits text into clean lowercase words (removes punctuation) |
| `text_input.fs` | Loads text from `.txt` files using `System.IO` |
| `counting.fs` | Counts words, sentences, and paragraphs |
| `frequency.fs` | Word frequency and top-N words |
| `readability.fs` | Average sentence length |
| `gui.fs` | Windows Forms interface |
| `Program.fs` | Entry point, connects the functions to the GUI |
| `tests.fsx` | Tests for the analysis logic |

> File order in `textAnalyzer_F-.fsproj` matters: `tokenizer.fs` comes first, and `gui.fs` and `Program.fs` come last.

## Requirements

- Windows (the GUI uses Windows Forms)
- [.NET SDK 11.0](https://dotnet.microsoft.com/download) (the project targets `net11.0-windows`)

Check your version with `dotnet --version` (it should start with `11.`).

## How to Run

```
git clone https://github.com/gsme-Ghada/textAnalyzer_F-.git
cd textAnalyzer_F-
dotnet build
dotnet run
```

## How to Use

1. Type or paste text in the **Text** box, or click **Load .txt File** to open a text file.
2. Click **Analyze**.
3. The **Statistics** panel shows the number of words, sentences, paragraphs, and the average sentence length with a level: Easy (12 words or fewer), Medium (up to 20), Hard (more than 20).
4. The **Most Frequent Words** panel shows the top words. Change **Top words** to show more or fewer.
5. **Clear** empties the text and the results.

Empty text, empty files, and non-`.txt` files show a clear error message instead of crashing.

## Tests

The analysis logic (tokenizer, counting, frequency, readability) has tests with English, Arabic, empty text, and multiple paragraphs:

```
dotnet fsi tests.fsx
```

The script prints `PASS`/`FAIL` for each case and ends with `All tests passed.`

The tests do not need the GUI, so they also run on macOS and Linux.

## Known Limitations

- Sentences are detected by their ending punctuation (`.` `!` `?` `؟` `…`), so decimal numbers like `3.14` and abbreviations like `Dr.` are counted as sentence endings.
- Words are split on any character that is not a letter, digit, or apostrophe, so `well-known` counts as two words.
- Common words such as "the" are not filtered out of the most-frequent-words list.

## Functional Programming Concepts Used

- Immutable data
- First-class functions
- Pattern matching
- Sequences (`Seq.countBy`, `Seq.sortBy`, `Seq.truncate`, `Seq.fold`, ...)

## Team

| Member | Part |
|---|---|
| abdelrahman adel | GUI (`gui.fs`) |
| abdallah  | Text input (`text_input.fs`) |
| shahd | Counting (`counting.fs`) |
| ghada | Tokenizer (`tokenizer.fs`) |
| sama | Word frequency (`frequency.fs`) |
| fatma | Readability (`readability.fs`) |
| abdelrahman magdy | Integration, testing, and docs (`Program.fs`, `README.md`) |

## Git Workflow

- Each member works on their own branch (e.g. `feature/frequency`).
- Make small, regular commits.
- Open a Pull Request and merge into `main`.
