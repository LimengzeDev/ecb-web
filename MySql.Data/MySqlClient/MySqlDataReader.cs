using System;
using System.Collections;
using System.Data;
using System.Data.Common;
using System.Data.SqlTypes;
using System.Globalization;
using MySql.Data.Types;

namespace MySql.Data.MySqlClient
{
	// Token: 0x0200003A RID: 58
	public sealed class MySqlDataReader : DbDataReader, IDataReader, IDisposable, IDataRecord
	{
		// Token: 0x06000304 RID: 772 RVA: 0x00012298 File Offset: 0x00011298
		internal MySqlDataReader(MySqlCommand cmd, PreparableStatement statement, CommandBehavior behavior)
		{
			this.command = cmd;
			this.connection = this.command.Connection;
			this.commandBehavior = behavior;
			this.driver = this.connection.driver;
			this.affectedRows = -1L;
			this.statement = statement;
			this.nextResultDone = false;
		}

		// Token: 0x17000110 RID: 272
		// (get) Token: 0x06000305 RID: 773 RVA: 0x000122F8 File Offset: 0x000112F8
		internal long InsertedId
		{
			get
			{
				return this.lastInsertId;
			}
		}

		// Token: 0x17000111 RID: 273
		// (get) Token: 0x06000306 RID: 774 RVA: 0x00012300 File Offset: 0x00011300
		internal CommandBehavior Behavior
		{
			get
			{
				return this.commandBehavior;
			}
		}

		// Token: 0x17000112 RID: 274
		// (get) Token: 0x06000307 RID: 775 RVA: 0x00012308 File Offset: 0x00011308
		public override int Depth
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000113 RID: 275
		// (get) Token: 0x06000308 RID: 776 RVA: 0x0001230B File Offset: 0x0001130B
		public override int FieldCount
		{
			get
			{
				if (this.fields != null)
				{
					return this.fields.Length;
				}
				return 0;
			}
		}

		// Token: 0x17000114 RID: 276
		// (get) Token: 0x06000309 RID: 777 RVA: 0x0001231F File Offset: 0x0001131F
		public override bool HasRows
		{
			get
			{
				return this.hasRows;
			}
		}

		// Token: 0x17000115 RID: 277
		// (get) Token: 0x0600030A RID: 778 RVA: 0x00012327 File Offset: 0x00011327
		public override bool IsClosed
		{
			get
			{
				return !this.isOpen;
			}
		}

		// Token: 0x17000116 RID: 278
		// (get) Token: 0x0600030B RID: 779 RVA: 0x00012332 File Offset: 0x00011332
		public override int RecordsAffected
		{
			get
			{
				return (int)this.affectedRows;
			}
		}

		// Token: 0x17000117 RID: 279
		public override object this[int i]
		{
			get
			{
				return this.GetValue(i);
			}
		}

		// Token: 0x17000118 RID: 280
		public override object this[string name]
		{
			get
			{
				return this[this.GetOrdinal(name)];
			}
		}

		// Token: 0x0600030E RID: 782 RVA: 0x00012354 File Offset: 0x00011354
		public override void Close()
		{
			if (!this.isOpen)
			{
				return;
			}
			bool flag = (this.commandBehavior & CommandBehavior.CloseConnection) != CommandBehavior.Default;
			this.commandBehavior = CommandBehavior.Default;
			this.connection.Reader = null;
			if (!this.nextResultDone)
			{
				while (this.NextResult())
				{
				}
			}
			this.command.Close();
			if (flag)
			{
				this.connection.Close();
			}
			this.command = null;
			this.connection = null;
			this.isOpen = false;
		}

		// Token: 0x0600030F RID: 783 RVA: 0x000123CB File Offset: 0x000113CB
		public bool GetBoolean(string name)
		{
			return this.GetBoolean(this.GetOrdinal(name));
		}

		// Token: 0x06000310 RID: 784 RVA: 0x000123DA File Offset: 0x000113DA
		public override bool GetBoolean(int i)
		{
			return Convert.ToBoolean(this.GetValue(i));
		}

