using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Metadata;
using System.Web.Http.ModelBinding;
using System.Web.Http.Properties;
using System.Web.Http.ValueProviders;

namespace System.Web.Http.Tracing.Tracers
{
	// Token: 0x020000E2 RID: 226
	internal class HttpParameterBindingTracer : HttpParameterBinding, IValueProviderParameterBinding
	{
		// Token: 0x060005A5 RID: 1445 RVA: 0x0001456E File Offset: 0x0001276E
		public HttpParameterBindingTracer(HttpParameterBinding innerBinding, ITraceWriter traceWriter) : base(innerBinding.Descriptor)
		{
			this.InnerBinding = innerBinding;
			this.TraceWriter = traceWriter;
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060005A6 RID: 1446 RVA: 0x0001458A File Offset: 0x0001278A
		// (set) Token: 0x060005A7 RID: 1447 RVA: 0x00014592 File Offset: 0x00012792
		private protected HttpParameterBinding InnerBinding { protected get; private set; }

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060005A8 RID: 1448 RVA: 0x0001459B File Offset: 0x0001279B
		// (set) Token: 0x060005A9 RID: 1449 RVA: 0x000145A3 File Offset: 0x000127A3
		private protected ITraceWriter TraceWriter { protected get; private set; }

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060005AA RID: 1450 RVA: 0x000145AC File Offset: 0x000127AC
		public override string ErrorMessage
		{
			get
			{
				return this.InnerBinding.ErrorMessage;
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060005AB RID: 1451 RVA: 0x000145B9 File Offset: 0x000127B9
		public override bool WillReadBody
		{
			get
			{
				return this.InnerBinding.WillReadBody;
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x060005AC RID: 1452 RVA: 0x000145C8 File Offset: 0x000127C8
		public IEnumerable<ValueProviderFactory> ValueProviderFactories
		{
			get
			{
				IValueProviderParameterBinding valueProviderParameterBinding = this.InnerBinding as IValueProviderParameterBinding;
				if (valueProviderParameterBinding == null)
				{
					return Enumerable.Empty<ValueProviderFactory>();
				}
				return valueProviderParameterBinding.ValueProviderFactories;
			}
		}

		// Token: 0x060005AD RID: 1453 RVA: 0x00014730 File Offset: 0x00012930
		public override Task ExecuteBindingAsync(ModelMetadataProvider metadataProvider, HttpActionContext actionContext, CancellationToken cancellationToken)
		{
			Action<TraceRecord> beginTrace = delegate(TraceRecord tr)
			{
				tr.Message = Error.Format(SRResources.TraceBeginParameterBind, new object[]
				{
					this.InnerBinding.Descriptor.ParameterName
				});
			};
			Func<Task> execute = () => this.InnerBinding.ExecuteBindingAsync(metadataProvider, actionContext, cancellationToken);
			Action<TraceRecord> endTrace = delegate(TraceRecord tr)
			{
				string parameterName = this.InnerBinding.Descriptor.ParameterName;
				if (!actionContext.ModelState.IsValid && actionContext.ModelState.ContainsKey(parameterName))
				{
					tr.Message = Error.Format(SRResources.TraceModelStateInvalidMessage, new object[]
					{
						FormattingUtilities.ModelStateToString(actionContext.ModelState)
					});
					return;
				}
				tr.Message = (actionContext.ActionArguments.ContainsKey(parameterName) ? Error.Format(SRResources.TraceEndParameterBind, new object[]
				{
					parameterName,
					FormattingUtilities.ValueToString(actionContext.ActionArguments[parameterName], CultureInfo.CurrentCulture)
				}) : Error.Format(SRResources.TraceEndParameterBindNoBind, new object[]
				{
					parameterName
				}));
			};
			Action<TraceRecord> errorTrace = null;
			return this.TraceWriter.TraceBeginEndAsync(actionContext.Request, TraceCategories.ModelBindingCategory, TraceLevel.Info, this.InnerBinding.GetType().Name, "ExecuteBindingAsync", beginTrace, execute, endTrace, errorTrace);
		}

		// Token: 0x040001BC RID: 444
		private const string ExecuteBindingAsyncMethodName = "ExecuteBindingAsync";
	}
}
