using System;
using NPOI.Util;

namespace NPOI.SS.Formula.Constant
{
	// Token: 0x02000235 RID: 565
	public class ConstantValueParser
	{
		// Token: 0x06001456 RID: 5206 RVA: 0x0004B0DF File Offset: 0x000492DF
		private ConstantValueParser()
		{
		}

		// Token: 0x06001457 RID: 5207 RVA: 0x0004B0E8 File Offset: 0x000492E8
		public static object[] Parse(ILittleEndianInput in1, int nValues)
		{
			object[] array = new object[nValues];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ConstantValueParser.ReadAConstantValue(in1);
			}
			return array;
		}

		// Token: 0x06001458 RID: 5208 RVA: 0x0004B114 File Offset: 0x00049314
		private static object ReadAConstantValue(ILittleEndianInput in1)
		{
			byte b = (byte)in1.ReadByte();
			byte b2 = b;
			switch (b2)
			{
			case 0:
				in1.ReadLong();
				return null;
			case 1:
				return in1.ReadDouble();
			case 2:
				return StringUtil.ReadUnicodeString(in1);
			case 3:
				break;
			case 4:
				return ConstantValueParser.ReadBoolean(in1);
			default:
				if (b2 == 16)
				{
					int errorCode = in1.ReadUShort();
					in1.ReadUShort();
					in1.ReadInt();
					return ErrorConstant.ValueOf(errorCode);
				}
				break;
			}
			throw new Exception("Unknown grbit value (" + b + ")");
		}

		// Token: 0x06001459 RID: 5209 RVA: 0x0004B1A8 File Offset: 0x000493A8
		private static object ReadBoolean(ILittleEndianInput in1)
		{
			byte b = (byte)in1.ReadLong();
			switch (b)
			{
			case 0:
				return false;
			case 1:
				return true;
			default:
				throw new Exception("unexpected bool encoding (" + b + ")");
			}
		}

		// Token: 0x0600145A RID: 5210 RVA: 0x0004B1F8 File Offset: 0x000493F8
		public static int GetEncodedSize(Array values)
		{
			int num = values.Length;
			for (int i = 0; i < values.Length; i++)
			{
				num += ConstantValueParser.GetEncodedSize(values.GetValue(i));
			}
			return num;
		}

		// Token: 0x0600145B RID: 5211 RVA: 0x0004B230 File Offset: 0x00049430
		private static int GetEncodedSize(object obj)
		{
			if (obj == null)
			{
				return 8;
			}
			Type type = obj.GetType();
			if (type == typeof(bool) || type == typeof(double) || type == typeof(ErrorConstant))
			{
				return 8;
			}
			string value = (string)obj;
			return StringUtil.GetEncodedSize(value);
		}

		// Token: 0x0600145C RID: 5212 RVA: 0x0004B290 File Offset: 0x00049490
		public static void Encode(ILittleEndianOutput out1, Array values)
		{
			for (int i = 0; i < values.Length; i++)
			{
				ConstantValueParser.EncodeSingleValue(out1, values.GetValue(i));
			}
		}

		// Token: 0x0600145D RID: 5213 RVA: 0x0004B2BC File Offset: 0x000494BC
		private static void EncodeSingleValue(ILittleEndianOutput out1, object value)
		{
			if (value == null)
			{
				out1.WriteByte(0);
				out1.WriteLong(0L);
				return;
			}
			if (value is bool)
			{
				bool flag = (bool)value;
				out1.WriteByte(4);
				long v = flag ? 1L : 0L;
				out1.WriteLong(v);
				return;
			}
			if (value is double)
			{
				double v2 = (double)value;
				out1.WriteByte(1);
				out1.WriteDouble(v2);
				return;
			}
			if (value is string)
			{
				string value2 = (string)value;
				out1.WriteByte(2);
				StringUtil.WriteUnicodeString(out1, value2);
				return;
			}
			if (value is ErrorConstant)
			{
				ErrorConstant errorConstant = (ErrorConstant)value;
				out1.WriteByte(16);
				long v3 = (long)errorConstant.ErrorCode;
				out1.WriteLong(v3);
				return;
			}
			throw new Exception("Unexpected value type (" + value.GetType().Name + "'");
		}

		// Token: 0x04000B7B RID: 2939
		private const int TYPE_EMPTY = 0;

		// Token: 0x04000B7C RID: 2940
		private const int TYPE_NUMBER = 1;

		// Token: 0x04000B7D RID: 2941
		private const int TYPE_STRING = 2;

		// Token: 0x04000B7E RID: 2942
		private const int TYPE_BOOLEAN = 4;

		// Token: 0x04000B7F RID: 2943
		private const int TYPE_ERROR_CODE = 16;

		// Token: 0x04000B80 RID: 2944
		private const int TRUE_ENCODING = 1;

		// Token: 0x04000B81 RID: 2945
		private const int FALSE_ENCODING = 0;

		// Token: 0x04000B82 RID: 2946
		private const object EMPTY_REPRESENTATION = null;
	}
}
