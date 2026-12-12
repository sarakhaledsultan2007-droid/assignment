using System;

class Program
{
    static void Main()
    {
        double[] prices = { 25.5, 40.0, 33.75 };
        Console.WriteLine(prices[1]);

        int[,] shelfCopies =
        {
        {3,5 },{1,4}
    };
        Console.WriteLine(shelfCopies[1, 0]);
        PrintWelcomMessage();
        PrintBookTitle("Clean Code");

    }
}
{
    int pages = 400;
    AddBonusPages(pages);
    Console.WriteLine(pages);
}
double[] prices = { 25.5, 40.0 };
ApplyDiscount(prices);
Console.WriteLine(prices[0]);
{
    int pages = 400;
    AddBonusPagesByRef(ref pages);
    Console.WriteLine(pages);
}
ReplaceArray(ref prices);
Console.WriteLine(prices.Length);
PrintBookInfo("Clean Code");
PrintBookInfo("Refactoring", 450);
PrintBookInfo(pages: 500, title: "the progmatic programmer");
}
static void PrintWelcomMessage()
{
    Console.WriteLine("Welcom to the library!");
}
static void PrintbookTitle(string title)
{
    Console.WriteLine("Book title:" + title);
}
static void AddBonusPages(int pages)
{
    pages = pages + 50;
}
static void ApplyDiscount(double[] prices)
{
    prices[0] = prices[0] - 5;
}
static void AddBonusPagesByRef(ref int pages)
{
    pages = pages + 50;
}
static void ReplaceArray(ref double[] prices)
{
    prices = new double[] { 10.0, 12.5, 15.0 };

}
static void PrintBookInfo(string title, int pages = 300)
{
    Console.WriteLine("book title:" + title);
    Console.WriteLine("pages:" + pages);
}