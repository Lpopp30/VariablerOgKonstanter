using VariablerOgKonstanter;

Console.WriteLine("Skriv dit fødsels år:");
if (!int.TryParse(Console.ReadLine(), out int year))
{
    Console.WriteLine("Ugyldig år.");
}

Console.WriteLine("Skriv din fødselsmåned (tal):");
if (!int.TryParse(Console.ReadLine(), out int month))
{
    Console.WriteLine("Ugyldig måned.");
}

Console.WriteLine("Skriv din fødselsdag:");
if (!int.TryParse(Console.ReadLine(), out int day))
{
    Console.WriteLine("Ugyldig dag.");
}

DateOnly birthDate;
try
{
    birthDate = new DateOnly(year, month, day);
}
catch (ArgumentOutOfRangeException)
{
    Console.WriteLine("Ugyldig dato.");
    return;
}

var dto = new DTO { BirthDate = birthDate };

Console.WriteLine($"Du er {dto.Age} år gammel.");
Console.WriteLine($"År til pension: {dto.YearsUntilRetirement}");
Console.WriteLine($"Pensionsdato: {dto.RetirementDate:yyyy-MM-dd}");

