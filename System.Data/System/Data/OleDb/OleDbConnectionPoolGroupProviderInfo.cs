using System;
using System.Data.ProviderBase;

namespace System.Data.OleDb
{
	// Token: 0x02000246 RID: 582
	internal sealed class OleDbConnectionPoolGroupProviderInfo : DbConnectionPoolGroupProviderInfo
	{
		// Token: 0x060024D4 RID: 9428 RVA: 0x000FC4F4 File Offset: 0x000FB8F4
		internal OleDbConnectionPoolGroupProviderInfo()
		{
		}

		// Token: 0x170005EC RID: 1516
		// (get) Token: 0x060024D5 RID: 9429 RVA: 0x000FC508 File Offset: 0x000FB908
		internal bool HasQuoteFix
		{
			get
			{
				return this._hasQuoteFix;
			}
		}

		// Token: 0x170005ED RID: 1517
		// (get) Token: 0x060024D6 RID: 9430 RVA: 0x000FC51C File Offset: 0x000FB91C
		internal string QuotePrefix
		{
			get
			{
				return this._quotePrefix;
			}
		}

		// Token: 0x170005EE RID: 1518
		// (get) Token: 0x060024D7 RID: 9431 RVA: 0x000FC530 File Offset: 0x000FB930
		internal string QuoteSuffix
		{
			get
			{
				return this._quoteSuffix;
			}
		}

		// Token: 0x060024D8 RID: 9432 RVA: 0x000FC544 File Offset: 0x000FB944
		internal void SetQuoteFix(string prefix, string suffix)
		{
			this._quotePrefix = prefix;
			this._quoteSuffix = suffix;
			this._hasQuoteFix = true;
		}

		// Token: 0x040015A4 RID: 5540
		private bool _hasQuoteFix;

		// Token: 0x040015A5 RID: 5541
		private string _quotePrefix;

		// Token: 0x040015A6 RID: 5542
		private string _quoteSuffix;
	}
}
