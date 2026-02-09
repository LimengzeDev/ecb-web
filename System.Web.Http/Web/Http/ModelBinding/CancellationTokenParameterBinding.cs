using System;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Metadata;

namespace System.Web.Http.ModelBinding
{
	// Token: 0x02000034 RID: 52
	public class CancellationTokenParameterBinding : HttpParameterBinding
	{
		// Token: 0x06000114 RID: 276 RVA: 0x00005C94 File Offset: 0x00003E94
		public CancellationTokenParameterBinding(HttpParameterDescriptor descriptor) : base(descriptor)
		{
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00005CA0 File Offset: 0x00003EA0
		public override Task ExecuteBindingAsync(ModelMetadataProvider metadataProvider, HttpActionContext actionContext, CancellationToken cancellationToken)
		{
			string parameterName = base.Descriptor.ParameterName;
			actionContext.ActionArguments.Add(parameterName, cancellationToken);
			return TaskHelpers.Completed();
		}
	}
}
