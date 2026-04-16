using System;

namespace VariablerOgKonstanter;

internal class DTO
{
    public const int RetirementAge = 71;

    public DateOnly BirthDate { get; init; }

    public DateOnly RetirementDate => BirthDate.AddYears(RetirementAge);

    public int Age
    {
        get
        {
            DateOnly today = DateOnly.FromDateTime(DateTime.Now);
            int age = today.Year - BirthDate.Year;
            if (today < BirthDate.AddYears(age))
                age--;
            return age;
        }
    }

    public int YearsUntilRetirement => Math.Max(0, RetirementAge - Age);
}
