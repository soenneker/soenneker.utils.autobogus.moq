using System;
using Moq;
using Soenneker.Reflection.Cache.Methods;
using Soenneker.Reflection.Cache.Types;
using System.Diagnostics.CodeAnalysis;
using Soenneker.Utils.AutoBogus.Context;

namespace Soenneker.Utils.AutoBogus.Moq;

/// <summary>
/// An AutoFakerBinder for interfaces and abstract objects using Moq
/// </summary>
public class MoqAutoFakerBinder : AutoFakerBinder
{
    private CachedMethod? _ofMethod;

    /// <summary>
    /// Creates instance.
    /// </summary>
    /// <typeparam name="TType">The TType type.</typeparam>
    /// <param name="context">The context.</param>
    /// <param name="cachedType">The cached type.</param>
    /// <returns>The result of the operation.</returns>
    [RequiresUnreferencedCode("Moq proxies and the base binder require runtime member metadata.")]
    [RequiresDynamicCode("Moq generates proxy implementations at runtime. Use a statically registered factory for Native AOT.")]
    public override TType? CreateInstance<TType>(AutoFakerContext context, CachedType cachedType) where TType : default
    {
        if (cachedType.IsInterface || cachedType.IsAbstract)
        {
            if (_ofMethod == null)
            {
                CachedType mockType = context.CacheService.Cache.GetCachedType(typeof(Mock));
                _ofMethod = mockType.GetCachedMethod("Of", Type.EmptyTypes);
            }

            CachedMethod? ofGenericMethod = _ofMethod!.MakeCachedGenericMethod(cachedType);

            return ofGenericMethod!.Invoke<TType>();
        }

        return base.CreateInstance<TType>(context, cachedType);
    }
}