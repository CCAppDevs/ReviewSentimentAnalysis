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

string connectionString = "Server=(localdb)\\mssqllocaldb;Database=SteamReviews;Trusted_Connection=True;";
string query = "SELECT " +
    "top 1000 " +
    "app_id, " +
    "app_name, " +
    "review_text, " +
    "review_score, " +
    "review_votes" +
    " FROM reviews";

void ImportCSVIntoDatabase()
{
    var inputPath = Path.Combine(
    Directory.GetCurrentDirectory(),
    "Data",
    "dataset.csv"
    );


    var outputPath = Path.Combine(
        Directory.GetCurrentDirectory(),
        "Data",
        "Fixed");

    Console.WriteLine("Begin reading file");
    List<SteamModel> records;
    using (var reader = new StreamReader(inputPath))
    using (var csv = new CsvReader(reader, CultureInfo.InvariantCulture))
    {
        records = csv.GetRecords<SteamModel>().ToList();
    }
    Console.WriteLine("Finished reading file into list");

    string connectionString = "Server=(localdb)\\mssqllocaldb;Database=SteamReviews;Trusted_Connection=True;";
    string destinationTableName = "reviews";

    Console.WriteLine("Begin building datatable");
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
    Console.WriteLine("Finished writing datatable");

    Console.WriteLine("Opening sql connection and writing to sql");
    // Perform the bulk copy operation
    using (SqlConnection connection = new SqlConnection(connectionString))
    {
        connection.Open();
        using (SqlBulkCopy bulkCopy = new SqlBulkCopy(connection, SqlBulkCopyOptions.TableLock,
        null))
        {
            bulkCopy.DestinationTableName = destinationTableName;
            bulkCopy.BatchSize = 10_000;
            bulkCopy.BulkCopyTimeout = 0;

            bulkCopy.ColumnMappings.Add("app_id", "app_id");
            bulkCopy.ColumnMappings.Add("app_name", "app_name");
            bulkCopy.ColumnMappings.Add("review_text", "review_text");
            bulkCopy.ColumnMappings.Add("review_score", "review_score");
            bulkCopy.ColumnMappings.Add("review_votes", "review_votes");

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
    Console.WriteLine("Finished importing");
}




var sentiment = new ReviewSentiment<SteamInput, ReviewOutput>(
    "review_text",
    connectionString,
    query);


while (true)
{
    Console.WriteLine("What is the review?");
    string input = Console.ReadLine();

    var sampleStatement = new SteamInput() { review_text = input };

    var prediction = sentiment.Predict(sampleStatement);

    Console.WriteLine($"The text of: {sampleStatement.review_text}");
    Console.WriteLine($"The algorithim came up with a label of {prediction.Prediction}.");
    Console.WriteLine($"The algorithim came up with a score of {prediction.Score}.");
    Console.WriteLine($"The algorithim came up with a probabilty of {prediction.Probability}.");
    Console.ReadLine();
}
