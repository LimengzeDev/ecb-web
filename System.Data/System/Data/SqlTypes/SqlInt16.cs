using System;
using System.Data.Common;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace System.Data.SqlTypes
{
	// Token: 0x02000161 RID: 353
	[XmlSchemaProvider("GetXsdType")]
	[Serializable]
	public struct SqlInt16 : INullable, IComparable, IXmlSerializable
	{
		// Token: 0x060015C8 RID: 5576 RVA: 0x000A4C98 File Offset: 0x000A4098
		private SqlInt16(bool fNull)
		{
			this.m_fNotNull = false;
			this.m_value = 0;
		}

		// Token: 0x060015C9 RID: 5577 RVA: 0x000A4CB4 File Offset: 0x000A40B4
		public SqlInt16(short value)
		{
			this.m_value = value;
			this.m_fNotNull = true;
		}

		// Token: 0x1700032B RID: 811
		// (get) Token: 0x060015CA RID: 5578 RVA: 0x000A4CD0 File Offset: 0x000A40D0
		public bool IsNull
		{
			get
			{
				return !this.m_fNotNull;
			}
		}

		// Token: 0x1700032C RID: 812
		// (get) Token: 0x060015CB RID: 5579 RVA: 0x000A4CE8 File Offset: 0x000A40E8
		public short Value
		{
			get
			{
				if (this.m_fNotNull)
				{
					return this.m_value;
				}
				throw new SqlNullValueException();
			}
		}

		// Token: 0x060015CC RID: 5580 RVA: 0x000A4D0C File Offset: 0x000A410C
		public static implicit operator SqlInt16(short x)
		{
			return new SqlInt16(x);
		}

		// Token: 0x060015CD RID: 5581 RVA: 0x000A4D20 File Offset: 0x000A4120
		public static explicit operator short(SqlInt16 x)
		{
			return x.Value;
		}

		// Token: 0x060015CE RID: 5582 RVA: 0x000A4D34 File Offset: 0x000A4134
		public override string ToString()
		{
			if (!this.IsNull)
			{
				return this.m_value.ToString(null);
			}
			return SQLResource.NullString;
		}

		// Token: 0x060015CF RID: 5583 RVA: 0x000A4D5C File Offset: 0x000A415C
		public static SqlInt16 Parse(string s)
		{
			if (s == SQLResource.NullString)
			{
				return SqlInt16.Null;
			}
			return new SqlInt16(short.Parse(s, null));
		}

		// Token: 0x060015D0 RID: 5584 RVA: 0x000A4D88 File Offset: 0x000A4188
		public static SqlInt16 operator -(SqlInt16 x)
		{
			if (!x.IsNull)
			{
				return new SqlInt16(-x.m_value);
			}
			return SqlInt16.Null;
		}

		// Token: 0x060015D1 RID: 5585 RVA: 0x000A4DB4 File Offset: 0x000A41B4
		public static SqlInt16 operator ~(SqlInt16 x)
		{
			if (!x.IsNull)
			{
				return new SqlInt16(~x.m_value);
			}
			return SqlInt16.Null;
		}

		// Token: 0x060015D2 RID: 5586 RVA: 0x000A4DE0 File Offset: 0x000A41E0
		public static SqlInt16 operator +(SqlInt16 x, SqlInt16 y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlInt16.Null;
			}
			int num = (int)(x.m_value + y.m_value);
			if (((num >> 15 ^ num >> 16) & 1) != 0)
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			return new SqlInt16((short)num);
		}

		// Token: 0x060015D3 RID: 5587 RVA: 0x000A4E34 File Offset: 0x000A4234
		public static SqlInt16 operator -(SqlInt16 x, SqlInt16 y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlInt16.Null;
			}
			int num = (int)(x.m_value - y.m_value);
			if (((num >> 15 ^ num >> 16) & 1) != 0)
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			return new SqlInt16((short)num);
		}

		// Token: 0x060015D4 RID: 5588 RVA: 0x000A4E88 File Offset: 0x000A4288
		public static SqlInt16 operator *(SqlInt16 x, SqlInt16 y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlInt16.Null;
			}
			int num = (int)(x.m_value * y.m_value);
			int num2 = num & -32768;
			if (num2 != 0 && num2 != -32768)
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			return new SqlInt16((short)num);
		}

		// Token: 0x060015D5 RID: 5589 RVA: 0x000A4EE0 File Offset: 0x000A42E0
		public static SqlInt16 operator /(SqlInt16 x, SqlInt16 y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlInt16.Null;
			}
			if (y.m_value == 0)
			{
				throw new DivideByZeroException(SQLResource.DivideByZeroMessage);
			}
			if (x.m_value == -32768 && y.m_value == -1)
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			return new SqlInt16(x.m_value / y.m_value);
		}

		// Token: 0x060015D6 RID: 5590 RVA: 0x000A4F4C File Offset: 0x000A434C
		public static SqlInt16 operator %(SqlInt16 x, SqlInt16 y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlInt16.Null;
			}
			if (y.m_value == 0)
			{
				throw new DivideByZeroException(SQLResource.DivideByZeroMessage);
			}
			if (x.m_value == -32768 && y.m_value == -1)
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			return new SqlInt16(x.m_value % y.m_value);
		}

		// Token: 0x060015D7 RID: 5591 RVA: 0x000A4FB8 File Offset: 0x000A43B8
		public static SqlInt16 operator &(SqlInt16 x, SqlInt16 y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlInt16(x.m_value & y.m_value);
			}
			return SqlInt16.Null;
		}

		// Token: 0x060015D8 RID: 5592 RVA: 0x000A4FF0 File Offset: 0x000A43F0
		public static SqlInt16 operator |(SqlInt16 x, SqlInt16 y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlInt16((short)((ushort)x.m_value | (ushort)y.m_value));
			}
			return SqlInt16.Null;
		}

		// Token: 0x060015D9 RID: 5593 RVA: 0x000A502C File Offset: 0x000A442C
		public static SqlInt16 operator ^(SqlInt16 x, SqlInt16 y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlInt16(x.m_value ^ y.m_value);
			}
			return SqlInt16.Null;
		}

		// Token: 0x060015DA RID: 5594 RVA: 0x000A5064 File Offset: 0x000A4464
		public static explicit operator SqlInt16(SqlBoolean x)
		{
			if (!x.IsNull)
			{
				return new SqlInt16((short)x.ByteValue);
			}
			return SqlInt16.Null;
		}

		// Token: 0x060015DB RID: 5595 RVA: 0x000A508C File Offset: 0x000A448C
		public static implicit operator SqlInt16(SqlByte x)
		{
			if (!x.IsNull)
			{
				return new SqlInt16((short)x.Value);
			}
			return SqlInt16.Null;
		}

		// Token: 0x060015DC RID: 5596 RVA: 0x000A50B4 File Offset: 0x000A44B4
		public static explicit operator SqlInt16(SqlInt32 x)
		{
			if (x.IsNull)
			{
				return SqlInt16.Null;
			}
			int value = x.Value;
			if (value > 32767 || value < -32768)
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			return new SqlInt16((short)value);
		}

		// Token: 0x060015DD RID: 5597 RVA: 0x000A50FC File Offset: 0x000A44FC
		public static explicit operator SqlInt16(SqlInt64 x)
		{
			if (x.IsNull)
			{
				return SqlInt16.Null;
			}
			long value = x.Value;
			if (value > 32767L || value < -32768L)
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			return new SqlInt16((short)value);
		}

		// Token: 0x060015DE RID: 5598 RVA: 0x000A5144 File Offset: 0x000A4544
		public static explicit operator SqlInt16(SqlSingle x)
		{
			if (x.IsNull)
			{
				return SqlInt16.Null;
			}
			float value = x.Value;
			if (value < -32768f || value > 32767f)
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			return new SqlInt16((short)value);
		}

		// Token: 0x060015DF RID: 5599 RVA: 0x000A518C File Offset: 0x000A458C
		public static explicit operator SqlInt16(SqlDouble x)
		{
			if (x.IsNull)
			{
				return SqlInt16.Null;
			}
			double value = x.Value;
			if (value < -32768.0 || value > 32767.0)
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			return new SqlInt16((short)value);
		}

		// Token: 0x060015E0 RID: 5600 RVA: 0x000A51DC File Offset: 0x000A45DC
		public static explicit operator SqlInt16(SqlMoney x)
		{
			if (!x.IsNull)
			{
				return new SqlInt16(checked((short)x.ToInt32()));
			}
			return SqlInt16.Null;
		}

		// Token: 0x060015E1 RID: 5601 RVA: 0x000A5208 File Offset: 0x000A4608
		public static explicit operator SqlInt16(SqlDecimal x)
		{
			return (SqlInt16)((SqlInt32)x);
		}

		// Token: 0x060015E2 RID: 5602 RVA: 0x000A5220 File Offset: 0x000A4620
		public static explicit operator SqlInt16(SqlString x)
		{
			if (!x.IsNull)
			{
				return new SqlInt16(short.Parse(x.Value, null));
			}
			return SqlInt16.Null;
		}

		// Token: 0x060015E3 RID: 5603 RVA: 0x000A5250 File Offset: 0x000A4650
		public static SqlBoolean operator ==(SqlInt16 x, SqlInt16 y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(x.m_value == y.m_value);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x060015E4 RID: 5604 RVA: 0x000A5288 File Offset: 0x000A4688
		public static SqlBoolean operator !=(SqlInt16 x, SqlInt16 y)
		{
			return !(x == y);
		}

		// Token: 0x060015E5 RID: 5605 RVA: 0x000A52A4 File Offset: 0x000A46A4
		public static SqlBoolean operator <(SqlInt16 x, SqlInt16 y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(x.m_value < y.m_value);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x060015E6 RID: 5606 RVA: 0x000A52DC File Offset: 0x000A46DC
		public static SqlBoolean operator >(SqlInt16 x, SqlInt16 y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(x.m_value > y.m_value);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x060015E7 RID: 5607 RVA: 0x000A5314 File Offset: 0x000A4714
		public static SqlBoolean operator <=(SqlInt16 x, SqlInt16 y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(x.m_value <= y.m_value);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x060015E8 RID: 5608 RVA: 0x000A5350 File Offset: 0x000A4750
		public static SqlBoolean operator >=(SqlInt16 x, SqlInt16 y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(x.m_value >= y.m_value);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x060015E9 RID: 5609 RVA: 0x000A538C File Offset: 0x000A478C
		public static SqlInt16 OnesComplement(SqlInt16 x)
		{
			return ~x;
		}

		// Token: 0x060015EA RID: 5610 RVA: 0x000A53A0 File Offset: 0x000A47A0
		public static SqlInt16 Add(SqlInt16 x, SqlInt16 y)
		{
			return x + y;
		}

		// Token: 0x060015EB RID: 5611 RVA: 0x000A53B4 File Offset: 0x000A47B4
		public static SqlInt16 Subtract(SqlInt16 x, SqlInt16 y)
		{
			return x - y;
		}

		// Token: 0x060015EC RID: 5612 RVA: 0x000A53C8 File Offset: 0x000A47C8
		public static SqlInt16 Multiply(SqlInt16 x, SqlInt16 y)
		{
			return x * y;
		}

		// Token: 0x060015ED RID: 5613 RVA: 0x000A53DC File Offset: 0x000A47DC
		public static SqlInt16 Divide(SqlInt16 x, SqlInt16 y)
		{
			return x / y;
		}

		// Token: 0x060015EE RID: 5614 RVA: 0x000A53F0 File Offset: 0x000A47F0
		public static SqlInt16 Mod(SqlInt16 x, SqlInt16 y)
		{
			return x % y;
		}

		// Token: 0x060015EF RID: 5615 RVA: 0x000A5404 File Offset: 0x000A4804
		public static SqlInt16 Modulus(SqlInt16 x, SqlInt16 y)
		{
			return x % y;
		}

		// Token: 0x060015F0 RID: 5616 RVA: 0x000A5418 File Offset: 0x000A4818
		public static SqlInt16 BitwiseAnd(SqlInt16 x, SqlInt16 y)
		{
			return x & y;
		}

		// Token: 0x060015F1 RID: 5617 RVA: 0x000A542C File Offset: 0x000A482C
		public static SqlInt16 BitwiseOr(SqlInt16 x, SqlInt16 y)
		{
			return x | y;
		}

		// Token: 0x060015F2 RID: 5618 RVA: 0x000A5440 File Offset: 0x000A4840
		public static SqlInt16 Xor(SqlInt16 x, SqlInt16 y)
		{
			return x ^ y;
		}

		// Token: 0x060015F3 RID: 5619 RVA: 0x000A5454 File Offset: 0x000A4854
		public static SqlBoolean Equals(SqlInt16 x, SqlInt16 y)
		{
			return x == y;
		}

		// Token: 0x060015F4 RID: 5620 RVA: 0x000A5468 File Offset: 0x000A4868
		public static SqlBoolean NotEquals(SqlInt16 x, SqlInt16 y)
		{
			return x != y;
		}

		// Token: 0x060015F5 RID: 5621 RVA: 0x000A547C File Offset: 0x000A487C
		public static SqlBoolean LessThan(SqlInt16 x, SqlInt16 y)
		{
			return x < y;
		}

		// Token: 0x060015F6 RID: 5622 RVA: 0x000A5490 File Offset: 0x000A4890
		public static SqlBoolean GreaterThan(SqlInt16 x, SqlInt16 y)
		{
			return x > y;
		}

		// Token: 0x060015F7 RID: 5623 RVA: 0x000A54A4 File Offset: 0x000A48A4
		public static SqlBoolean LessThanOrEqual(SqlInt16 x, SqlInt16 y)
		{
			return x <= y;
		}

		// Token: 0x060015F8 RID: 5624 RVA: 0x000A54B8 File Offset: 0x000A48B8
		public static SqlBoolean GreaterThanOrEqual(SqlInt16 x, SqlInt16 y)
		{
			return x >= y;
		}

		// Token: 0x060015F9 RID: 5625 RVA: 0x000A54CC File Offset: 0x000A48CC
		public SqlBoolean ToSqlBoolean()
		{
			return (SqlBoolean)this;
		}

		// Token: 0x060015FA RID: 5626 RVA: 0x000A54E4 File Offset: 0x000A48E4
		public SqlByte ToSqlByte()
		{
			return (SqlByte)this;
		}

		// Token: 0x060015FB RID: 5627 RVA: 0x000A54FC File Offset: 0x000A48FC
		public SqlDouble ToSqlDouble()
		{
			return this;
		}

		// Token: 0x060015FC RID: 5628 RVA: 0x000A5514 File Offset: 0x000A4914
		public SqlInt32 ToSqlInt32()
		{
			return this;
		}

		// Token: 0x060015FD RID: 5629 RVA: 0x000A552C File Offset: 0x000A492C
		public SqlInt64 ToSqlInt64()
		{
			return this;
		}

		// Token: 0x060015FE RID: 5630 RVA: 0x000A5544 File Offset: 0x000A4944
		public SqlMoney ToSqlMoney()
		{
			return this;
		}

		// Token: 0x060015FF RID: 5631 RVA: 0x000A555C File Offset: 0x000A495C
		public SqlDecimal ToSqlDecimal()
		{
			return this;
		}

		// Token: 0x06001600 RID: 5632 RVA: 0x000A5574 File Offset: 0x000A4974
		public SqlSingle ToSqlSingle()
		{
			return this;
		}

		// Token: 0x06001601 RID: 5633 RVA: 0x000A558C File Offset: 0x000A498C
		public SqlString ToSqlString()
		{
			return (SqlString)this;
		}

		// Token: 0x06001602 RID: 5634 RVA: 0x000A55A4 File Offset: 0x000A49A4
		public int CompareTo(object value)
		{
			if (value is SqlInt16)
			{
				SqlInt16 value2 = (SqlInt16)value;
				return this.CompareTo(value2);
			}
			throw ADP.WrongType(value.GetType(), typeof(SqlInt16));
		}

		// Token: 0x06001603 RID: 5635 RVA: 0x000A55E0 File Offset: 0x000A49E0
		public int CompareTo(SqlInt16 value)
		{
			if (this.IsNull)
			{
				if (!value.IsNull)
				{
					return -1;
				}
				return 0;
			}
			else
			{
				if (value.IsNull)
				{
					return 1;
				}
				if (this < value)
				{
					return -1;
				}
				if (this > value)
				{
					return 1;
				}
				return 0;
			}
		}

		// Token: 0x06001604 RID: 5636 RVA: 0x000A5638 File Offset: 0x000A4A38
		public override bool Equals(object value)
		{
			if (!(value is SqlInt16))
			{
				return false;
			}
			SqlInt16 y = (SqlInt16)value;
			if (y.IsNull || this.IsNull)
			{
				return y.IsNull && this.IsNull;
			}
			return (this == y).Value;
		}

		// Token: 0x06001605 RID: 5637 RVA: 0x000A5690 File Offset: 0x000A4A90
		public override int GetHashCode()
		{
			if (!this.IsNull)
			{
				return this.Value.GetHashCode();
			}
			return 0;
		}

		// Token: 0x06001606 RID: 5638 RVA: 0x000A56B8 File Offset: 0x000A4AB8
		XmlSchema IXmlSerializable.GetSchema()
		{
			return null;
		}

		// Token: 0x06001607 RID: 5639 RVA: 0x000A56C8 File Offset: 0x000A4AC8
		void IXmlSerializable.ReadXml(XmlReader reader)
		{
			string attribute = reader.GetAttribute("nil", "http://www.w3.org/2001/XMLSchema-instance");
			if (attribute != null && XmlConvert.ToBoolean(attribute))
			{
				reader.ReadElementString();
				this.m_fNotNull = false;
				return;
			}
			this.m_value = XmlConvert.ToInt16(reader.ReadElementString());
			this.m_fNotNull = true;
		}

		// Token: 0x06001608 RID: 5640 RVA: 0x000A5718 File Offset: 0x000A4B18
		void IXmlSerializable.WriteXml(XmlWriter writer)
		{
			if (this.IsNull)
			{
				writer.WriteAttributeString("xsi", "nil", "http://www.w3.org/2001/XMLSchema-instance", "true");
				return;
			}
			writer.WriteString(XmlConvert.ToString(this.m_value));
		}

		// Token: 0x06001609 RID: 5641 RVA: 0x000A575C File Offset: 0x000A4B5C
		public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet)
		{
			return new XmlQualifiedName("short", "http://www.w3.org/2001/XMLSchema");
		}

		// Token: 0x04000DE8 RID: 3560
		private bool m_fNotNull;

		// Token: 0x04000DE9 RID: 3561
		private short m_value;

		// Token: 0x04000DEA RID: 3562
		private const int O_MASKI2 = -32768;

		// Token: 0x04000DEB RID: 3563
		public static readonly SqlInt16 Null = new SqlInt16(true);

		// Token: 0x04000DEC RID: 3564
		public static readonly SqlInt16 Zero = new SqlInt16(0);

		// Token: 0x04000DED RID: 3565
		public static readonly SqlInt16 MinValue = new SqlInt16(short.MinValue);

		// Token: 0x04000DEE RID: 3566
		public static readonly SqlInt16 MaxValue = new SqlInt16(short.MaxValue);
	}
}
