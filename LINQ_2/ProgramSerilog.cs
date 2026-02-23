using Serilog;
using System.Reflection;

Serilog.Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .WriteTo.Console(
        restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Information,
        outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}"
    )
    .WriteTo.File(
        path: "logs/log-.txt",
        rollingInterval: RollingInterval.Day,
        fileSizeLimitBytes: 10 * 1024 * 1024, // 10 MB
        outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}",
        restrictedToMinimumLevel: Serilog.Events.LogEventLevel.Debug
    )   
    .CreateLogger();

var random = new Random();

var intNums = Enumerable.Range(0, 20)
    .Select(_ => random.Next(0, 100))
    .ToList();

Serilog.Log.Debug("Generated random integers: {IntNums}", intNums);


Console.WriteLine("Task1");

//Отримати весь масив цілих;
Serilog.Log.Information("Int list: {list}", intNums);



Console.WriteLine("Task2");
//Отримати парні цілі;
var evenNums = intNums
    .Where(x => x % 2 == 0)
    .ToList();

Console.WriteLine();

Serilog.Log.Information("Even integers: {EvenNums}", evenNums);



Console.WriteLine("Task3");
//Отримати непарні цілі;
var oddNums = intNums
    .Where(x => x % 2 != 0)
    .ToList();

Console.WriteLine();

Serilog.Log.Information("Odd integers: {OddNums}", oddNums);



Console.WriteLine("Task4");
//Отримати значення більше заданого;
int setNum = 30;
var listMoreThanValue = intNums
    .Where(x => x > setNum)
    .ToList();

Console.WriteLine();

Serilog.Log.Information("Integers greater than {setNum}: {array}", setNum, listMoreThanValue);



Console.WriteLine("Task5");
//Отримати числа в заданому діапазоні;
var rangeMin = 2;
var rangeMax = 30;

var listInRange = intNums
    .Where(x => x >= rangeMin && x <= rangeMax)
    .ToList();

Console.WriteLine();

Serilog.Log.Information("Integers in range from {minNum} to {maxNum} are: {array}", rangeMin, rangeMax, listInRange);



Console.WriteLine("Task6");
//Отримати числа кратні семи. Результат відсортувати за зростанням;
var numsDivisible7asc = intNums
    .Where(x => x % 7 == 0)
    .OrderBy(x => x)
    .ToList();

Console.WriteLine();

Serilog.Log.Information("Integers divisible by 7 ascending are: {array}", numsDivisible7asc);



Console.WriteLine("Task7");

//Отримати числа кратні восьми. Результат відсортувати за спаданням.
var numsDivisible8des = intNums
    .Where(x => x % 8 == 0)
    .OrderByDescending(x => x)
    .ToList();

Console.WriteLine();

Serilog.Log.Information("Integers divisible by 8 descending are: {array}", numsDivisible8des);


