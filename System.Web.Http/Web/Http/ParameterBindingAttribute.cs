using System;
using System.Web.Http.Controllers;

namespace System.Web.Http
{
	// Token: 0x02000044 RID: 68
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Parameter, Inherited = true, AllowMultiple = false)]
	public abstract class ParameterBindingAttribute : Attribute
	{
		// Token: 0x06000187 RID: 391
		public abstract HttpParameterBinding GetBinding(HttpParameterDescriptor parameter);
	}
}
