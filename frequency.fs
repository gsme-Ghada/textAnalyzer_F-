//module Frequency
module Frequency

open System

/// Counts each word's frequency, sorted by most frequent first (ties alphabetical).
let wordFrequency (words: seq<string>) : seq<string * int> =
    words
    |> Seq.countBy id
    |> Seq.sortBy (fun (word, count) -> -count, word)

/// Returns the top N most used words.
let topN (n: int) (words: seq<string>) : (string * int) list =
    words
    |> wordFrequency
    |> Seq.truncate n
    |> Seq.toList

/// Formats the top N words as text for the GUI result area.
let formatTopN (n: int) (words: seq<string>) : string =
    match topN n words with
    | [] -> "No words to analyze."
    | items ->
        items
        |> List.mapi (fun i (word, count) -> sprintf "%d. %s - %d" (i + 1) word count)
        |> String.concat Environment.NewLine

/// Convenience: raw text in, formatted top N out (uses the shared Tokenizer).
let analyzeFrequency (n: int) (text: string) : string =
    Tokenizer.tokenize text |> formatTopN n


////////////////////////////////////////// how to test?/////////////////////////
//cmd in folder :     
// cd D:\progthree\textAnalyzer_F-
// dotnet fsi

// #load "tokenizer.fs";;
// #load "frequency.fs";;
// Frequency.analyzeFrequency 5 "Hello, hello World! hello world don't";; 
// Frequency.analyzeFrequency 5 "";;   //nothing  
// #quit;;