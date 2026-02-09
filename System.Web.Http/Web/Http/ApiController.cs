using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Dispatcher;
using System.Web.Http.Filters;
using System.Web.Http.ModelBinding;
using System.Web.Http.Properties;
using System.Web.Http.Routing;

namespace System.Web.Http
{
	// Token: 0x0200011C RID: 284
	public abstract class ApiController : IHttpController, IDisposable
	{
		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000702 RID: 1794 RVA: 0x000199DC File Offset: 0x00017BDC
		// (set) Token: 0x06000703 RID: 1795 RVA: 0x000199E4 File Offset: 0x00017BE4
		public HttpRequestMessage Request
		{
			get
			{
				return this._request;
			}
			set
			{
				if (value == null)
				{
					throw Error.PropertyNull();
				}
				this._request = value;
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000704 RID: 1796 RVA: 0x000199F6 File Offset: 0x00017BF6
		// (set) Token: 0x06000705 RID: 1797 RVA: 0x000199FE File Offset: 0x00017BFE
		public HttpConfiguration Configuration
		{
			get
			{
				return this._configuration;
			}
			set
			{
				if (value == null)
				{
					throw Error.PropertyNull();
				}
				this._configuration = value;
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000706 RID: 1798 RVA: 0x00019A10 File Offset: 0x00017C10
		// (set) Token: 0x06000707 RID: 1799 RVA: 0x00019A18 File Offset: 0x00017C18
		public HttpControllerContext ControllerContext
		{
			get
			{
				return this._controllerContext;
			}
			set
			{
				if (value == null)
				{
					throw Error.PropertyNull();
				}
				this._controllerContext = value;
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000708 RID: 1800 RVA: 0x00019A2A File Offset: 0x00017C2A
		public ModelStateDictionary ModelState
		{
			get
			{
				if (this._modelState == null)
				{
					this._modelState = new ModelStateDictionary();
				}
				return this._modelState;
			}
		}

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000709 RID: 1801 RVA: 0x00019A45 File Offset: 0x00017C45
		// (set) Token: 0x0600070A RID: 1802 RVA: 0x00019A66 File Offset: 0x00017C66
		public UrlHelper Url
		{
			get
			{
				if (this._urlHelper == null)
				{
					this._urlHelper = this.Request.GetUrlHelper();
				}
				return this._urlHelper;
			}
			set
			{
				if (value == null)
				{
					throw Error.PropertyNull();
				}
				this._urlHelper = value;
			}
		}

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x0600070B RID: 1803 RVA: 0x00019A78 File Offset: 0x00017C78
		public IPrincipal User
		{
			get
			{
				return Thread.CurrentPrincipal;
			}
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x00019B40 File Offset: 0x00017D40
		public virtual Task<HttpResponseMessage> ExecuteAsync(HttpControllerContext controllerContext, CancellationToken cancellationToken)
		{
			if (this._request != null)
			{
				throw Error.InvalidOperation(SRResources.CannotSupportSingletonInstance, new object[]
				{
					typeof(ApiController).Name,
					typeof(IHttpControllerActivator).Name
				});
			}
			this.Initialize(controllerContext);
			if (this._request != null)
			{
				this._request.RegisterForDispose(this);
			}
			HttpControllerDescriptor controllerDescriptor = controllerContext.ControllerDescriptor;
			ServicesContainer controllerServices = controllerDescriptor.Configuration.Services;
			HttpActionDescriptor actionDescriptor = controllerServices.GetActionSelector().SelectAction(controllerContext);
			HttpActionContext actionContext = new HttpActionContext(controllerContext, actionDescriptor);
			IEnumerable<FilterInfo> filterPipeline = actionDescriptor.GetFilterPipeline();
			ApiController.FilterGrouping filterGrouping = new ApiController.FilterGrouping(filterPipeline);
			IEnumerable<IActionFilter> actionFilters = filterGrouping.ActionFilters;
			IEnumerable<IAuthorizationFilter> authorizationFilters = filterGrouping.AuthorizationFilters;
			IEnumerable<IExceptionFilter> exceptionFilters = filterGrouping.ExceptionFilters;
			Task<HttpResponseMessage> actionTask = ApiController.InvokeActionWithAuthorizationFilters(actionContext, cancellationToken, authorizationFilters, delegate
			{
				HttpActionBinding actionBinding = actionDescriptor.ActionBinding;
				Task task = actionBinding.ExecuteBindingAsync(actionContext, cancellationToken);
				return task.Then(delegate()
				{
					this._modelState = actionContext.ModelState;
					Func<Task<HttpResponseMessage>> func = ApiController.InvokeActionWithActionFilters(actionContext, cancellationToken, actionFilters, () => controllerServices.GetActionInvoker().InvokeActionAsync(actionContext, cancellationToken));
					return func();
				}, default(CancellationToken), false);
			})();
			return ApiController.InvokeActionWithExceptionFilters(actionTask, actionContext, cancellationToken, exceptionFilters);
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x00019C7B File Offset: 0x00017E7B
		protected virtual void Initialize(HttpControllerContext controllerContext)
		{
			if (controllerContext == null)
			{
				throw Error.ArgumentNull("controllerContext");
			}
			this.ControllerContext = controllerContext;
			this._request = controllerContext.Request;
			this._configuration = controllerContext.Configuration;
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x00019D94 File Offset: 0x00017F94
		internal static Task<HttpResponseMessage> InvokeActionWithExceptionFilters(Task<HttpResponseMessage> actionTask, HttpActionContext actionContext, CancellationToken cancellationToken, IEnumerable<IExceptionFilter> filters)
		{
			return actionTask.Catch(delegate(CatchInfo<HttpResponseMessage> info)
			{
				HttpActionExecutedContext executedContext = new HttpActionExecutedContext(actionContext, info.Exception);
				filters = filters.Reverse<IExceptionFilter>();
				IEnumerable<Task> asyncIterator = from filter in filters
				select filter.ExecuteExceptionFilterAsync(executedContext, cancellationToken);
				bool runSynchronously = true;
				Task<HttpResponseMessage> task = TaskHelpers.Iterate(asyncIterator, cancellationToken, true).Then(delegate()
				{
					if (executedContext.Response != null)
					{
						return TaskHelpers.FromResult<HttpResponseMessage>(executedContext.Response);
					}
					return TaskHelpers.FromError<HttpResponseMessage>(executedContext.Exception);
				}, default(CancellationToken), runSynchronously);
				return info.Task(task);
			}, default(CancellationToken));
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x00019E44 File Offset: 0x00018044
		internal static Func<Task<HttpResponseMessage>> InvokeActionWithAuthorizationFilters(HttpActionContext actionContext, CancellationToken cancellationToken, IEnumerable<IAuthorizationFilter> filters, Func<Task<HttpResponseMessage>> innerAction)
		{
			filters = filters.Reverse<IAuthorizationFilter>();
			return filters.Aggregate(innerAction, (Func<Task<HttpResponseMessage>> continuation, IAuthorizationFilter filter) => () => filter.ExecuteAuthorizationFilterAsync(actionContext, cancellationToken, continuation));
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x00019EF0 File Offset: 0x000180F0
		internal static Func<Task<HttpResponseMessage>> InvokeActionWithActionFilters(HttpActionContext actionContext, CancellationToken cancellationToken, IEnumerable<IActionFilter> filters, Func<Task<HttpResponseMessage>> innerAction)
		{
			filters = filters.Reverse<IActionFilter>();
			return filters.Aggregate(innerAction, (Func<Task<HttpResponseMessage>> continuation, IActionFilter filter) => () => filter.ExecuteActionFilterAsync(actionContext, cancellationToken, continuation));
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x00019F2E File Offset: 0x0001812E
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x00019F3D File Offset: 0x0001813D
		protected virtual void Dispose(bool disposing)
		{
			if (!this._disposed)
			{
				this._disposed = true;
			}
		}

		// Token: 0x0400021D RID: 541
		private bool _disposed;

		// Token: 0x0400021E RID: 542
		private HttpRequestMessage _request;

		// Token: 0x0400021F RID: 543
		private ModelStateDictionary _modelState;

		// Token: 0x04000220 RID: 544
		private HttpConfiguration _configuration;

		// Token: 0x04000221 RID: 545
		private HttpControllerContext _controllerContext;

		// Token: 0x04000222 RID: 546
		private UrlHelper _urlHelper;

		// Token: 0x0200011D RID: 285
		private class FilterGrouping
		{
			// Token: 0x06000714 RID: 1812 RVA: 0x00019F58 File Offset: 0x00018158
			public FilterGrouping(IEnumerable<FilterInfo> filters)
			{
				foreach (FilterInfo filterInfo in filters)
				{
					IFilter instance = filterInfo.Instance;
					ApiController.FilterGrouping.Categorize<IActionFilter>(instance, this._actionFilters);
					ApiController.FilterGrouping.Categorize<IAuthorizationFilter>(instance, this._authorizationFilters);
					ApiController.FilterGrouping.Categorize<IExceptionFilter>(instance, this._exceptionFilters);
				}
			}

			// Token: 0x170001A0 RID: 416
			// (get) Token: 0x06000715 RID: 1813 RVA: 0x00019FEC File Offset: 0x000181EC
			public IEnumerable<IActionFilter> ActionFilters
			{
				get
				{
					return this._actionFilters;
				}
			}

			// Token: 0x170001A1 RID: 417
			// (get) Token: 0x06000716 RID: 1814 RVA: 0x00019FF4 File Offset: 0x000181F4
			public IEnumerable<IAuthorizationFilter> AuthorizationFilters
			{
				get
				{
					return this._authorizationFilters;
				}
			}

			// Token: 0x170001A2 RID: 418
			// (get) Token: 0x06000717 RID: 1815 RVA: 0x00019FFC File Offset: 0x000181FC
			public IEnumerable<IExceptionFilter> ExceptionFilters
			{
				get
				{
					return this._exceptionFilters;
				}
			}

			// Token: 0x06000718 RID: 1816 RVA: 0x0001A004 File Offset: 0x00018204
			private static void Categorize<T>(IFilter filter, List<T> list) where T : class
			{
				T t = filter as T;
				if (t != null)
				{
					list.Add(t);
				}
			}

			// Token: 0x04000223 RID: 547
			private List<IActionFilter> _actionFilters = new List<IActionFilter>();

			// Token: 0x04000224 RID: 548
			private List<IAuthorizationFilter> _authorizationFilters = new List<IAuthorizationFilter>();

			// Token: 0x04000225 RID: 549
			private List<IExceptionFilter> _exceptionFilters = new List<IExceptionFilter>();
		}
	}
}
