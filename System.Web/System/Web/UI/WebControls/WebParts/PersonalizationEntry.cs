using System;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000558 RID: 1368
	public sealed class PersonalizationEntry
	{
		// Token: 0x060045A0 RID: 17824 RVA: 0x000E58D9 File Offset: 0x000E3AD9
		public PersonalizationEntry(object value, PersonalizationScope scope) : this(value, scope, false)
		{
		}

		// Token: 0x060045A1 RID: 17825 RVA: 0x000E58E4 File Offset: 0x000E3AE4
		public PersonalizationEntry(object value, PersonalizationScope scope, bool isSensitive)
		{
			PersonalizationProviderHelper.CheckPersonalizationScope(scope);
			this._value = value;
			this._scope = scope;
			this._isSensitive = isSensitive;
		}

		// Token: 0x17001486 RID: 5254
		// (get) Token: 0x060045A2 RID: 17826 RVA: 0x000E5907 File Offset: 0x000E3B07
		// (set) Token: 0x060045A3 RID: 17827 RVA: 0x000E590F File Offset: 0x000E3B0F
		public PersonalizationScope Scope
		{
			get
			{
				return this._scope;
			}
			set
			{
				if (value < PersonalizationScope.User || value > PersonalizationScope.Shared)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this._scope = value;
			}
		}

		// Token: 0x17001487 RID: 5255
		// (get) Token: 0x060045A4 RID: 17828 RVA: 0x000E592B File Offset: 0x000E3B2B
		// (set) Token: 0x060045A5 RID: 17829 RVA: 0x000E5933 File Offset: 0x000E3B33
		public object Value
		{
			get
			{
				return this._value;
			}
			set
			{
				this._value = value;
			}
		}

		// Token: 0x17001488 RID: 5256
		// (get) Token: 0x060045A6 RID: 17830 RVA: 0x000E593C File Offset: 0x000E3B3C
		// (set) Token: 0x060045A7 RID: 17831 RVA: 0x000E5944 File Offset: 0x000E3B44
		public bool IsSensitive
		{
			get
			{
				return this._isSensitive;
			}
			set
			{
				this._isSensitive = value;
			}
		}

		// Token: 0x04002670 RID: 9840
		private PersonalizationScope _scope;

		// Token: 0x04002671 RID: 9841
		private object _value;

		// Token: 0x04002672 RID: 9842
		private bool _isSensitive;
	}
}
