using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Http.Controllers
{
	// Token: 0x0200004E RID: 78
	public class ApiControllerActionInvoker : IHttpActionInvoker
	{
		// Token: 0x060001C4 RID: 452 RVA: 0x000083CC File Offset: 0x000065CC
		public virtual Task<HttpResponseMessage> InvokeActionAsync(HttpActionContext actionContext, CancellationToken cancellationToken)
		{
			if (actionContext == null)
			{
				throw Error.ArgumentNull("actionContext");
			}
			HttpActionDescriptor actionDescriptor = actionContext.ActionDescriptor;
			HttpControllerContext controllerContext = actionContext.ControllerContext;
			return TaskHelpers.RunSynchronously<HttpResponseMessage>(() => actionDescriptor.ExecuteAsync(controllerContext, actionContext.ActionArguments, cancellationToken).Then((object value) => actionDescriptor.ResultConverter.Convert(controllerContext, value), cancellationToken, false), cancellationToken).Catch(delegate(CatchInfo<HttpResponseMessage> info)
			{
				HttpResponseException ex = info.Exception as HttpResponseException;
				if (ex == null)
				{
					return info.Throw();
				}
				HttpResponseMessage response = ex.Response;
				response.EnsureResponseHasRequest(actionContext.Request);
				return info.Handled(response);
			}, cancellationToken);
		}
	}
}
