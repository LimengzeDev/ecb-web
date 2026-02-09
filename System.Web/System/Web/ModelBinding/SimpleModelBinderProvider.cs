using System;

namespace System.Web.ModelBinding
{
	// Token: 0x02000686 RID: 1670
	public sealed class SimpleModelBinderProvider : ModelBinderProvider
	{
		// Token: 0x060050FC RID: 20732 RVA: 0x0011708C File Offset: 0x0011528C
		public SimpleModelBinderProvider(Type modelType, IModelBinder modelBinder)
		{
			if (modelType == null)
			{
				throw new ArgumentNullException("modelType");
			}
			if (modelBinder == null)
			{
				throw new ArgumentNullException("modelBinder");
			}
			this._modelType = modelType;
			this._modelBinderFactory = (() => modelBinder);
		}

		// Token: 0x060050FD RID: 20733 RVA: 0x001170EC File Offset: 0x001152EC
		public SimpleModelBinderProvider(Type modelType, Func<IModelBinder> modelBinderFactory)
		{
			if (modelType == null)
			{
				throw new ArgumentNullException("modelType");
			}
			if (modelBinderFactory == null)
			{
				throw new ArgumentNullException("modelBinderFactory");
			}
			this._modelType = modelType;
			this._modelBinderFactory = modelBinderFactory;
		}

		// Token: 0x1700173E RID: 5950
		// (get) Token: 0x060050FE RID: 20734 RVA: 0x00117124 File Offset: 0x00115324
		public Type ModelType
		{
			get
			{
				return this._modelType;
			}
		}

		// Token: 0x1700173F RID: 5951
		// (get) Token: 0x060050FF RID: 20735 RVA: 0x0011712C File Offset: 0x0011532C
		// (set) Token: 0x06005100 RID: 20736 RVA: 0x00117134 File Offset: 0x00115334
		public bool SuppressPrefixCheck { get; set; }

		// Token: 0x06005101 RID: 20737 RVA: 0x00117140 File Offset: 0x00115340
		public override IModelBinder GetBinder(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			ModelBinderUtil.ValidateBindingContext(bindingContext);
			if (bindingContext.ModelType == this.ModelType && (this.SuppressPrefixCheck || bindingContext.UnvalidatedValueProvider.ContainsPrefix(bindingContext.ModelName)))
			{
				return this._modelBinderFactory();
			}
			return null;
		}

		// Token: 0x04002AD7 RID: 10967
		private readonly Func<IModelBinder> _modelBinderFactory;

		// Token: 0x04002AD8 RID: 10968
		private readonly Type _modelType;
	}
}
