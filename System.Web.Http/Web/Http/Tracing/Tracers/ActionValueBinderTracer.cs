using System;
using System.Web.Http.Controllers;
using System.Web.Http.ModelBinding;

namespace System.Web.Http.Tracing.Tracers
{
	// Token: 0x020000D5 RID: 213
	internal class ActionValueBinderTracer : IActionValueBinder
	{
		// Token: 0x06000561 RID: 1377 RVA: 0x000131AA File Offset: 0x000113AA
		public ActionValueBinderTracer(IActionValueBinder innerBinder, ITraceWriter traceWriter)
		{
			this._innerBinder = innerBinder;
			this._traceWriter = traceWriter;
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x000131C0 File Offset: 0x000113C0
		HttpActionBinding IActionValueBinder.GetBinding(HttpActionDescriptor actionDescriptor)
		{
			HttpActionBinding binding = this._innerBinder.GetBinding(actionDescriptor);
			HttpParameterBinding[] parameterBindings = binding.ParameterBindings;
			HttpParameterBinding[] array = new HttpParameterBinding[parameterBindings.Length];
			for (int i = 0; i < array.Length; i++)
			{
				HttpParameterBinding httpParameterBinding = parameterBindings[i];
				FormatterParameterBinding formatterParameterBinding = httpParameterBinding as FormatterParameterBinding;
				array[i] = ((formatterParameterBinding != null) ? new FormatterParameterBindingTracer(formatterParameterBinding, this._traceWriter) : new HttpParameterBindingTracer(httpParameterBinding, this._traceWriter));
			}
			binding.ParameterBindings = array;
			return new HttpActionBindingTracer(binding, this._traceWriter);
		}

		// Token: 0x04000198 RID: 408
		private readonly IActionValueBinder _innerBinder;

		// Token: 0x04000199 RID: 409
		private readonly ITraceWriter _traceWriter;
	}
}
