using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Metadata;

namespace System.Web.Http.Controllers
{
	// Token: 0x02000037 RID: 55
	public class HttpActionBinding
	{
		// Token: 0x06000124 RID: 292 RVA: 0x00006350 File Offset: 0x00004550
		public HttpActionBinding()
		{
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00006358 File Offset: 0x00004558
		public HttpActionBinding(HttpActionDescriptor actionDescriptor, HttpParameterBinding[] bindings)
		{
			this.ActionDescriptor = actionDescriptor;
			this.ParameterBindings = bindings;
		}

		// Token: 0x17000032 RID: 50
		// (get) Token: 0x06000126 RID: 294 RVA: 0x0000636E File Offset: 0x0000456E
		// (set) Token: 0x06000127 RID: 295 RVA: 0x00006376 File Offset: 0x00004576
		public HttpActionDescriptor ActionDescriptor
		{
			get
			{
				return this._actionDescriptor;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this._actionDescriptor = value;
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x06000128 RID: 296 RVA: 0x0000638D File Offset: 0x0000458D
		// (set) Token: 0x06000129 RID: 297 RVA: 0x00006395 File Offset: 0x00004595
		public HttpParameterBinding[] ParameterBindings
		{
			get
			{
				return this._parameterBindings;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this._parameterBindings = value;
			}
		}

		// Token: 0x0600012A RID: 298 RVA: 0x000063D4 File Offset: 0x000045D4
		public virtual Task ExecuteBindingAsync(HttpActionContext actionContext, CancellationToken cancellationToken)
		{
			if (this._parameterBindings.Length == 0)
			{
				return TaskHelpers.Completed();
			}
			foreach (HttpParameterBinding httpParameterBinding in this.ParameterBindings)
			{
				if (!httpParameterBinding.IsValid)
				{
					return TaskHelpers.FromError(new InvalidOperationException(httpParameterBinding.ErrorMessage));
				}
			}
			if (this._metadataProvider == null)
			{
				HttpConfiguration configuration = actionContext.ControllerContext.Configuration;
				this._metadataProvider = configuration.Services.GetModelMetadataProvider();
			}
			IEnumerable<Task> asyncIterator = from parameterBinder in this.ParameterBindings
			select parameterBinder.ExecuteBindingAsync(this._metadataProvider, actionContext, cancellationToken);
			bool disposeEnumerator = false;
			return TaskHelpers.Iterate(asyncIterator, cancellationToken, disposeEnumerator);
		}

		// Token: 0x0400004F RID: 79
		private HttpActionDescriptor _actionDescriptor;

		// Token: 0x04000050 RID: 80
		private HttpParameterBinding[] _parameterBindings;

		// Token: 0x04000051 RID: 81
		private ModelMetadataProvider _metadataProvider;
	}
}
