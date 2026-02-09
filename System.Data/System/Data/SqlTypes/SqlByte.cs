using System;
using System.Data.Common;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace System.Data.SqlTypes
{
	// Token: 0x02000152 RID: 338
	[XmlSchemaProvider("GetXsdType")]
	[Serializable]
	public struct SqlByte : INullable, IComparable, IXmlSerializable
	{
		// Token: 0x060013DF RID: 5087 RVA: 0x0009CCAC File Offset: 0x0009C0AC
		private SqlByte(bool fNull)
		{
			this.m_fNotNull = false;
			this.m_value = 0;
		}

		// Token: 0x060013E0 RID: 5088 RVA: 0x0009CCC8 File Offset: 0x0009C0C8
		public SqlByte(byte value)
		{
			this.m_value = value;
			this.m_fNotNull = true;
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x060013E1 RID: 5089 RVA: 0x0009CCE4 File Offset: 0x0009C0E4
		public bool IsNull
		{
			get
			{
				return !this.m_fNotNull;
			}
		}

		// Token: 0x170002EC RID: 748
		// (get) Token: 0x060013E2 RID: 5090 RVA: 0x0009CCFC File Offset: 0x0009C0FC
		public byte Value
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

		// Token: 0x060013E3 RID: 5091 RVA: 0x0009CD20 File Offset: 0x0009C120
		public static implicit operator SqlByte(byte x)
		{
			return new SqlByte(x);
		}

		// Token: 0x060013E4 RID: 5092 RVA: 0x0009CD34 File Offset: 0x0009C134
		public static explicit operator byte(SqlByte x)
		{
			return x.Value;
		}

		// Token: 0x060013E5 RID: 5093 RVA: 0x0009CD48 File Offset: 0x0009C148
		public override string ToString()
		{
			if (!this.IsNull)
			{
				return this.m_value.ToString(null);
			}
			return SQLResource.NullString;
		}

		// Token: 0x060013E6 RID: 5094 RVA: 0x0009CD70 File Offset: 0x0009C170
		public static SqlByte Parse(string s)
		{
			if (s == SQLResource.NullString)
			{
				return SqlByte.Null;
			}
			return new SqlByte(byte.Parse(s, null));
		}

		// Token: 0x060013E7 RID: 5095 RVA: 0x0009CD9C File Offset: 0x0009C19C
		public static SqlByte operator ~(SqlByte x)
		{
			if (!x.IsNull)
			{
				return new SqlByte(~x.m_value);
			}
			return SqlByte.Null;
		}

		// Token: 0x060013E8 RID: 5096 RVA: 0x0009CDC8 File Offset: 0x0009C1C8
		public static SqlByte operator +(SqlByte x, SqlByte y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlByte.Null;
			}
			int num = (int)(x.m_value + y.m_value);
			if ((num & -256) != 0)
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			return new SqlByte((byte)num);
		}

		// Token: 0x060013E9 RID: 5097 RVA: 0x0009CE18 File Offset: 0x0009C218
		public static SqlByte operator -(SqlByte x, SqlByte y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlByte.Null;
			}
			int num = (int)(x.m_value - y.m_value);
			if ((num & -256) != 0)
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			return new SqlByte((byte)num);
		}

		// Token: 0x060013EA RID: 5098 RVA: 0x0009CE68 File Offset: 0x0009C268
		public static SqlByte operator *(SqlByte x, SqlByte y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlByte.Null;
			}
			int num = (int)(x.m_value * y.m_value);
			if ((num & -256) != 0)
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			return new SqlByte((byte)num);
		}

		// Token: 0x060013EB RID: 5099 RVA: 0x0009CEB8 File Offset: 0x0009C2B8
		public static SqlByte operator /(SqlByte x, SqlByte y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlByte.Null;
			}
			if (y.m_value != 0)
			{
				return new SqlByte(x.m_value / y.m_value);
			}
			throw new DivideByZeroException(SQLResource.DivideByZeroMessage);
		}

		// Token: 0x060013EC RID: 5100 RVA: 0x0009CF04 File Offset: 0x0009C304
		public static SqlByte operator %(SqlByte x, SqlByte y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlByte.Null;
			}
			if (y.m_value != 0)
			{
				return new SqlByte(x.m_value % y.m_value);
			}
			throw new DivideByZeroException(SQLResource.DivideByZeroMessage);
		}

		// Token: 0x060013ED RID: 5101 RVA: 0x0009CF50 File Offset: 0x0009C350
		public static SqlByte operator &(SqlByte x, SqlByte y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlByte(x.m_value & y.m_value);
			}
			return SqlByte.Null;
		}

		// Token: 0x060013EE RID: 5102 RVA: 0x0009CF88 File Offset: 0x0009C388
		public static SqlByte operator |(SqlByte x, SqlByte y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlByte(x.m_value | y.m_value);
			}
			return SqlByte.Null;
		}

		// Token: 0x060013EF RID: 5103 RVA: 0x0009CFC0 File Offset: 0x0009C3C0
		public static SqlByte operator ^(SqlByte x, SqlByte y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlByte(x.m_value ^ y.m_value);
			}
			return SqlByte.Null;
		}

		// Token: 0x060013F0 RID: 5104 RVA: 0x0009CFF8 File Offset: 0x0009C3F8
		public static explicit operator SqlByte(SqlBoolean x)
		{
			if (!x.IsNull)
			{
				return new SqlByte(x.ByteValue);
			}
			return SqlByte.Null;
		}

		// Token: 0x060013F1 RID: 5105 RVA: 0x0009D020 File Offset: 0x0009C420
		public static explicit operator SqlByte(SqlMoney x)
		{
			if (!x.IsNull)
			{
				return new SqlByte(checked((byte)x.ToInt32()));
			}
			return SqlByte.Null;
		}

		// Token: 0x060013F2 RID: 5106 RVA: 0x0009D04C File Offset: 0x0009C44C
		public static explicit operator SqlByte(SqlInt16 x)
		{
			if (x.IsNull)
			{
				return SqlByte.Null;
			}
			if (x.Value > 255 || x.Value < 0)
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			if (!x.IsNull)
			{
				return new SqlByte((byte)x.Value);
			}
			return SqlByte.Null;
		}

		// Token: 0x060013F3 RID: 5107 RVA: 0x0009D0A8 File Offset: 0x0009C4A8
		public static explicit operator SqlByte(SqlInt32 x)
		{
			if (x.IsNull)
			{
				return SqlByte.Null;
			}
			if (x.Value > 255 || x.Value < 0)
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			if (!x.IsNull)
			{
				return new SqlByte((byte)x.Value);
			}
			return SqlByte.Null;
		}

		// Token: 0x060013F4 RID: 5108 RVA: 0x0009D104 File Offset: 0x0009C504
		public static explicit operator SqlByte(SqlInt64 x)
		{
			if (x.IsNull)
			{
				return SqlByte.Null;
			}
			if (x.Value > 255L || x.Value < 0L)
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			if (!x.IsNull)
			{
				return new SqlByte((byte)x.Value);
			}
			return SqlByte.Null;
		}

		// Token: 0x060013F5 RID: 5109 RVA: 0x0009D164 File Offset: 0x0009C564
		public static explicit operator SqlByte(SqlSingle x)
		{
			if (x.IsNull)
			{
				return SqlByte.Null;
			}
			if (x.Value > 255f || x.Value < 0f)
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			if (!x.IsNull)
			{
				return new SqlByte((byte)x.Value);
			}
			return SqlByte.Null;
		}

		// Token: 0x060013F6 RID: 5110 RVA: 0x0009D1C4 File Offset: 0x0009C5C4
		public static explicit operator SqlByte(SqlDouble x)
		{
			if (x.IsNull)
			{
				return SqlByte.Null;
			}
			if (x.Value > 255.0 || x.Value < 0.0)
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			if (!x.IsNull)
			{
				return new SqlByte((byte)x.Value);
			}
			return SqlByte.Null;
		}

		// Token: 0x060013F7 RID: 5111 RVA: 0x0009D22C File Offset: 0x0009C62C
		public static explicit operator SqlByte(SqlDecimal x)
		{
			return (SqlByte)((SqlInt32)x);
		}

		// Token: 0x060013F8 RID: 5112 RVA: 0x0009D244 File Offset: 0x0009C644
		public static explicit operator SqlByte(SqlString x)
		{
			if (!x.IsNull)
			{
				return new SqlByte(byte.Parse(x.Value, null));
			}
			return SqlByte.Null;
		}

		// Token: 0x060013F9 RID: 5113 RVA: 0x0009D274 File Offset: 0x0009C674
		public static SqlBoolean operator ==(SqlByte x, SqlByte y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(x.m_value == y.m_value);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x060013FA RID: 5114 RVA: 0x0009D2AC File Offset: 0x0009C6AC
		public static SqlBoolean operator !=(SqlByte x, SqlByte y)
		{
			return !(x == y);
		}

		// Token: 0x060013FB RID: 5115 RVA: 0x0009D2C8 File Offset: 0x0009C6C8
		public static SqlBoolean operator <(SqlByte x, SqlByte y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(x.m_value < y.m_value);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x060013FC RID: 5116 RVA: 0x0009D300 File Offset: 0x0009C700
		public static SqlBoolean operator >(SqlByte x, SqlByte y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(x.m_value > y.m_value);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x060013FD RID: 5117 RVA: 0x0009D338 File Offset: 0x0009C738
		public static SqlBoolean operator <=(SqlByte x, SqlByte y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(x.m_value <= y.m_value);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x060013FE RID: 5118 RVA: 0x0009D374 File Offset: 0x0009C774
		public static SqlBoolean operator >=(SqlByte x, SqlByte y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(x.m_value >= y.m_value);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x060013FF RID: 5119 RVA: 0x0009D3B0 File Offset: 0x0009C7B0
		public static SqlByte OnesComplement(SqlByte x)
		{
			return ~x;
		}

		// Token: 0x06001400 RID: 5120 RVA: 0x0009D3C4 File Offset: 0x0009C7C4
		public static SqlByte Add(SqlByte x, SqlByte y)
		{
			return x + y;
		}

		// Token: 0x06001401 RID: 5121 RVA: 0x0009D3D8 File Offset: 0x0009C7D8
		public static SqlByte Subtract(SqlByte x, SqlByte y)
		{
			return x - y;
		}

		// Token: 0x06001402 RID: 5122 RVA: 0x0009D3EC File Offset: 0x0009C7EC
		public static SqlByte Multiply(SqlByte x, SqlByte y)
		{
			return x * y;
		}

		// Token: 0x06001403 RID: 5123 RVA: 0x0009D400 File Offset: 0x0009C800
		public static SqlByte Divide(SqlByte x, SqlByte y)
		{
			return x / y;
		}

		// Token: 0x06001404 RID: 5124 RVA: 0x0009D414 File Offset: 0x0009C814
		public static SqlByte Mod(SqlByte x, SqlByte y)
		{
			return x % y;
		}

		// Token: 0x06001405 RID: 5125 RVA: 0x0009D428 File Offset: 0x0009C828
		public static SqlByte Modulus(SqlByte x, SqlByte y)
		{
			return x % y;
		}

		// Token: 0x06001406 RID: 5126 RVA: 0x0009D43C File Offset: 0x0009C83C
		public static SqlByte BitwiseAnd(SqlByte x, SqlByte y)
		{
			return x & y;
		}

		// Token: 0x06001407 RID: 5127 RVA: 0x0009D450 File Offset: 0x0009C850
		public static SqlByte BitwiseOr(SqlByte x, SqlByte y)
		{
			return x | y;
		}

		// Token: 0x06001408 RID: 5128 RVA: 0x0009D464 File Offset: 0x0009C864
		public static SqlByte Xor(SqlByte x, SqlByte y)
		{
			return x ^ y;
		}

		// Token: 0x06001409 RID: 5129 RVA: 0x0009D478 File Offset: 0x0009C878
		public static SqlBoolean Equals(SqlByte x, SqlByte y)
		{
			return x == y;
		}

		// Token: 0x0600140A RID: 5130 RVA: 0x0009D48C File Offset: 0x0009C88C
		public static SqlBoolean NotEquals(SqlByte x, SqlByte y)
		{
			return x != y;
		}

		// Token: 0x0600140B RID: 5131 RVA: 0x0009D4A0 File Offset: 0x0009C8A0
		public static SqlBoolean LessThan(SqlByte x, SqlByte y)
		{
			return x < y;
		}

		// Token: 0x0600140C RID: 5132 RVA: 0x0009D4B4 File Offset: 0x0009C8B4
		public static SqlBoolean GreaterThan(SqlByte x, SqlByte y)
		{
			return x > y;
		}

		// Token: 0x0600140D RID: 5133 RVA: 0x0009D4C8 File Offset: 0x0009C8C8
		public static SqlBoolean LessThanOrEqual(SqlByte x, SqlByte y)
		{
			return x <= y;
		}

		// Token: 0x0600140E RID: 5134 RVA: 0x0009D4DC File Offset: 0x0009C8DC
		public static SqlBoolean GreaterThanOrEqual(SqlByte x, SqlByte y)
		{
			return x >= y;
		}

		// Token: 0x0600140F RID: 5135 RVA: 0x0009D4F0 File Offset: 0x0009C8F0
		public SqlBoolean ToSqlBoolean()
		{
			return (SqlBoolean)this;
		}

		// Token: 0x06001410 RID: 5136 RVA: 0x0009D508 File Offset: 0x0009C908
		public SqlDouble ToSqlDouble()
		{
			return this;
		}

		// Token: 0x06001411 RID: 5137 RVA: 0x0009D520 File Offset: 0x0009C920
		public SqlInt16 ToSqlInt16()
		{
			return this;
		}

		// Token: 0x06001412 RID: 5138 RVA: 0x0009D538 File Offset: 0x0009C938
		public SqlInt32 ToSqlInt32()
		{
			return this;
		}

		// Token: 0x06001413 RID: 5139 RVA: 0x0009D550 File Offset: 0x0009C950
		public SqlInt64 ToSqlInt64()
		{
			return this;
		}

		// Token: 0x06001414 RID: 5140 RVA: 0x0009D568 File Offset: 0x0009C968
		public SqlMoney ToSqlMoney()
		{
			return this;
		}

		// Token: 0x06001415 RID: 5141 RVA: 0x0009D580 File Offset: 0x0009C980
		public SqlDecimal ToSqlDecimal()
		{
			return this;
		}

		// Token: 0x06001416 RID: 5142 RVA: 0x0009D598 File Offset: 0x0009C998
		public SqlSingle ToSqlSingle()
		{
			return this;
		}

		// Token: 0x06001417 RID: 5143 RVA: 0x0009D5B0 File Offset: 0x0009C9B0
		public SqlString ToSqlString()
		{
			return (SqlString)this;
		}

		// Token: 0x06001418 RID: 5144 RVA: 0x0009D5C8 File Offset: 0x0009C9C8
		public int CompareTo(object value)
		{
			if (value is SqlByte)
			{
				SqlByte value2 = (SqlByte)value;
				return this.CompareTo(value2);
			}
			throw ADP.WrongType(value.GetType(), typeof(SqlByte));
		}

		// Token: 0x06001419 RID: 5145 RVA: 0x0009D604 File Offset: 0x0009CA04
		public int CompareTo(SqlByte value)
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

		// Token: 0x0600141A RID: 5146 RVA: 0x0009D65C File Offset: 0x0009CA5C
		public override bool Equals(object value)
		{
			if (!(value is SqlByte))
			{
				return false;
			}
			SqlByte y = (SqlByte)value;
			if (y.IsNull || this.IsNull)
			{
				return y.IsNull && this.IsNull;
			}
			return (this == y).Value;
		}

		// Token: 0x0600141B RID: 5147 RVA: 0x0009D6B4 File Offset: 0x0009CAB4
		public override int GetHashCode()
		{
			if (!this.IsNull)
			{
				return this.Value.GetHashCode();
			}
			return 0;
		}

		// Token: 0x0600141C RID: 5148 RVA: 0x0009D6DC File Offset: 0x0009CADC
		XmlSchema IXmlSerializable.GetSchema()
		{
			return null;
		}

		// Token: 0x0600141D RID: 5149 RVA: 0x0009D6EC File Offset: 0x0009CAEC
		void IXmlSerializable.ReadXml(XmlReader reader)
		{
			string attribute = reader.GetAttribute("nil", "http://www.w3.org/2001/XMLSchema-instance");
			if (attribute != null && XmlConvert.ToBoolean(attribute))
			{
				reader.ReadElementString();
				this.m_fNotNull = false;
				return;
			}
			this.m_value = XmlConvert.ToByte(reader.ReadElementString());
			this.m_fNotNull = true;
		}

		// Token: 0x0600141E RID: 5150 RVA: 0x0009D73C File Offset: 0x0009CB3C
		void IXmlSerializable.WriteXml(XmlWriter writer)
		{
			if (this.IsNull)
			{
				writer.WriteAttributeString("xsi", "nil", "http://www.w3.org/2001/XMLSchema-instance", "true");
				return;
			}
			writer.WriteString(XmlConvert.ToString(this.m_value));
		}

		// Token: 0x0600141F RID: 5151 RVA: 0x0009D780 File Offset: 0x0009CB80
		public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet)
		{
			return new XmlQualifiedName("unsignedByte", "http://www.w3.org/2001/XMLSchema");
		}

		// Token: 0x04000D55 RID: 3413
		private bool m_fNotNull;

		// Token: 0x04000D56 RID: 3414
		private byte m_value;

		// Token: 0x04000D57 RID: 3415
		private const int x_iBitNotByteMax = -256;

		// Token: 0x04000D58 RID: 3416
		public static readonly SqlByte Null = new SqlByte(true);

		// Token: 0x04000D59 RID: 3417
		public static readonly SqlByte Zero = new SqlByte(0);

		// Token: 0x04000D5A RID: 3418
		public static readonly SqlByte MinValue = new SqlByte(0);

		// Token: 0x04000D5B RID: 3419
		public static readonly SqlByte MaxValue = new SqlByte(byte.MaxValue);
	}
}