		// Token: 0x06000311 RID: 785 RVA: 0x000123E8 File Offset: 0x000113E8
		public byte GetByte(string name)
		{
			return this.GetByte(this.GetOrdinal(name));
		}

		// Token: 0x06000312 RID: 786 RVA: 0x000123F8 File Offset: 0x000113F8
		public override byte GetByte(int i)
		{
			IMySqlValue fieldValue = this.GetFieldValue(i, false);
			if (fieldValue is MySqlUByte)
			{
				return ((MySqlUByte)fieldValue).Value;
			}
			return (byte)((MySqlByte)fieldValue).Value;
		}

		// Token: 0x06000313 RID: 787 RVA: 0x00012434 File Offset: 0x00011434
		public override long GetBytes(int i, long fieldOffset, byte[] buffer, int bufferoffset, int length)
		{
			if (i >= this.fields.Length)
			{
				throw new IndexOutOfRangeException();
			}
			IMySqlValue fieldValue = this.GetFieldValue(i, false);
			if (!(fieldValue is MySqlBinary))
			{
				throw new MySqlException("GetBytes can only be called on binary columns");
			}
			MySqlBinary mySqlBinary = (MySqlBinary)fieldValue;
			if (buffer == null)
			{
				return (long)mySqlBinary.Value.Length;
			}
			if (bufferoffset >= buffer.Length || bufferoffset < 0)
			{
				throw new IndexOutOfRangeException("Buffer index must be a valid index in buffer");
			}
			if (buffer.Length < bufferoffset + length)
			{
				throw new ArgumentException("Buffer is not large enough to hold the requested data");
			}
			if (fieldOffset < 0L || (fieldOffset >= (long)mySqlBinary.Value.Length && (long)mySqlBinary.Value.Length != 0L))
			{
				throw new IndexOutOfRangeException("Data index must be a valid index in the field");
			}
			byte[] value = mySqlBinary.Value;
			if ((long)mySqlBinary.Value.Length < fieldOffset + (long)length)
			{
				length = (int)((long)mySqlBinary.Value.Length - fieldOffset);
			}
			Buffer.BlockCopy(value, (int)fieldOffset, buffer, bufferoffset, length);
			return (long)length;
		}

		// Token: 0x06000314 RID: 788 RVA: 0x00012512 File Offset: 0x00011512
		public char GetChar(string name)
		{
			return this.GetChar(this.GetOrdinal(name));
		}

		// Token: 0x06000315 RID: 789 RVA: 0x00012524 File Offset: 0x00011524
		public override char GetChar(int i)
		{
			string @string = this.GetString(i);
			return @string[0];
		}

		// Token: 0x06000316 RID: 790 RVA: 0x00012540 File Offset: 0x00011540
		public override long GetChars(int i, long fieldoffset, char[] buffer, int bufferoffset, int length)
		{
			if (i >= this.fields.Length)
			{
				throw new IndexOutOfRangeException();
			}
			string @string = this.GetString(i);
			if (buffer == null)
			{
				return (long)@string.Length;
			}
			if (bufferoffset >= buffer.Length || bufferoffset < 0)
			{
				throw new IndexOutOfRangeException("Buffer index must be a valid index in buffer");
			}
			if (buffer.Length < bufferoffset + length)
			{
				throw new ArgumentException("Buffer is not large enough to hold the requested data");
			}
			if (fieldoffset < 0L || fieldoffset >= (long)@string.Length)
			{
				throw new IndexOutOfRangeException("Field offset must be a valid index in the field");
			}
			if (@string.Length < length)
			{
				length = @string.Length;
			}
			@string.CopyTo((int)fieldoffset, buffer, bufferoffset, length);
			return (long)length;
		}

		// Token: 0x06000317 RID: 791 RVA: 0x000125D9 File Offset: 0x000115D9
		public override string GetDataTypeName(int i)
		{
			if (!this.isOpen)
			{
				throw new Exception("No current query in data reader");
			}
			if (i >= this.fields.Length)
			{
				throw new IndexOutOfRangeException();
			}
			return this.values[i].MySqlTypeName;
		}

