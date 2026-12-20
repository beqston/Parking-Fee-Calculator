// ============================================================
//  Parking Fee Calculator – დავალება (04 – Conditions)
// ============================================================
//  კოდი დაწერეთ პირდაპირ ამ ფაილში, ქვემოთ მონიშნულ ადგილებში.
//  ახალი პროექტის (.csproj) შექმნა საჭირო არ არის.
//
//  გაშვება (.NET 10 SDK):
//    1. ეს ფაილი ჩადეთ ცალკე, ცარიელ საქაღალდეში
//       (იქ .csproj ფაილი არ უნდა იყოს).
//    2. გახსენით ტერმინალი ამ საქაღალდეში.
//    3. შეამოწმეთ ვერსია:   dotnet --version   (უნდა იყოს 10.x)
//    4. გაუშვით:            dotnet run ParkingFeeCalculator.cs
// ============================================================

// ₾ სიმბოლო კონსოლში სწორად რომ გამოჩნდეს
Console.OutputEncoding = System.Text.Encoding.UTF8;

// 1. const მნიშვნელობები (უფასო წუთები, ფასდაკლებები, ლიმიტები, ღამის საფასური...)
const int freeTime = 15;
const double weekendsPriceSale = 0.5;


// 2. მონაცემების შეყვანა და შემოწმება int.TryParse()-ით
// enter transport type
string transportInput = "1";
bool isIntTransport = int.TryParse(transportInput, out int choiceTransport);

if (isIntTransport && (choiceTransport< 1 || choiceTransport > 4))
{
    Console.WriteLine("Vehicle type must be between 1 and 4.");
}
int regularCustomer = 1;
int electricVehicle  = 1;
int discount = 0;

// 3. ტრანსპორტის სახელი და საათობრივი ტარიფი — switch expression
(string name, double price) = choiceTransport switch
{
    1=>("Car", price= 2.00),
    2=>("Motorcycle", price= 1.00),
    3=>("Bus", price= 5.00),
    4=>("Truck", price= 7.00),
    _=>("Vehicle type must be between 1 and 4", 0),
};

// week day
int inputWeekDay = 7;
if(inputWeekDay < 1 || inputWeekDay > 7)
{
    Console.WriteLine("Weekday must be between 1 and 7.");
}

string weekDay = inputWeekDay switch
{
    1=>"Monday",
    2=>"Tuesday",
    3=>"Wednesday",
    4=>"Thursday",
    5=>"Friday",
    6=>"Sutarday",
    7=>"Sunday",
    _=>"Weekday must be between 1 and 7."
};
// check if is weekends
if(weekDay == "Sutarday" || weekDay == "Sunday")
{
    price = (double)price * (double)weekendsPriceSale;
    weekDay = "Weekend";
}

Console.WriteLine($"Vehicle:{name}");
Console.WriteLine($"Day Type: {weekDay}");
// check is regular customer
if(regularCustomer is int || electricVehicle is int)
{
    if(regularCustomer< 0  || regularCustomer > 1)
    {
        Console.WriteLine("Regular customer value must be 1 or 0.");
    }
    else
    {
        Console.WriteLine($"Regular Customer (1-Yes, 0-No): {regularCustomer}");
    }

    if(electricVehicle < 0 || electricVehicle > 1)
    {
        Console.WriteLine("Electric vehicle value must be 1 or 0.");
    }
    else
    {
        Console.WriteLine($"Electric Vehicle (1-Yes, 0-No): {electricVehicle}");
    }
}
else
{
    Console.WriteLine("All inputs must be integers.");
}

int chargerHours = 0;
int parkingDuration = 780;
double totalCost = 0;


if(parkingDuration < 1 || parkingDuration > 1440)
{
    Console.WriteLine("Parking duration must be between 1 and 1440 minutes.");
}
else
{
    Console.WriteLine($"Parking Duration (minutes): {parkingDuration}");
}


// 4. დაწყებული საათების დათვლა — %
if(parkingDuration > freeTime)
{   
    if(parkingDuration <=60)
    {
        chargerHours = 1;
    }
    else
    {
        double isNotWhole = parkingDuration % 60;
        chargerHours =isNotWhole > 0? (parkingDuration / 60) + 1:parkingDuration / 60;
    }
    totalCost = price * chargerHours;
    Console.WriteLine($"Base Price: {totalCost} ₾");

    if(parkingDuration > 720)
    {
        totalCost = (double)totalCost + 3;
    }

    if(totalCost > 20)
    {
        totalCost = 20;
    }
}


// 5. ფასდაკლებები და დამატებითი პირობები — if / else, &&, ||, is
if(regularCustomer == 1)
{
    discount+=10;
}

if (electricVehicle == 1)
{
    if(electricVehicle != 3 || electricVehicle != 4)
    {
        discount+=15;
    }
        
}

if(discount > 70)
{
    discount = 70;
}
if(discount > 0)
{
    totalCost = (double)(totalCost -(totalCost * discount/100));
}


// 6. შედეგის დაბეჭდვა — String Interpolation
Console.WriteLine($"Charged Hours: {chargerHours}");
Console.WriteLine("Night Service Fee: 3.00 ₾");
Console.WriteLine($"Total Discount: {discount}%");
Console.WriteLine($"Final Price: {totalCost} ₾%");