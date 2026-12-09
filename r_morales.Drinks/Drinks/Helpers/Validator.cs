namespace Drinks_Info.Helpers
{
    public static class Validator
    {
        public static bool IsValidDrinkID(string input)
        {
            return !string.IsNullOrWhiteSpace(input) && input.Trim().All(c => char.IsDigit(c) || c == ' ');
        }
    }
}
