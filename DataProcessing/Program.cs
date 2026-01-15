using DataProcessing;
using Microsoft.ML;
using static TorchSharp.torch.nn;

var sentiment = new ReviewSentiment(Path.Combine(
                Environment.CurrentDirectory,
                "Data",
                "amazon_cells_labelled.txt"),
                false);


while (true)
{
    Console.WriteLine("What is the review?");
    string input = Console.ReadLine();

    var sampleStatement = new ReviewInput() { Review = input };

    var prediction = sentiment.Predict(sampleStatement);

    Console.WriteLine($"The algorithim came up with a label of {prediction.Prediction}.");
    Console.WriteLine($"The algorithim came up with a score of {prediction.Score}.");
    Console.WriteLine($"The algorithim came up with a probabilty of {prediction.Probability}.");
    Console.ReadLine();
}
