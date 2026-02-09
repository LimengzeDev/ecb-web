using System;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Web.Http.Controllers;

namespace System.Web.Http
{
	// Token: 0x0200004B RID: 75
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
	public sealed class HttpDeleteAttribute : Attribute, IActionHttpMethodProvider
	{
		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060001BF RID: 447 RVA: 0x000082F3 File Offset: 0x000064F3
		public Collection<HttpMethod> HttpMethods
		{
			get
			{
				return HttpDeleteAttribute._supportedMethods;
			}
		}

		// Token: 0x04000080 RID: 128
		private static readonly Collection<HttpMethod> _supportedMethods = new Collection<HttpMethod>(new HttpMethod[]
		{
			HttpMethod.Delete
		});
	}
}
