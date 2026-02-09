using System;
using System.Collections;
using System.Data.SqlTypes;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace System.Data.Common
{
	// Token: 0x02000316 RID: 790
	internal sealed class SqlBytesStorage : DataStorage
	{
		// Token: 0x060031D2 RID: 12754 RVA: 0x00136D4C File Offset: 0x0013614C
		public SqlBytesStorage(DataColumn column) : base(column, typeof(SqlBytes), SqlBytes.Null, SqlBytes.Null, StorageType.SqlBytes)
		{
		}

		// Token: 0x060031D3 RID: 12755 RVA: 0x00136D78 File Offset: 0x00136178
		public override object Aggregate(int[] records, AggregateType kind)
		{
			try
			{
				if (kind != AggregateType.First)
				{
					if (kind == AggregateType.Count)
					{
						int num = 0;
						for (int i = 0; i < records.Length; i++)
						{
							if (!this.IsNull(records[i]))
							{
								num++;
							}
						}
						return num;
					}
				}
				else
				{
					if (records.Length != 0)
					{
						return this.values[records[0]];
					}
					return null;
				}
			}
			catch (OverflowException)
			{
				throw ExprException.Overflow(typeof(SqlBytes));
			}
			throw ExceptionBuilder.AggregateException(kind, this.DataType);
		}

		// Token: 0x060031D4 RID: 12756 RVA: 0x00136E0C File Offset: 0x0013620C
		public override int Compare(int recordNo1, int recordNo2)
		{
			return 0;
		}

		// Token: 0x060031D5 RID: 12757 RVA: 0x00136E1C File Offset: 0x0013621C
		public override int CompareValueTo(int recordNo, object value)
		{
			return 0;
		}

		// Token: 0x060031D6 RID: 12758 RVA: 0x00136E2C File Offset: 0x0013622C
		public override void Copy(int recordNo1, int recordNo2)
		{
			this.values[recordNo2] = this.values[recordNo1];
		}

		// Token: 0x060031D7 RID: 12759 RVA: 0x00136E4C File Offset: 0x0013624C
		public override object Get(int record)
		{
			return this.values[record];
		}

		// Token: 0x060031D8 RID: 12760 RVA: 0x00136E64 File Offset: 0x00136264
		public override bool IsNull(int record)
		{
			return this.values[record].IsNull;
		}

		// Token: 0x060031D9 RID: 12761 RVA: 0x00136E80 File Offset: 0x00136280
		public override void Set(int record, object value)
		{
			if (value == DBNull.Value || value == null)
			{
				this.values[record] = SqlBytes.Null;
				return;
			}
			this.values[record] = (SqlBytes)value;
		}

		// Token: 0x060031DA RID: 12762 RVA: 0x00136EB4 File Offset: 0x001362B4
		public override void SetCapacity(int capacity)
		{
			SqlBytes[] destinationArray = new SqlBytes[capacity];
			if (this.values != null)
			{
				Array.Copy(this.values, 0, destinationArray, 0, Math.Min(capacity, this.values.Length));
			}
			this.values = destinationArray;
		}

		// Token: 0x060031DB RID: 12763 RVA: 0x00136EF4 File Offset: 0x001362F4
		public override object ConvertXmlToObject(string s)
		{
			SqlBinary sqlBinary = default(SqlBinary);
			string s2 = "<col>" + s + "</col>";
			StringReader input = new StringReader(s2);
			IXmlSerializable xmlSerializable = sqlBinary;
			using (XmlTextReader xmlTextReader = new XmlTextReader(input))
			{
				xmlSerializable.ReadXml(xmlTextReader);
			}
			return new SqlBytes((SqlBinary)xmlSerializable);
		}

		// Token: 0x060031DC RID: 12764 RVA: 0x00136F6C File Offset: 0x0013636C
		public override string ConvertObjectToXml(object value)
		{
			StringWriter stringWriter = new StringWriter(base.FormatProvider);
			using (XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter))
			{
				((IXmlSerializable)value).WriteXml(xmlTextWriter);
			}
			return stringWriter.ToString();
		}

		// Token: 0x060031DD RID: 12765 RVA: 0x00136FC8 File Offset: 0x001363C8
		protected override object GetEmptyStorage(int recordCount)
		{
			return new SqlBytes[recordCount];
		}

		// Token: 0x060031DE RID: 12766 RVA: 0x00136FDC File Offset: 0x001363DC
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
			SqlBytes[] array = (SqlBytes[])store;
			array[storeIndex] = this.values[record];
			nullbits.Set(storeIndex, this.IsNull(record));
		}

		// Token: 0x060031DF RID: 12767 RVA: 0x0013700C File Offset: 0x0013640C
		protected override void SetStorage(object store, BitArray nullbits)
		{
			this.values = (SqlBytes[])store;
		}

		// Token: 0x04001DA9 RID: 7593
		private SqlBytes[] values;
	}
}
