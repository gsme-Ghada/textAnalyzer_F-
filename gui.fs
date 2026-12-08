module Gui

open System.Drawing
open System.Windows.Forms

/// All the controls Program.fs needs to wire up. Layout only, no logic here.
type MainWindow =
    {
        Form: Form
        InputBox: TextBox
        LoadButton: Button
        AnalyzeButton: Button
        ClearButton: Button
        TopNInput: NumericUpDown
        StatusLabel: Label
        WordsLabel: Label
        SentencesLabel: Label
        ParagraphsLabel: Label
        ReadabilityLabel: Label
        TopWordsBox: TextBox
    }

let private makeButton (text: string) =
    new Button(Text = text, AutoSize = true, Margin = Padding(0, 0, 8, 0))

let private makeResultLabel (text: string) =
    new Label(Text = text, AutoSize = true, Margin = Padding(0, 4, 0, 4))

/// Builds the main window: input area on the left, results on the right.
let createMainWindow () : MainWindow =
    let font = new Font("Segoe UI", 10.0f)

    let form =
        new Form(
            Text = "Text Analyzer",
            Width = 1000,
            Height = 650,
            MinimumSize = Size(800, 500),
            StartPosition = FormStartPosition.CenterScreen,
            Font = font
        )

    // ----- Input side -----
    let inputBox =
        new TextBox(
            Multiline = true,
            ScrollBars = ScrollBars.Vertical,
            AcceptsReturn = true,
            AcceptsTab = true,
            Dock = DockStyle.Fill
        )

    let loadButton = makeButton "Load .txt File"
    let analyzeButton = makeButton "Analyze"
    let clearButton = makeButton "Clear"
    let topNLabel = new Label(Text = "Top words:", AutoSize = true, Margin = Padding(8, 6, 4, 0))
    let topNInput = new NumericUpDown(Minimum = 1m, Maximum = 100m, Value = 10m, Width = 60)

    let buttons = new FlowLayoutPanel(Dock = DockStyle.Top, AutoSize = true, Padding = Padding(0, 0, 0, 8))
    buttons.Controls.AddRange([| loadButton :> Control; analyzeButton; clearButton; topNLabel; topNInput |])

    let statusLabel =
        new Label(
            Text = "Type or paste text, or load a .txt file, then press Analyze.",
            Dock = DockStyle.Bottom,
            AutoSize = true,
            ForeColor = Color.DimGray,
            Padding = Padding(0, 6, 0, 0)
        )

    let inputGroup = new GroupBox(Text = "Text", Dock = DockStyle.Fill, Padding = Padding(10))
    // Fill control must be added first so docked Top/Bottom controls take their space before it.
    inputGroup.Controls.AddRange([| inputBox :> Control; buttons; statusLabel |])

    // ----- Results side -----
    let wordsLabel = makeResultLabel "Words: -"
    let sentencesLabel = makeResultLabel "Sentences: -"
    let paragraphsLabel = makeResultLabel "Paragraphs: -"
    let readabilityLabel = makeResultLabel "Average sentence length: -"

    let stats =
        new FlowLayoutPanel(
            Dock = DockStyle.Top,
            FlowDirection = FlowDirection.TopDown,
            AutoSize = true,
            WrapContents = false
        )

    stats.Controls.AddRange([| wordsLabel :> Control; sentencesLabel; paragraphsLabel; readabilityLabel |])

    let statsGroup = new GroupBox(Text = "Statistics", Dock = DockStyle.Top, AutoSize = true, Padding = Padding(10))
    statsGroup.Controls.Add stats

    let topWordsBox =
        new TextBox(
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            Dock = DockStyle.Fill,
            Font = new Font("Consolas", 10.0f)
        )

    let topWordsGroup = new GroupBox(Text = "Most Frequent Words", Dock = DockStyle.Fill, Padding = Padding(10))
    topWordsGroup.Controls.Add topWordsBox

    let resultsPanel = new Panel(Dock = DockStyle.Fill)
    resultsPanel.Controls.AddRange([| topWordsGroup :> Control; statsGroup |])

    // ----- Two columns: 60% input, 40% results -----
    let layout = new TableLayoutPanel(Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Padding = Padding(10))
    layout.ColumnStyles.Add(ColumnStyle(SizeType.Percent, 60.0f)) |> ignore
    layout.ColumnStyles.Add(ColumnStyle(SizeType.Percent, 40.0f)) |> ignore
    layout.Controls.Add(inputGroup, 0, 0)
    layout.Controls.Add(resultsPanel, 1, 0)
    form.Controls.Add layout

    {
        Form = form
        InputBox = inputBox
        LoadButton = loadButton
        AnalyzeButton = analyzeButton
        ClearButton = clearButton
        TopNInput = topNInput
        StatusLabel = statusLabel
        WordsLabel = wordsLabel
        SentencesLabel = sentencesLabel
        ParagraphsLabel = paragraphsLabel
        ReadabilityLabel = readabilityLabel
        TopWordsBox = topWordsBox
    }