		// Token: 0x06000318 RID: 792 RVA: 0x0001260C File Offset: 0x0001160C
		public MySqlDateTime GetMySqlDateTime(string column)
		{
			return this.GetMySqlDateTime(this.GetOrdinal(column));
		}

		// Token: 0x06000319 RID: 793 RVA: 0x0001261B File Offset: 0x0001161B
		public MySqlDateTime GetMySqlDateTime(int column)
		{
			return (MySqlDateTime)this.GetFieldValue(column, true);
		}

		// Token: 0x0600031A RID: 794 RVA: 0x0001262A File Offset: 0x0001162A
		public DateTime GetDateTime(string column)
		{
			return this.GetDateTime(this.GetOrdinal(column));
		}

		// Token: 0x0600031B RID: 795 RVA: 0x0001263C File Offset: 0x0001163C
		public override DateTime GetDateTime(int i)
		{
			IMySqlValue fieldValue = this.GetFieldValue(i, true);
			MySqlDateTime mySqlDateTime;
			if (fieldValue is MySqlDateTime)
			{
				mySqlDateTime = (MySqlDateTime)fieldValue;
			}
			else
			{
				string @string = this.GetString(i);
				mySqlDateTime = MySqlDateTime.Parse(@string, this.connection.driver.Version);
			}
			if (this.connection.Settings.ConvertZeroDateTime && !mySqlDateTime.IsValidDateTime)
			{
				return DateTime.MinValue;
			}
			return mySqlDateTime.GetDateTime();
		}

		// Token: 0x0600031C RID: 796 RVA: 0x000126AA File Offset: 0x000116AA
		public decimal GetDecimal(string column)
		{
			return this.GetDecimal(this.GetOrdinal(column));
		}

		// Token: 0x0600031D RID: 797 RVA: 0x000126BC File Offset: 0x000116BC
		public override decimal GetDecimal(int i)
		{
			IMySqlValue fieldValue = this.GetFieldValue(i, true);
			if (fieldValue is MySqlDecimal)
			{
				return ((MySqlDecimal)fieldValue).Value;
			}
			return Convert.ToDecimal(fieldValue.Value);
		}

		// Token: 0x0600031E RID: 798 RVA: 0x000126F4 File Offset: 0x000116F4
		public double GetDouble(string column)
		{
			return this.GetDouble(this.GetOrdinal(column));
		}

		// Token: 0x0600031F RID: 799 RVA: 0x00012704 File Offset: 0x00011704
		public override double GetDouble(int i)
		{
			IMySqlValue fieldValue = this.GetFieldValue(i, true);
			if (fieldValue is MySqlDouble)
			{
				return ((MySqlDouble)fieldValue).Value;
			}
			return Convert.ToDouble(fieldValue.Value);
		}

		// Token: 0x06000320 RID: 800 RVA: 0x0001273C File Offset: 0x0001173C
		public override Type GetFieldType(int i)
		{
			if (!this.isOpen)
			{
				throw new Exception("No current query in data reader");
			}
			if (i >= this.fields.Length)
			{
				throw new IndexOutOfRangeException();
			}
			if (!(this.values[i] is MySqlDateTime))
			{
				return this.values[i].SystemType;
			}
			if (!this.connection.Settings.AllowZeroDateTime)
			{
				return typeof(DateTime);
			}
			return typeof(MySqlDateTime);
		}

		// Token: 0x06000321 RID: 801 RVA: 0x000127B1 File Offset: 0x000117B1
		public float GetFloat(string column)
		{
			return this.GetFloat(this.GetOrdinal(column));
		}

		// Token: 0x06000322 RID: 802 RVA: 0x000127C0 File Offset: 0x000117C0
		public override float GetFloat(int i)
		{
			IMySqlValue fieldValue = this.GetFieldValue(i, true);
			if (fieldValue is MySqlSingle)
			{
				return ((MySqlSingle)fieldValue).Value;
			}
			return Convert.ToSingle(fieldValue.Value);
		}

