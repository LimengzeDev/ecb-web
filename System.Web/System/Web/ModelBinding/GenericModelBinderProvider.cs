using System;

namespace System.Web.ModelBinding
{
	// Token: 0x02000670 RID: 1648
	public sealed class GenericModelBinderProvider : ModelBinderProvider
	{
		// Token: 0x06005070 RID: 20592 RVA: 0x001157F8 File Offset: 0x001139F8
		public GenericModelBinderProvider(Type modelType, IModelBinder modelBinder)
		{
			if (modelType == null)
			{
				throw new ArgumentNullException("modelType");
			}
			if (modelBinder == null)
			{
				throw new ArgumentNullException("modelBinder");
			}
			GenericModelBinderProvider.ValidateParameters(modelType, null);
			this._modelType = modelType;
			this._modelBinderFactory = ((Type[] _) => modelBinder);
		}

		// Token: 0x06005071 RID: 20593 RVA: 0x00115860 File Offset: 0x00113A60
		public GenericModelBinderProvider(Type modelType, Type modelBinderType)
		{
			GenericModelBinderProvider.<>c__DisplayClass3_1 CS$<>8__locals1 = new GenericModelBinderProvider.<>c__DisplayClass3_1();
			CS$<>8__locals1.modelBinderType = modelBinderType;
			base..ctor();
			if (modelType == null)
			{
				throw new ArgumentNullException("modelType");
			}
			if (CS$<>8__locals1.modelBinderType == null)
			{
				throw new ArgumentNullException("modelBinderType");
			}
			GenericModelBinderProvider.ValidateParameters(modelType, CS$<>8__locals1.modelBinderType);
			bool modelBinderTypeIsOpenGeneric = CS$<>8__locals1.modelBinderType.IsGenericTypeDefinition;
			this._modelType = modelType;
			this._modelBinderFactory = delegate(Type[] typeArguments)
			{
				Type type = modelBinderTypeIsOpenGeneric ? CS$<>8__locals1.modelBinderType.MakeGenericType(typeArguments) : CS$<>8__locals1.modelBinderType;
				return (IModelBinder)Activator.CreateInstance(type);
			};
		}

		// Token: 0x06005072 RID: 20594 RVA: 0x001158FF File Offset: 0x00113AFF
		public GenericModelBinderProvider(Type modelType, Func<Type[], IModelBinder> modelBinderFactory)
		{
			if (modelType == null)
			{
				throw new ArgumentNullException("modelType");
			}
			if (modelBinderFactory == null)
			{
				throw new ArgumentNullException("modelBinderFactory");
			}
			GenericModelBinderProvider.ValidateParameters(modelType, null);
			this._modelType = modelType;
			this._modelBinderFactory = modelBinderFactory;
		}

		// Token: 0x1700172A RID: 5930
		// (get) Token: 0x06005073 RID: 20595 RVA: 0x0011593E File Offset: 0x00113B3E
		public Type ModelType
		{
			get
			{
				return this._modelType;
			}
		}

		// Token: 0x1700172B RID: 5931
		// (get) Token: 0x06005074 RID: 20596 RVA: 0x00115946 File Offset: 0x00113B46
		// (set) Token: 0x06005075 RID: 20597 RVA: 0x0011594E File Offset: 0x00113B4E
		public bool SuppressPrefixCheck { get; set; }

		// Token: 0x06005076 RID: 20598 RVA: 0x00115958 File Offset: 0x00113B58
		public override IModelBinder GetBinder(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			ModelBinderUtil.ValidateBindingContext(bindingContext);
			Type[] array = null;
			if (this.ModelType.IsInterface)
			{
				Type type = TypeHelpers.ExtractGenericInterface(bindingContext.ModelType, this.ModelType);
				if (type != null)
				{
					array = type.GetGenericArguments();
				}
			}
			else
			{
				array = TypeHelpers.GetTypeArgumentsIfMatch(bindingContext.ModelType, this.ModelType);
			}
			if (array != null && (this.SuppressPrefixCheck || bindingContext.UnvalidatedValueProvider.ContainsPrefix(bindingContext.ModelName)))
			{
				return this._modelBinderFactory(array);
			}
			return null;
		}

		// Token: 0x06005077 RID: 20599 RVA: 0x001159DC File Offset: 0x00113BDC
		private static void ValidateParameters(Type modelType, Type modelBinderType)
		{
			if (!modelType.IsGenericTypeDefinition)
			{
				throw Error.GenericModelBinderProvider_ParameterMustSpecifyOpenGenericType(modelType, "modelType");
			}
			if (modelBinderType != null)
			{
				if (!typeof(IModelBinder).IsAssignableFrom(modelBinderType))
				{
					throw Error.Common_TypeMustImplementInterface(modelBinderType, typeof(IModelBinder), "modelBinderType");
				}
				if (modelBinderType.IsGenericTypeDefinition && modelType.GetGenericArguments().Length != modelBinderType.GetGenericArguments().Length)
				{
					throw Error.GenericModelBinderProvider_TypeArgumentCountMismatch(modelType, modelBinderType);
				}
			}
		}

		// Token: 0x04002AC0 RID: 10944
		private readonly Func<Type[], IModelBinder> _modelBinderFactory;

		// Token: 0x04002AC1 RID: 10945
		private readonly Type _modelType;
	}
}
