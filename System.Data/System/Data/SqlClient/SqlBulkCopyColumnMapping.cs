using System;
using System.Data.Common;

namespace System.Data.SqlClient
{
	// Token: 0x020001AA RID: 426
	public sealed class SqlBulkCopyColumnMapping
	{
		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06001904 RID: 6404 RVA: 0x000B2B80 File Offset: 0x000B1F80
		// (set) Token: 0x06001905 RID: 6405 RVA: 0x000B2BA4 File Offset: 0x000B1FA4
		public string DestinationColumn
		{
			get
			{
				if (this._destinationColumnName != null)
				{
					return this._destinationColumnName;
				}
				return string.Empty;
			}
			set
			{
				this._destinationColumnOrdinal = (this._internalDestinationColumnOrdinal = -1);
				this._destinationColumnName = value;
			}
		}

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06001906 RID: 6406 RVA: 0x000B2BC8 File Offset: 0x000B1FC8
		// (set) Token: 0x06001907 RID: 6407 RVA: 0x000B2BDC File Offset: 0x000B1FDC
		public int DestinationOrdinal
		{
			get
			{
				return this._destinationColumnOrdinal;
			}
			set
			{
				if (value >= 0)
				{
					this._destinationColumnName = null;
					this._internalDestinationColumnOrdinal = value;
					this._destinationColumnOrdinal = value;
					return;
				}
				throw ADP.IndexOutOfRange(value);
			}
		}

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06001908 RID: 6408 RVA: 0x000B2C0C File Offset: 0x000B200C
		// (set) Token: 0x06001909 RID: 6409 RVA: 0x000B2C30 File Offset: 0x000B2030
		public string SourceColumn
		{
			get
			{
				if (this._sourceColumnName != null)
				{
					return this._sourceColumnName;
				}
				return string.Empty;
			}
			set
			{
				this._sourceColumnOrdinal = (this._internalSourceColumnOrdinal = -1);
				this._sourceColumnName = value;
			}
		}

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x0600190A RID: 6410 RVA: 0x000B2C54 File Offset: 0x000B2054
		// (set) Token: 0x0600190B RID: 6411 RVA: 0x000B2C68 File Offset: 0x000B2068
		public int SourceOrdinal
		{
			get
			{
				return this._sourceColumnOrdinal;
			}
			set
			{
				if (value >= 0)
				{
					this._sourceColumnName = null;
					this._internalSourceColumnOrdinal = value;
					this._sourceColumnOrdinal = value;
					return;
				}
				throw ADP.IndexOutOfRange(value);
			}
		}

		// Token: 0x0600190C RID: 6412 RVA: 0x000B2C98 File Offset: 0x000B2098
		public SqlBulkCopyColumnMapping()
		{
			this._internalSourceColumnOrdinal = -1;
		}

		// Token: 0x0600190D RID: 6413 RVA: 0x000B2CB4 File Offset: 0x000B20B4
		public SqlBulkCopyColumnMapping(string sourceColumn, string destinationColumn)
		{
			this.SourceColumn = sourceColumn;
			this.DestinationColumn = destinationColumn;
		}

		// Token: 0x0600190E RID: 6414 RVA: 0x000B2CD8 File Offset: 0x000B20D8
		public SqlBulkCopyColumnMapping(int sourceColumnOrdinal, string destinationColumn)
		{
			this.SourceOrdinal = sourceColumnOrdinal;
			this.DestinationColumn = destinationColumn;
		}

		// Token: 0x0600190F RID: 6415 RVA: 0x000B2CFC File Offset: 0x000B20FC
		public SqlBulkCopyColumnMapping(string sourceColumn, int destinationOrdinal)
		{
			this.SourceColumn = sourceColumn;
			this.DestinationOrdinal = destinationOrdinal;
		}

		// Token: 0x06001910 RID: 6416 RVA: 0x000B2D20 File Offset: 0x000B2120
		public SqlBulkCopyColumnMapping(int sourceColumnOrdinal, int destinationOrdinal)
		{
			this.SourceOrdinal = sourceColumnOrdinal;
			this.DestinationOrdinal = destinationOrdinal;
		}

		// Token: 0x04000EE8 RID: 3816
		internal string _destinationColumnName;

		// Token: 0x04000EE9 RID: 3817
		internal int _destinationColumnOrdinal;

		// Token: 0x04000EEA RID: 3818
		internal string _sourceColumnName;

		// Token: 0x04000EEB RID: 3819
		internal int _sourceColumnOrdinal;

		// Token: 0x04000EEC RID: 3820
		internal int _internalDestinationColumnOrdinal;

		// Token: 0x04000EED RID: 3821
		internal int _internalSourceColumnOrdinal;
	}
}
