using DataProcessing;
using Microsoft.ML;
using Microsoft.VisualBasic.FileIO;
using System.Runtime.InteropServices;

var inputPath = Path.Combine(
    Directory.GetCurrentDirectory(),
    "Data",
    "dataset.csv"
    );


var outputPath = Path.Combine(
    Directory.GetCurrentDirectory(),
    "Data",
    "Fixed");

using (TextFieldParser parser = new TextFieldParser(inputPath))
{
    parser.TextFieldType = FieldType.Delimited;
    parser.SetDelimiters(",");
    int fileCount = 1;
    int lineCount = 0;

    while (!parser.EndOfData)
    {
        lineCount++;
        //Processing row
        string[] fields = parser.ReadFields();

        if (lineCount % 100000 == 0)
        {
            fileCount++;
        }

        foreach (string field in fields)
        {
            // do process
        }
    }
}

// while processing lines
// create new file

// while we have processed less than 100,000 lines
// pull the next line from the document
// check its validity
// if valid, increment our line count
// put into a file




//var sentiment = new ReviewSentiment<SteamInput, ReviewOutput>(Path.Combine(
//                Environment.CurrentDirectory,
//                "Data",
//                "dataset.csv"),
//                true,
//                "review_text");


//while (true)
//{
//    Console.WriteLine("What is the review?");
//    string input = Console.ReadLine();

//    var sampleStatement = new SteamInput() { review_text = input };

//    var prediction = sentiment.Predict(sampleStatement);

//    Console.WriteLine($"The algorithim came up with a label of {prediction.Prediction}.");
//    Console.WriteLine($"The algorithim came up with a score of {prediction.Score}.");
//    Console.WriteLine($"The algorithim came up with a probabilty of {prediction.Probability}.");
//    Console.ReadLine();
//}
