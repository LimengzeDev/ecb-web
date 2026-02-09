using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Filters;
using System.Web.Http.Properties;

namespace System.Web.Http.Tracing.Tracers
{
	// Token: 0x020000CF RID: 207
	internal class HttpActionDescriptorTracer : HttpActionDescriptor
	{
		// Token: 0x06000537 RID: 1335 RVA: 0x0001262E File Offset: 0x0001082E
		public HttpActionDescriptorTracer(HttpControllerContext controllerContext, HttpActionDescriptor innerDescriptor, ITraceWriter traceWriter) : base(controllerContext.ControllerDescriptor)
		{
			this._innerDescriptor = innerDescriptor;
			this._traceWriter = traceWriter;
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000538 RID: 1336 RVA: 0x0001264A File Offset: 0x0001084A
		public override ConcurrentDictionary<object, object> Properties
		{
			get
			{
				return this._innerDescriptor.Properties;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x06000539 RID: 1337 RVA: 0x00012657 File Offset: 0x00010857
		// (set) Token: 0x0600053A RID: 1338 RVA: 0x00012664 File Offset: 0x00010864
		public override HttpActionBinding ActionBinding
		{
			get
			{
				return this._innerDescriptor.ActionBinding;
			}
			set
			{
				this._innerDescriptor.ActionBinding = value;
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x0600053B RID: 1339 RVA: 0x00012672 File Offset: 0x00010872
		public override Collection<HttpMethod> SupportedHttpMethods
		{
			get
			{
				return this._innerDescriptor.SupportedHttpMethods;
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x0600053C RID: 1340 RVA: 0x0001267F File Offset: 0x0001087F
		public override string ActionName
		{
			get
			{
				return this._innerDescriptor.ActionName;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x0600053D RID: 1341 RVA: 0x0001268C File Offset: 0x0001088C
		public override IActionResultConverter ResultConverter
		{
			get
			{
				return this._innerDescriptor.ResultConverter;
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x0600053E RID: 1342 RVA: 0x00012699 File Offset: 0x00010899
		public override Type ReturnType
		{
			get
			{
				return this._innerDescriptor.ReturnType;
			}
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x00012748 File Offset: 0x00010948
		public override Task<object> ExecuteAsync(HttpControllerContext controllerContext, IDictionary<string, object> arguments, CancellationToken cancellationToken)
		{
			Action<TraceRecord> beginTrace = delegate(TraceRecord tr)
			{
				tr.Message = Error.Format(SRResources.TraceInvokingAction, new object[]
				{
					FormattingUtilities.ActionInvokeToString(this.ActionName, arguments)
				});
			};
			Func<Task<object>> execute = () => this._innerDescriptor.ExecuteAsync(controllerContext, arguments, cancellationToken);
			Action<TraceRecord, object> endTrace = delegate(TraceRecord tr, object value)
			{
				tr.Message = Error.Format(SRResources.TraceActionReturnValue, new object[]
				{
					FormattingUtilities.ValueToString(value, CultureInfo.CurrentCulture)
				});
			};
			Action<TraceRecord> errorTrace = null;
			return this._traceWriter.TraceBeginEndAsync(controllerContext.Request, TraceCategories.ActionCategory, TraceLevel.Info, this._innerDescriptor.GetType().Name, "ExecuteAsync", beginTrace, execute, endTrace, errorTrace);
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x000127E8 File Offset: 0x000109E8
		public override Collection<T> GetCustomAttributes<T>()
		{
			return this._innerDescriptor.GetCustomAttributes<T>();
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x000127F8 File Offset: 0x000109F8
		public override Collection<IFilter> GetFilters()
		{
			List<IFilter> list = new List<IFilter>(this._innerDescriptor.GetFilters());
			List<IFilter> list2 = new List<IFilter>(list.Count);
			for (int i = 0; i < list.Count; i++)
			{
				if (FilterTracer.IsFilterTracer(list[i]))
				{
					list2.Add(list[i]);
				}
				else
				{
					IEnumerable<IFilter> enumerable = FilterTracer.CreateFilterTracers(list[i], this._traceWriter);
					foreach (IFilter item in enumerable)
					{
						list2.Add(item);
					}
				}
			}
			return new Collection<IFilter>(list2);
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x000128AC File Offset: 0x00010AAC
		public override Collection<FilterInfo> GetFilterPipeline()
		{
			List<FilterInfo> list = new List<FilterInfo>(this._innerDescriptor.GetFilterPipeline());
			List<FilterInfo> list2 = new List<FilterInfo>(list.Count);
			for (int i = 0; i < list.Count; i++)
			{
				if (FilterTracer.IsFilterTracer(list[i].Instance))
				{
					list2.Add(list[i]);
				}
				else
				{
					IEnumerable<FilterInfo> enumerable = FilterTracer.CreateFilterTracers(list[i], this._traceWriter);
					foreach (FilterInfo item in enumerable)
					{
						list2.Add(item);
					}
				}
			}
			return new Collection<FilterInfo>(list2);
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x00012964 File Offset: 0x00010B64
		public override Collection<HttpParameterDescriptor> GetParameters()
		{
			return this._innerDescriptor.GetParameters();
		}

		// Token: 0x04000185 RID: 389
		private const string ExecuteMethodName = "ExecuteAsync";

		// Token: 0x04000186 RID: 390
		private readonly HttpActionDescriptor _innerDescriptor;

		// Token: 0x04000187 RID: 391
		private readonly ITraceWriter _traceWriter;
	}
}
