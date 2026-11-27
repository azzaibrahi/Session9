namespace Session9;

/// <summary>Q9: extension methods on string.</summary>
public static class TextHelper
{
    /// <summary>Bonus step 1: the ordinary static method, called as TextHelper.IsShorterThanNormal(text, 5).</summary>
    public static bool IsShorterThanNormal(string value, int length) => value.Length < length;

    /// <summary>Bonus step 2: same logic converted to an extension by adding 'this' to the first parameter.</summary>
    public static bool IsShorterThan(this string value, int length) => IsShorterThanNormal(value, length);

    /// <summary>Returns the text repeated 'times' times; a negative count repeats it zero times.</summary>
    public static string Repeat(this string value, int times) =>
        string.Concat(Enumerable.Repeat(value, Math.Max(0, times)));
}
