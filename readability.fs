module Readability


let averageSentenceLength (text: string) : float =
    match Counting.countSentences text with
    | 0 -> 0.0
    | sentences -> float (Counting.countWords text) / float sentences

let readabilityLevel (average: float) : string =
    match average with
    | a when a = 0.0 -> "No text"
    | a when a <= 12.0 -> "Easy"
    | a when a <= 20.0 -> "Medium"
    | _ -> "Hard"

let formatReadability (text: string) : string =
    let average = averageSentenceLength text
    sprintf "Average sentence length: %.2f words (%s)" average (readabilityLevel average)