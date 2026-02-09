using System;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Http.Filters
{
	// Token: 0x0200005F RID: 95
	public interface IExceptionFilter : IFilter
	{
		// Token: 0x06000228 RID: 552
		Task ExecuteExceptionFilterAsync(HttpActionExecutedContext actionExecutedContext, CancellationToken cancellationToken);
	}
}
