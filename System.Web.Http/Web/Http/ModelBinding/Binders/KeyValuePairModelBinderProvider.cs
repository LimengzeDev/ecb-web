using System;
using System.Collections.Generic;

namespace System.Web.Http.ModelBinding.Binders
{
	// Token: 0x020000BB RID: 187
	public sealed class KeyValuePairModelBinderProvider : ModelBinderProvider
	{
		// Token: 0x06000443 RID: 1091 RVA: 0x00010458 File Offset: 0x0000E658
		public override IModelBinder GetBinder(HttpConfiguration configuration, Type modelType)
		{
			Type typeFromHandle = typeof(KeyValuePair<, >);
			Type typeFromHandle2 = typeof(KeyValuePairModelBinder<, >);
			return ModelBindingHelper.GetPossibleBinderInstance(modelType, typeFromHandle, typeFromHandle2);
		}
	}
}
