using System;

namespace System.Web.Http.ModelBinding.Binders
{
	// Token: 0x020000F4 RID: 244
	public sealed class MutableObjectModelBinderProvider : ModelBinderProvider
	{
		// Token: 0x06000647 RID: 1607 RVA: 0x00016CBC File Offset: 0x00014EBC
		public override IModelBinder GetBinder(HttpConfiguration configuration, Type modelType)
		{
			if (!MutableObjectModelBinder.CanBindType(modelType))
			{
				return null;
			}
			return new MutableObjectModelBinder();
		}
	}
}
