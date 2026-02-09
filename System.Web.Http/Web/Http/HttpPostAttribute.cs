using System;
using System.Collections.ObjectModel;
using System.Net.Http;
using System.Web.Http.Controllers;

namespace System.Web.Http
{
	// Token: 0x02000055 RID: 85
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
	public sealed class HttpPostAttribute : Attribute, IActionHttpMethodProvider
	{
		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060001E2 RID: 482 RVA: 0x000088DB File Offset: 0x00006ADB
		public Collection<HttpMethod> HttpMethods
		{
			get
			{
				return HttpPostAttribute._supportedMethods;
			}
		}

		// Token: 0x0400008D RID: 141
		private static readonly Collection<HttpMethod> _supportedMethods = new Collection<HttpMethod>(new HttpMethod[]
		{
			HttpMethod.Post
		});
	}
}
