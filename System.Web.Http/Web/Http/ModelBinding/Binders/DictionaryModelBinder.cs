using System;
using System.Collections.Generic;
using System.Web.Http.Controllers;
using System.Web.Http.Internal;

namespace System.Web.Http.ModelBinding.Binders
{
	// Token: 0x020000B7 RID: 183
	public class DictionaryModelBinder<TKey, TValue> : CollectionModelBinder<KeyValuePair<TKey, TValue>>
	{
		// Token: 0x0600041C RID: 1052 RVA: 0x00010091 File Offset: 0x0000E291
		protected override bool CreateOrReplaceCollection(HttpActionContext actionContext, ModelBindingContext bindingContext, IList<KeyValuePair<TKey, TValue>> newCollection)
		{
			CollectionModelBinderUtil.CreateOrReplaceDictionary<TKey, TValue>(bindingContext, newCollection, () => new Dictionary<TKey, TValue>());
			return true;
		}
	}
}
