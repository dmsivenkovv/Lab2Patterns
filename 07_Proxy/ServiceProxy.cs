using System.Reflection;

namespace Proxy;

// Proxy на базе System.Reflection.DispatchProxy (встроено в .NET, без NuGet).
// Совмещает три роли: Logging proxy, Protection proxy и Caching proxy.
public class ServiceProxy : DispatchProxy
{
    private IProductService? _target;
    private string _role = "guest";
    private Dictionary<string, decimal> _cache = new();

    public static IProductService Wrap(IProductService target, string role, Dictionary<string, decimal> cache)
    {
        IProductService proxy = Create<IProductService, ServiceProxy>();
        var sp = (ServiceProxy)(object)proxy;
        sp._target = target;
        sp._role = role;
        sp._cache = cache;
        return proxy;
    }

    protected override object? Invoke(MethodInfo? method, object?[]? args)
    {
        string name = method!.Name;

        // Logging proxy
        Console.WriteLine($"[LOG] {name}({string.Join(", ", args ?? Array.Empty<object?>())}), роль: {_role}");

        // Protection proxy
        if (name == nameof(IProductService.DeleteProduct) && _role != "admin")
            throw new UnauthorizedAccessException("Удалять товары может только администратор");

        // Caching proxy
        if (name == nameof(IProductService.GetPrice))
        {
            string key = (string)args![0]!;
            if (_cache.TryGetValue(key, out decimal cached))
            {
                Console.WriteLine("  [CACHE] попадание в кэш");
                return cached;
            }

            object? result = CallTarget(method, args);
            _cache[key] = (decimal)result!;
            return result;
        }

        // Изменения сбрасывают кэш
        if (name is nameof(IProductService.SetPrice) or nameof(IProductService.DeleteProduct))
            _cache.Clear();

        return CallTarget(method, args);
    }

    private object? CallTarget(MethodInfo method, object?[]? args)
    {
        try
        {
            return method.Invoke(_target, args);
        }
        catch (TargetInvocationException ex) when (ex.InnerException != null)
        {
            throw ex.InnerException;
        }
    }
}