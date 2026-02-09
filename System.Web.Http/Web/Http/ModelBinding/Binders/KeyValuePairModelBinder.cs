using System;
using System.Collections.Generic;
using System.Web.Http.Controllers;
using System.Web.Http.Metadata;

namespace System.Web.Http.ModelBinding.Binders
{
	// Token: 0x020000BC RID: 188
	public sealed class KeyValuePairModelBinder<TKey, TValue> : IModelBinder
	{
		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000445 RID: 1093 RVA: 0x0001048D File Offset: 0x0000E68D
		// (set) Token: 0x06000446 RID: 1094 RVA: 0x00010495 File Offset: 0x0000E695
		internal ModelMetadataProvider MetadataProvider { private get; set; }

		// Token: 0x06000447 RID: 1095 RVA: 0x000104A0 File Offset: 0x0000E6A0
		public bool BindModel(HttpActionContext actionContext, ModelBindingContext bindingContext)
		{
			ModelMetadataProvider metadataProvider = this.MetadataProvider ?? actionContext.GetMetadataProvider();
			ModelBindingHelper.ValidateBindingContext(bindingContext, typeof(KeyValuePair<TKey, TValue>), true);
			TKey key;
			bool flag = actionContext.TryBindStrongModel(bindingContext, "key", metadataProvider, out key);
			TValue value;
			bool flag2 = actionContext.TryBindStrongModel(bindingContext, "value", metadataProvider, out value);
			if (flag && flag2)
			{
				bindingContext.Model = new KeyValuePair<TKey, TValue>(key, value);
			}
			return flag || flag2;
		}
	}
}
