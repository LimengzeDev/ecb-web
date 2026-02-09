using System;
using System.Collections.Generic;
using System.Web.Http.Filters;

namespace System.Web.Http.Tracing.Tracers
{
	// Token: 0x020000D1 RID: 209
	internal class FilterTracer : IFilter
	{
		// Token: 0x0600054E RID: 1358 RVA: 0x00012CA4 File Offset: 0x00010EA4
		public FilterTracer(IFilter innerFilter, ITraceWriter traceWriter)
		{
			this.InnerFilter = innerFilter;
			this.TraceWriter = traceWriter;
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x0600054F RID: 1359 RVA: 0x00012CBA File Offset: 0x00010EBA
		// (set) Token: 0x06000550 RID: 1360 RVA: 0x00012CC2 File Offset: 0x00010EC2
		public IFilter InnerFilter { get; set; }

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x06000551 RID: 1361 RVA: 0x00012CCB File Offset: 0x00010ECB
		// (set) Token: 0x06000552 RID: 1362 RVA: 0x00012CD3 File Offset: 0x00010ED3
		public ITraceWriter TraceWriter { get; set; }

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x06000553 RID: 1363 RVA: 0x00012CDC File Offset: 0x00010EDC
		public bool AllowMultiple
		{
			get
			{
				return this.InnerFilter.AllowMultiple;
			}
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x00012CEC File Offset: 0x00010EEC
		public static IEnumerable<IFilter> CreateFilterTracers(IFilter filter, ITraceWriter traceWriter)
		{
			List<IFilter> list = new List<IFilter>();
			bool flag = false;
			bool flag2 = false;
			bool flag3 = false;
			ActionFilterAttribute actionFilterAttribute = filter as ActionFilterAttribute;
			if (actionFilterAttribute != null)
			{
				list.Add(new ActionFilterAttributeTracer(actionFilterAttribute, traceWriter));
				flag = true;
			}
			AuthorizationFilterAttribute authorizationFilterAttribute = filter as AuthorizationFilterAttribute;
			if (authorizationFilterAttribute != null)
			{
				list.Add(new AuthorizationFilterAttributeTracer(authorizationFilterAttribute, traceWriter));
				flag2 = true;
			}
			ExceptionFilterAttribute exceptionFilterAttribute = filter as ExceptionFilterAttribute;
			if (exceptionFilterAttribute != null)
			{
				list.Add(new ExceptionFilterAttributeTracer(exceptionFilterAttribute, traceWriter));
				flag3 = true;
			}
			IActionFilter actionFilter = filter as IActionFilter;
			if (actionFilter != null && !flag)
			{
				list.Add(new ActionFilterTracer(actionFilter, traceWriter));
			}
			IAuthorizationFilter authorizationFilter = filter as IAuthorizationFilter;
			if (authorizationFilter != null && !flag2)
			{
				list.Add(new AuthorizationFilterTracer(authorizationFilter, traceWriter));
			}
			IExceptionFilter exceptionFilter = filter as IExceptionFilter;
			if (exceptionFilter != null && !flag3)
			{
				list.Add(new ExceptionFilterTracer(exceptionFilter, traceWriter));
			}
			if (list.Count == 0)
			{
				list.Add(new FilterTracer(filter, traceWriter));
			}
			return list;
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x00012DC8 File Offset: 0x00010FC8
		public static IEnumerable<FilterInfo> CreateFilterTracers(FilterInfo filter, ITraceWriter traceWriter)
		{
			IFilter instance = filter.Instance;
			IEnumerable<IFilter> enumerable = FilterTracer.CreateFilterTracers(instance, traceWriter);
			List<FilterInfo> list = new List<FilterInfo>();
			foreach (IFilter instance2 in enumerable)
			{
				list.Add(new FilterInfo(instance2, filter.Scope));
			}
			return list;
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x00012E38 File Offset: 0x00011038
		public static bool IsFilterTracer(IFilter filter)
		{
			return filter is FilterTracer || filter is ActionFilterAttributeTracer || filter is AuthorizationFilterAttributeTracer || filter is ExceptionFilterAttributeTracer;
		}
	}
}
