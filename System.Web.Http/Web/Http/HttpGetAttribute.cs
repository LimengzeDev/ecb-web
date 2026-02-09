using System;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Web.Http.Controllers;

namespace System.Web.Http
{
	// Token: 0x02000054 RID: 84
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
	public sealed class HttpGetAttribute : Attribute, IActionHttpMethodProvider
	{
		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060001DF RID: 479 RVA: 0x000088A5 File Offset: 0x00006AA5
		public Collection<HttpMethod> HttpMethods
		{
			get
			{
				return HttpGetAttribute._supportedMethods;
			}
		}

		// Token: 0x0400008C RID: 140
		private static readonly Collection<HttpMethod> _supportedMethods = new Collection<HttpMethod>(new HttpMethod[]
		{
			HttpMethod.Get
		});
	}
}