		// Token: 0x06000323 RID: 803 RVA: 0x000127F8 File Offset: 0x000117F8
		public Guid GetGuid(string column)
		{
			return this.GetGuid(this.GetOrdinal(column));
		}

		// Token: 0x06000324 RID: 804 RVA: 0x00012807 File Offset: 0x00011807
		public override Guid GetGuid(int i)
		{
			return new Guid(this.GetString(i));
		}

		// Token: 0x06000325 RID: 805 RVA: 0x00012815 File Offset: 0x00011815
		public short GetInt16(string column)
		{
			return this.GetInt16(this.GetOrdinal(column));
		}

		// Token: 0x06000326 RID: 806 RVA: 0x00012824 File Offset: 0x00011824
		public override short GetInt16(int i)
		{
			IMySqlValue fieldValue = this.GetFieldValue(i, true);
			if (fieldValue is MySqlInt16)
			{
				return ((MySqlInt16)fieldValue).Value;
			}
			this.connection.UsageAdvisor.Converting(this.command.CommandText, this.fields[i].ColumnName, fieldValue.MySqlTypeName, "Int16");
			return ((IConvertible)fieldValue.Value).ToInt16(null);
		}

		// Token: 0x06000327 RID: 807 RVA: 0x00012895 File Offset: 0x00011895
		public int GetInt32(string column)
		{
			return this.GetInt32(this.GetOrdinal(column));
		}

		// Token: 0x06000328 RID: 808 RVA: 0x000128A4 File Offset: 0x000118A4
		public override int GetInt32(int i)
		{
			IMySqlValue fieldValue = this.GetFieldValue(i, true);
			if (fieldValue is MySqlInt32)
			{
				return ((MySqlInt32)fieldValue).Value;
			}
			this.connection.UsageAdvisor.Converting(this.command.CommandText, this.fields[i].ColumnName, fieldValue.MySqlTypeName, "Int32");
			return ((IConvertible)fieldValue.Value).ToInt32(null);
		}

		// Token: 0x06000329 RID: 809 RVA: 0x00012915 File Offset: 0x00011915
		public long GetInt64(string column)
		{
			return this.GetInt64(this.GetOrdinal(column));
		}

		// Token: 0x0600032A RID: 810 RVA: 0x00012924 File Offset: 0x00011924
		public override long GetInt64(int i)
		{
			IMySqlValue fieldValue = this.GetFieldValue(i, true);
			if (fieldValue is MySqlInt64)
			{
				return ((MySqlInt64)fieldValue).Value;
			}
			this.connection.UsageAdvisor.Converting(this.command.CommandText, this.fields[i].ColumnName, fieldValue.MySqlTypeName, "Int64");
			return ((IConvertible)fieldValue.Value).ToInt64(null);
		}

		// Token: 0x0600032B RID: 811 RVA: 0x00012995 File Offset: 0x00011995
		public override string GetName(int i)
		{
			return this.fields[i].ColumnName;
		}

		// Token: 0x0600032C RID: 812 RVA: 0x000129A4 File Offset: 0x000119A4
		public override int GetOrdinal(string name)
		{
			if (!this.isOpen)
			{
				throw new Exception("No current query in data reader");
			}
			name = name.ToLower(CultureInfo.InvariantCulture);
			for (int i = 0; i < this.fields.Length; i++)
			{
				if (this.fields[i].ColumnName.ToLower(CultureInfo.InvariantCulture) == name)
				{
					return i;
				}
			}
			throw new IndexOutOfRangeException("Could not find specified column in results");
		}

