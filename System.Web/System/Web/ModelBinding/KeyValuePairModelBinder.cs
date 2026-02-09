using System;
using System.Collections.Generic;

namespace System.Web.ModelBinding
{
	// Token: 0x02000674 RID: 1652
	public sealed class KeyValuePairModelBinder<TKey, TValue> : IModelBinder
	{
		// Token: 0x1700172C RID: 5932
		// (get) Token: 0x0600507C RID: 20604 RVA: 0x00115B53 File Offset: 0x00113D53
		// (set) Token: 0x0600507D RID: 20605 RVA: 0x00115B6E File Offset: 0x00113D6E
		internal ModelMetadataProvider MetadataProvider
		{
			get
			{
				if (this._metadataProvider == null)
				{
					this._metadataProvider = ModelMetadataProviders.Current;
				}
				return this._metadataProvider;
			}
			set
			{
				this._metadataProvider = value;
			}
		}

		// Token: 0x0600507E RID: 20606 RVA: 0x00115B78 File Offset: 0x00113D78
		public bool BindModel(ModelBindingExecutionContext modelBindingExecutionContext, ModelBindingContext bindingContext)
		{
			ModelBinderUtil.ValidateBindingContext(bindingContext, typeof(KeyValuePair<TKey, TValue>), true);
			TKey key;
			bool flag = KeyValuePairModelBinderUtil.TryBindStrongModel<TKey>(modelBindingExecutionContext, bindingContext, "key", this.MetadataProvider, out key);
			TValue value;
			bool flag2 = KeyValuePairModelBinderUtil.TryBindStrongModel<TValue>(modelBindingExecutionContext, bindingContext, "value", this.MetadataProvider, out value);
			if (flag && flag2)
			{
				bindingContext.Model = new KeyValuePair<TKey, TValue>(key, value);
			}
			return flag || flag2;
		}

		// Token: 0x04002AC3 RID: 10947
		private ModelMetadataProvider _metadataProvider;
	}
}
