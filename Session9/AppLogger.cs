namespace Session9;

/// <summary>
/// Q5: Singleton - private constructor, one private static field that starts as null, and GetLogger() creating the
/// instance only on the first call. This is written exactly as the question asks; unlike Session 08's Lazy&lt;T&gt;
/// singleton it is not thread-safe, because thread safety was not requested here.
/// </summary>
public sealed class AppLogger
{
    private static AppLogger? _instance;

    private AppLogger()
    {
    }

    public static AppLogger GetLogger()
    {
        if (_instance is null)
        {
            _instance = new AppLogger();
        }

        return _instance;
    }
}