		// Token: 0x0600032D RID: 813 RVA: 0x00012A10 File Offset: 0x00011A10
		public override DataTable GetSchemaTable()
		{
			if (this.fields == null || this.fields.Length == 0)
			{
				return null;
			}
			DataTable dataTable = new DataTable("SchemaTable");
			dataTable.Columns.Add("ColumnName", typeof(string));
			dataTable.Columns.Add("ColumnOrdinal", typeof(int));
			dataTable.Columns.Add("ColumnSize", typeof(int));
			dataTable.Columns.Add("NumericPrecision", typeof(int));
			dataTable.Columns.Add("NumericScale", typeof(int));
			dataTable.Columns.Add("IsUnique", typeof(bool));
			dataTable.Columns.Add("IsKey", typeof(bool));
			DataColumn dataColumn = dataTable.Columns["IsKey"];
			dataColumn.AllowDBNull = true;
			dataTable.Columns.Add("BaseCatalogName", typeof(string));
			dataTable.Columns.Add("BaseColumnName", typeof(string));
			dataTable.Columns.Add("BaseSchemaName", typeof(string));
			dataTable.Columns.Add("BaseTableName", typeof(string));
			dataTable.Columns.Add("DataType", typeof(Type));
			dataTable.Columns.Add("AllowDBNull", typeof(bool));
			dataTable.Columns.Add("ProviderType", typeof(int));
			dataTable.Columns.Add("IsAliased", typeof(bool));
			dataTable.Columns.Add("IsExpression", typeof(bool));
			dataTable.Columns.Add("IsIdentity", typeof(bool));
			dataTable.Columns.Add("IsAutoIncrement", typeof(bool));
			dataTable.Columns.Add("IsRowVersion", typeof(bool));
			dataTable.Columns.Add("IsHidden", typeof(bool));
			dataTable.Columns.Add("IsLong", typeof(bool));
			dataTable.Columns.Add("IsReadOnly", typeof(bool));
			int num = 1;
			for (int i = 0; i < this.fields.Length; i++)
			{
				MySqlField mySqlField = this.fields[i];
				DataRow dataRow = dataTable.NewRow();
				dataRow["ColumnName"] = mySqlField.ColumnName;
				dataRow["ColumnOrdinal"] = num++;
				dataRow["ColumnSize"] = (mySqlField.IsTextField ? (mySqlField.ColumnLength / mySqlField.MaxLength) : mySqlField.ColumnLength);
				int precision = (int)mySqlField.Precision;
				int scale = (int)mySqlField.Scale;
				if (precision != -1)
				{
					dataRow["NumericPrecision"] = (short)precision;
				}
				if (scale != -1)
				{
					dataRow["NumericScale"] = (short)scale;
				}
				dataRow["DataType"] = this.GetFieldType(i);
				dataRow["ProviderType"] = (int)mySqlField.Type;
				dataRow["IsLong"] = (mySqlField.IsBlob && mySqlField.ColumnLength > 255);
				dataRow["AllowDBNull"] = mySqlField.AllowsNull;
				dataRow["IsReadOnly"] = false;
				dataRow["IsRowVersion"] = false;
				dataRow["IsUnique"] = mySqlField.IsUnique;
				dataRow["IsKey"] = mySqlField.IsPrimaryKey;
				dataRow["IsAutoIncrement"] = mySqlField.IsAutoIncrement;
				dataRow["BaseSchemaName"] = mySqlField.DatabaseName;
				dataRow["BaseCatalogName"] = null;
				dataRow["BaseTableName"] = mySqlField.RealTableName;
				dataRow["BaseColumnName"] = mySqlField.OriginalColumnName;
				dataTable.Rows.Add(dataRow);
			}
			return dataTable;
		}

		// Token: 0x0600032E RID: 814 RVA: 0x00012EA0 File Offset: 0x00011EA0
		public string GetString(string column)
		{
			return this.GetString(this.GetOrdinal(column));
		}

		// Token: 0x0600032F RID: 815 RVA: 0x00012EB0 File Offset: 0x00011EB0
		public override string GetString(int i)
		{
			IMySqlValue fieldValue = this.GetFieldValue(i, true);
			if (fieldValue is MySqlBinary)
			{
				byte[] value = ((MySqlBinary)fieldValue).Value;
				return this.fields[i].Encoding.GetString(value, 0, value.Length);
			}
			return fieldValue.Value.ToString();
		}

