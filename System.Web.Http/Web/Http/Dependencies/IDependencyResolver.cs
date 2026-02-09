using System;

namespace System.Web.Http.Dependencies
{
	// Token: 0x0200008B RID: 139
	public interface IDependencyResolver : IDependencyScope, IDisposable
	{
		// Token: 0x060002F6 RID: 758
		IDependencyScope BeginScope();
	}
}
