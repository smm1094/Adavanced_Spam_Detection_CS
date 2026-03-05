// See https://aka.ms/new-console-template for more information
using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;
using System.IO;

var path = "spam_ham_emails.csv";
using var reader = new StreamReader(path);
using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);

var records = csv.GetRecords<SpamWord>();
foreach (var record in records) {
        Console.WriteLine($"Subject: {record.Index}, Subject: {record.Subject}, Message: {record.Message}, SpamOrHam: {record.Spam_or_Ham}, Date: {record.Date}");

}

public class SpamWord {
    public int Index { get; set; }
    public string Subject { get; set; }
    public string Message { get; set; }
    public string Spam_or_Ham { get; set; }
    public string Date { get; set; }

}