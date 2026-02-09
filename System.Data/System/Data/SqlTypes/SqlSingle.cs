using System;
using System.Data.Common;
using System.Globalization;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace System.Data.SqlTypes
{
	// Token: 0x02000166 RID: 358
	[XmlSchemaProvider("GetXsdType")]
	[Serializable]
	public struct SqlSingle : INullable, IComparable, IXmlSerializable
	{
		// Token: 0x060016DC RID: 5852 RVA: 0x000A7D34 File Offset: 0x000A7134
		private SqlSingle(bool fNull)
		{
			this.m_fNotNull = false;
			this.m_value = 0f;
		}

		// Token: 0x060016DD RID: 5853 RVA: 0x000A7D54 File Offset: 0x000A7154
		public SqlSingle(float value)
		{
			if (float.IsInfinity(value) || float.IsNaN(value))
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			this.m_fNotNull = true;
			this.m_value = value;
		}

		// Token: 0x060016DE RID: 5854 RVA: 0x000A7D8C File Offset: 0x000A718C
		public SqlSingle(double value)
		{
			this = new SqlSingle((float)value);
		}

		// Token: 0x17000333 RID: 819
		// (get) Token: 0x060016DF RID: 5855 RVA: 0x000A7DA4 File Offset: 0x000A71A4
		public bool IsNull
		{
			get
			{
				return !this.m_fNotNull;
			}
		}

		// Token: 0x17000334 RID: 820
		// (get) Token: 0x060016E0 RID: 5856 RVA: 0x000A7DBC File Offset: 0x000A71BC
		public float Value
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

		// Token: 0x060016E1 RID: 5857 RVA: 0x000A7DE0 File Offset: 0x000A71E0
		public static implicit operator SqlSingle(float x)
		{
			return new SqlSingle(x);
		}

		// Token: 0x060016E2 RID: 5858 RVA: 0x000A7DF4 File Offset: 0x000A71F4
		public static explicit operator float(SqlSingle x)
		{
			return x.Value;
		}

		// Token: 0x060016E3 RID: 5859 RVA: 0x000A7E08 File Offset: 0x000A7208
		public override string ToString()
		{
			if (!this.IsNull)
			{
				return this.m_value.ToString(null);
			}
			return SQLResource.NullString;
		}

		// Token: 0x060016E4 RID: 5860 RVA: 0x000A7E30 File Offset: 0x000A7230
		public static SqlSingle Parse(string s)
		{
			if (s == SQLResource.NullString)
			{
				return SqlSingle.Null;
			}
			return new SqlSingle(float.Parse(s, CultureInfo.InvariantCulture));
		}

		// Token: 0x060016E5 RID: 5861 RVA: 0x000A7E60 File Offset: 0x000A7260
		public static SqlSingle operator -(SqlSingle x)
		{
			if (!x.IsNull)
			{
				return new SqlSingle(-x.m_value);
			}
			return SqlSingle.Null;
		}

		// Token: 0x060016E6 RID: 5862 RVA: 0x000A7E88 File Offset: 0x000A7288
		public static SqlSingle operator +(SqlSingle x, SqlSingle y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlSingle.Null;
			}
			float num = x.m_value + y.m_value;
			if (float.IsInfinity(num))
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			return new SqlSingle(num);
		}

		// Token: 0x060016E7 RID: 5863 RVA: 0x000A7ED4 File Offset: 0x000A72D4
		public static SqlSingle operator -(SqlSingle x, SqlSingle y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlSingle.Null;
			}
			float num = x.m_value - y.m_value;
			if (float.IsInfinity(num))
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			return new SqlSingle(num);
		}

		// Token: 0x060016E8 RID: 5864 RVA: 0x000A7F20 File Offset: 0x000A7320
		public static SqlSingle operator *(SqlSingle x, SqlSingle y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlSingle.Null;
			}
			float num = x.m_value * y.m_value;
			if (float.IsInfinity(num))
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			return new SqlSingle(num);
		}

		// Token: 0x060016E9 RID: 5865 RVA: 0x000A7F6C File Offset: 0x000A736C
		public static SqlSingle operator /(SqlSingle x, SqlSingle y)
		{
			if (x.IsNull || y.IsNull)
			{
				return SqlSingle.Null;
			}
			if (y.m_value == 0f)
			{
				throw new DivideByZeroException(SQLResource.DivideByZeroMessage);
			}
			float num = x.m_value / y.m_value;
			if (float.IsInfinity(num))
			{
				throw new OverflowException(SQLResource.ArithOverflowMessage);
			}
			return new SqlSingle(num);
		}

		// Token: 0x060016EA RID: 5866 RVA: 0x000A7FD0 File Offset: 0x000A73D0
		public static explicit operator SqlSingle(SqlBoolean x)
		{
			if (!x.IsNull)
			{
				return new SqlSingle((float)x.ByteValue);
			}
			return SqlSingle.Null;
		}

		// Token: 0x060016EB RID: 5867 RVA: 0x000A7FFC File Offset: 0x000A73FC
		public static implicit operator SqlSingle(SqlByte x)
		{
			if (!x.IsNull)
			{
				return new SqlSingle((float)x.Value);
			}
			return SqlSingle.Null;
		}

		// Token: 0x060016EC RID: 5868 RVA: 0x000A8028 File Offset: 0x000A7428
		public static implicit operator SqlSingle(SqlInt16 x)
		{
			if (!x.IsNull)
			{
				return new SqlSingle((float)x.Value);
			}
			return SqlSingle.Null;
		}

		// Token: 0x060016ED RID: 5869 RVA: 0x000A8054 File Offset: 0x000A7454
		public static implicit operator SqlSingle(SqlInt32 x)
		{
			if (!x.IsNull)
			{
				return new SqlSingle((float)x.Value);
			}
			return SqlSingle.Null;
		}

		// Token: 0x060016EE RID: 5870 RVA: 0x000A8080 File Offset: 0x000A7480
		public static implicit operator SqlSingle(SqlInt64 x)
		{
			if (!x.IsNull)
			{
				return new SqlSingle((float)x.Value);
			}
			return SqlSingle.Null;
		}

		// Token: 0x060016EF RID: 5871 RVA: 0x000A80AC File Offset: 0x000A74AC
		public static implicit operator SqlSingle(SqlMoney x)
		{
			if (!x.IsNull)
			{
				return new SqlSingle(x.ToDouble());
			}
			return SqlSingle.Null;
		}

		// Token: 0x060016F0 RID: 5872 RVA: 0x000A80D4 File Offset: 0x000A74D4
		public static implicit operator SqlSingle(SqlDecimal x)
		{
			if (!x.IsNull)
			{
				return new SqlSingle(x.ToDouble());
			}
			return SqlSingle.Null;
		}

		// Token: 0x060016F1 RID: 5873 RVA: 0x000A80FC File Offset: 0x000A74FC
		public static explicit operator SqlSingle(SqlDouble x)
		{
			if (!x.IsNull)
			{
				return new SqlSingle(x.Value);
			}
			return SqlSingle.Null;
		}

		// Token: 0x060016F2 RID: 5874 RVA: 0x000A8124 File Offset: 0x000A7524
		public static explicit operator SqlSingle(SqlString x)
		{
			if (x.IsNull)
			{
				return SqlSingle.Null;
			}
			return SqlSingle.Parse(x.Value);
		}

		// Token: 0x060016F3 RID: 5875 RVA: 0x000A814C File Offset: 0x000A754C
		public static SqlBoolean operator ==(SqlSingle x, SqlSingle y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(x.m_value == y.m_value);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x060016F4 RID: 5876 RVA: 0x000A8184 File Offset: 0x000A7584
		public static SqlBoolean operator !=(SqlSingle x, SqlSingle y)
		{
			return !(x == y);
		}

		// Token: 0x060016F5 RID: 5877 RVA: 0x000A81A0 File Offset: 0x000A75A0
		public static SqlBoolean operator <(SqlSingle x, SqlSingle y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(x.m_value < y.m_value);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x060016F6 RID: 5878 RVA: 0x000A81D8 File Offset: 0x000A75D8
		public static SqlBoolean operator >(SqlSingle x, SqlSingle y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(x.m_value > y.m_value);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x060016F7 RID: 5879 RVA: 0x000A8210 File Offset: 0x000A7610
		public static SqlBoolean operator <=(SqlSingle x, SqlSingle y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(x.m_value <= y.m_value);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x060016F8 RID: 5880 RVA: 0x000A824C File Offset: 0x000A764C
		public static SqlBoolean operator >=(SqlSingle x, SqlSingle y)
		{
			if (!x.IsNull && !y.IsNull)
			{
				return new SqlBoolean(x.m_value >= y.m_value);
			}
			return SqlBoolean.Null;
		}

		// Token: 0x060016F9 RID: 5881 RVA: 0x000A8288 File Offset: 0x000A7688
		public static SqlSingle Add(SqlSingle x, SqlSingle y)
		{
			return x + y;
		}

		// Token: 0x060016FA RID: 5882 RVA: 0x000A829C File Offset: 0x000A769C
		public static SqlSingle Subtract(SqlSingle x, SqlSingle y)
		{
			return x - y;
		}

		// Token: 0x060016FB RID: 5883 RVA: 0x000A82B0 File Offset: 0x000A76B0
		public static SqlSingle Multiply(SqlSingle x, SqlSingle y)
		{
			return x * y;
		}

		// Token: 0x060016FC RID: 5884 RVA: 0x000A82C4 File Offset: 0x000A76C4
		public static SqlSingle Divide(SqlSingle x, SqlSingle y)
		{
			return x / y;
		}

		// Token: 0x060016FD RID: 5885 RVA: 0x000A82D8 File Offset: 0x000A76D8
		public static SqlBoolean Equals(SqlSingle x, SqlSingle y)
		{
			return x == y;
		}

		// Token: 0x060016FE RID: 5886 RVA: 0x000A82EC File Offset: 0x000A76EC
		public static SqlBoolean NotEquals(SqlSingle x, SqlSingle y)
		{
			return x != y;
		}

		// Token: 0x060016FF RID: 5887 RVA: 0x000A8300 File Offset: 0x000A7700
		public static SqlBoolean LessThan(SqlSingle x, SqlSingle y)
		{
			return x < y;
		}

		// Token: 0x06001700 RID: 5888 RVA: 0x000A8314 File Offset: 0x000A7714
		public static SqlBoolean GreaterThan(SqlSingle x, SqlSingle y)
		{
			return x > y;
		}

		// Token: 0x06001701 RID: 5889 RVA: 0x000A8328 File Offset: 0x000A7728
		public static SqlBoolean LessThanOrEqual(SqlSingle x, SqlSingle y)
		{
			return x <= y;
		}

		// Token: 0x06001702 RID: 5890 RVA: 0x000A833C File Offset: 0x000A773C
		public static SqlBoolean GreaterThanOrEqual(SqlSingle x, SqlSingle y)
		{
			return x >= y;
		}

		// Token: 0x06001703 RID: 5891 RVA: 0x000A8350 File Offset: 0x000A7750
		public SqlBoolean ToSqlBoolean()
		{
			return (SqlBoolean)this;
		}

		// Token: 0x06001704 RID: 5892 RVA: 0x000A8368 File Offset: 0x000A7768
		public SqlByte ToSqlByte()
		{
			return (SqlByte)this;
		}

		// Token: 0x06001705 RID: 5893 RVA: 0x000A8380 File Offset: 0x000A7780
		public SqlDouble ToSqlDouble()
		{
			return this;
		}

		// Token: 0x06001706 RID: 5894 RVA: 0x000A8398 File Offset: 0x000A7798
		public SqlInt16 ToSqlInt16()
		{
			return (SqlInt16)this;
		}

		// Token: 0x06001707 RID: 5895 RVA: 0x000A83B0 File Offset: 0x000A77B0
		public SqlInt32 ToSqlInt32()
		{
			return (SqlInt32)this;
		}

		// Token: 0x06001708 RID: 5896 RVA: 0x000A83C8 File Offset: 0x000A77C8
		public SqlInt64 ToSqlInt64()
		{
			return (SqlInt64)this;
		}

		// Token: 0x06001709 RID: 5897 RVA: 0x000A83E0 File Offset: 0x000A77E0
		public SqlMoney ToSqlMoney()
		{
			return (SqlMoney)this;
		}

		// Token: 0x0600170A RID: 5898 RVA: 0x000A83F8 File Offset: 0x000A77F8
		public SqlDecimal ToSqlDecimal()
		{
			return (SqlDecimal)this;
		}

		// Token: 0x0600170B RID: 5899 RVA: 0x000A8410 File Offset: 0x000A7810
		public SqlString ToSqlString()
		{
			return (SqlString)this;
		}

		// Token: 0x0600170C RID: 5900 RVA: 0x000A8428 File Offset: 0x000A7828
		public int CompareTo(object value)
		{
			if (value is SqlSingle)
			{
				SqlSingle value2 = (SqlSingle)value;
				return this.CompareTo(value2);
			}
			throw ADP.WrongType(value.GetType(), typeof(SqlSingle));
		}

		// Token: 0x0600170D RID: 5901 RVA: 0x000A8464 File Offset: 0x000A7864
		public int CompareTo(SqlSingle value)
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

		// Token: 0x0600170E RID: 5902 RVA: 0x000A84BC File Offset: 0x000A78BC
		public override bool Equals(object value)
		{
			if (!(value is SqlSingle))
			{
				return false;
			}
			SqlSingle y = (SqlSingle)value;
			if (y.IsNull || this.IsNull)
			{
				return y.IsNull && this.IsNull;
			}
			return (this == y).Value;
		}

		// Token: 0x0600170F RID: 5903 RVA: 0x000A8514 File Offset: 0x000A7914
		public override int GetHashCode()
		{
			if (!this.IsNull)
			{
				return this.Value.GetHashCode();
			}
			return 0;
		}

		// Token: 0x06001710 RID: 5904 RVA: 0x000A853C File Offset: 0x000A793C
		XmlSchema IXmlSerializable.GetSchema()
		{
			return null;
		}

		// Token: 0x06001711 RID: 5905 RVA: 0x000A854C File Offset: 0x000A794C
		void IXmlSerializable.ReadXml(XmlReader reader)
		{
			string attribute = reader.GetAttribute("nil", "http://www.w3.org/2001/XMLSchema-instance");
			if (attribute != null && XmlConvert.ToBoolean(attribute))
			{
				reader.ReadElementString();
				this.m_fNotNull = false;
				return;
			}
			this.m_value = XmlConvert.ToSingle(reader.ReadElementString());
			this.m_fNotNull = true;
		}

		// Token: 0x06001712 RID: 5906 RVA: 0x000A859C File Offset: 0x000A799C
		void IXmlSerializable.WriteXml(XmlWriter writer)
		{
			if (this.IsNull)
			{
				writer.WriteAttributeString("xsi", "nil", "http://www.w3.org/2001/XMLSchema-instance", "true");
				return;
			}
			writer.WriteString(XmlConvert.ToString(this.m_value));
		}

		// Token: 0x06001713 RID: 5907 RVA: 0x000A85E0 File Offset: 0x000A79E0
		public static XmlQualifiedName GetXsdType(XmlSchemaSet schemaSet)
		{
			return new XmlQualifiedName("float", "http://www.w3.org/2001/XMLSchema");
		}

		// Token: 0x04000E1E RID: 3614
		private bool m_fNotNull;

		// Token: 0x04000E1F RID: 3615
		private float m_value;

		// Token: 0x04000E20 RID: 3616
		public static readonly SqlSingle Null = new SqlSingle(true);

		// Token: 0x04000E21 RID: 3617
		public static readonly SqlSingle Zero = new SqlSingle(0f);

		// Token: 0x04000E22 RID: 3618
		public static readonly SqlSingle MinValue = new SqlSingle(float.MinValue);

		// Token: 0x04000E23 RID: 3619
		public static readonly SqlSingle MaxValue = new SqlSingle(float.MaxValue);
	}
}
