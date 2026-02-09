using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;

namespace System.Web.Http.Filters
{
	// Token: 0x02000052 RID: 82
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = true)]
	public abstract class AuthorizationFilterAttribute : FilterAttribute, IAuthorizationFilter, IFilter
	{
		// Token: 0x060001CD RID: 461 RVA: 0x000084C6 File Offset: 0x000066C6
		public virtual void OnAuthorization(HttpActionContext actionContext)
		{
		}

		// Token: 0x060001CE RID: 462 RVA: 0x000084C8 File Offset: 0x000066C8
		Task<HttpResponseMessage> IAuthorizationFilter.ExecuteAuthorizationFilterAsync(HttpActionContext actionContext, CancellationToken cancellationToken, Func<Task<HttpResponseMessage>> continuation)
		{
			if (actionContext == null)
			{
				throw Error.ArgumentNull("actionContext");
			}
			if (continuation == null)
			{
				throw Error.ArgumentNull("continuation");
			}
			try
			{
				this.OnAuthorization(actionContext);
			}
			catch (Exception exception)
			{
				return TaskHelpers.FromError<HttpResponseMessage>(exception);
			}
			if (actionContext.Response != null)
			{
				return TaskHelpers.FromResult<HttpResponseMessage>(actionContext.Response);
			}
			return continuation();
		}
	}
}
