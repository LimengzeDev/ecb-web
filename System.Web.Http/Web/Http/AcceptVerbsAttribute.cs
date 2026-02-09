using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Web.Http.Controllers;

namespace System.Web.Http
{
	// Token: 0x02000014 RID: 20
	[AttributeUsage(AttributeTargets.Method, AllowMultiple = false, Inherited = true)]
	[CLSCompliant(false)]
	public sealed class AcceptVerbsAttribute : Attribute, IActionHttpMethodProvider
	{
		// Token: 0x0600007C RID: 124 RVA: 0x00004528 File Offset: 0x00002728
		public AcceptVerbsAttribute(params string[] methods)
		{
			Collection<HttpMethod> httpMethods;
			if (methods == null)
			{
				httpMethods = new Collection<HttpMethod>(new HttpMethod[0]);
			}
			else
			{
				httpMethods = new Collection<HttpMethod>((from method in methods
				select HttpMethodHelper.GetHttpMethod(method)).ToArray<HttpMethod>());
			}
			this._httpMethods = httpMethods;
		}

		// Token: 0x0600007D RID: 125 RVA: 0x0000457E File Offset: 0x0000277E
		internal AcceptVerbsAttribute(params HttpMethod[] methods)
		{
			this._httpMethods = new Collection<HttpMethod>(methods);
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600007E RID: 126 RVA: 0x00004592 File Offset: 0x00002792
		public Collection<HttpMethod> HttpMethods
		{
			get
			{
				return this._httpMethods;
			}
		}

		// Token: 0x04000015 RID: 21
		private readonly Collection<HttpMethod> _httpMethods;
	}
}
