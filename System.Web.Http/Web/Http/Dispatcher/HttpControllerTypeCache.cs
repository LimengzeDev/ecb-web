using System;
using System.Collections.Generic;
using System.Linq;

namespace System.Web.Http.Dispatcher
{
	// Token: 0x02000085 RID: 133
	internal sealed class HttpControllerTypeCache
	{
		// Token: 0x060002C5 RID: 709 RVA: 0x0000BBE1 File Offset: 0x00009DE1
		public HttpControllerTypeCache(HttpConfiguration configuration)
		{
			if (configuration == null)
			{
				throw Error.ArgumentNull("configuration");
			}
			this._configuration = configuration;
			this._cache = new Lazy<Dictionary<string, ILookup<string, Type>>>(new Func<Dictionary<string, ILookup<string, Type>>>(this.InitializeCache));
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060002C6 RID: 710 RVA: 0x0000BC15 File Offset: 0x00009E15
		internal Dictionary<string, ILookup<string, Type>> Cache
		{
			get
			{
				return this._cache.Value;
			}
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x0000BC24 File Offset: 0x00009E24
		public ICollection<Type> GetControllerTypes(string controllerName)
		{
			if (string.IsNullOrEmpty(controllerName))
			{
				throw Error.ArgumentNullOrEmpty("controllerName");
			}
			HashSet<Type> hashSet = new HashSet<Type>();
			ILookup<string, Type> lookup;
			if (this._cache.Value.TryGetValue(controllerName, out lookup))
			{
				foreach (IGrouping<string, Type> other in lookup)
				{
					hashSet.UnionWith(other);
				}
			}
			return hashSet;
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x0000BD04 File Offset: 0x00009F04
		private Dictionary<string, ILookup<string, Type>> InitializeCache()
		{
			IAssembliesResolver assembliesResolver = this._configuration.Services.GetAssembliesResolver();
			IHttpControllerTypeResolver httpControllerTypeResolver = this._configuration.Services.GetHttpControllerTypeResolver();
			ICollection<Type> controllerTypes = httpControllerTypeResolver.GetControllerTypes(assembliesResolver);
			IEnumerable<IGrouping<string, Type>> source = controllerTypes.GroupBy((Type t) => t.Name.Substring(0, t.Name.Length - DefaultHttpControllerSelector.ControllerSuffix.Length), StringComparer.OrdinalIgnoreCase);
			return source.ToDictionary((IGrouping<string, Type> g) => g.Key, (IGrouping<string, Type> g) => g.ToLookup((Type t) => t.Namespace ?? string.Empty, StringComparer.OrdinalIgnoreCase), StringComparer.OrdinalIgnoreCase);
		}

		// Token: 0x040000C4 RID: 196
		private readonly HttpConfiguration _configuration;

		// Token: 0x040000C5 RID: 197
		private readonly Lazy<Dictionary<string, ILookup<string, Type>>> _cache;
	}
}
