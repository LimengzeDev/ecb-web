using System;
using System.Collections.Generic;

namespace System.Web.Http.Dispatcher
{
	// Token: 0x02000088 RID: 136
	public interface IHttpControllerTypeResolver
	{
		// Token: 0x060002D8 RID: 728
		ICollection<Type> GetControllerTypes(IAssembliesResolver assembliesResolver);
	}
}
