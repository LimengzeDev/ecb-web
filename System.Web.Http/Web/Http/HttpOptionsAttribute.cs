using System;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Web.Http.Controllers;

namespace System.Web.Http
{
	// Token: 0x02000025 RID: 37
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
	public sealed class HttpOptionsAttribute : Attribute, IActionHttpMethodProvider
	{
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x060000B6 RID: 182 RVA: 0x00004CB6 File Offset: 0x00002EB6
		public Collection<HttpMethod> HttpMethods
		{
			get
			{
				return HttpOptionsAttribute._supportedMethods;
			}
		}

		// Token: 0x04000025 RID: 37
		private static readonly Collection<HttpMethod> _supportedMethods = new Collection<HttpMethod>(new HttpMethod[]
		{
			HttpMethod.Options
		});
	}
}
