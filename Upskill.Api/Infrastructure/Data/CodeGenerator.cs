public static class CodeGenerator
{
    private static readonly Random _random = new Random();

    public static string GenerateLeagueCode()
    {
        const string letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        const string numbers = "0123456789";

        var code = new char[6];

        // First 3 = letters
        for (int i = 0; i < 3; i++)
        {
            code[i] = letters[_random.Next(letters.Length)];
        }

        // Last 3 = numbers
        for (int i = 3; i < 6; i++)
        {
            code[i] = numbers[_random.Next(numbers.Length)];
        }

        return new string(code);
    }
}