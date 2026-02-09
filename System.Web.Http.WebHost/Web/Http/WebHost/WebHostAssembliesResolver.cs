using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Web.Compilation;
using System.Web.Http.Dispatcher;

namespace System.Web.Http.WebHost
{
	// Token: 0x02000020 RID: 32
	internal sealed class WebHostAssembliesResolver : IAssembliesResolver
	{
		// Token: 0x060000CD RID: 205 RVA: 0x0000507E File Offset: 0x0000327E
		ICollection<Assembly> IAssembliesResolver.GetAssemblies()
		{
			return BuildManager.GetReferencedAssemblies().OfType<Assembly>().ToList<Assembly>();
		}
	}
}
