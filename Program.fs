module Program

open System
open System.Windows.Forms
open Gui

/// Runs every analysis module on the text and shows the results.
let private showResults (ui: MainWindow) (text: string) =
    let counts = Counting.analyzeCounts text
    ui.WordsLabel.Text <- sprintf "Words: %d" counts.WordCount
    ui.SentencesLabel.Text <- sprintf "Sentences: %d" counts.SentenceCount
    ui.ParagraphsLabel.Text <- sprintf "Paragraphs: %d" counts.ParagraphCount
    ui.ReadabilityLabel.Text <- Readability.formatReadability text
    ui.TopWordsBox.Text <- Frequency.analyzeFrequency (int ui.TopNInput.Value) text

let private showError (message: string) =
    MessageBox.Show(message, "Text Analyzer", MessageBoxButtons.OK, MessageBoxIcon.Warning) |> ignore

let private resetResults (ui: MainWindow) =
    ui.WordsLabel.Text <- "Words: -"
    ui.SentencesLabel.Text <- "Sentences: -"
    ui.ParagraphsLabel.Text <- "Paragraphs: -"
    ui.ReadabilityLabel.Text <- "Average sentence length: -"
    ui.TopWordsBox.Text <- ""

let private analyze (ui: MainWindow) =
    match TextInput.validateDirectInput ui.InputBox.Text with
    | Ok text ->
        showResults ui text
        ui.StatusLabel.Text <- "Analysis complete."
    | Error message -> showError message

let private loadFile (ui: MainWindow) =
    match TextInput.browseAndLoadFile () with
    | Ok None -> () // dialog cancelled
    | Ok(Some file) ->
        // TextInput normalizes line endings to "\n", but a WinForms TextBox needs "\r\n" to show line breaks.
        ui.InputBox.Text <- file.Content.Replace("\n", Environment.NewLine)
        showResults ui file.Content
        ui.StatusLabel.Text <- sprintf "Loaded: %s" file.FileName
    | Error message -> showError message

let private clear (ui: MainWindow) =
    ui.InputBox.Clear()
    resetResults ui
    ui.StatusLabel.Text <- "Cleared."

[<EntryPoint>]
[<STAThread>]
let main argv =
    Application.EnableVisualStyles()
    Application.SetCompatibleTextRenderingDefault false

    let ui = createMainWindow ()
    ui.AnalyzeButton.Click.Add(fun _ -> analyze ui)
    ui.LoadButton.Click.Add(fun _ -> loadFile ui)
    ui.ClearButton.Click.Add(fun _ -> clear ui)
    // Re-run the analysis when Top N changes, if there is already text.
    ui.TopNInput.ValueChanged.Add(fun _ ->
        if TextInput.hasMeaningfulText ui.InputBox.Text then analyze ui)

    Application.Run ui.Form
    0
