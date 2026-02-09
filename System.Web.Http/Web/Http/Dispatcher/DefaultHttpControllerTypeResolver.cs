using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web.Http.Internal;

namespace System.Web.Http.Dispatcher
{
	// Token: 0x02000089 RID: 137
	public class DefaultHttpControllerTypeResolver : IHttpControllerTypeResolver
	{
		// Token: 0x060002D9 RID: 729 RVA: 0x0000C1A0 File Offset: 0x0000A3A0
		public DefaultHttpControllerTypeResolver() : this(new Predicate<Type>(DefaultHttpControllerTypeResolver.IsControllerType))
		{
		}

		// Token: 0x060002DA RID: 730 RVA: 0x0000C1B4 File Offset: 0x0000A3B4
		public DefaultHttpControllerTypeResolver(Predicate<Type> predicate)
		{
			if (predicate == null)
			{
				throw Error.ArgumentNull("predicate");
			}
			this._isControllerTypePredicate = predicate;
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060002DB RID: 731 RVA: 0x0000C1D1 File Offset: 0x0000A3D1
		protected Predicate<Type> IsControllerTypePredicate
		{
			get
			{
				return this._isControllerTypePredicate;
			}
		}

		// Token: 0x060002DC RID: 732 RVA: 0x0000C1DC File Offset: 0x0000A3DC
		internal static bool IsControllerType(Type t)
		{
			return t != null && t.IsClass && t.IsPublic && t.Name.EndsWith(DefaultHttpControllerSelector.ControllerSuffix, StringComparison.OrdinalIgnoreCase) && !t.IsAbstract && TypeHelper.HttpControllerType.IsAssignableFrom(t);
		}

		// Token: 0x060002DD RID: 733 RVA: 0x0000C238 File Offset: 0x0000A438
		public virtual ICollection<Type> GetControllerTypes(IAssembliesResolver assembliesResolver)
		{
			if (assembliesResolver == null)
			{
				throw Error.ArgumentNull("assembliesResolver");
			}
			List<Type> list = new List<Type>();
			ICollection<Assembly> assemblies = assembliesResolver.GetAssemblies();
			foreach (Assembly assembly in assemblies)
			{
				Type[] array = null;
				if (!(assembly == null) && !assembly.IsDynamic)
				{
					try
					{
						array = assembly.GetExportedTypes();
					}
					catch (ReflectionTypeLoadException ex)
					{
						array = ex.Types;
					}
					catch
					{
						continue;
					}
					if (array != null)
					{
						list.AddRange(from x in array
						where this.IsControllerTypePredicate(x)
						select x);
					}
				}
			}
			return list;
		}

		// Token: 0x040000D1 RID: 209
		private readonly Predicate<Type> _isControllerTypePredicate;
	}
}
