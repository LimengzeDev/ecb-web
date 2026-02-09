using System;
using System.Globalization;
using System.Runtime.Serialization;
using Newtonsoft.Json.Linq;
using Newtonsoft.Json.Utilities;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000040 RID: 64
	internal class JsonFormatterConverter : IFormatterConverter
	{
		// Token: 0x060002A2 RID: 674 RVA: 0x0000AD97 File Offset: 0x00008F97
		public JsonFormatterConverter(JsonSerializer serializer)
		{
			ValidationUtils.ArgumentNotNull(serializer, "serializer");
			this._serializer = serializer;
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x0000ADB4 File Offset: 0x00008FB4
		private T GetTokenValue<T>(object value)
		{
			ValidationUtils.ArgumentNotNull(value, "value");
			JValue jvalue = (JValue)value;
			return (T)((object)System.Convert.ChangeType(jvalue.Value, typeof(T), CultureInfo.InvariantCulture));
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x0000ADF4 File Offset: 0x00008FF4
		public object Convert(object value, Type type)
		{
			ValidationUtils.ArgumentNotNull(value, "value");
			JToken jtoken = value as JToken;
			if (jtoken == null)
			{
				throw new ArgumentException("Value is not a JToken.", "value");
			}
			return this._serializer.Deserialize(jtoken.CreateReader(), type);
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x0000AE38 File Offset: 0x00009038
		public object Convert(object value, TypeCode typeCode)
		{
			ValidationUtils.ArgumentNotNull(value, "value");
			if (value is JValue)
			{
				value = ((JValue)value).Value;
			}
			return System.Convert.ChangeType(value, typeCode, CultureInfo.InvariantCulture);
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x0000AE66 File Offset: 0x00009066
		public bool ToBoolean(object value)
		{
			return this.GetTokenValue<bool>(value);
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x0000AE6F File Offset: 0x0000906F
		public byte ToByte(object value)
		{
			return this.GetTokenValue<byte>(value);
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x0000AE78 File Offset: 0x00009078
		public char ToChar(object value)
		{
			return this.GetTokenValue<char>(value);
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x0000AE81 File Offset: 0x00009081
		public DateTime ToDateTime(object value)
		{
			return this.GetTokenValue<DateTime>(value);
		}

		// Token: 0x060002AA RID: 682 RVA: 0x0000AE8A File Offset: 0x0000908A
		public decimal ToDecimal(object value)
		{
			return this.GetTokenValue<decimal>(value);
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0000AE93 File Offset: 0x00009093
		public double ToDouble(object value)
		{
			return this.GetTokenValue<double>(value);
		}

		// Token: 0x060002AC RID: 684 RVA: 0x0000AE9C File Offset: 0x0000909C
		public short ToInt16(object value)
		{
			return this.GetTokenValue<short>(value);
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0000AEA5 File Offset: 0x000090A5
		public int ToInt32(object value)
		{
			return this.GetTokenValue<int>(value);
		}

		// Token: 0x060002AE RID: 686 RVA: 0x0000AEAE File Offset: 0x000090AE
		public long ToInt64(object value)
		{
			return this.GetTokenValue<long>(value);
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0000AEB7 File Offset: 0x000090B7
		public sbyte ToSByte(object value)
		{
			return this.GetTokenValue<sbyte>(value);
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0000AEC0 File Offset: 0x000090C0
		public float ToSingle(object value)
		{
			return this.GetTokenValue<float>(value);
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0000AEC9 File Offset: 0x000090C9
		public string ToString(object value)
		{
			return this.GetTokenValue<string>(value);
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0000AED2 File Offset: 0x000090D2
		public ushort ToUInt16(object value)
		{
			return this.GetTokenValue<ushort>(value);
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x0000AEDB File Offset: 0x000090DB
		public uint ToUInt32(object value)
		{
			return this.GetTokenValue<uint>(value);
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0000AEE4 File Offset: 0x000090E4
		public ulong ToUInt64(object value)
		{
			return this.GetTokenValue<ulong>(value);
		}

		// Token: 0x040000E3 RID: 227
		private readonly JsonSerializer _serializer;
	}
}
