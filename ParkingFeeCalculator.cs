// Run with: dotnet run ParkingFeeCalculator.cs
Console.OutputEncoding = System.Text.Encoding.UTF8;

// 1. Constants
const int FreeMinutes = 15;
const int NightFeeThresholdMinutes = 720;
const int MinutesPerHour = 60;
const int MaxParkingMinutes = 1440;
const decimal NightFee = 3.00m;
const decimal MaxDailyFee = 20.00m;
const decimal WeekendMultiplier = 0.5m;
const int RegularCustomerDiscount = 10;
const int ElectricVehicleDiscount = 15;
const int MaxDiscount = 70;

// 2. Input + validation (re-asks until the value is valid)
int ReadInt(string prompt, int min, int max)
{
    while (true)
    {
        Console.Write(prompt);
        string? input = Console.ReadLine();

        if (!int.TryParse(input, out int value))
        {
            Console.WriteLine("Input must be an integer.");
        }
        else if (value < min || value > max)
        {
            Console.WriteLine($"Value must be between {min} and {max}.");
        }
        else
        {
            return value;
        }
    }
}

int vehicleType      = ReadInt("Vehicle type (1-Car, 2-Motorcycle, 3-Bus, 4-Truck): ", 1, 4);
int weekDay          = ReadInt("Weekday (1-Monday ... 7-Sunday): ", 1, 7);
int regularCustomer  = ReadInt("Regular customer (1-Yes, 0-No): ", 0, 1);
int electricVehicle  = ReadInt("Electric vehicle (1-Yes, 0-No): ", 0, 1);
int parkingDuration  = ReadInt($"Parking duration in minutes (1-{MaxParkingMinutes}): ", 1, MaxParkingMinutes);

// 3. Vehicle name and hourly rate (switch expression)
(string vehicleName, decimal hourlyRate) = vehicleType switch
{
    1 => ("Car", 2.00m),
    2 => ("Motorcycle", 1.00m),
    3 => ("Bus", 5.00m),
    4 => ("Truck", 7.00m),
    _ => throw new InvalidOperationException("Unreachable: input already validated.")
};

string dayName = weekDay switch
{
    1 => "Monday",
    2 => "Tuesday",
    3 => "Wednesday",
    4 => "Thursday",
    5 => "Friday",
    6 => "Saturday",
    7 => "Sunday",
    _ => throw new InvalidOperationException("Unreachable: input already validated.")
};

bool isWeekend = weekDay is 6 or 7;
if (isWeekend)
{
    hourlyRate *= WeekendMultiplier;
}

// 4. Charged hours (every started hour counts) and base cost
int chargedHours = 0;
decimal totalCost = 0m;
bool nightFeeApplied = false;

if (parkingDuration > FreeMinutes)
{
    chargedHours = parkingDuration / MinutesPerHour + (parkingDuration % MinutesPerHour > 0 ? 1 : 0);
    totalCost = hourlyRate * chargedHours;

    Console.WriteLine($"Base Price: {totalCost:F2} ₾");

    if (parkingDuration > NightFeeThresholdMinutes)
    {
        totalCost += NightFee;
        nightFeeApplied = true;
    }

    if (totalCost > MaxDailyFee)
    {
        totalCost = MaxDailyFee;
    }
}

// 5. Discounts
int discount = 0;

if (regularCustomer == 1)
{
    discount += RegularCustomerDiscount;
}

// EV discount applies only to cars and motorcycles (not bus / truck)
if (electricVehicle == 1 && vehicleType is 1 or 2)
{
    discount += ElectricVehicleDiscount;
}

discount = Math.Min(discount, MaxDiscount);
totalCost -= totalCost * discount / 100;

// 6. Output
Console.WriteLine();
Console.WriteLine($"Vehicle: {vehicleName}");
Console.WriteLine($"Day Type: {(isWeekend ? "Weekend" : "Weekday")} ({dayName})");
Console.WriteLine($"Regular Customer: {(regularCustomer == 1 ? "Yes" : "No")}");
Console.WriteLine($"Electric Vehicle: {(electricVehicle == 1 ? "Yes" : "No")}");
Console.WriteLine($"Parking Duration (minutes): {parkingDuration}");
Console.WriteLine($"Charged Hours: {chargedHours}");
if (nightFeeApplied)
{
    Console.WriteLine($"Night Service Fee: {NightFee:F2} ₾");
}
Console.WriteLine($"Total Discount: {discount}%");
Console.WriteLine($"Final Price: {totalCost:F2} ₾");