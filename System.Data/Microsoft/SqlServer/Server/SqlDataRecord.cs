using System;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.ProviderBase;
using System.Data.SqlClient;
using System.Data.SqlTypes;

namespace Microsoft.SqlServer.Server
{
	// Token: 0x0200004F RID: 79
	public class SqlDataRecord : IDataRecord
	{
		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600031E RID: 798 RVA: 0x0003E184 File Offset: 0x0003D584
		public virtual int FieldCount
		{
			get
			{
				this.EnsureSubclassOverride();
				return this._columnMetaData.Length;
			}
		}

		// Token: 0x0600031F RID: 799 RVA: 0x0003E1A0 File Offset: 0x0003D5A0
		public virtual string GetName(int ordinal)
		{
			this.EnsureSubclassOverride();
			return this.GetSqlMetaData(ordinal).Name;
		}

		// Token: 0x06000320 RID: 800 RVA: 0x0003E1C0 File Offset: 0x0003D5C0
		public virtual string GetDataTypeName(int ordinal)
		{
			this.EnsureSubclassOverride();
			SqlMetaData sqlMetaData = this.GetSqlMetaData(ordinal);
			if (SqlDbType.Udt == sqlMetaData.SqlDbType)
			{
				return sqlMetaData.UdtTypeName;
			}
			return MetaType.GetMetaTypeFromSqlDbType(sqlMetaData.SqlDbType, false).TypeName;
		}

		// Token: 0x06000321 RID: 801 RVA: 0x0003E200 File Offset: 0x0003D600
		public virtual Type GetFieldType(int ordinal)
		{
			this.EnsureSubclassOverride();
			if (SqlDbType.Udt == this.GetSqlMetaData(ordinal).SqlDbType)
			{
				return this.GetSqlMetaData(ordinal).Type;
			}
			SqlMetaData sqlMetaData = this.GetSqlMetaData(ordinal);
			return MetaType.GetMetaTypeFromSqlDbType(sqlMetaData.SqlDbType, false).ClassType;
		}

		// Token: 0x06000322 RID: 802 RVA: 0x0003E24C File Offset: 0x0003D64C
		public virtual object GetValue(int ordinal)
		{
			this.EnsureSubclassOverride();
			SmiMetaData smiMetaData = this.GetSmiMetaData(ordinal);
			if (this.SmiVersion >= 210UL)
			{
				return ValueUtilsSmi.GetValue200(this._eventSink, this._recordBuffer, ordinal, smiMetaData, this._recordContext);
			}
			return ValueUtilsSmi.GetValue(this._eventSink, this._recordBuffer, ordinal, smiMetaData, this._recordContext);
		}

		// Token: 0x06000323 RID: 803 RVA: 0x0003E2A8 File Offset: 0x0003D6A8
		public virtual int GetValues(object[] values)
		{
			this.EnsureSubclassOverride();
			if (values == null)
			{
				throw ADP.ArgumentNull("values");
			}
			int num = (values.Length < this.FieldCount) ? values.Length : this.FieldCount;
			for (int i = 0; i < num; i++)
			{
				values[i] = this.GetValue(i);
			}
			return num;
		}

		// Token: 0x06000324 RID: 804 RVA: 0x0003E2F8 File Offset: 0x0003D6F8
		public virtual int GetOrdinal(string name)
		{
			this.EnsureSubclassOverride();
			if (this._fieldNameLookup == null)
			{
				string[] array = new string[this.FieldCount];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = this.GetSqlMetaData(i).Name;
				}
				this._fieldNameLookup = new FieldNameLookup(array, -1);
			}
			return this._fieldNameLookup.GetOrdinal(name);
		}

		// Token: 0x1700005B RID: 91
		public virtual object this[int ordinal]
		{
			get
			{
				this.EnsureSubclassOverride();
				return this.GetValue(ordinal);
			}
		}

		// Token: 0x1700005C RID: 92
		public virtual object this[string name]
		{
			get
			{
				this.EnsureSubclassOverride();
				return this.GetValue(this.GetOrdinal(name));
			}
		}

