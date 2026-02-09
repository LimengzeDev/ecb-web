using System;

namespace System.Web.Compilation
{
	// Token: 0x02000843 RID: 2115
	public sealed class ImplicitResourceKey
	{
		// Token: 0x0600649D RID: 25757 RVA: 0x000031C1 File Offset: 0x000013C1
		public ImplicitResourceKey()
		{
		}

		// Token: 0x0600649E RID: 25758 RVA: 0x001606C6 File Offset: 0x0015E8C6
		public ImplicitResourceKey(string filter, string keyPrefix, string property)
		{
			this._filter = filter;
			this._keyPrefix = keyPrefix;
			this._property = property;
		}

		// Token: 0x17001C54 RID: 7252
		// (get) Token: 0x0600649F RID: 25759 RVA: 0x001606E3 File Offset: 0x0015E8E3
		// (set) Token: 0x060064A0 RID: 25760 RVA: 0x001606EB File Offset: 0x0015E8EB
		public string Filter
		{
			get
			{
				return this._filter;
			}
			set
			{
				this._filter = value;
			}
		}

		// Token: 0x17001C55 RID: 7253
		// (get) Token: 0x060064A1 RID: 25761 RVA: 0x001606F4 File Offset: 0x0015E8F4
		// (set) Token: 0x060064A2 RID: 25762 RVA: 0x001606FC File Offset: 0x0015E8FC
		public string KeyPrefix
		{
			get
			{
				return this._keyPrefix;
			}
			set
			{
				this._keyPrefix = value;
			}
		}

		// Token: 0x17001C56 RID: 7254
		// (get) Token: 0x060064A3 RID: 25763 RVA: 0x00160705 File Offset: 0x0015E905
		// (set) Token: 0x060064A4 RID: 25764 RVA: 0x0016070D File Offset: 0x0015E90D
		public string Property
		{
			get
			{
				return this._property;
			}
			set
			{
				this._property = value;
			}
		}

		// Token: 0x040033EB RID: 13291
		private string _filter;

		// Token: 0x040033EC RID: 13292
		private string _keyPrefix;

		// Token: 0x040033ED RID: 13293
		private string _property;
	}
}
