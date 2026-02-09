using System;
using System.Collections.Generic;

namespace System.Web.ModelBinding
{
	// Token: 0x0200063C RID: 1596
	public class DictionaryModelBinder<TKey, TValue> : CollectionModelBinder<KeyValuePair<TKey, TValue>>
	{
		// Token: 0x06004F1D RID: 20253 RVA: 0x00112DE5 File Offset: 0x00110FE5
		protected override bool CreateOrReplaceCollection(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext, IList<KeyValuePair<TKey, TValue>> newCollection)
		{
			CollectionModelBinderUtil.CreateOrReplaceDictionary<TKey, TValue>(bindingContext, newCollection, () => new Dictionary<TKey, TValue>());
			return true;
		}
	}
}
