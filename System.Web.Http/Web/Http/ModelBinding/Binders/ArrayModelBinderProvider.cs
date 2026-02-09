using System;

namespace System.Web.Http.ModelBinding.Binders
{
	// Token: 0x020000AD RID: 173
	public sealed class ArrayModelBinderProvider : ModelBinderProvider
	{
		// Token: 0x060003FA RID: 1018 RVA: 0x0000FB20 File Offset: 0x0000DD20
		public override IModelBinder GetBinder(HttpConfiguration configuration, Type modelType)
		{
			if (modelType == null)
			{
				throw Error.ArgumentNull("modelType");
			}
			if (!modelType.IsArray)
			{
				return null;
			}
			Type elementType = modelType.GetElementType();
			return (IModelBinder)Activator.CreateInstance(typeof(ArrayModelBinder<>).MakeGenericType(new Type[]
			{
				elementType
			}));
		}
	}
}
