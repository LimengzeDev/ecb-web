using System;
using System.Collections.Generic;

namespace System.Web.Http.Dependencies
{
	// Token: 0x0200001F RID: 31
	public interface IDependencyScope : IDisposable
	{
		// Token: 0x060000AA RID: 170
		object GetService(Type serviceType);

		// Token: 0x060000AB RID: 171
		IEnumerable<object> GetServices(Type serviceType);
	}
}
