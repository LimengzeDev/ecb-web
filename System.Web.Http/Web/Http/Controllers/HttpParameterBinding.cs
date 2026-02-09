using System;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Metadata;

namespace System.Web.Http.Controllers
{
	// Token: 0x02000032 RID: 50
	public abstract class HttpParameterBinding
	{
		// Token: 0x06000103 RID: 259 RVA: 0x00005A20 File Offset: 0x00003C20
		protected HttpParameterBinding(HttpParameterDescriptor descriptor)
		{
			if (descriptor == null)
			{
				throw Error.ArgumentNull("descriptor");
			}
			this._descriptor = descriptor;
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x06000104 RID: 260 RVA: 0x00005A3D File Offset: 0x00003C3D
		public virtual bool WillReadBody
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x06000105 RID: 261 RVA: 0x00005A40 File Offset: 0x00003C40
		public bool IsValid
		{
			get
			{
				return this.ErrorMessage == null;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x06000106 RID: 262 RVA: 0x00005A4B File Offset: 0x00003C4B
		public virtual string ErrorMessage
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000107 RID: 263 RVA: 0x00005A4E File Offset: 0x00003C4E
		public HttpParameterDescriptor Descriptor
		{
			get
			{
				return this._descriptor;
			}
		}

		// Token: 0x06000108 RID: 264
		public abstract Task ExecuteBindingAsync(ModelMetadataProvider metadataProvider, HttpActionContext actionContext, CancellationToken cancellationToken);

		// Token: 0x06000109 RID: 265 RVA: 0x00005A58 File Offset: 0x00003C58
		protected object GetValue(HttpActionContext actionContext)
		{
			if (actionContext == null)
			{
				throw Error.ArgumentNull("actionContext");
			}
			object result;
			actionContext.ActionArguments.TryGetValue(this.Descriptor.ParameterName, out result);
			return result;
		}

		// Token: 0x0600010A RID: 266 RVA: 0x00005A8D File Offset: 0x00003C8D
		protected void SetValue(HttpActionContext actionContext, object value)
		{
			if (actionContext == null)
			{
				throw Error.ArgumentNull("actionContext");
			}
			actionContext.ActionArguments[this.Descriptor.ParameterName] = value;
		}

		// Token: 0x0400004A RID: 74
		private readonly HttpParameterDescriptor _descriptor;
	}
}
