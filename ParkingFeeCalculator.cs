Console.OutputEncoding = System.Text.Encoding.UTF8;

System.Globalization.CultureInfo.CurrentCulture = System.Globalization.CultureInfo.InvariantCulture;

const int MinutesPerHour = 60;
const int FreeMinutes = 15;
const int MaxMinutes = 1440;
const int NightThresholdMinutes = 720;

const int WeekendDiscount = 50;
const int RegularDiscount = 10;
const int ElectricDiscount = 15;
const int MaxDiscount = 70;

const decimal NightServiceFee = 3.00m;
const decimal MaxDailyPrice = 20.00m;

Console.Write("Vehicle Type (1-4): ");
string? vehicleInput = Console.ReadLine();

Console.Write("Weekday (1-7): ");
string? weekdayInput = Console.ReadLine();

Console.Write("Parking Duration (minutes): ");
string? minutesInput = Console.ReadLine();

Console.Write("Regular Customer (1-Yes, 0-No): ");
string? regularInput = Console.ReadLine();

Console.Write("Electric Vehicle (1-Yes, 0-No): ");
string? electricInput = Console.ReadLine();

if (!int.TryParse(vehicleInput, out int vehicleType) ||
    !int.TryParse(weekdayInput, out int weekday) ||
    !int.TryParse(minutesInput, out int minutes) ||
    !int.TryParse(regularInput, out int regular) ||
    !int.TryParse(electricInput, out int electric))
{
    Console.WriteLine("All inputs must be integers.");
    return;
}

if (vehicleType is < 1 or > 4)
{
    Console.WriteLine("Vehicle type must be between 1 and 4.");
    return;
}

if (weekday is < 1 or > 7)
{
    Console.WriteLine("Weekday must be between 1 and 7.");
    return;
}

if (minutes is < 1 or > MaxMinutes)
{
    Console.WriteLine("Parking duration must be between 1 and 1440 minutes.");
    return;
}

if (regular is not (0 or 1))
{
    Console.WriteLine("Regular customer value must be 1 or 0.");
    return;
}

if (electric is not (0 or 1))
{
    Console.WriteLine("Electric vehicle value must be 1 or 0.");
    return;
}

string vehicleName = vehicleType switch
{
    1 => "Car",
    2 => "Motorcycle",
    3 => "Bus",
    4 => "Truck",
    _ => "Unknown"
};

decimal hourlyRate = vehicleType switch
{
    1 => 2.00m,
    2 => 1.00m,
    3 => 5.00m,
    4 => 7.00m,
    _ => 0m
};

int chargedHours = 0;
if (minutes > FreeMinutes)
{
    chargedHours = minutes / MinutesPerHour;
    if (minutes % MinutesPerHour != 0)
    {
        chargedHours++;
    }
}

decimal basePrice = chargedHours * hourlyRate;

decimal nightFee = 0m;
if (minutes > NightThresholdMinutes)
{
    nightFee = NightServiceFee;
}

bool isWeekend = weekday is 6 or 7;
bool isRegular = regular == 1;
bool isElectric = electric == 1;
bool isBusOrTruck = vehicleType == 3 || vehicleType == 4;

int totalDiscount = 0;
if (isWeekend)
{
    totalDiscount += WeekendDiscount;
}
if (isRegular)
{
    totalDiscount += RegularDiscount;
}
if (isElectric && !isBusOrTruck)
{
    totalDiscount += ElectricDiscount;
}

if (totalDiscount > MaxDiscount)
{
    totalDiscount = MaxDiscount;
}

decimal finalPrice = (basePrice + nightFee) * (100 - totalDiscount) / 100m;

if (finalPrice > MaxDailyPrice)
{
    finalPrice = MaxDailyPrice;
}

string dayType;
if (isWeekend)
{
    dayType = "Weekend";
}
else
{
    dayType = "Weekday";
}

Console.WriteLine();
Console.WriteLine($"Vehicle: {vehicleName}");
Console.WriteLine($"Day Type: {dayType}");
Console.WriteLine($"Charged Hours: {chargedHours}");
Console.WriteLine();
Console.WriteLine($"Base Price: {basePrice:F2} ₾");
Console.WriteLine($"Night Service Fee: {nightFee:F2} ₾");
Console.WriteLine($"Total Discount: {totalDiscount}%");
Console.WriteLine();
Console.WriteLine($"Final Price: {finalPrice:F2} ₾");
