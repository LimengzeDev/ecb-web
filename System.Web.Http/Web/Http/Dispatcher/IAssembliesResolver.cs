using System;
using System.Collections.Generic;
using System.Reflection;

namespace System.Web.Http.Dispatcher
{
	// Token: 0x02000020 RID: 32
	public interface IAssembliesResolver
	{
		// Token: 0x060000AC RID: 172
		ICollection<Assembly> GetAssemblies();
	}
}
