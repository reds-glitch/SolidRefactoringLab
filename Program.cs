using System;

interface IReportFormatter
{
    void FormatReport();
}

class PdfFormatter : IReportFormatter
{
    public void FormatReport() => Console.WriteLine("Generating PDF Report");
}

class WordFormatter : IReportFormatter
{
    public void FormatReport() => Console.WriteLine("Generating Word Report");
}

class PlainTextFormatter : IReportFormatter
{
    public void FormatReport() => Console.WriteLine("Generating Plain Text Report");
}

class ReportManager
{
    private readonly IReportFormatter formatter;

    public ReportManager(IReportFormatter formatter)
    {
        this.formatter = formatter;
    }

    public void GenerateReport() => formatter.FormatReport();
}

class ReportSaver
{
    public void SaveToFile(string fileName) => Console.WriteLine("Saving to " + fileName);
}

class Program
{
    static void Main()
    {
        var saver = new ReportSaver();

        new ReportManager(new PdfFormatter()).GenerateReport();
        saver.SaveToFile("report.pdf");

        new ReportManager(new WordFormatter()).GenerateReport();
        saver.SaveToFile("report.docx");

        new ReportManager(new PlainTextFormatter()).GenerateReport();
        saver.SaveToFile("report.txt");
    }
}