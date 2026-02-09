using System;
using System.Collections.Generic;
using System.Web.Http.Internal;

namespace System.Web.Http.ModelBinding.Binders
{
	// Token: 0x020000B6 RID: 182
	public sealed class DictionaryModelBinderProvider : ModelBinderProvider
	{
		// Token: 0x0600041A RID: 1050 RVA: 0x0001005C File Offset: 0x0000E25C
		public override IModelBinder GetBinder(HttpConfiguration configuration, Type modelType)
		{
			return CollectionModelBinderUtil.GetGenericBinder(typeof(IDictionary<, >), typeof(Dictionary<, >), typeof(DictionaryModelBinder<, >), modelType);
		}
	}
}
