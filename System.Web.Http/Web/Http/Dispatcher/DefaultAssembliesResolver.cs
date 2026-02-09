using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace System.Web.Http.Dispatcher
{
	// Token: 0x02000021 RID: 33
	public class DefaultAssembliesResolver : IAssembliesResolver
	{
		// Token: 0x060000AD RID: 173 RVA: 0x00004A69 File Offset: 0x00002C69
		public virtual ICollection<Assembly> GetAssemblies()
		{
			return AppDomain.CurrentDomain.GetAssemblies().ToList<Assembly>();
		}
	}
}
