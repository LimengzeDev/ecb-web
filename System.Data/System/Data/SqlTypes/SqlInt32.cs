using System;
using System.Data.Common;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace System.Data.SqlTypes
{
	// Token: 0x02000162 RID: 354
	[XmlSchemaProvider("GetXsdType")]
	[Serializable]
	public struct SqlInt32 : INullable, IComparable, IXmlSerializable
	{
		// Token: 0x0600160B RID: 5643 RVA: 0x000A57BC File Offset: 0x000A4BBC
		private SqlInt32(bool fNull)
		{
			this.m_fNotNull = false;
			this.m_value = 0;
		}

		// Token: 0x0600160C RID: 5644 RVA: 0x000A57D8 File Offset: 0x000A4BD8
		public SqlInt32(int value)
		{
			this.m_value = value;
			this.m_fNotNull = true;
		}

		// Token: 0x1700032D RID: 813
		// (get) Token: 0x0600160D RID: 5645 RVA: 0x000A57F4 File Offset: 0x000A4BF4
		public bool IsNull
		{
			get
			{
				return !this.m_fNotNull;
			}
		}

		// Token: 0x1700032E RID: 814
		// (get) Token: 0x0600160E RID: 5646 RVA: 0x000A580C File Offset: 0x000A4C0C
		public int Value
		{
			get
			{
				if (this.IsNull)
				{
					throw new SqlNullValueException();
				}
				return this.m_value;
			}
		}

		// Token: 0x0600160F RID: 5647 RVA: 0x000A5830 File Offset: 0x000A4C30
		public static implicit operator SqlInt32(int x)
		{
			return new SqlInt32(x);
		}

		// Token: 0x06001610 RID: 5648 RVA: 0x000A5844 File Offset: 0x000A4C44
		public static explicit operator int(SqlInt32 x)
		{
			return x.Value;
		}

		// Token: 0x06001611 RID: 5649 RVA: 0x000A5858 File Offset: 0x000A4C58
		public override string ToString()
		{
			if (!this.IsNull)
			{
				return this.m_value.ToString(null);
			}
			return SQLResource.NullString;
		}

		// Token: 0x06001612 RID: 5650 RVA: 0x000A5880 File Offset: 0x000A4C80
		public static SqlInt32 Parse(string s)
		{
			if (s == SQLResource.NullString)
			{
				return SqlInt32.Null;
			}
			return new SqlInt32(int.Parse(s, null));
		}

		// Token: 0x06001613 RID: 5651 RVA: 0x000A58AC File Offset: 0x000A4CAC
		public static SqlInt32 operator -(SqlInt32 x)
		{
			if (!x.IsNull)
			{
				return new SqlInt32(-x.m_value);
			}
			return SqlInt32.Null;
		}

		// Token: 0x06001614 RID: 5652 RVA: 0x000A58D4 File Offset: 0x000A4CD4
		public static SqlInt32 operator ~(SqlInt32 x)
		{
			if (!x.IsNull)
			{
				return new SqlInt32(~x.m_value);
			}
			return SqlInt32.Null;
		}

		// Token: 0x06001615 RID: 5653 RVA: 0x000A58FC File Offset: 0x000A4CFC
		public static SqlInt32 operator +(SqlInt32 x, SqlInt32 y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlInt32.Null;
			}
			int num = x.m_value + y.m_value;
			if (SqlInt32.SameSignInt(x.m_value, y.m_value) && !SqlInt32.SameSignInt(x.m_value, num))
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			return new SqlInt32(num);
		}

		// Token: 0x06001616 RID: 5654 RVA: 0x000A5964 File Offset: 0x000A4D64
		public static SqlInt32 operator -(SqlInt32 x, SqlInt32 y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlInt32.Null;
			}
			int num = x.m_value - y.m_value;
			if (!SqlInt32.SameSignInt(x.m_value, y.m_value) && SqlInt32.SameSignInt(y.m_value, num))
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			return new SqlInt32(num);
		}

		// Token: 0x06001617 RID: 5655 RVA: 0x000A59CC File Offset: 0x000A4DCC
		public static SqlInt32 operator *(SqlInt32 x, SqlInt32 y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlInt32.Null;
			}
			long num = (long)x.m_value * (long)y.m_value;
			long num2 = num & -2147483648L;
			if (num2 != 0L && num2 != -2147483648L)
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			return new SqlInt32((int)num);
		}

		// Token: 0x06001618 RID: 5656 RVA: 0x000A5A28 File Offset: 0x000A4E28
		public static SqlInt32 operator /(SqlInt32 x, SqlInt32 y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlInt32.Null;
			}
			if (y.m_value == 0)
			{
				throw new DivideByZeroException(SQLResource.DivideByZeroMessage);
			}
			if ((long)x.m_value == -2147483648L && y.m_value == -1)
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			return new SqlInt32(x.m_value / y.m_value);
		}

		// Token: 0x06001619 RID: 5657 RVA: 0x000A5A98 File Offset: 0x000A4E98
		public static SqlInt32 operator %(SqlInt32 x, SqlInt32 y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlInt32.Null;
			}
			if (y.m_value == 0)
			{
				throw new DivideByZeroException(SQLResource.DivideByZeroMessage);
			}
			if ((long)x.m_value == -2147483648L && y.m_value == -1)
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			return new SqlInt32(x.m_value % y.m_value);
		}

		// Token: 0x0600161A RID: 5658 RVA: 0x000A5B08 File Offset: 0x000A4F08
		public static SqlInt32 operator &(SqlInt32 x, SqlInt32 y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlInt32(x.m_value & y.m_value);
			}
			return SqlInt32.Null;
		}

		// Token: 0x0600161B RID: 5659 RVA: 0x000A5B40 File Offset: 0x000A4F40
		public static SqlInt32 operator |(SqlInt32 x, SqlInt32 y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlInt32(x.m_value | y.m_value);
			}
			return SqlInt32.Null;
		}

		// Token: 0x0600161C RID: 5660 RVA: 0x000A5B78 File Offset: 0x000A4F78
		public static SqlInt32 operator ^(SqlInt32 x, SqlInt32 y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlInt32(x.m_value ^ y.m_value);
			}
			return SqlInt32.Null;
		}

		// Token: 0x0600161D RID: 5661 RVA: 0x000A5BB0 File Offset: 0x000A4FB0
		public static explicit operator SqlInt32(SqlBoolean x)
		{
			if (!x.IsNull)
			{
				return new SqlInt32((int)x.ByteValue);
			}
			return SqlInt32.Null;
		}

		// Token: 0x0600161E RID: 5662 RVA: 0x000A5BD8 File Offset: 0x000A4FD8
		public static implicit operator SqlInt32(SqlByte x)
		{
			if (!x.IsNull)
			{
				return new SqlInt32((int)x.Value);
			}
			return SqlInt32.Null;
		}

		// Token: 0x0600161F RID: 5663 RVA: 0x000A5C00 File Offset: 0x000A5000
		public static implicit operator SqlInt32(SqlInt16 x)
		{
			if (!x.IsNull)
			{
				return new SqlInt32((int)x.Value);
			}
			return SqlInt32.Null;
		}

		// Token: 0x06001620 RID: 5664 RVA: 0x000A5C28 File Offset: 0x000A5028
		public static explicit operator SqlInt32(SqlInt64 x)
		{
			if (x.IsNull)
			{
				return SqlInt32.Null;
			}
			long value = x.Value;
			if (value > 2147483647L || value < -2147483648L)
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			return new SqlInt32((int)value);
		}

		// Token: 0x06001621 RID: 5665 RVA: 0x000A5C70 File Offset: 0x000A5070
		public static explicit operator SqlInt32(SqlSingle x)
		{
			if (x.IsNull)
			{
				return SqlInt32.Null;
			}
			float value = x.Value;
			if (value > 2.1474836E+09f || value < -2.1474836E+09f)
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			return new SqlInt32((int)value);
		}

		// Token: 0x06001622 RID: 5666 RVA: 0x000A5CB8 File Offset: 0x000A50B8
		public static explicit operator SqlInt32(SqlDouble x)
		{
			if (x.IsNull)
			{
				return SqlInt32.Null;
			}
			double value = x.Value;
			if (value > 2147483647.0 || value < -2147483648.0)
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			return new SqlInt32((int)value);
		}

		// Token: 0x06001623 RID: 5667 RVA: 0x000A5D08 File Offset: 0x000A5108
		public static explicit operator SqlInt32(SqlMoney x)
		{
			if (!x.IsNull)
			{
				return new SqlInt32(x.ToInt32());
			}
			return SqlInt32.Null;
		}

		// Token: 0x06001624 RID: 5668 RVA: 0x000A5D30 File Offset: 0x000A5130
		public static explicit operator SqlInt32(SqlDecimal x)
		{
			if (x.IsNull)
			{
				return SqlInt32.Null;
			}
			x.AdjustScale((int)(-(int)x.Scale), true);
			long num = (long)((ulong)x.m_data1);
			if (!x.IsPositive)
			{
				num = -num;
			}
			if (x.m_bLen > 1 || num > 2147483647L || num < -2147483648L)
			{
				throw new OverflowException(SQLResource.ConversionOverflowMessage);
			}
			return new SqlInt32((int)num);
		}

		// Token: 0x06001625 RID: 5669 RVA: 0x000A5DA0 File Offset: 0x000A51A0
		public static explicit operator SqlInt32(SqlString x)
		{
			if (!x.IsNull)
			{
				return new SqlInt32(int.Parse(x.Value, null));
			}
			return SqlInt32.Null;
		}

		// Token: 0x06001626 RID: 5670 RVA: 0x000A5DD0 File Offset: 0x000A51D0
		private static bool SameSignInt(int x, int y)
		{
			return ((long)(x ^ y) & (long)((ulong)int.MinValue)) == 0L;
		}

		// Token: 0x06001627 RID: 5671 RVA: 0x000A5DEC File Offset: 0x000A51EC
		public static SqlBoolean operator ==(SqlInt32 x, SqlInt32 y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(x.m_value == y.m_value);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x06001628 RID: 5672 RVA: 0x000A5E24 File Offset: 0x000A5224
		public static SqlBoolean operator !=(SqlInt32 x, SqlInt32 y)
		{
			return !(x == y);
		}

		// Token: 0x06001629 RID: 5673 RVA: 0x000A5E40 File Offset: 0x000A5240
		public static SqlBoolean operator <(SqlInt32 x, SqlInt32 y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(x.m_value < y.m_value);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x0600162A RID: 5674 RVA: 0x000A5E78 File Offset: 0x000A5278
		public static SqlBoolean operator >(SqlInt32 x, SqlInt32 y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(x.m_value > y.m_value);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x0600162B RID: 5675 RVA: 0x000A5EB0 File Offset: 0x000A52B0
		public static SqlBoolean operator <=(SqlInt32 x, SqlInt32 y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(x.m_value <= y.m_value);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x0600162C RID: 5676 RVA: 0x000A5EEC File Offset: 0x000A52EC
		public static SqlBoolean operator >=(SqlInt32 x, SqlInt32 y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(x.m_value >= y.m_value);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x0600162D RID: 5677 RVA: 0x000A5F28 File Offset: 0x000A5328
		public static SqlInt32 OnesComplement(SqlInt32 x)
		{
			return ~x;
		}

		// Token: 0x0600162E RID: 5678 RVA: 0x000A5F3C File Offset: 0x000A533C
		public static SqlInt32 Add(SqlInt32 x, SqlInt32 y)
		{
			return x + y;
		}

		// Token: 0x0600162F RID: 5679 RVA: 0x000A5F50 File Offset: 0x000A5350
		public static SqlInt32 Subtract(SqlInt32 x, SqlInt32 y)
		{
			return x - y;
		}

		// Token: 0x06001630 RID: 5680 RVA: 0x000A5F64 File Offset: 0x000A5364
		public static SqlInt32 Multiply(SqlInt32 x, SqlInt32 y)
		{
			return x * y;
		}

		// Token: 0x06001631 RID: 5681 RVA: 0x000A5F78 File Offset: 0x000A5378
		public static SqlInt32 Divide(SqlInt32 x, SqlInt32 y)
		{
			return x / y;
		}

		// Token: 0x06001632 RID: 5682 RVA: 0x000A5F8C File Offset: 0x000A538C
		public static SqlInt32 Mod(SqlInt32 x, SqlInt32 y)
		{
			return x % y;
		}

		// Token: 0x06001633 RID: 5683 RVA: 0x000A5FA0 File Offset: 0x000A53A0
		public static SqlInt32 Modulus(SqlInt32 x, SqlInt32 y)
		{
			return x % y;
		}

		// Token: 0x06001634 RID: 5684 RVA: 0x000A5FB4 File Offset: 0x000A53B4
		public static SqlInt32 BitwiseAnd(SqlInt32 x, SqlInt32 y)
		{
			return x & y;
		}

		// Token: 0x06001635 RID: 5685 RVA: 0x000A5FC8 File Offset: 0x000A53C8
		public static SqlInt32 BitwiseOr(SqlInt32 x, SqlInt32 y)
		{
			return x | y;
		}

		// Token: 0x06001636 RID: 5686 RVA: 0x000A5FDC File Offset: 0x000A53DC
		public static SqlInt32 Xor(SqlInt32 x, SqlInt32 y)
		{
			return x ^ y;
		}

		// Token: 0x06001637 RID: 5687 RVA: 0x000A5FF0 File Offset: 0x000A53F0
		public static SqlBoolean Equals(SqlInt32 x, SqlInt32 y)
		{
			return x == y;
		}

		// Token: 0x06001638 RID: 5688 RVA: 0x000A6004 File Offset: 0x000A5404
		public static SqlBoolean NotEquals(SqlInt32 x, SqlInt32 y)
		{
			return x != y;
		}

		// Token: 0x06001639 RID: 5689 RVA: 0x000A6018 File Offset: 0x000A5418
		public static SqlBoolean LessThan(SqlInt32 x, SqlInt32 y)
		{
			return x < y;
		}

		// Token: 0x0600163A RID: 5690 RVA: 0x000A602C File Offset: 0x000A542C
		public static SqlBoolean GreaterThan(SqlInt32 x, SqlInt32 y)
		{
			return x > y;
		}

		// Token: 0x0600163B RID: 5691 RVA: 0x000A6040 File Offset: 0x000A5440
		public static SqlBoolean LessThanOrEqual(SqlInt32 x, SqlInt32 y)
		{
			return x <= y;
		}

		// Token: 0x0600163C RID: 5692 RVA: 0x000A6054 File Offset: 0x000A5454
		public static SqlBoolean GreaterThanOrEqual(SqlInt32 x, SqlInt32 y)
		{
			return x >= y;
		}

		// Token: 0x0600163D RID: 5693 RVA: 0x000A6068 File Offset: 0x000A5468
		public SqlBoolean ToSqlBoolean()
		{
			return (SqlBoolean)this;
		}

		// Token: 0x0600163E RID: 5694 RVA: 0x000A6080 File Offset: 0x000A5480
		public SqlByte ToSqlByte()
		{
			return (SqlByte)this;
		}

		// Token: 0x0600163F RID: 5695 RVA: 0x000A6098 File Offset: 0x000A5498
		public SqlDouble ToSqlDouble()
		{
			return this;
		}

		// Token: 0x06001640 RID: 5696 RVA: 0x000A60B0 File Offset: 0x000A54B0
		public SqlInt16 ToSqlInt16()
		{
			return (SqlInt16)this;
		}

		// Token: 0x06001641 RID: 5697 RVA: 0x000A60C8 File Offset: 0x000A54C8
		public SqlInt64 ToSqlInt64()
		{
			return this;
		}

		// Token: 0x06001642 RID: 5698 RVA: 0x000A60E0 File Offset: 0x000A54E0
		public SqlMoney ToSqlMoney()
		{
			return this;
		}

		// Token: 0x06001643 RID: 5699 RVA: 0x000A60F8 File Offset: 0x000A54F8
		public SqlDecimal ToSqlDecimal()
		{
			return this;
		}

		// Token: 0x06001644 RID: 5700 RVA: 0x000A6110 File Offset: 0x000A5510
		public SqlSingle ToSqlSingle()
		{
			return this;
		}

		// Token: 0x06001645 RID: 5701 RVA: 0x000A6128 File Offset: 0x000A5528
		public SqlString ToSqlString()
		{
			return (SqlString)this;
		}

		// Token: 0x06001646 RID: 5702 RVA: 0x000A6140 File Offset: 0x000A5540
		public int CompareTo(object value)
		{
			if (value is SqlInt32)
			{
				SqlInt32 value2 = (SqlInt32)value;
				return this.CompareTo(value2);
			}
			throw ADP.WrongType(value.GetType(), typeof(SqlInt32));
		}

		// Token: 0x06001647 RID: 5703 RVA: 0x000A617C File Offset: 0x000A557C
		public int CompareTo(SqlInt32 value)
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

		// Token: 0x06001648 RID: 5704 RVA: 0x000A61D4 File Offset: 0x000A55D4
		public override bool Equals(object value)
		{
			if (!(value is SqlInt32))
			{
				return false;
			}
			SqlInt32 y = (SqlInt32)value;
			if (y.IsNull || this.IsNull)
			{
				return y.IsNull && this.IsNull;
			}
			return (this == y).Value;
		}

		// Token: 0x06001649 RID: 5705 RVA: 0x000A622C File Offset: 0x000A562C
		public override int GetHashCode()
		{
			if (!this.IsNull)
			{
				return this.Value.GetHashCode();
			}
			return 0;
		}

		// Token: 0x0600164A RID: 5706 RVA: 0x000A6254 File Offset: 0x000A5654
		XmlSchema IXmlSerializable.GetSchema()
		{
			return null;
		}

		// Token: 0x0600164B RID: 5707 RVA: 0x000A6264 File Offset: 0x000A5664
		void IXmlSerializable.ReadXml(XmlReader reader)
		{
			string attribute = reader.GetAttribute("nil", "http://www.w3.org/2001/XMLSchema-instance");
			if (attribute != null && XmlConvert.ToBoolean(attribute))
			{
				reader.ReadElementString();
				this.m_fNotNull = false;
				return;
			}
			this.m_value = XmlConvert.ToInt32(reader.ReadElementString());
			this.m_fNotNull = true;
		}

		// Token: 0x0600164C RID: 5708 RVA: 0x000A62B4 File Offset: 0x000A56B4
		void IXmlSerializable.WriteXml(XmlWriter writer)
		{
			if (this.IsNull)
			{
				writer.WriteAttributeString("xsi", "nil", "http://www.w3.org/2001/XMLSchema-instance", "true");
				return;
			}
			writer.WriteString(XmlConvert.ToString(this.m_value));
		}

		// Token: 0x0600164D RID: 5709 RVA: 0x000A62F8 File Offset: 0x000A56F8
		public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet)
		{
			return new XmlQualifiedName("int", "http://www.w3.org/2001/XMLSchema");
		}

		// Token: 0x04000DEF RID: 3567
		private bool m_fNotNull;

		// Token: 0x04000DF0 RID: 3568
		private int m_value;

		// Token: 0x04000DF1 RID: 3569
		private const long x_iIntMin = -2147483648L;

		// Token: 0x04000DF2 RID: 3570
		private const long x_lBitNotIntMax = -2147483648L;

		// Token: 0x04000DF3 RID: 3571
		public static readonly SqlInt32 Null = new SqlInt32(true);

		// Token: 0x04000DF4 RID: 3572
		public static readonly SqlInt32 Zero = new SqlInt32(0);

		// Token: 0x04000DF5 RID: 3573
		public static readonly SqlInt32 MinValue = new SqlInt32(int.MinValue);

		// Token: 0x04000DF6 RID: 3574
		public static readonly SqlInt32 MaxValue = new SqlInt32(int.MaxValue);
	}
}
