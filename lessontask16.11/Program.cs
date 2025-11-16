using System.Security.Authentication;
using lessontask16._11;

double result = Exchange(Currency.usd, Currency.eur, 100);
Console.WriteLine($"konv meblegi:{result}");
double Exchange(Currency from, Currency to, double amount)
{
    if (from == to) return amount;
    double rate = from switch
    {
        Currency.Azn when to == Currency.usd => 1 / 1.7,
        Currency.Azn when to == Currency.eur => 1 / 1.8,
        Currency.usd when to == Currency.Azn => 1.7,
        Currency.usd when to == Currency.eur => 1.7 / 1.8,
        Currency.eur when to == Currency.Azn => 1.8,
        Currency.eur when to == Currency.usd => 1.8 / 1.7,
        _ => throw new InvalidCredentialException("Duzgun valyuta secin")
    };
    return amount * rate;
}