using System;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Metadata;

namespace System.Web.Http.ModelBinding
{
	// Token: 0x02000035 RID: 53
	public class ErrorParameterBinding : HttpParameterBinding
	{
		// Token: 0x06000116 RID: 278 RVA: 0x00005CD0 File Offset: 0x00003ED0
		public ErrorParameterBinding(HttpParameterDescriptor descriptor, string message) : base(descriptor)
		{
			if (message == null)
			{
				throw Error.ArgumentNull(message);
			}
			this._message = message;
		}

		// Token: 0x17000031 RID: 49
		// (get) Token: 0x06000117 RID: 279 RVA: 0x00005CEA File Offset: 0x00003EEA
		public override string ErrorMessage
		{
			get
			{
				return this._message;
			}
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00005CF2 File Offset: 0x00003EF2
		public override Task ExecuteBindingAsync(ModelMetadataProvider metadataProvider, HttpActionContext actionContext, CancellationToken cancellationToken)
		{
			return TaskHelpers.FromError(new InvalidOperationException());
		}

		// Token: 0x0400004E RID: 78
		private readonly string _message;
	}
}
