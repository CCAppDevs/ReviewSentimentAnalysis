using CsvHelper;
using DataProcessing;
using Microsoft.ML;
using Microsoft.VisualBasic.FileIO;
using System.Data;
using System.Formats.Asn1;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Data.SqlClient;
using Microsoft.Data.SqlClient;

var inputPath = Path.Combine(
    Directory.GetCurrentDirectory(),
    "Data",
    "dataset.csv"
    );


var outputPath = Path.Combine(
    Directory.GetCurrentDirectory(),
    "Data",
    "Fixed");


List<SteamModel> records;
using (var reader = new StreamReader(inputPath))
using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
{
    records = csv.GetRecords<SteamModel>().ToList();
}


string connectionString = "Your_SQL_Server_Connection_String";
string destinationTableName = "YourDestinationTable";

// Convert List<DataRecord> to DataTable (a common approach)
DataTable dataTable = new DataTable();
// app_id,app_name,review_text,review_score,review_votes
// Add columns to the DataTable with names matching the SQL table columns
dataTable.Columns.Add("app_id", typeof(int));
dataTable.Columns.Add("app_name", typeof(string));
dataTable.Columns.Add("review_text", typeof(string));
dataTable.Columns.Add("review_score", typeof(int));
dataTable.Columns.Add("review_votes", typeof(int));

foreach (var record in records)
{
    dataTable.Rows.Add(
        record.app_id,
        record.app_name,
        record.review_text,
        record.review_score,
        record.review_votes);
}

// Perform the bulk copy operation
using (SqlConnection connection = new SqlConnection(connectionString))
{
    connection.Open();
    using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection))
    {
        bulkCopy.DestinationTableName = destinationTableName;

        // TODO: Map the columns from the source DataTable to the destination SQL table
        bulkCopy.ColumnMappings.Add("FirstName", "FirstName");
        bulkCopy.ColumnMappings.Add("LastName", "LastName");
        bulkCopy.ColumnMappings.Add("Age", "Age");

        try
        {
            // Write the data to the server
            bulkCopy.WriteToServer(dataTable);
            Console.WriteLine("Data imported successfully!");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
        finally
        {
            // Optional: Set batch size for large imports to manage transactions
            // bulkCopy.BatchSize = 10000;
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