		// Token: 0x06000327 RID: 807 RVA: 0x0003E394 File Offset: 0x0003D794
		public virtual bool GetBoolean(int ordinal)
		{
			this.EnsureSubclassOverride();
			return ValueUtilsSmi.GetBoolean(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal));
		}

		// Token: 0x06000328 RID: 808 RVA: 0x0003E3C0 File Offset: 0x0003D7C0
		public virtual byte GetByte(int ordinal)
		{
			this.EnsureSubclassOverride();
			return ValueUtilsSmi.GetByte(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal));
		}

		// Token: 0x06000329 RID: 809 RVA: 0x0003E3EC File Offset: 0x0003D7EC
		public virtual long GetBytes(int ordinal, long fieldOffset, byte[] buffer, int bufferOffset, int length)
		{
			this.EnsureSubclassOverride();
			return ValueUtilsSmi.GetBytes(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal), fieldOffset, buffer, bufferOffset, length, true);
		}

		// Token: 0x0600032A RID: 810 RVA: 0x0003E420 File Offset: 0x0003D820
		public virtual char GetChar(int ordinal)
		{
			this.EnsureSubclassOverride();
			throw ADP.NotSupported();
		}

		// Token: 0x0600032B RID: 811 RVA: 0x0003E438 File Offset: 0x0003D838
		public virtual long GetChars(int ordinal, long fieldOffset, char[] buffer, int bufferOffset, int length)
		{
			this.EnsureSubclassOverride();
			return ValueUtilsSmi.GetChars(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal), fieldOffset, buffer, bufferOffset, length);
		}

		// Token: 0x0600032C RID: 812 RVA: 0x0003E46C File Offset: 0x0003D86C
		public virtual Guid GetGuid(int ordinal)
		{
			this.EnsureSubclassOverride();
			return ValueUtilsSmi.GetGuid(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal));
		}

		// Token: 0x0600032D RID: 813 RVA: 0x0003E498 File Offset: 0x0003D898
		public virtual short GetInt16(int ordinal)
		{
			this.EnsureSubclassOverride();
			return ValueUtilsSmi.GetInt16(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal));
		}

		// Token: 0x0600032E RID: 814 RVA: 0x0003E4C4 File Offset: 0x0003D8C4
		public virtual int GetInt32(int ordinal)
		{
			this.EnsureSubclassOverride();
			return ValueUtilsSmi.GetInt32(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal));
		}

		// Token: 0x0600032F RID: 815 RVA: 0x0003E4F0 File Offset: 0x0003D8F0
		public virtual long GetInt64(int ordinal)
		{
			this.EnsureSubclassOverride();
			return ValueUtilsSmi.GetInt64(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal));
		}

		// Token: 0x06000330 RID: 816 RVA: 0x0003E51C File Offset: 0x0003D91C
		public virtual float GetFloat(int ordinal)
		{
			this.EnsureSubclassOverride();
			return ValueUtilsSmi.GetSingle(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal));
		}

		// Token: 0x06000331 RID: 817 RVA: 0x0003E548 File Offset: 0x0003D948
		public virtual double GetDouble(int ordinal)
		{
			this.EnsureSubclassOverride();
			return ValueUtilsSmi.GetDouble(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal));
		}

		// Token: 0x06000332 RID: 818 RVA: 0x0003E574 File Offset: 0x0003D974
		public virtual string GetString(int ordinal)
		{
			this.EnsureSubclassOverride();
			SmiMetaData smiMetaData = this.GetSmiMetaData(ordinal);
			if (this._usesStringStorageForXml && SqlDbType.Xml == smiMetaData.SqlDbType)
			{
				return ValueUtilsSmi.GetString(this._eventSink, this._recordBuffer, ordinal, SqlDataRecord.__maxNVarCharForXml);
			}
			return ValueUtilsSmi.GetString(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal));
		}

		// Token: 0x06000333 RID: 819 RVA: 0x0003E5D4 File Offset: 0x0003D9D4
		public virtual decimal GetDecimal(int ordinal)
		{
			this.EnsureSubclassOverride();
			return ValueUtilsSmi.GetDecimal(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal));
		}

		// Token: 0x06000334 RID: 820 RVA: 0x0003E600 File Offset: 0x0003DA00
		public virtual DateTime GetDateTime(int ordinal)
		{
			this.EnsureSubclassOverride();
			return ValueUtilsSmi.GetDateTime(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal));
		}

		// Token: 0x06000335 RID: 821 RVA: 0x0003E62C File Offset: 0x0003DA2C
		public virtual DateTimeOffset GetDateTimeOffset(int ordinal)
		{
			this.EnsureSubclassOverride();
			return ValueUtilsSmi.GetDateTimeOffset(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal));
		}

		// Token: 0x06000336 RID: 822 RVA: 0x0003E658 File Offset: 0x0003DA58
		public virtual TimeSpan GetTimeSpan(int ordinal)
		{
			this.EnsureSubclassOverride();
			return ValueUtilsSmi.GetTimeSpan(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal));
		}

		// Token: 0x06000337 RID: 823 RVA: 0x0003E684 File Offset: 0x0003DA84
		[EditorBrowsable(EditorBrowsableState.Never)]
		IDataReader IDataRecord.GetData(int ordinal)
		{
			throw ADP.NotSupported();
		}

		// Token: 0x06000338 RID: 824 RVA: 0x0003E698 File Offset: 0x0003DA98
		public virtual bool IsDBNull(int ordinal)
		{
			this.EnsureSubclassOverride();
			this.ThrowIfInvalidOrdinal(ordinal);
			return ValueUtilsSmi.IsDBNull(this._eventSink, this._recordBuffer, ordinal);
		}

		// Token: 0x06000339 RID: 825 RVA: 0x0003E6C4 File Offset: 0x0003DAC4
		public virtual SqlMetaData GetSqlMetaData(int ordinal)
		{
			this.EnsureSubclassOverride();
			return this._columnMetaData[ordinal];
		}

		// Token: 0x0600033A RID: 826 RVA: 0x0003E6E0 File Offset: 0x0003DAE0
		public virtual Type GetSqlFieldType(int ordinal)
		{
			this.EnsureSubclassOverride();
			SqlMetaData sqlMetaData = this.GetSqlMetaData(ordinal);
			return MetaType.GetMetaTypeFromSqlDbType(sqlMetaData.SqlDbType, false).SqlType;
		}

		// Token: 0x0600033B RID: 827 RVA: 0x0003E70C File Offset: 0x0003DB0C
		public virtual object GetSqlValue(int ordinal)
		{
			this.EnsureSubclassOverride();
			SmiMetaData smiMetaData = this.GetSmiMetaData(ordinal);
			if (this.SmiVersion >= 210UL)
			{
				return ValueUtilsSmi.GetSqlValue200(this._eventSink, this._recordBuffer, ordinal, smiMetaData, this._recordContext);
			}
			return ValueUtilsSmi.GetSqlValue(this._eventSink, this._recordBuffer, ordinal, smiMetaData, this._recordContext);
		}

		// Token: 0x0600033C RID: 828 RVA: 0x0003E768 File Offset: 0x0003DB68
		public virtual int GetSqlValues(object[] values)
		{
			this.EnsureSubclassOverride();
			if (values == null)
			{
				throw ADP.ArgumentNull("values");
			}
			int num = (values.Length < this.FieldCount) ? values.Length : this.FieldCount;
			for (int i = 0; i < num; i++)
			{
				values[i] = this.GetSqlValue(i);
			}
			return num;
		}

		// Token: 0x0600033D RID: 829 RVA: 0x0003E7B8 File Offset: 0x0003DBB8
		public virtual SqlBinary GetSqlBinary(int ordinal)
		{
			this.EnsureSubclassOverride();
			return ValueUtilsSmi.GetSqlBinary(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal));
		}

		// Token: 0x0600033E RID: 830 RVA: 0x0003E7E4 File Offset: 0x0003DBE4
		public virtual SqlBytes GetSqlBytes(int ordinal)
		{
			this.EnsureSubclassOverride();
			return ValueUtilsSmi.GetSqlBytes(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal), this._recordContext);
		}

		// Token: 0x0600033F RID: 831 RVA: 0x0003E818 File Offset: 0x0003DC18
		public virtual SqlXml GetSqlXml(int ordinal)
		{
			this.EnsureSubclassOverride();
			return ValueUtilsSmi.GetSqlXml(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal), this._recordContext);
		}

		// Token: 0x06000340 RID: 832 RVA: 0x0003E84C File Offset: 0x0003DC4C
		public virtual SqlBoolean GetSqlBoolean(int ordinal)
		{
			this.EnsureSubclassOverride();
			return ValueUtilsSmi.GetSqlBoolean(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal));
		}

		// Token: 0x06000341 RID: 833 RVA: 0x0003E878 File Offset: 0x0003DC78
		public virtual SqlByte GetSqlByte(int ordinal)
		{
			this.EnsureSubclassOverride();
			return ValueUtilsSmi.GetSqlByte(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal));
		}

		// Token: 0x06000342 RID: 834 RVA: 0x0003E8A4 File Offset: 0x0003DCA4
		public virtual SqlChars GetSqlChars(int ordinal)
		{
			this.EnsureSubclassOverride();
			return ValueUtilsSmi.GetSqlChars(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal), this._recordContext);
		}

		// Token: 0x06000343 RID: 835 RVA: 0x0003E8D8 File Offset: 0x0003DCD8
		public virtual SqlInt16 GetSqlInt16(int ordinal)
		{
			this.EnsureSubclassOverride();
			return ValueUtilsSmi.GetSqlInt16(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal));
		}

		// Token: 0x06000344 RID: 836 RVA: 0x0003E904 File Offset: 0x0003DD04
		public virtual SqlInt32 GetSqlInt32(int ordinal)
		{
			this.EnsureSubclassOverride();
			return ValueUtilsSmi.GetSqlInt32(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal));
		}

		// Token: 0x06000345 RID: 837 RVA: 0x0003E930 File Offset: 0x0003DD30
		public virtual SqlInt64 GetSqlInt64(int ordinal)
		{
			this.EnsureSubclassOverride();
			return ValueUtilsSmi.GetSqlInt64(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal));
		}

		// Token: 0x06000346 RID: 838 RVA: 0x0003E95C File Offset: 0x0003DD5C
		public virtual SqlSingle GetSqlSingle(int ordinal)
		{
			this.EnsureSubclassOverride();
			return ValueUtilsSmi.GetSqlSingle(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal));
		}

		// Token: 0x06000347 RID: 839 RVA: 0x0003E988 File Offset: 0x0003DD88
		public virtual SqlDouble GetSqlDouble(int ordinal)
		{
			this.EnsureSubclassOverride();
			return ValueUtilsSmi.GetSqlDouble(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal));
		}

		// Token: 0x06000348 RID: 840 RVA: 0x0003E9B4 File Offset: 0x0003DDB4
		public virtual SqlMoney GetSqlMoney(int ordinal)
		{
			this.EnsureSubclassOverride();
			return ValueUtilsSmi.GetSqlMoney(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal));
		}

		// Token: 0x06000349 RID: 841 RVA: 0x0003E9E0 File Offset: 0x0003DDE0
		public virtual SqlDateTime GetSqlDateTime(int ordinal)
		{
			this.EnsureSubclassOverride();
			return ValueUtilsSmi.GetSqlDateTime(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal));
		}

		// Token: 0x0600034A RID: 842 RVA: 0x0003EA0C File Offset: 0x0003DE0C
		public virtual SqlDecimal GetSqlDecimal(int ordinal)
		{
			this.EnsureSubclassOverride();
			return ValueUtilsSmi.GetSqlDecimal(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal));
		}

		// Token: 0x0600034B RID: 843 RVA: 0x0003EA38 File Offset: 0x0003DE38
		public virtual SqlString GetSqlString(int ordinal)
		{
			this.EnsureSubclassOverride();
			return ValueUtilsSmi.GetSqlString(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal));
		}

		// Token: 0x0600034C RID: 844 RVA: 0x0003EA64 File Offset: 0x0003DE64
		public virtual SqlGuid GetSqlGuid(int ordinal)
		{
			this.EnsureSubclassOverride();
			return ValueUtilsSmi.GetSqlGuid(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal));
		}

		// Token: 0x0600034D RID: 845 RVA: 0x0003EA90 File Offset: 0x0003DE90
		public virtual int SetValues(params object[] values)
		{
			this.EnsureSubclassOverride();
			if (values == null)
			{
				throw ADP.ArgumentNull("values");
			}
			int num = (values.Length > this.FieldCount) ? this.FieldCount : values.Length;
			ExtendedClrTypeCode[] array = new ExtendedClrTypeCode[num];
			for (int i = 0; i < num; i++)
			{
				SqlMetaData sqlMetaData = this.GetSqlMetaData(i);
				array[i] = MetaDataUtilsSmi.DetermineExtendedTypeCodeForUseWithSqlDbType(sqlMetaData.SqlDbType, false, values[i], sqlMetaData.Type, this.SmiVersion);
				if (ExtendedClrTypeCode.Invalid == array[i])
				{
					throw ADP.InvalidCast();
				}
			}
			for (int j = 0; j < num; j++)
			{
				if (this.SmiVersion >= 210UL)
				{
					ValueUtilsSmi.SetCompatibleValueV200(this._eventSink, this._recordBuffer, j, this.GetSmiMetaData(j), values[j], array[j], 0, 0, null);
				}
				else
				{
					ValueUtilsSmi.SetCompatibleValue(this._eventSink, this._recordBuffer, j, this.GetSmiMetaData(j), values[j], array[j], 0);
				}
			}
			return num;
		}

		// Token: 0x0600034E RID: 846 RVA: 0x0003EB70 File Offset: 0x0003DF70
		public virtual void SetValue(int ordinal, object value)
		{
			this.EnsureSubclassOverride();
			SqlMetaData sqlMetaData = this.GetSqlMetaData(ordinal);
			ExtendedClrTypeCode extendedClrTypeCode = MetaDataUtilsSmi.DetermineExtendedTypeCodeForUseWithSqlDbType(sqlMetaData.SqlDbType, false, value, sqlMetaData.Type, this.SmiVersion);
			if (ExtendedClrTypeCode.Invalid == extendedClrTypeCode)
			{
				throw ADP.InvalidCast();
			}
			if (this.SmiVersion >= 210UL)
			{
				ValueUtilsSmi.SetCompatibleValueV200(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal), value, extendedClrTypeCode, 0, 0, null);
				return;
			}
			ValueUtilsSmi.SetCompatibleValue(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal), value, extendedClrTypeCode, 0);
		}

		// Token: 0x0600034F RID: 847 RVA: 0x0003EBF8 File Offset: 0x0003DFF8
		public virtual void SetBoolean(int ordinal, bool value)
		{
			this.EnsureSubclassOverride();
			ValueUtilsSmi.SetBoolean(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal), value);
		}

		// Token: 0x06000350 RID: 848 RVA: 0x0003EC28 File Offset: 0x0003E028
		public virtual void SetByte(int ordinal, byte value)
		{
			this.EnsureSubclassOverride();
			ValueUtilsSmi.SetByte(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal), value);
		}

		// Token: 0x06000351 RID: 849 RVA: 0x0003EC58 File Offset: 0x0003E058
		public virtual void SetBytes(int ordinal, long fieldOffset, byte[] buffer, int bufferOffset, int length)
		{
			this.EnsureSubclassOverride();
			ValueUtilsSmi.SetBytes(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal), fieldOffset, buffer, bufferOffset, length);
		}

		// Token: 0x06000352 RID: 850 RVA: 0x0003EC8C File Offset: 0x0003E08C
		public virtual void SetChar(int ordinal, char value)
		{
			this.EnsureSubclassOverride();
			throw ADP.NotSupported();
		}

		// Token: 0x06000353 RID: 851 RVA: 0x0003ECA4 File Offset: 0x0003E0A4
		public virtual void SetChars(int ordinal, long fieldOffset, char[] buffer, int bufferOffset, int length)
		{
			this.EnsureSubclassOverride();
			ValueUtilsSmi.SetChars(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal), fieldOffset, buffer, bufferOffset, length);
		}

		// Token: 0x06000354 RID: 852 RVA: 0x0003ECD8 File Offset: 0x0003E0D8
		public virtual void SetInt16(int ordinal, short value)
		{
			this.EnsureSubclassOverride();
			ValueUtilsSmi.SetInt16(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal), value);
		}

		// Token: 0x06000355 RID: 853 RVA: 0x0003ED08 File Offset: 0x0003E108
		public virtual void SetInt32(int ordinal, int value)
		{
			this.EnsureSubclassOverride();
			ValueUtilsSmi.SetInt32(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal), value);
		}

		// Token: 0x06000356 RID: 854 RVA: 0x0003ED38 File Offset: 0x0003E138
		public virtual void SetInt64(int ordinal, long value)
		{
			this.EnsureSubclassOverride();
			ValueUtilsSmi.SetInt64(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal), value);
		}

		// Token: 0x06000357 RID: 855 RVA: 0x0003ED68 File Offset: 0x0003E168
		public virtual void SetFloat(int ordinal, float value)
		{
			this.EnsureSubclassOverride();
			ValueUtilsSmi.SetSingle(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal), value);
		}

		// Token: 0x06000358 RID: 856 RVA: 0x0003ED98 File Offset: 0x0003E198
		public virtual void SetDouble(int ordinal, double value)
		{
			this.EnsureSubclassOverride();
			ValueUtilsSmi.SetDouble(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal), value);
		}

		// Token: 0x06000359 RID: 857 RVA: 0x0003EDC8 File Offset: 0x0003E1C8
		public virtual void SetString(int ordinal, string value)
		{
			this.EnsureSubclassOverride();
			ValueUtilsSmi.SetString(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal), value);
		}

		// Token: 0x0600035A RID: 858 RVA: 0x0003EDF8 File Offset: 0x0003E1F8
		public virtual void SetDecimal(int ordinal, decimal value)
		{
			this.EnsureSubclassOverride();
			ValueUtilsSmi.SetDecimal(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal), value);
		}

		// Token: 0x0600035B RID: 859 RVA: 0x0003EE28 File Offset: 0x0003E228
		public virtual void SetDateTime(int ordinal, DateTime value)
		{
			this.EnsureSubclassOverride();
			ValueUtilsSmi.SetDateTime(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal), value);
		}

		// Token: 0x0600035C RID: 860 RVA: 0x0003EE58 File Offset: 0x0003E258
		public virtual void SetTimeSpan(int ordinal, TimeSpan value)
		{
			this.EnsureSubclassOverride();
			ValueUtilsSmi.SetTimeSpan(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal), value, this.SmiVersion >= 210UL);
		}

		// Token: 0x0600035D RID: 861 RVA: 0x0003EE98 File Offset: 0x0003E298
		public virtual void SetDateTimeOffset(int ordinal, DateTimeOffset value)
		{
			this.EnsureSubclassOverride();
			ValueUtilsSmi.SetDateTimeOffset(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal), value, this.SmiVersion >= 210UL);
		}

		// Token: 0x0600035E RID: 862 RVA: 0x0003EED8 File Offset: 0x0003E2D8
		public virtual void SetDBNull(int ordinal)
		{
			this.EnsureSubclassOverride();
			ValueUtilsSmi.SetDBNull(this._eventSink, this._recordBuffer, ordinal, true);
		}

		// Token: 0x0600035F RID: 863 RVA: 0x0003EF00 File Offset: 0x0003E300
		public virtual void SetGuid(int ordinal, Guid value)
		{
			this.EnsureSubclassOverride();
			ValueUtilsSmi.SetGuid(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal), value);
		}

		// Token: 0x06000360 RID: 864 RVA: 0x0003EF30 File Offset: 0x0003E330
		public virtual void SetSqlBoolean(int ordinal, SqlBoolean value)
		{
			this.EnsureSubclassOverride();
			ValueUtilsSmi.SetSqlBoolean(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal), value);
		}

		// Token: 0x06000361 RID: 865 RVA: 0x0003EF60 File Offset: 0x0003E360
		public virtual void SetSqlByte(int ordinal, SqlByte value)
		{
			this.EnsureSubclassOverride();
			ValueUtilsSmi.SetSqlByte(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal), value);
		}

		// Token: 0x06000362 RID: 866 RVA: 0x0003EF90 File Offset: 0x0003E390
		public virtual void SetSqlInt16(int ordinal, SqlInt16 value)
		{
			this.EnsureSubclassOverride();
			ValueUtilsSmi.SetSqlInt16(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal), value);
		}

		// Token: 0x06000363 RID: 867 RVA: 0x0003EFC0 File Offset: 0x0003E3C0
		public virtual void SetSqlInt32(int ordinal, SqlInt32 value)
		{
			this.EnsureSubclassOverride();
			ValueUtilsSmi.SetSqlInt32(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal), value);
		}

		// Token: 0x06000364 RID: 868 RVA: 0x0003EFF0 File Offset: 0x0003E3F0
		public virtual void SetSqlInt64(int ordinal, SqlInt64 value)
		{
			this.EnsureSubclassOverride();
			ValueUtilsSmi.SetSqlInt64(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal), value);
		}

		// Token: 0x06000365 RID: 869 RVA: 0x0003F020 File Offset: 0x0003E420
		public virtual void SetSqlSingle(int ordinal, SqlSingle value)
		{
			this.EnsureSubclassOverride();
			ValueUtilsSmi.SetSqlSingle(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal), value);
		}

		// Token: 0x06000366 RID: 870 RVA: 0x0003F050 File Offset: 0x0003E450
		public virtual void SetSqlDouble(int ordinal, SqlDouble value)
		{
			this.EnsureSubclassOverride();
			ValueUtilsSmi.SetSqlDouble(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal), value);
		}

		// Token: 0x06000367 RID: 871 RVA: 0x0003F080 File Offset: 0x0003E480
		public virtual void SetSqlMoney(int ordinal, SqlMoney value)
		{
			this.EnsureSubclassOverride();
			ValueUtilsSmi.SetSqlMoney(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal), value);
		}

		// Token: 0x06000368 RID: 872 RVA: 0x0003F0B0 File Offset: 0x0003E4B0
		public virtual void SetSqlDateTime(int ordinal, SqlDateTime value)
		{
			this.EnsureSubclassOverride();
			ValueUtilsSmi.SetSqlDateTime(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal), value);
		}

		// Token: 0x06000369 RID: 873 RVA: 0x0003F0E0 File Offset: 0x0003E4E0
		public virtual void SetSqlXml(int ordinal, SqlXml value)
		{
			this.EnsureSubclassOverride();
			ValueUtilsSmi.SetSqlXml(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal), value);
		}

		// Token: 0x0600036A RID: 874 RVA: 0x0003F110 File Offset: 0x0003E510
		public virtual void SetSqlDecimal(int ordinal, SqlDecimal value)
		{
			this.EnsureSubclassOverride();
			ValueUtilsSmi.SetSqlDecimal(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal), value);
		}

		// Token: 0x0600036B RID: 875 RVA: 0x0003F140 File Offset: 0x0003E540
		public virtual void SetSqlString(int ordinal, SqlString value)
		{
			this.EnsureSubclassOverride();
			ValueUtilsSmi.SetSqlString(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal), value);
		}

		// Token: 0x0600036C RID: 876 RVA: 0x0003F170 File Offset: 0x0003E570
		public virtual void SetSqlBinary(int ordinal, SqlBinary value)
		{
			this.EnsureSubclassOverride();
			ValueUtilsSmi.SetSqlBinary(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal), value);
		}

		// Token: 0x0600036D RID: 877 RVA: 0x0003F1A0 File Offset: 0x0003E5A0
		public virtual void SetSqlGuid(int ordinal, SqlGuid value)
		{
			this.EnsureSubclassOverride();
			ValueUtilsSmi.SetSqlGuid(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal), value);
		}

		// Token: 0x0600036E RID: 878 RVA: 0x0003F1D0 File Offset: 0x0003E5D0
		public virtual void SetSqlChars(int ordinal, SqlChars value)
		{
			this.EnsureSubclassOverride();
			ValueUtilsSmi.SetSqlChars(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal), value);
		}

		// Token: 0x0600036F RID: 879 RVA: 0x0003F200 File Offset: 0x0003E600
		public virtual void SetSqlBytes(int ordinal, SqlBytes value)
		{
			this.EnsureSubclassOverride();
			ValueUtilsSmi.SetSqlBytes(this._eventSink, this._recordBuffer, ordinal, this.GetSmiMetaData(ordinal), value);
		}

		// Token: 0x06000370 RID: 880 RVA: 0x0003F230 File Offset: 0x0003E630
		public SqlDataRecord(params SqlMetaData[] metaData)
		{
			if (metaData == null)
			{
				throw ADP.ArgumentNull("metadata");
			}
			this._columnMetaData = new SqlMetaData[metaData.Length];
			this._columnSmiMetaData = new SmiExtendedMetaData[metaData.Length];
			ulong smiVersion = this.SmiVersion;
			for (int i = 0; i < this._columnSmiMetaData.Length; i++)
			{
				if (metaData[i] == null)
				{
					throw ADP.ArgumentNull("metadata[" + i + "]");
				}
				this._columnMetaData[i] = metaData[i];
				this._columnSmiMetaData[i] = MetaDataUtilsSmi.SqlMetaDataToSmiExtendedMetaData(this._columnMetaData[i]);
				if (!MetaDataUtilsSmi.IsValidForSmiVersion(this._columnSmiMetaData[i], smiVersion))
				{
					throw ADP.VersionDoesNotSupportDataType(this._columnSmiMetaData[i].TypeName);
				}
			}
			this._eventSink = new SmiEventSink_Default();
			if (InOutOfProcHelper.InProc)
			{
				this._recordContext = SmiContextFactory.Instance.GetCurrentContext();
				this._recordBuffer = this._recordContext.CreateRecordBuffer(this._columnSmiMetaData, this._eventSink);
				this._usesStringStorageForXml = false;
			}
			else
			{
				this._recordContext = null;
				this._recordBuffer = new MemoryRecordBuffer(this._columnSmiMetaData);
				this._usesStringStorageForXml = true;
			}
			this._eventSink.ProcessMessagesAndThrow();
		}

		// Token: 0x06000371 RID: 881 RVA: 0x0003F35C File Offset: 0x0003E75C
		internal SqlDataRecord(SmiRecordBuffer recordBuffer, params SmiExtendedMetaData[] metaData)
		{
			this._columnMetaData = new SqlMetaData[metaData.Length];
			this._columnSmiMetaData = new SmiExtendedMetaData[metaData.Length];
			for (int i = 0; i < this._columnSmiMetaData.Length; i++)
			{
				this._columnSmiMetaData[i] = metaData[i];
				this._columnMetaData[i] = MetaDataUtilsSmi.SmiExtendedMetaDataToSqlMetaData(this._columnSmiMetaData[i]);
			}
			this._eventSink = new SmiEventSink_Default();
			if (InOutOfProcHelper.InProc)
			{
				this._recordContext = SmiContextFactory.Instance.GetCurrentContext();
			}
			else
			{
				this._recordContext = null;
			}
			this._recordBuffer = recordBuffer;
			this._eventSink.ProcessMessagesAndThrow();
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000372 RID: 882 RVA: 0x0003F3FC File Offset: 0x0003E7FC
		internal SmiRecordBuffer RecordBuffer
		{
			get
			{
				return this._recordBuffer;
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000373 RID: 883 RVA: 0x0003F410 File Offset: 0x0003E810
		internal SmiContext RecordContext
		{
			get
			{
				return this._recordContext;
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x06000374 RID: 884 RVA: 0x0003F424 File Offset: 0x0003E824
		private ulong SmiVersion
		{
			get
			{
				if (!InOutOfProcHelper.InProc)
				{
					return 210UL;
				}
				return SmiContextFactory.Instance.NegotiatedSmiVersion;
			}
		}

		// Token: 0x06000375 RID: 885 RVA: 0x0003F44C File Offset: 0x0003E84C
		internal SqlMetaData[] InternalGetMetaData()
		{
			return this._columnMetaData;
		}

		// Token: 0x06000376 RID: 886 RVA: 0x0003F460 File Offset: 0x0003E860
		internal SmiExtendedMetaData[] InternalGetSmiMetaData()
		{
			return this._columnSmiMetaData;
		}

		// Token: 0x06000377 RID: 887 RVA: 0x0003F474 File Offset: 0x0003E874
		internal SmiExtendedMetaData GetSmiMetaData(int ordinal)
		{
			return this._columnSmiMetaData[ordinal];
		}

		// Token: 0x06000378 RID: 888 RVA: 0x0003F48C File Offset: 0x0003E88C
		internal void ThrowIfInvalidOrdinal(int ordinal)
		{
			if (0 > ordinal || this.FieldCount <= ordinal)
			{
				throw ADP.IndexOutOfRange(ordinal);
			}
		}

		// Token: 0x06000379 RID: 889 RVA: 0x0003F4B0 File Offset: 0x0003E8B0
		private void EnsureSubclassOverride()
		{
			if (this._recordBuffer == null)
			{
				throw SQL.SubclassMustOverride();
			}
		}

		// Token: 0x0400017F RID: 383
		private SmiRecordBuffer _recordBuffer;

		// Token: 0x04000180 RID: 384
		private SmiContext _recordContext;

		// Token: 0x04000181 RID: 385
		private SmiExtendedMetaData[] _columnSmiMetaData;

		// Token: 0x04000182 RID: 386
		private SmiEventSink_Default _eventSink;

		// Token: 0x04000183 RID: 387
		private SqlMetaData[] _columnMetaData;

		// Token: 0x04000184 RID: 388
		private FieldNameLookup _fieldNameLookup;

		// Token: 0x04000185 RID: 389
		private bool _usesStringStorageForXml;

		// Token: 0x04000186 RID: 390
		private static readonly SmiMetaData __maxNVarCharForXml = new SmiMetaData(SqlDbType.NVarChar, -1L, SmiMetaData.DefaultNVarChar_NoCollation.Precision, SmiMetaData.DefaultNVarChar_NoCollation.Scale, SmiMetaData.DefaultNVarChar.LocaleId, SmiMetaData.DefaultNVarChar.CompareOptions, null);
	}
}
