using System;
using System.Data.Common;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace System.Data.SqlTypes
{
	// Token: 0x02000151 RID: 337
	[XmlSchemaProvider("GetXsdType")]
	[Serializable]
	public struct SqlBoolean : INullable, IComparable, IXmlSerializable
	{
		// Token: 0x060013A1 RID: 5025 RVA: 0x0009C314 File Offset: 0x0009B714
		public SqlBoolean(bool value)
		{
			this.m_value = (value ? 2 : 1);
		}

		// Token: 0x060013A2 RID: 5026 RVA: 0x0009C330 File Offset: 0x0009B730
		public SqlBoolean(int value)
		{
			this = new SqlBoolean(value, false);
		}

		// Token: 0x060013A3 RID: 5027 RVA: 0x0009C348 File Offset: 0x0009B748
		private SqlBoolean(int value, bool fNull)
		{
			if (fNull)
			{
				this.m_value = 0;
				return;
			}
			this.m_value = ((value != 0) ? 2 : 1);
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x060013A4 RID: 5028 RVA: 0x0009C370 File Offset: 0x0009B770
		public bool IsNull
		{
			get
			{
				return this.m_value == 0;
			}
		}

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x060013A5 RID: 5029 RVA: 0x0009C388 File Offset: 0x0009B788
		public bool Value
		{
			get
			{
				byte value = this.m_value;
				if (value == 1)
				{
					return false;
				}
				if (value == 2)
				{
					return true;
				}
				throw new SqlNullValueException();
			}
		}

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x060013A6 RID: 5030 RVA: 0x0009C3B0 File Offset: 0x0009B7B0
		public bool IsTrue
		{
			get
			{
				return this.m_value == 2;
			}
		}

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x060013A7 RID: 5031 RVA: 0x0009C3C8 File Offset: 0x0009B7C8
		public bool IsFalse
		{
			get
			{
				return this.m_value == 1;
			}
		}

		// Token: 0x060013A8 RID: 5032 RVA: 0x0009C3E0 File Offset: 0x0009B7E0
		public static implicit operator SqlBoolean(bool x)
		{
			return new SqlBoolean(x);
		}

		// Token: 0x060013A9 RID: 5033 RVA: 0x0009C3F4 File Offset: 0x0009B7F4
		public static explicit operator bool(SqlBoolean x)
		{
			return x.Value;
		}

		// Token: 0x060013AA RID: 5034 RVA: 0x0009C408 File Offset: 0x0009B808
		public static SqlBoolean operator !(SqlBoolean x)
		{
			byte value = x.m_value;
			if (value == 1)
			{
				return SqlBoolean.True;
			}
			if (value == 2)
			{
				return SqlBoolean.False;
			}
			return SqlBoolean.Null;
		}

		// Token: 0x060013AB RID: 5035 RVA: 0x0009C438 File Offset: 0x0009B838
		public static bool operator true(SqlBoolean x)
		{
			return x.IsTrue;
		}

		// Token: 0x060013AC RID: 5036 RVA: 0x0009C44C File Offset: 0x0009B84C
		public static bool operator false(SqlBoolean x)
		{
			return x.IsFalse;
		}

		// Token: 0x060013AD RID: 5037 RVA: 0x0009C460 File Offset: 0x0009B860
		public static SqlBoolean operator &(SqlBoolean x, SqlBoolean y)
		{
			if (x.m_value == 1 || y.m_value == 1)
			{
				return SqlBoolean.False;
			}
			if (x.m_value == 2 && y.m_value == 2)
			{
				return SqlBoolean.True;
			}
			return SqlBoolean.Null;
		}

		// Token: 0x060013AE RID: 5038 RVA: 0x0009C4A4 File Offset: 0x0009B8A4
		public static SqlBoolean operator |(SqlBoolean x, SqlBoolean y)
		{
			if (x.m_value == 2 || y.m_value == 2)
			{
				return SqlBoolean.True;
			}
			if (x.m_value == 1 && y.m_value == 1)
			{
				return SqlBoolean.False;
			}
			return SqlBoolean.Null;
		}

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x060013AF RID: 5039 RVA: 0x0009C4E8 File Offset: 0x0009B8E8
		public byte ByteValue
		{
			get
			{
				if (this.IsNull)
				{
					throw new SqlNullValueException();
				}
				if (this.m_value != 2)
				{
					return 0;
				}
				return 1;
			}
		}

		// Token: 0x060013B0 RID: 5040 RVA: 0x0009C510 File Offset: 0x0009B910
		public override string ToString()
		{
			if (!this.IsNull)
			{
				return this.Value.ToString(null);
			}
			return SQLResource.NullString;
		}

		// Token: 0x060013B1 RID: 5041 RVA: 0x0009C53C File Offset: 0x0009B93C
		public static SqlBoolean Parse(string s)
		{
			if (s == null)
			{
				return new SqlBoolean(bool.Parse(s));
			}
			if (s == SQLResource.NullString)
			{
				return SqlBoolean.Null;
			}
			s = s.TrimStart(new char[0]);
			char c = s[0];
			if (char.IsNumber(c) || '-' == c || '+' == c)
			{
				return new SqlBoolean(int.Parse(s, null));
			}
			return new SqlBoolean(bool.Parse(s));
		}

		// Token: 0x060013B2 RID: 5042 RVA: 0x0009C5AC File Offset: 0x0009B9AC
		public static SqlBoolean operator ~(SqlBoolean x)
		{
			return !x;
		}

		// Token: 0x060013B3 RID: 5043 RVA: 0x0009C5C0 File Offset: 0x0009B9C0
		public static SqlBoolean operator ^(SqlBoolean x, SqlBoolean y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(x.m_value != y.m_value);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x060013B4 RID: 5044 RVA: 0x0009C5FC File Offset: 0x0009B9FC
		public static explicit operator SqlBoolean(SqlByte x)
		{
			if (!x.IsNull)
			{
				return new SqlBoolean(x.Value > 0);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x060013B5 RID: 5045 RVA: 0x0009C628 File Offset: 0x0009BA28
		public static explicit operator SqlBoolean(SqlInt16 x)
		{
			if (!x.IsNull)
			{
				return new SqlBoolean(x.Value != 0);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x060013B6 RID: 5046 RVA: 0x0009C654 File Offset: 0x0009BA54
		public static explicit operator SqlBoolean(SqlInt32 x)
		{
			if (!x.IsNull)
			{
				return new SqlBoolean(x.Value != 0);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x060013B7 RID: 5047 RVA: 0x0009C680 File Offset: 0x0009BA80
		public static explicit operator SqlBoolean(SqlInt64 x)
		{
			if (!x.IsNull)
			{
				return new SqlBoolean(x.Value != 0L);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x060013B8 RID: 5048 RVA: 0x0009C6AC File Offset: 0x0009BAAC
		public static explicit operator SqlBoolean(SqlDouble x)
		{
			if (!x.IsNull)
			{
				return new SqlBoolean(x.Value != 0.0);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x060013B9 RID: 5049 RVA: 0x0009C6E4 File Offset: 0x0009BAE4
		public static explicit operator SqlBoolean(SqlSingle x)
		{
			if (!x.IsNull)
			{
				return new SqlBoolean((double)x.Value != 0.0);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x060013BA RID: 5050 RVA: 0x0009C71C File Offset: 0x0009BB1C
		public static explicit operator SqlBoolean(SqlMoney x)
		{
			if (!x.IsNull)
			{
				return x != SqlMoney.Zero;
			}
			return SqlBoolean.Null;
		}

		// Token: 0x060013BB RID: 5051 RVA: 0x0009C744 File Offset: 0x0009BB44
		public static explicit operator SqlBoolean(SqlDecimal x)
		{
			if (!x.IsNull)
			{
				return new SqlBoolean(x.m_data1 != 0U || x.m_data2 != 0U || x.m_data3 != 0U || x.m_data4 > 0U);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x060013BC RID: 5052 RVA: 0x0009C78C File Offset: 0x0009BB8C
		public static explicit operator SqlBoolean(SqlString x)
		{
			if (!x.IsNull)
			{
				return SqlBoolean.Parse(x.Value);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x060013BD RID: 5053 RVA: 0x0009C7B4 File Offset: 0x0009BBB4
		public static SqlBoolean operator ==(SqlBoolean x, SqlBoolean y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(x.m_value == y.m_value);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x060013BE RID: 5054 RVA: 0x0009C7EC File Offset: 0x0009BBEC
		public static SqlBoolean operator !=(SqlBoolean x, SqlBoolean y)
		{
			return !(x == y);
		}

		// Token: 0x060013BF RID: 5055 RVA: 0x0009C808 File Offset: 0x0009BC08
		public static SqlBoolean operator <(SqlBoolean x, SqlBoolean y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(x.m_value < y.m_value);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x060013C0 RID: 5056 RVA: 0x0009C840 File Offset: 0x0009BC40
		public static SqlBoolean operator >(SqlBoolean x, SqlBoolean y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(x.m_value > y.m_value);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x060013C1 RID: 5057 RVA: 0x0009C878 File Offset: 0x0009BC78
		public static SqlBoolean operator <=(SqlBoolean x, SqlBoolean y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(x.m_value <= y.m_value);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x060013C2 RID: 5058 RVA: 0x0009C8B4 File Offset: 0x0009BCB4
		public static SqlBoolean operator >=(SqlBoolean x, SqlBoolean y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(x.m_value >= y.m_value);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x060013C3 RID: 5059 RVA: 0x0009C8F0 File Offset: 0x0009BCF0
		public static SqlBoolean OnesComplement(SqlBoolean x)
		{
			return ~x;
		}

		// Token: 0x060013C4 RID: 5060 RVA: 0x0009C904 File Offset: 0x0009BD04
		public static SqlBoolean And(SqlBoolean x, SqlBoolean y)
		{
			return x & y;
		}

		// Token: 0x060013C5 RID: 5061 RVA: 0x0009C918 File Offset: 0x0009BD18
		public static SqlBoolean Or(SqlBoolean x, SqlBoolean y)
		{
			return x | y;
		}

		// Token: 0x060013C6 RID: 5062 RVA: 0x0009C92C File Offset: 0x0009BD2C
		public static SqlBoolean Xor(SqlBoolean x, SqlBoolean y)
		{
			return x ^ y;
		}

		// Token: 0x060013C7 RID: 5063 RVA: 0x0009C940 File Offset: 0x0009BD40
		public static SqlBoolean Equals(SqlBoolean x, SqlBoolean y)
		{
			return x == y;
		}

		// Token: 0x060013C8 RID: 5064 RVA: 0x0009C954 File Offset: 0x0009BD54
		public static SqlBoolean NotEquals(SqlBoolean x, SqlBoolean y)
		{
			return x != y;
		}

		// Token: 0x060013C9 RID: 5065 RVA: 0x0009C968 File Offset: 0x0009BD68
		public static SqlBoolean GreaterThan(SqlBoolean x, SqlBoolean y)
		{
			return x > y;
		}

		// Token: 0x060013CA RID: 5066 RVA: 0x0009C97C File Offset: 0x0009BD7C
		public static SqlBoolean LessThan(SqlBoolean x, SqlBoolean y)
		{
			return x < y;
		}

		// Token: 0x060013CB RID: 5067 RVA: 0x0009C990 File Offset: 0x0009BD90
		public static SqlBoolean GreaterThanOrEquals(SqlBoolean x, SqlBoolean y)
		{
			return x >= y;
		}

		// Token: 0x060013CC RID: 5068 RVA: 0x0009C9A4 File Offset: 0x0009BDA4
		public static SqlBoolean LessThanOrEquals(SqlBoolean x, SqlBoolean y)
		{
			return x <= y;
		}

		// Token: 0x060013CD RID: 5069 RVA: 0x0009C9B8 File Offset: 0x0009BDB8
		public SqlByte ToSqlByte()
		{
			return (SqlByte)this;
		}

		// Token: 0x060013CE RID: 5070 RVA: 0x0009C9D0 File Offset: 0x0009BDD0
		public SqlDouble ToSqlDouble()
		{
			return (SqlDouble)this;
		}

		// Token: 0x060013CF RID: 5071 RVA: 0x0009C9E8 File Offset: 0x0009BDE8
		public SqlInt16 ToSqlInt16()
		{
			return (SqlInt16)this;
		}

		// Token: 0x060013D0 RID: 5072 RVA: 0x0009CA00 File Offset: 0x0009BE00
		public SqlInt32 ToSqlInt32()
		{
			return (SqlInt32)this;
		}

		// Token: 0x060013D1 RID: 5073 RVA: 0x0009CA18 File Offset: 0x0009BE18
		public SqlInt64 ToSqlInt64()
		{
			return (SqlInt64)this;
		}

		// Token: 0x060013D2 RID: 5074 RVA: 0x0009CA30 File Offset: 0x0009BE30
		public SqlMoney ToSqlMoney()
		{
			return (SqlMoney)this;
		}

		// Token: 0x060013D3 RID: 5075 RVA: 0x0009CA48 File Offset: 0x0009BE48
		public SqlDecimal ToSqlDecimal()
		{
			return (SqlDecimal)this;
		}

		// Token: 0x060013D4 RID: 5076 RVA: 0x0009CA60 File Offset: 0x0009BE60
		public SqlSingle ToSqlSingle()
		{
			return (SqlSingle)this;
		}

		// Token: 0x060013D5 RID: 5077 RVA: 0x0009CA78 File Offset: 0x0009BE78
		public SqlString ToSqlString()
		{
			return (SqlString)this;
		}

		// Token: 0x060013D6 RID: 5078 RVA: 0x0009CA90 File Offset: 0x0009BE90
		public int CompareTo(object value)
		{
			if (value is SqlBoolean)
			{
				SqlBoolean value2 = (SqlBoolean)value;
				return this.CompareTo(value2);
			}
			throw ADP.WrongType(value.GetType(), typeof(SqlBoolean));
		}

		// Token: 0x060013D7 RID: 5079 RVA: 0x0009CACC File Offset: 0x0009BECC
		public int CompareTo(SqlBoolean value)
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
				if (this.ByteValue < value.ByteValue)
				{
					return -1;
				}
				if (this.ByteValue > value.ByteValue)
				{
					return 1;
				}
				return 0;
			}
		}

		// Token: 0x060013D8 RID: 5080 RVA: 0x0009CB1C File Offset: 0x0009BF1C
		public override bool Equals(object value)
		{
			if (!(value is SqlBoolean))
			{
				return false;
			}
			SqlBoolean y = (SqlBoolean)value;
			if (y.IsNull || this.IsNull)
			{
				return y.IsNull && this.IsNull;
			}
			return (this == y).Value;
		}

		// Token: 0x060013D9 RID: 5081 RVA: 0x0009CB74 File Offset: 0x0009BF74
		public override int GetHashCode()
		{
			if (!this.IsNull)
			{
				return this.Value.GetHashCode();
			}
			return 0;
		}

		// Token: 0x060013DA RID: 5082 RVA: 0x0009CB9C File Offset: 0x0009BF9C
		XmlSchema IXmlSerializable.GetSchema()
		{
			return null;
		}

		// Token: 0x060013DB RID: 5083 RVA: 0x0009CBAC File Offset: 0x0009BFAC
		void IXmlSerializable.ReadXml(XmlReader reader)
		{
			string attribute = reader.GetAttribute("nil", "http://www.w3.org/2001/XMLSchema-instance");
			if (attribute != null && XmlConvert.ToBoolean(attribute))
			{
				reader.ReadElementString();
				this.m_value = 0;
				return;
			}
			this.m_value = (XmlConvert.ToBoolean(reader.ReadElementString()) ? 2 : 1);
		}

		// Token: 0x060013DC RID: 5084 RVA: 0x0009CBFC File Offset: 0x0009BFFC
		void IXmlSerializable.WriteXml(XmlWriter writer)
		{
			if (this.IsNull)
			{
				writer.WriteAttributeString("xsi", "nil", "http://www.w3.org/2001/XMLSchema-instance", "true");
				return;
			}
			writer.WriteString((this.m_value == 2) ? "true" : "false");
		}

		// Token: 0x060013DD RID: 5085 RVA: 0x0009CC48 File Offset: 0x0009C048
		public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet)
		{
			return new XmlQualifiedName("boolean", "http://www.w3.org/2001/XMLSchema");
		}

		// Token: 0x04000D4C RID: 3404
		private byte m_value;

		// Token: 0x04000D4D RID: 3405
		private const byte x_Null = 0;

		// Token: 0x04000D4E RID: 3406
		private const byte x_False = 1;

		// Token: 0x04000D4F RID: 3407
		private const byte x_True = 2;

		// Token: 0x04000D50 RID: 3408
		public static readonly SqlBoolean True = new SqlBoolean(true);

		// Token: 0x04000D51 RID: 3409
		public static readonly SqlBoolean False = new SqlBoolean(false);

		// Token: 0x04000D52 RID: 3410
		public static readonly SqlBoolean Null = new SqlBoolean(0, true);

		// Token: 0x04000D53 RID: 3411
		public static readonly SqlBoolean Zero = new SqlBoolean(0);

		// Token: 0x04000D54 RID: 3412
		public static readonly SqlBoolean One = new SqlBoolean(1);
	}
}
