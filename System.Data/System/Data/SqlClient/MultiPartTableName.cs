using System;
using System.Data.Common;

namespace System.Data.SqlClient
{
	// Token: 0x02000227 RID: 551
	internal struct MultiPartTableName
	{
		// Token: 0x06002239 RID: 8761 RVA: 0x000EE60C File Offset: 0x000EDA0C
		internal MultiPartTableName(string[] parts)
		{
			this._multipartName = null;
			this._serverName = parts[0];
			this._catalogName = parts[1];
			this._schemaName = parts[2];
			this._tableName = parts[3];
		}

		// Token: 0x0600223A RID: 8762 RVA: 0x000EE644 File Offset: 0x000EDA44
		internal MultiPartTableName(string multipartName)
		{
			this._multipartName = multipartName;
			this._serverName = null;
			this._catalogName = null;
			this._schemaName = null;
			this._tableName = null;
		}

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x0600223B RID: 8763 RVA: 0x000EE674 File Offset: 0x000EDA74
		// (set) Token: 0x0600223C RID: 8764 RVA: 0x000EE690 File Offset: 0x000EDA90
		internal string ServerName
		{
			get
			{
				this.ParseMultipartName();
				return this._serverName;
			}
			set
			{
				this._serverName = value;
			}
		}

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x0600223D RID: 8765 RVA: 0x000EE6A4 File Offset: 0x000EDAA4
		// (set) Token: 0x0600223E RID: 8766 RVA: 0x000EE6C0 File Offset: 0x000EDAC0
		internal string CatalogName
		{
			get
			{
				this.ParseMultipartName();
				return this._catalogName;
			}
			set
			{
				this._catalogName = value;
			}
		}

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x0600223F RID: 8767 RVA: 0x000EE6D4 File Offset: 0x000EDAD4
		// (set) Token: 0x06002240 RID: 8768 RVA: 0x000EE6F0 File Offset: 0x000EDAF0
		internal string SchemaName
		{
			get
			{
				this.ParseMultipartName();
				return this._schemaName;
			}
			set
			{
				this._schemaName = value;
			}
		}

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x06002241 RID: 8769 RVA: 0x000EE704 File Offset: 0x000EDB04
		// (set) Token: 0x06002242 RID: 8770 RVA: 0x000EE720 File Offset: 0x000EDB20
		internal string TableName
		{
			get
			{
				this.ParseMultipartName();
				return this._tableName;
			}
			set
			{
				this._tableName = value;
			}
		}

		// Token: 0x06002243 RID: 8771 RVA: 0x000EE734 File Offset: 0x000EDB34
		private void ParseMultipartName()
		{
			if (this._multipartName != null)
			{
				string[] array = MultipartIdentifier.ParseMultipartIdentifier(this._multipartName, "[\"", "]\"", "SQL_TDSParserTableName", false);
				this._serverName = array[0];
				this._catalogName = array[1];
				this._schemaName = array[2];
				this._tableName = array[3];
				this._multipartName = null;
			}
		}

		// Token: 0x040014A8 RID: 5288
		private string _multipartName;

		// Token: 0x040014A9 RID: 5289
		private string _serverName;

		// Token: 0x040014AA RID: 5290
		private string _catalogName;

		// Token: 0x040014AB RID: 5291
		private string _schemaName;

		// Token: 0x040014AC RID: 5292
		private string _tableName;

		// Token: 0x040014AD RID: 5293
		internal static readonly MultiPartTableName Null = new MultiPartTableName(new string[4]);
	}
}
