using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Http.Controllers
{
	// Token: 0x0200004D RID: 77
	public interface IHttpActionInvoker
	{
		// Token: 0x060001C3 RID: 451
		Task<HttpResponseMessage> InvokeActionAsync(HttpActionContext actionContext, CancellationToken cancellationToken);
	}
}
