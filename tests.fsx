// Logic tests for the analysis modules (no GUI needed).
// Run from the project folder:  dotnet fsi tests.fsx

#load "tokenizer.fs" "counting.fs" "frequency.fs" "readability.fs"

let mutable failures = 0

let check name expected actual =
    if expected = actual then
        printfn "PASS  %s" name
    else
        failures <- failures + 1
        printfn "FAIL  %s\n      expected: %A\n      actual:   %A" name expected actual

// ----- Empty text -----
check "empty: tokens" [] (Tokenizer.tokenize "")
check "empty: counts" { Counting.WordCount = 0; Counting.SentenceCount = 0; Counting.ParagraphCount = 0 } (Counting.analyzeCounts "")
check "empty: frequency" "No words to analyze." (Frequency.analyzeFrequency 5 "")
check "empty: readability" "Average sentence length: 0.00 words (No text)" (Readability.formatReadability "")
check "whitespace only: counts" { Counting.WordCount = 0; Counting.SentenceCount = 0; Counting.ParagraphCount = 0 } (Counting.analyzeCounts "   \n\n  ")

// ----- English -----
let english = "Hello, World! Hello again.\nDon't stop?!\n\nNew paragraph here..."
check "english: tokens" [ "hello"; "world"; "hello"; "again"; "don't"; "stop"; "new"; "paragraph"; "here" ] (Tokenizer.tokenize english)
check "english: counts" { Counting.WordCount = 9; Counting.SentenceCount = 4; Counting.ParagraphCount = 2 } (Counting.analyzeCounts english)
check "english: top 2" [ ("hello", 2); ("again", 1) ] (Frequency.topN 2 (Tokenizer.tokenize english))
check "english: average" 2.25 (Readability.averageSentenceLength english)

// ----- Arabic (with tashkeel and Arabic question mark) -----
let arabic = "مَرْحَبًا بالعالم. مرحبا مرة أخرى؟\n\nفقرة جديدة"
check "arabic: tokens" [ "مرحبا"; "بالعالم"; "مرحبا"; "مرة"; "أخرى"; "فقرة"; "جديدة" ] (Tokenizer.tokenize arabic)
check "arabic: counts" { Counting.WordCount = 7; Counting.SentenceCount = 3; Counting.ParagraphCount = 2 } (Counting.analyzeCounts arabic)
check "arabic: top word" [ ("مرحبا", 2) ] (Frequency.topN 1 (Tokenizer.tokenize arabic))

// ----- Many paragraphs, Windows line endings -----
let paragraphs = "One.\r\n\r\nTwo.\r\n\r\n\r\nThree.\r\nStill three."
check "paragraphs: count" 3 (Counting.countParagraphs paragraphs)
check "paragraphs: sentences" 4 (Counting.countSentences paragraphs)

// ----- Readability levels -----
check "level easy" "Easy" (Readability.readabilityLevel 8.0)
check "level medium" "Medium" (Readability.readabilityLevel 15.0)
check "level hard" "Hard" (Readability.readabilityLevel 25.0)

printfn "\n%s" (if failures = 0 then "All tests passed." else sprintf "%d test(s) failed." failures)
exit (if failures = 0 then 0 else 1)
