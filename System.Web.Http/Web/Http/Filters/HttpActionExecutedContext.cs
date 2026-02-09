using System;
using System.Net.Http;
using System.Web.Http.Controllers;

namespace System.Web.Http.Filters
{
	// Token: 0x02000030 RID: 48
	public class HttpActionExecutedContext
	{
		// Token: 0x060000F8 RID: 248 RVA: 0x00005912 File Offset: 0x00003B12
		public HttpActionExecutedContext(HttpActionContext actionContext, Exception exception)
		{
			if (actionContext == null)
			{
				throw Error.ArgumentNull("actionContext");
			}
			this.Exception = exception;
			this._actionContext = actionContext;
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00005936 File Offset: 0x00003B36
		public HttpActionExecutedContext()
		{
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000FA RID: 250 RVA: 0x0000593E File Offset: 0x00003B3E
		// (set) Token: 0x060000FB RID: 251 RVA: 0x00005946 File Offset: 0x00003B46
		public HttpActionContext ActionContext
		{
			get
			{
				return this._actionContext;
			}
			set
			{
				if (value == null)
				{
					throw Error.PropertyNull();
				}
				this._actionContext = value;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x060000FC RID: 252 RVA: 0x00005958 File Offset: 0x00003B58
		// (set) Token: 0x060000FD RID: 253 RVA: 0x00005960 File Offset: 0x00003B60
		public Exception Exception { get; set; }

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x060000FE RID: 254 RVA: 0x00005969 File Offset: 0x00003B69
		// (set) Token: 0x060000FF RID: 255 RVA: 0x00005980 File Offset: 0x00003B80
		public HttpResponseMessage Response
		{
			get
			{
				if (this.ActionContext == null)
				{
					return null;
				}
				return this.ActionContext.Response;
			}
			set
			{
				this.ActionContext.Response = value;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x06000100 RID: 256 RVA: 0x0000598E File Offset: 0x00003B8E
		public HttpRequestMessage Request
		{
			get
			{
				if (this.ActionContext == null || this.ActionContext.ControllerContext == null)
				{
					return null;
				}
				return this.ActionContext.ControllerContext.Request;
			}
		}

		// Token: 0x04000047 RID: 71
		private HttpActionContext _actionContext;
	}
}
