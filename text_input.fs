module TextInput

open System
open System.IO
open System.Windows.Forms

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

/// Maps file-reading exceptions to clear user-facing error messages.
let private formatFileReadError (ex: exn) : string =
    match ex with
    | :? UnauthorizedAccessException -> "Permission denied while trying to read the file."
    | :? PathTooLongException -> "The selected file path is too long."
    | :? IOException as ioEx -> sprintf "Unable to read the file: %s" ioEx.Message
    | other -> sprintf "Unexpected error while reading the file: %s" other.Message

/// Validates loaded file text, treating empty or whitespace-only files as an error.
let private validateLoadedFileContent (content: string) : Result<string, string> =
    validateContent "The selected .txt file is empty." content

/// Validates that a file path points to an existing .txt file.
let validateTxtFilePath (filePath: string) : Result<string, string> =
    match String.IsNullOrWhiteSpace filePath with
    | true -> Error "No file path was provided."
    | false ->
        match File.Exists filePath with
        | false -> Error(sprintf "File not found: %s" filePath)
        | true ->
            match Path.GetExtension(filePath).ToLowerInvariant() with
            | ".txt" -> Ok filePath
            | "" -> Error "Invalid file type. Please select a .txt file."
            | ext -> Error(sprintf "Unsupported file type '%s'. Only .txt files are supported." ext)

/// Loads and validates text from a .txt file using System.IO.File.ReadAllText.
let loadTextFromFile (filePath: string) : Result<string, string> =
    match validateTxtFilePath filePath with
    | Error err -> Error err
    | Ok validPath ->
        try
            File.ReadAllText(validPath) |> validateLoadedFileContent
        with ex ->
            Error(formatFileReadError ex)

/// Asynchronously loads and validates text from a .txt file.
let loadTextFromFileAsync (filePath: string) : Async<Result<string, string>> =
    async {
        match validateTxtFilePath filePath with
        | Error err -> return Error err
        | Ok validPath ->
            try
                let! content = File.ReadAllTextAsync(validPath) |> Async.AwaitTask
                return validateLoadedFileContent content
            with ex ->
                return Error(formatFileReadError ex)
    }

/// Opens a Windows Forms file picker filtered to .txt files.
/// Returns Some filePath when confirmed, or None when cancelled.
let selectTxtFile () : string option =
    use dialog = new OpenFileDialog()
    dialog.Title <- "Select a Text File"
    dialog.Filter <- "Text files (*.txt)|*.txt|All files (*.*)|*.*"
    dialog.FilterIndex <- 1
    dialog.CheckFileExists <- true
    dialog.Multiselect <- false

    match dialog.ShowDialog() with
    | DialogResult.OK -> Some dialog.FileName
    | _ -> None

/// Lets the user choose a .txt file with OpenFileDialog and loads its validated content.
/// Returns Ok None if the dialog is cancelled, Ok (Some file) on success,
/// or Error message if the file is empty, unsupported, or unreadable.
let browseAndLoadFile () : Result<LoadedFile option, string> =
    match selectTxtFile () with
    | None -> Ok None
    | Some filePath ->
        match loadTextFromFile filePath with
        | Error err -> Error err
        | Ok content ->
            Ok(
                Some
                    {
                        FilePath = filePath
                        FileName = Path.GetFileName filePath
                        Content = content
                    }
            )

/// Loads and validates text from either direct GUI input or a .txt file path.
let getTextFromSource (source: InputSource) : Result<string, string> =
    match source with
    | DirectInput text -> validateDirectInput text
    | FileInput filePath -> loadTextFromFile filePath
