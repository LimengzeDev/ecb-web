using System;
using System.Data.Common;

namespace System.Data.ProviderBase
{
	// Token: 0x020002B6 RID: 694
	internal abstract class DataReaderContainer
	{
		// Token: 0x06002A00 RID: 10752 RVA: 0x001171B8 File Offset: 0x001165B8
		internal static DataReaderContainer Create(IDataReader dataReader, bool returnProviderSpecificTypes)
		{
			if (returnProviderSpecificTypes)
			{
				DbDataReader dbDataReader = dataReader as DbDataReader;
				if (dbDataReader != null)
				{
					return new DataReaderContainer.ProviderSpecificDataReader(dataReader, dbDataReader);
				}
			}
			return new DataReaderContainer.CommonLanguageSubsetDataReader(dataReader);
		}

		// Token: 0x06002A01 RID: 10753 RVA: 0x001171E0 File Offset: 0x001165E0
		protected DataReaderContainer(IDataReader dataReader)
		{
			this._dataReader = dataReader;
		}

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x06002A02 RID: 10754 RVA: 0x001171FC File Offset: 0x001165FC
		internal int FieldCount
		{
			get
			{
				return this._fieldCount;
			}
		}

		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x06002A03 RID: 10755
		internal abstract bool ReturnProviderSpecificTypes { get; }

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x06002A04 RID: 10756
		protected abstract int VisibleFieldCount { get; }

		// Token: 0x06002A05 RID: 10757
		internal abstract Type GetFieldType(int ordinal);

		// Token: 0x06002A06 RID: 10758
		internal abstract object GetValue(int ordinal);

		// Token: 0x06002A07 RID: 10759
		internal abstract int GetValues(object[] values);

		// Token: 0x06002A08 RID: 10760 RVA: 0x00117210 File Offset: 0x00116610
		internal string GetName(int ordinal)
		{
			string name = this._dataReader.GetName(ordinal);
			if (name == null)
			{
				return "";
			}
			return name;
		}

		// Token: 0x06002A09 RID: 10761 RVA: 0x00117234 File Offset: 0x00116634
		internal DataTable GetSchemaTable()
		{
			return this._dataReader.GetSchemaTable();
		}

		// Token: 0x06002A0A RID: 10762 RVA: 0x0011724C File Offset: 0x0011664C
		internal bool NextResult()
		{
			this._fieldCount = 0;
			if (this._dataReader.NextResult())
			{
				this._fieldCount = this.VisibleFieldCount;
				return true;
			}
			return false;
		}

		// Token: 0x06002A0B RID: 10763 RVA: 0x0011727C File Offset: 0x0011667C
		internal bool Read()
		{
			return this._dataReader.Read();
		}

		// Token: 0x04001B08 RID: 6920
		protected readonly IDataReader _dataReader;

		// Token: 0x04001B09 RID: 6921
		protected int _fieldCount;

		// Token: 0x0200042E RID: 1070
		private sealed class ProviderSpecificDataReader : DataReaderContainer
		{
			// Token: 0x060035FC RID: 13820 RVA: 0x001494D8 File Offset: 0x001488D8
			internal ProviderSpecificDataReader(IDataReader dataReader, DbDataReader dbDataReader) : base(dataReader)
			{
				this._providerSpecificDataReader = dbDataReader;
				this._fieldCount = this.VisibleFieldCount;
			}

			// Token: 0x17000866 RID: 2150
			// (get) Token: 0x060035FD RID: 13821 RVA: 0x00149500 File Offset: 0x00148900
			internal override bool ReturnProviderSpecificTypes
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17000867 RID: 2151
			// (get) Token: 0x060035FE RID: 13822 RVA: 0x00149510 File Offset: 0x00148910
			protected override int VisibleFieldCount
			{
				get
				{
					int visibleFieldCount = this._providerSpecificDataReader.VisibleFieldCount;
					if (0 > visibleFieldCount)
					{
						return 0;
					}
					return visibleFieldCount;
				}
			}

			// Token: 0x060035FF RID: 13823 RVA: 0x00149530 File Offset: 0x00148930
			internal override Type GetFieldType(int ordinal)
			{
				return this._providerSpecificDataReader.GetProviderSpecificFieldType(ordinal);
			}

			// Token: 0x06003600 RID: 13824 RVA: 0x0014954C File Offset: 0x0014894C
			internal override object GetValue(int ordinal)
			{
				return this._providerSpecificDataReader.GetProviderSpecificValue(ordinal);
			}

			// Token: 0x06003601 RID: 13825 RVA: 0x00149568 File Offset: 0x00148968
			internal override int GetValues(object[] values)
			{
				return this._providerSpecificDataReader.GetProviderSpecificValues(values);
			}

			// Token: 0x040022D6 RID: 8918
			private DbDataReader _providerSpecificDataReader;
		}

		// Token: 0x0200042F RID: 1071
		private sealed class CommonLanguageSubsetDataReader : DataReaderContainer
		{
			// Token: 0x06003602 RID: 13826 RVA: 0x00149584 File Offset: 0x00148984
			internal CommonLanguageSubsetDataReader(IDataReader dataReader) : base(dataReader)
			{
				this._fieldCount = this.VisibleFieldCount;
			}

			// Token: 0x17000868 RID: 2152
			// (get) Token: 0x06003603 RID: 13827 RVA: 0x001495A4 File Offset: 0x001489A4
			internal override bool ReturnProviderSpecificTypes
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17000869 RID: 2153
			// (get) Token: 0x06003604 RID: 13828 RVA: 0x001495B4 File Offset: 0x001489B4
			protected override int VisibleFieldCount
			{
				get
				{
					int fieldCount = this._dataReader.FieldCount;
					if (0 > fieldCount)
					{
						return 0;
					}
					return fieldCount;
				}
			}

			// Token: 0x06003605 RID: 13829 RVA: 0x001495D4 File Offset: 0x001489D4
			internal override Type GetFieldType(int ordinal)
			{
				return this._dataReader.GetFieldType(ordinal);
			}

			// Token: 0x06003606 RID: 13830 RVA: 0x001495F0 File Offset: 0x001489F0
			internal override object GetValue(int ordinal)
			{
				return this._dataReader.GetValue(ordinal);
			}

			// Token: 0x06003607 RID: 13831 RVA: 0x0014960C File Offset: 0x00148A0C
			internal override int GetValues(object[] values)
			{
				return this._dataReader.GetValues(values);
			}
		}
	}
}