		// Token: 0x06000330 RID: 816 RVA: 0x00012F00 File Offset: 0x00011F00
		public TimeSpan GetTimeSpan(string column)
		{
			return this.GetTimeSpan(this.GetOrdinal(column));
		}

		// Token: 0x06000331 RID: 817 RVA: 0x00012F10 File Offset: 0x00011F10
		public TimeSpan GetTimeSpan(int column)
		{
			IMySqlValue fieldValue = this.GetFieldValue(column, true);
			return ((MySqlTimeSpan)fieldValue).Value;
		}

		// Token: 0x06000332 RID: 818 RVA: 0x00012F34 File Offset: 0x00011F34
		public override object GetValue(int i)
		{
			if (!this.isOpen)
			{
				throw new Exception("No current query in data reader");
			}
			if (i >= this.fields.Length)
			{
				throw new IndexOutOfRangeException();
			}
			IMySqlValue fieldValue = this.GetFieldValue(i, false);
			if (fieldValue.IsNull)
			{
				return DBNull.Value;
			}
			if (!(fieldValue is MySqlDateTime))
			{
				return fieldValue.Value;
			}
			MySqlDateTime mySqlDateTime = (MySqlDateTime)fieldValue;
			if (!mySqlDateTime.IsValidDateTime && this.connection.Settings.ConvertZeroDateTime)
			{
				return DateTime.MinValue;
			}
			if (this.connection.Settings.AllowZeroDateTime)
			{
				return fieldValue;
			}
			return mySqlDateTime.GetDateTime();
		}

		// Token: 0x06000333 RID: 819 RVA: 0x00012FD8 File Offset: 0x00011FD8
		public override int GetValues(object[] values)
		{
			if (!this.hasRead)
			{
				return 0;
			}
			int num = Math.Min(values.Length, this.fields.Length);
			for (int i = 0; i < num; i++)
			{
				values[i] = this.GetValue(i);
			}
			return num;
		}

		// Token: 0x06000334 RID: 820 RVA: 0x00013017 File Offset: 0x00012017
		public ushort GetUInt16(string column)
		{
			return this.GetUInt16(this.GetOrdinal(column));
		}

		// Token: 0x06000335 RID: 821 RVA: 0x00013028 File Offset: 0x00012028
		public ushort GetUInt16(int column)
		{
			IMySqlValue fieldValue = this.GetFieldValue(column, true);
			if (fieldValue is MySqlUInt16)
			{
				return ((MySqlUInt16)fieldValue).Value;
			}
			this.connection.UsageAdvisor.Converting(this.command.CommandText, this.fields[column].ColumnName, fieldValue.MySqlTypeName, "UInt16");
			return Convert.ToUInt16(fieldValue.Value);
		}

		// Token: 0x06000336 RID: 822 RVA: 0x00013093 File Offset: 0x00012093
		public uint GetUInt32(string column)
		{
			return this.GetUInt32(this.GetOrdinal(column));
		}

		// Token: 0x06000337 RID: 823 RVA: 0x000130A4 File Offset: 0x000120A4
		public uint GetUInt32(int column)
		{
			IMySqlValue fieldValue = this.GetFieldValue(column, true);
			if (fieldValue is MySqlUInt32)
			{
				return ((MySqlUInt32)fieldValue).Value;
			}
			this.connection.UsageAdvisor.Converting(this.command.CommandText, this.fields[column].ColumnName, fieldValue.MySqlTypeName, "UInt32");
			return Convert.ToUInt32(fieldValue.Value);
		}

		// Token: 0x06000338 RID: 824 RVA: 0x0001310F File Offset: 0x0001210F
		public ulong GetUInt64(string column)
		{
			return this.GetUInt64(this.GetOrdinal(column));
		}

		// Token: 0x06000339 RID: 825 RVA: 0x00013120 File Offset: 0x00012120
		public ulong GetUInt64(int column)
		{
			IMySqlValue fieldValue = this.GetFieldValue(column, true);
			if (fieldValue is MySqlUInt64)
			{
				return ((MySqlUInt64)fieldValue).Value;
			}
			this.connection.UsageAdvisor.Converting(this.command.CommandText, this.fields[column].ColumnName, fieldValue.MySqlTypeName, "UInt64");
			return Convert.ToUInt64(fieldValue.Value);
		}

