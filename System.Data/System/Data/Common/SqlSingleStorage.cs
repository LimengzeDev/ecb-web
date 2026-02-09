using System;
using System.Collections;
using System.Data.SqlTypes;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace System.Data.Common
{
	// Token: 0x02000321 RID: 801
	internal sealed class SqlSingleStorage : DataStorage
	{
		// Token: 0x06003275 RID: 12917 RVA: 0x0013AAAC File Offset: 0x00139EAC
		public SqlSingleStorage(DataColumn column) : base(column, typeof(SqlSingle), SqlSingle.Null, SqlSingle.Null, StorageType.SqlSingle)
		{
		}

		// Token: 0x06003276 RID: 12918 RVA: 0x0013AAE0 File Offset: 0x00139EE0
		public override object Aggregate(int[] records, AggregateType kind)
		{
			bool flag = false;
			try
			{
				switch (kind)
				{
				case AggregateType.Sum:
				{
					SqlSingle sqlSingle = 0f;
					foreach (int num in records)
					{
						if (!this.IsNull(num))
						{
							sqlSingle += this.values[num];
							flag = true;
						}
					}
					if (flag)
					{
						return sqlSingle;
					}
					return this.NullValue;
				}
				case AggregateType.Mean:
				{
					SqlDouble x = 0.0;
					int num2 = 0;
					foreach (int num3 in records)
					{
						if (!this.IsNull(num3))
						{
							x += this.values[num3].ToSqlDouble();
							num2++;
							flag = true;
						}
					}
					if (flag)
					{
						SqlSingle sqlSingle2 = 0f;
						sqlSingle2 = (x / (double)num2).ToSqlSingle();
						return sqlSingle2;
					}
					return this.NullValue;
				}
				case AggregateType.Min:
				{
					SqlSingle sqlSingle3 = SqlSingle.MaxValue;
					foreach (int num4 in records)
					{
						if (!this.IsNull(num4))
						{
							if (SqlSingle.LessThan(this.values[num4], sqlSingle3).IsTrue)
							{
								sqlSingle3 = this.values[num4];
							}
							flag = true;
						}
					}
					if (flag)
					{
						return sqlSingle3;
					}
					return this.NullValue;
				}
				case AggregateType.Max:
				{
					SqlSingle sqlSingle4 = SqlSingle.MinValue;
					foreach (int num5 in records)
					{
						if (!this.IsNull(num5))
						{
							if (SqlSingle.GreaterThan(this.values[num5], sqlSingle4).IsTrue)
							{
								sqlSingle4 = this.values[num5];
							}
							flag = true;
						}
					}
					if (flag)
					{
						return sqlSingle4;
					}
					return this.NullValue;
				}
				case AggregateType.First:
					if (records.Length != 0)
					{
						return this.values[records[0]];
					}
					return null;
				case AggregateType.Count:
				{
					int num6 = 0;
					for (int m = 0; m < records.Length; m++)
					{
						if (!this.IsNull(records[m]))
						{
							num6++;
						}
					}
					return num6;
				}
				case AggregateType.Var:
				case AggregateType.StDev:
				{
					int num6 = 0;
					SqlDouble sqlDouble = 0.0;
					SqlDouble x2 = 0.0;
					SqlDouble sqlDouble2 = 0.0;
					SqlDouble sqlDouble3 = 0.0;
					foreach (int num7 in records)
					{
						if (!this.IsNull(num7))
						{
							sqlDouble2 += this.values[num7].ToSqlDouble();
							sqlDouble3 += this.values[num7].ToSqlDouble() * this.values[num7].ToSqlDouble();
							num6++;
						}
					}
					if (num6 <= 1)
					{
						return this.NullValue;
					}
					sqlDouble = (double)num6 * sqlDouble3 - sqlDouble2 * sqlDouble2;
					x2 = sqlDouble / (sqlDouble2 * sqlDouble2);
					SqlBoolean sqlBoolean = x2 < 1E-15;
					if (sqlBoolean ? sqlBoolean : (sqlBoolean | sqlDouble < 0.0))
					{
						sqlDouble = 0.0;
					}
					else
					{
						sqlDouble /= (double)(num6 * (num6 - 1));
					}
					if (kind == AggregateType.StDev)
					{
						return Math.Sqrt(sqlDouble.Value);
					}
					return sqlDouble;
				}
				}
			}
			catch (OverflowException)
			{
				throw ExprException.Overflow(typeof(SqlSingle));
			}
			throw ExceptionBuilder.AggregateException(kind, this.DataType);
		}

		// Token: 0x06003277 RID: 12919 RVA: 0x0013AF20 File Offset: 0x0013A320
		public override int Compare(int recordNo1, int recordNo2)
		{
			return this.values[recordNo1].CompareTo(this.values[recordNo2]);
		}

		// Token: 0x06003278 RID: 12920 RVA: 0x0013AF4C File Offset: 0x0013A34C
		public override int CompareValueTo(int recordNo, object value)
		{
			return this.values[recordNo].CompareTo((SqlSingle)value);
		}

		// Token: 0x06003279 RID: 12921 RVA: 0x0013AF70 File Offset: 0x0013A370
		public override object ConvertValue(object value)
		{
			if (value != null)
			{
				return SqlConvert.ConvertToSqlSingle(value);
			}
			return this.NullValue;
		}

		// Token: 0x0600327A RID: 12922 RVA: 0x0013AF94 File Offset: 0x0013A394
		public override void Copy(int recordNo1, int recordNo2)
		{
			this.values[recordNo2] = this.values[recordNo1];
		}

		// Token: 0x0600327B RID: 12923 RVA: 0x0013AFBC File Offset: 0x0013A3BC
		public override object Get(int record)
		{
			return this.values[record];
		}

		// Token: 0x0600327C RID: 12924 RVA: 0x0013AFDC File Offset: 0x0013A3DC
		public override bool IsNull(int record)
		{
			return this.values[record].IsNull;
		}

		// Token: 0x0600327D RID: 12925 RVA: 0x0013AFFC File Offset: 0x0013A3FC
		public override void Set(int record, object value)
		{
			this.values[record] = SqlConvert.ConvertToSqlSingle(value);
		}

		// Token: 0x0600327E RID: 12926 RVA: 0x0013B01C File Offset: 0x0013A41C
		public override void SetCapacity(int capacity)
		{
			SqlSingle[] destinationArray = new SqlSingle[capacity];
			if (this.values != null)
			{
				Array.Copy(this.values, 0, destinationArray, 0, Math.Min(capacity, this.values.Length));
			}
			this.values = destinationArray;
		}

		// Token: 0x0600327F RID: 12927 RVA: 0x0013B05C File Offset: 0x0013A45C
		public override object ConvertXmlToObject(string s)
		{
			SqlSingle sqlSingle = default(SqlSingle);
			string s2 = "<col>" + s + "</col>";
			StringReader input = new StringReader(s2);
			IXmlSerializable xmlSerializable = sqlSingle;
			using (XmlTextReader xmlTextReader = new XmlTextReader(input))
			{
				xmlSerializable.ReadXml(xmlTextReader);
			}
			return (SqlSingle)xmlSerializable;
		}

		// Token: 0x06003280 RID: 12928 RVA: 0x0013B0D4 File Offset: 0x0013A4D4
		public override string ConvertObjectToXml(object value)
		{
			StringWriter stringWriter = new StringWriter(base.FormatProvider);
			using (XmlTextWriter xmlTextWriter = new XmlTextWriter(stringWriter))
			{
				((IXmlSerializable)value).WriteXml(xmlTextWriter);
			}
			return stringWriter.ToString();
		}

		// Token: 0x06003281 RID: 12929 RVA: 0x0013B130 File Offset: 0x0013A530
		protected override object GetEmptyStorage(int recordCount)
		{
			return new SqlSingle[recordCount];
		}

		// Token: 0x06003282 RID: 12930 RVA: 0x0013B144 File Offset: 0x0013A544
		protected override void CopyValue(int record, object store, BitArray nullbits, int storeIndex)
		{
			SqlSingle[] array = (SqlSingle[])store;
			array[storeIndex] = this.values[record];
			nullbits.Set(storeIndex, this.IsNull(record));
		}

		// Token: 0x06003283 RID: 12931 RVA: 0x0013B17C File Offset: 0x0013A57C
		protected override void SetStorage(object store, BitArray nullbits)
		{
			this.values = (SqlSingle[])store;
		}

		// Token: 0x04001DB4 RID: 7604
		private SqlSingle[] values;
	}
}
