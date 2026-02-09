using System;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Web.Http.Controllers;

namespace System.Web.Http
{
	// Token: 0x0200004A RID: 74
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
	public sealed class HttpPutAttribute : Attribute, IActionHttpMethodProvider
	{
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060001BC RID: 444 RVA: 0x000082BA File Offset: 0x000064BA
		public Collection<HttpMethod> HttpMethods
		{
			get
			{
				return HttpPutAttribute._supportedMethods;
			}
		}

		// Token: 0x0400007F RID: 127
		private static readonly Collection<HttpMethod> _supportedMethods = new Collection<HttpMethod>(new HttpMethod[]
		{
			HttpMethod.Put
		});
	}
}