		// Token: 0x0600033A RID: 826 RVA: 0x0001318B File Offset: 0x0001218B
		IDataReader IDataRecord.GetData(int i)
		{
			return base.GetData(i);
		}

		// Token: 0x0600033B RID: 827 RVA: 0x00013194 File Offset: 0x00012194
		public override bool IsDBNull(int i)
		{
			return DBNull.Value == this.GetValue(i);
		}

		// Token: 0x0600033C RID: 828 RVA: 0x000131A4 File Offset: 0x000121A4
		private long GetResultSet()
		{
			long num2;
			for (;;)
			{
				ulong num = 0UL;
				num2 = this.driver.ReadResult(ref num, ref this.lastInsertId);
				if (num2 > 0L)
				{
					break;
				}
				if (num2 == 0L)
				{
					this.command.lastInsertedId = this.lastInsertId;
					if (this.affectedRows == -1L)
					{
						this.affectedRows = (long)num;
					}
					else
					{
						this.affectedRows += (long)num;
					}
				}
				else if (num2 == -1L && !this.statement.ExecuteNext())
				{
					goto Block_4;
				}
			}
			return num2;
			Block_4:
			return -1L;
		}

		// Token: 0x0600033D RID: 829 RVA: 0x0001321C File Offset: 0x0001221C
		public override bool NextResult()
		{
			if (!this.isOpen)
			{
				throw new MySqlException(Resources.NextResultIsClosed);
			}
			bool flag = this.fields == null;
			if (this.fields != null)
			{
				this.ClearCurrentResultset();
				this.fields = null;
			}
			if (!flag && (this.commandBehavior & CommandBehavior.SingleResult) != CommandBehavior.Default)
			{
				return false;
			}
			bool result;
			try
			{
				long resultSet = this.GetResultSet();
				if (resultSet == -1L)
				{
					this.nextResultDone = true;
					this.hasRows = (this.canRead = false);
					result = false;
				}
				else
				{
					if (this.connection.Settings.UseUsageAdvisor)
					{
						if ((this.connection.driver.ServerStatus & ServerStatusFlags.NoIndex) != (ServerStatusFlags)0)
						{
							this.connection.UsageAdvisor.UsingNoIndex(this.command.CommandText);
						}
						if ((this.connection.driver.ServerStatus & ServerStatusFlags.BadIndex) != (ServerStatusFlags)0)
						{
							this.connection.UsageAdvisor.UsingBadIndex(this.command.CommandText);
						}
					}
					this.fields = this.driver.ReadColumnMetadata((int)resultSet);
					this.values = new IMySqlValue[this.fields.Length];
					for (int i = 0; i < this.fields.Length; i++)
					{
						this.values[i] = this.fields[i].GetValueObject();
					}
					this.hasRead = false;
					this.uaFieldsUsed = new bool[this.fields.Length];
					this.hasRows = (this.canRead = this.driver.FetchDataRow(this.statement.StatementId, 0, this.fields.Length));
					result = true;
				}
			}
			catch (MySqlException ex)
			{
				if (ex.IsFatal)
				{
					this.connection.Abort();
				}
				this.nextResultDone = true;
				this.hasRows = (this.canRead = false);
				throw;
			}
			return result;
		}

		// Token: 0x0600033E RID: 830 RVA: 0x000133F4 File Offset: 0x000123F4
		public override bool Read()
		{
			if (!this.isOpen)
			{
				throw new MySqlException("Invalid attempt to Read when reader is closed.");
			}
			if (!this.canRead)
			{
				return false;
			}
			if (this.Behavior == CommandBehavior.SingleRow && this.hasRead)
			{
				return false;
			}
			bool result;
			try
			{
				bool flag = (this.Behavior & CommandBehavior.SequentialAccess) != CommandBehavior.Default;
				this.seqIndex = -1;
				if (this.hasRead)
				{
					this.canRead = this.driver.FetchDataRow(this.statement.StatementId, 0, this.fields.Length);
				}
				this.hasRead = true;
				if (this.canRead && !flag)
				{
					for (int i = 0; i < this.fields.Length; i++)
					{
						this.values[i] = this.driver.ReadColumnValue(i, this.fields[i], this.values[i]);
					}
				}
				result = this.canRead;
			}
			catch (MySqlException ex)
			{
				if (ex.IsFatal)
				{
					this.connection.Abort();
				}
				throw;
			}
			return result;
		}

