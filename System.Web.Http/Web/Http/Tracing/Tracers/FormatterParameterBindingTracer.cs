using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.Http;
using System.Net.Http.Formatting;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Metadata;
using System.Web.Http.ModelBinding;
using System.Web.Http.Properties;

namespace System.Web.Http.Tracing.Tracers
{
	// Token: 0x020000E0 RID: 224
	internal class FormatterParameterBindingTracer : FormatterParameterBinding
	{
		// Token: 0x06000595 RID: 1429 RVA: 0x00014282 File Offset: 0x00012482
		public FormatterParameterBindingTracer(FormatterParameterBinding innerBinding, ITraceWriter traceWriter) : base(innerBinding.Descriptor, innerBinding.Formatters, innerBinding.BodyModelValidator)
		{
			this._innerBinding = innerBinding;
			this._traceWriter = traceWriter;
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000596 RID: 1430 RVA: 0x000142AA File Offset: 0x000124AA
		public override string ErrorMessage
		{
			get
			{
				return this._innerBinding.ErrorMessage;
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x06000597 RID: 1431 RVA: 0x000142B7 File Offset: 0x000124B7
		public override bool WillReadBody
		{
			get
			{
				return this._innerBinding.WillReadBody;
			}
		}

		// Token: 0x06000598 RID: 1432 RVA: 0x000142C4 File Offset: 0x000124C4
		public override Task<object> ReadContentAsync(HttpRequestMessage request, Type type, IEnumerable<MediaTypeFormatter> formatters, IFormatterLogger formatterLogger)
		{
			return this._innerBinding.ReadContentAsync(request, type, this.CreateFormatterTracers(request, formatters), formatterLogger);
		}

		// Token: 0x06000599 RID: 1433 RVA: 0x000143CC File Offset: 0x000125CC
		public override Task ExecuteBindingAsync(ModelMetadataProvider metadataProvider, HttpActionContext actionContext, CancellationToken cancellationToken)
		{
			Action<TraceRecord> beginTrace = delegate(TraceRecord tr)
			{
				tr.Message = Error.Format(SRResources.TraceBeginParameterBind, new object[]
				{
					this._innerBinding.Descriptor.ParameterName
				});
			};
			Func<Task> execute = () => this._innerBinding.ExecuteBindingAsync(metadataProvider, actionContext, cancellationToken);
			Action<TraceRecord> endTrace = delegate(TraceRecord tr)
			{
				string parameterName = this._innerBinding.Descriptor.ParameterName;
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
			return this._traceWriter.TraceBeginEndAsync(actionContext.Request, TraceCategories.ModelBindingCategory, TraceLevel.Info, this._innerBinding.GetType().Name, "ExecuteBindingAsync", beginTrace, execute, endTrace, errorTrace);
		}

		// Token: 0x0600059A RID: 1434 RVA: 0x0001445C File Offset: 0x0001265C
		private IEnumerable<MediaTypeFormatter> CreateFormatterTracers(HttpRequestMessage request, IEnumerable<MediaTypeFormatter> formatters)
		{
			List<MediaTypeFormatter> list = new List<MediaTypeFormatter>();
			foreach (MediaTypeFormatter formatter in formatters)
			{
				list.Add(MediaTypeFormatterTracer.CreateTracer(formatter, this._traceWriter, request));
			}
			return list;
		}

		// Token: 0x040001B8 RID: 440
		private const string ExecuteBindingAsyncMethodName = "ExecuteBindingAsync";

		// Token: 0x040001B9 RID: 441
		private FormatterParameterBinding _innerBinding;

		// Token: 0x040001BA RID: 442
		private ITraceWriter _traceWriter;
	}
}
