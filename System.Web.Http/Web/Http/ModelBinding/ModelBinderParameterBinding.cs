using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Metadata;
using System.Web.Http.ValueProviders;
using System.Web.Http.ValueProviders.Providers;

namespace System.Web.Http.ModelBinding
{
	// Token: 0x02000042 RID: 66
	public class ModelBinderParameterBinding : HttpParameterBinding, IValueProviderParameterBinding
	{
		// Token: 0x0600017D RID: 381 RVA: 0x000078D6 File Offset: 0x00005AD6
		public ModelBinderParameterBinding(HttpParameterDescriptor descriptor, IModelBinder modelBinder, IEnumerable<ValueProviderFactory> valueProviderFactories) : base(descriptor)
		{
			if (modelBinder == null)
			{
				throw Error.ArgumentNull("modelBinder");
			}
			if (valueProviderFactories == null)
			{
				throw Error.ArgumentNull("valueProviderFactories");
			}
			this._binder = modelBinder;
			this._valueProviderFactories = valueProviderFactories.ToArray<ValueProviderFactory>();
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x0600017E RID: 382 RVA: 0x0000790E File Offset: 0x00005B0E
		public IEnumerable<ValueProviderFactory> ValueProviderFactories
		{
			get
			{
				return this._valueProviderFactories;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x0600017F RID: 383 RVA: 0x00007916 File Offset: 0x00005B16
		public IModelBinder Binder
		{
			get
			{
				return this._binder;
			}
		}

		// Token: 0x06000180 RID: 384 RVA: 0x00007920 File Offset: 0x00005B20
		public override Task ExecuteBindingAsync(ModelMetadataProvider metadataProvider, HttpActionContext actionContext, CancellationToken cancellationToken)
		{
			string parameterName = base.Descriptor.ParameterName;
			ModelBindingContext modelBindingContext = this.GetModelBindingContext(metadataProvider, actionContext);
			object value = this._binder.BindModel(actionContext, modelBindingContext) ? modelBindingContext.Model : base.Descriptor.DefaultValue;
			base.SetValue(actionContext, value);
			return TaskHelpers.Completed();
		}

		// Token: 0x06000181 RID: 385 RVA: 0x00007974 File Offset: 0x00005B74
		private ModelBindingContext GetModelBindingContext(ModelMetadataProvider metadataProvider, HttpActionContext actionContext)
		{
			string parameterName = base.Descriptor.ParameterName;
			Type parameterType = base.Descriptor.ParameterType;
			string prefix = base.Descriptor.Prefix;
			IValueProvider valueProvider = CompositeValueProviderFactory.GetValueProvider(actionContext, this._valueProviderFactories);
			return new ModelBindingContext
			{
				ModelName = (prefix ?? parameterName),
				FallbackToEmptyPrefix = (prefix == null),
				ModelMetadata = metadataProvider.GetMetadataForType(null, parameterType),
				ModelState = actionContext.ModelState,
				ValueProvider = valueProvider
			};
		}

		// Token: 0x04000071 RID: 113
		private readonly ValueProviderFactory[] _valueProviderFactories;

		// Token: 0x04000072 RID: 114
		private readonly IModelBinder _binder;
	}
}
