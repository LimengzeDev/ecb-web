using System;
using System.Reflection;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000554 RID: 1364
	internal sealed class PersonalizablePropertyEntry
	{
		// Token: 0x0600455C RID: 17756 RVA: 0x000E4D1D File Offset: 0x000E2F1D
		public PersonalizablePropertyEntry(PropertyInfo pi, PersonalizableAttribute attr)
		{
			this._propertyInfo = pi;
			this._scope = attr.Scope;
			this._isSensitive = attr.IsSensitive;
		}

		// Token: 0x17001475 RID: 5237
		// (get) Token: 0x0600455D RID: 17757 RVA: 0x000E4D44 File Offset: 0x000E2F44
		public bool IsSensitive
		{
			get
			{
				return this._isSensitive;
			}
		}

		// Token: 0x17001476 RID: 5238
		// (get) Token: 0x0600455E RID: 17758 RVA: 0x000E4D4C File Offset: 0x000E2F4C
		public PersonalizationScope Scope
		{
			get
			{
				return this._scope;
			}
		}

		// Token: 0x17001477 RID: 5239
		// (get) Token: 0x0600455F RID: 17759 RVA: 0x000E4D54 File Offset: 0x000E2F54
		public PropertyInfo PropertyInfo
		{
			get
			{
				return this._propertyInfo;
			}
		}

		// Token: 0x04002662 RID: 9826
		private PropertyInfo _propertyInfo;

		// Token: 0x04002663 RID: 9827
		private PersonalizationScope _scope;

		// Token: 0x04002664 RID: 9828
		private bool _isSensitive;
	}
}