		// Token: 0x0600033F RID: 831 RVA: 0x000134F0 File Offset: 0x000124F0
		private IMySqlValue GetFieldValue(int index, bool checkNull)
		{
			if (index < 0 || index >= this.fields.Length)
			{
				throw new ArgumentException("You have specified an invalid column ordinal.");
			}
			if (!this.hasRead)
			{
				throw new MySqlException("Invalid attempt to access a field before calling Read()");
			}
			this.uaFieldsUsed[index] = true;
			if ((this.commandBehavior & CommandBehavior.SequentialAccess) != CommandBehavior.Default && index != this.seqIndex)
			{
				if (index < this.seqIndex)
				{
					throw new MySqlException("Invalid attempt to read a prior column using SequentialAccess");
				}
				while (this.seqIndex < index - 1)
				{
					this.driver.SkipColumnValue(this.values[++this.seqIndex]);
				}
				this.values[index] = this.driver.ReadColumnValue(index, this.fields[index], this.values[index]);
				this.seqIndex = index;
			}
			IMySqlValue mySqlValue = this.values[index];
			if (checkNull && mySqlValue.IsNull)
			{
				throw new SqlNullValueException();
			}
			return mySqlValue;
		}

		// Token: 0x06000340 RID: 832 RVA: 0x000135D0 File Offset: 0x000125D0
		private void ClearCurrentResultset()
		{
			if (!this.canRead)
			{
				return;
			}
			while (this.driver.SkipDataRow())
			{
			}
			if (!this.connection.Settings.UseUsageAdvisor)
			{
				return;
			}
			if (this.canRead)
			{
				this.connection.UsageAdvisor.ReadPartialResultSet(this.command.CommandText);
			}
			bool flag = true;
			foreach (bool flag2 in this.uaFieldsUsed)
			{
				flag = (flag && flag2);
			}
			if (!flag)
			{
				this.connection.UsageAdvisor.ReadPartialRowSet(this.command.CommandText, this.uaFieldsUsed, this.fields);
			}
		}

		// Token: 0x06000341 RID: 833 RVA: 0x00013672 File Offset: 0x00012672
		public override IEnumerator GetEnumerator()
		{
			return new DbEnumerator(this);
		}

		// Token: 0x04000216 RID: 534
		private bool isOpen = true;

		// Token: 0x04000217 RID: 535
		private MySqlField[] fields;

		// Token: 0x04000218 RID: 536
		internal IMySqlValue[] values;

		// Token: 0x04000219 RID: 537
		private CommandBehavior commandBehavior;

		// Token: 0x0400021A RID: 538
		private MySqlCommand command;

		// Token: 0x0400021B RID: 539
		private bool canRead;

		// Token: 0x0400021C RID: 540
		private bool hasRows;

		// Token: 0x0400021D RID: 541
		private long affectedRows;

		// Token: 0x0400021E RID: 542
		private bool[] uaFieldsUsed;

		// Token: 0x0400021F RID: 543
		private Driver driver;

		// Token: 0x04000220 RID: 544
		private long lastInsertId;

		// Token: 0x04000221 RID: 545
		private PreparableStatement statement;

		// Token: 0x04000222 RID: 546
		private int seqIndex;

		// Token: 0x04000223 RID: 547
		private bool hasRead;

		// Token: 0x04000224 RID: 548
		private bool nextResultDone;

		// Token: 0x04000225 RID: 549
		private MySqlConnection connection;
	}
}
