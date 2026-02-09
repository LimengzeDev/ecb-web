using System;
using System.Runtime.Serialization;

namespace System.Data.Common
{
	// Token: 0x02000308 RID: 776
	[Serializable]
	internal sealed class NameValuePair
	{
		// Token: 0x0600311E RID: 12574 RVA: 0x00132CFC File Offset: 0x001320FC
		internal NameValuePair(string name, string value, int length)
		{
			this._name = name;
			this._value = value;
			this._length = length;
		}

		// Token: 0x17000813 RID: 2067
		// (get) Token: 0x0600311F RID: 12575 RVA: 0x00132D24 File Offset: 0x00132124
		internal int Length
		{
			get
			{
				return this._length;
			}
		}

		// Token: 0x17000814 RID: 2068
		// (get) Token: 0x06003120 RID: 12576 RVA: 0x00132D38 File Offset: 0x00132138
		internal string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000815 RID: 2069
		// (get) Token: 0x06003121 RID: 12577 RVA: 0x00132D4C File Offset: 0x0013214C
		// (set) Token: 0x06003122 RID: 12578 RVA: 0x00132D60 File Offset: 0x00132160
		internal NameValuePair Next
		{
			get
			{
				return this._next;
			}
			set
			{
				if (this._next != null || value == null)
				{
					throw ADP.InternalError(ADP.InternalErrorCode.NameValuePairNext);
				}
				this._next = value;
			}
		}

		// Token: 0x17000816 RID: 2070
		// (get) Token: 0x06003123 RID: 12579 RVA: 0x00132D88 File Offset: 0x00132188
		internal string Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x04001D68 RID: 7528
		private readonly string _name;

		// Token: 0x04001D69 RID: 7529
		private readonly string _value;

		// Token: 0x04001D6A RID: 7530
		[OptionalField(VersionAdded = 2)]
		private readonly int _length;

		// Token: 0x04001D6B RID: 7531
		private NameValuePair _next;
	}
}
