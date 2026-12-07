module TextInput

open System

/// Represents the source of text provided to the analyzer.
type InputSource =
    | DirectInput of text: string
    | FileInput of filePath: string

/// Holds metadata and validated content for a loaded .txt file.
type LoadedFile =
    {
        FilePath: string
        FileName: string
        Content: string
    }

/// Returns true when the text contains at least one non-whitespace character.
let hasMeaningfulText (text: string) : bool =
    match text with
    | null
    | "" -> false
    | value -> value |> Seq.exists (fun c -> not (Char.IsWhiteSpace c))

/// Normalizes line endings to '\n' and strips any leading BOM using F# sequences.
let normalizeText (text: string) : string =
    match text with
    | null
    | "" -> ""
    | value ->
        value.TrimStart('\uFEFF').Split([| "\r\n"; "\r"; "\n" |], StringSplitOptions.None)
        |> Seq.ofArray
        |> String.concat "\n"

/// Validates text content and returns either normalized text or an error message.
let private validateContent (emptyMessage: string) (text: string) : Result<string, string> =
    match hasMeaningfulText text with
    | false -> Error emptyMessage
    | true -> Ok(normalizeText text)

/// Validates text entered or pasted directly in the GUI.
let validateDirectInput (text: string) : Result<string, string> =
    validateContent "Please enter some text or load a .txt file." text
