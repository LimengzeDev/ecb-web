using System;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Properties;

namespace System.Web.Http.Tracing.Tracers
{
	// Token: 0x020000CE RID: 206
	internal class HttpActionBindingTracer : HttpActionBinding
	{
		// Token: 0x06000535 RID: 1333 RVA: 0x00012498 File Offset: 0x00010698
		public HttpActionBindingTracer(HttpActionBinding innerBinding, ITraceWriter traceWriter)
		{
			this._innerBinding = innerBinding;
			this._traceWriter = traceWriter;
			if (this._innerBinding.ParameterBindings != null)
			{
				base.ParameterBindings = this._innerBinding.ParameterBindings;
			}
			if (this._innerBinding.ActionDescriptor != null)
			{
				base.ActionDescriptor = this._innerBinding.ActionDescriptor;
			}
		}

		// Token: 0x06000536 RID: 1334 RVA: 0x000125AC File Offset: 0x000107AC
		public override Task ExecuteBindingAsync(HttpActionContext actionContext, CancellationToken cancellationToken)
		{
			Action<TraceRecord> beginTrace = null;
			Func<Task> execute = () => this._innerBinding.ExecuteBindingAsync(actionContext, cancellationToken);
			Action<TraceRecord> endTrace = delegate(TraceRecord tr)
			{
				if (!actionContext.ModelState.IsValid)
				{
					tr.Message = Error.Format(SRResources.TraceModelStateInvalidMessage, new object[]
					{
						FormattingUtilities.ModelStateToString(actionContext.ModelState)
					});
					return;
				}
				if (actionContext.ActionDescriptor.GetParameters().Count > 0)
				{
					tr.Message = Error.Format(SRResources.TraceValidModelState, new object[]
					{
						FormattingUtilities.ActionArgumentsToString(actionContext.ActionArguments)
					});
				}
			};
			Action<TraceRecord> errorTrace = null;
			return this._traceWriter.TraceBeginEndAsync(actionContext.ControllerContext.Request, TraceCategories.ModelBindingCategory, TraceLevel.Info, this._innerBinding.GetType().Name, "ExecuteBindingAsync", beginTrace, execute, endTrace, errorTrace);
		}

		// Token: 0x04000182 RID: 386
		private const string ExecuteBindingAsyncMethodName = "ExecuteBindingAsync";

		// Token: 0x04000183 RID: 387
		private readonly HttpActionBinding _innerBinding;

		// Token: 0x04000184 RID: 388
		private readonly ITraceWriter _traceWriter;
	}
}
