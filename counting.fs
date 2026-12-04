module Counting

open System

/// The basic counting results for a text document.
type CountResult =
    {
        WordCount: int
        SentenceCount: int
        ParagraphCount: int
    }

/// Returns true when a character can end a sentence.
/// Supports common English and Arabic sentence-ending punctuation.
let private isSentenceTerminator (character: char) : bool =
    match character with
    | '.' | '!' | '?' | '\u061F' | '\u2026' -> true // . ! ? ؟ …
    | _ -> false

/// Counts sentences using a sequence and pattern matching.
///
/// A run of terminators such as "?!", "..." or "!!" is treated as
/// one sentence ending. Any remaining non-empty text at the end is
/// counted as a sentence even if it has no final punctuation.
let countSentences (text: string) : int =
    match text with
    | null
    | "" -> 0
    | _ ->
        let sentenceCount, hasSentenceContent =
            text
            |> Seq.fold (fun (count, hasContent) character ->
                match character with
                | c when isSentenceTerminator c ->
                    if hasContent then (count + 1, false)
                    else (count, false)
                | c when Char.IsWhiteSpace c -> (count, hasContent)
                | _ -> (count, true)
            ) (0, false)

        match hasSentenceContent with
        | true -> sentenceCount + 1
        | false -> sentenceCount

/// Counts paragraphs. A paragraph is a consecutive group of non-empty
/// lines; one or more blank/whitespace-only lines separate paragraphs.
let countParagraphs (text: string) : int =
    match text with
    | null
    | "" -> 0
    | _ ->
        let lines =
            text.Split(
                [| "\r\n"; "\n"; "\r" |],
                StringSplitOptions.None
            )

        let paragraphCount, isInsideParagraph =
            lines
            |> Seq.fold (fun (count, inside) line ->
                match String.IsNullOrWhiteSpace line with
                | true -> (count, false)
                | false ->
                    match inside with
                    | true -> (count, true)
                    | false -> (count + 1, true)
            ) (0, false)

        paragraphCount

/// Counts words using the shared Tokenizer module so that counting and
/// word-frequency analysis follow exactly the same word rules.
let countWords (text: string) : int =
    match text with
    | null
    | "" -> 0
    | _ -> Tokenizer.tokenize text |> Seq.length

/// Calculates all three basic counts in one call.
let analyzeCounts (text: string) : CountResult =
    {
        WordCount = countWords text
        SentenceCount = countSentences text
        ParagraphCount = countParagraphs text
    }
