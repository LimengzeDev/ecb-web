using System;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Constant
{
	// Token: 0x02000098 RID: 152
	public class ConstantValueParser
	{
		// Token: 0x06000480 RID: 1152 RVA: 0x0000B490 File Offset: 0x00009690
		private ConstantValueParser()
		{
		}

		// Token: 0x06000481 RID: 1153 RVA: 0x0000B498 File Offset: 0x00009698
		public static object[] Parse(LittleEndianInput in1, int nValues)
		{
			object[] array = new object[nValues];
			for (int i = 0; i < array.Length; i++)
			{
				array.SetValue(ConstantValueParser.ReadAConstantValue(in1), i);
			}
			return array;
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x0000B4C8 File Offset: 0x000096C8
		private static object ReadAConstantValue(LittleEndianInput in1)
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

		// Token: 0x06000483 RID: 1155 RVA: 0x0000B55C File Offset: 0x0000975C
		private static object ReadBoolean(LittleEndianInput in1)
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

		// Token: 0x06000484 RID: 1156 RVA: 0x0000B5AC File Offset: 0x000097AC
		public static int GetEncodedSize(Array values)
		{
			int num = values.Length;
			for (int i = 0; i < values.Length; i++)
			{
				num += ConstantValueParser.GetEncodedSize(values.GetValue(i));
			}
			return num;
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x0000B5E4 File Offset: 0x000097E4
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

		// Token: 0x06000486 RID: 1158 RVA: 0x0000B634 File Offset: 0x00009834
		public static void Encode(LittleEndianOutput out1, Array values)
		{
			for (int i = 0; i < values.Length; i++)
			{
				ConstantValueParser.EncodeSingleValue(out1, values.GetValue(i));
			}
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x0000B660 File Offset: 0x00009860
		private static void EncodeSingleValue(LittleEndianOutput out1, object value)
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

		// Token: 0x04000202 RID: 514
		private const int TYPE_EMPTY = 0;

		// Token: 0x04000203 RID: 515
		private const int TYPE_NUMBER = 1;

		// Token: 0x04000204 RID: 516
		private const int TYPE_STRING = 2;

		// Token: 0x04000205 RID: 517
		private const int TYPE_BOOLEAN = 4;

		// Token: 0x04000206 RID: 518
		private const int TYPE_ERROR_CODE = 16;

		// Token: 0x04000207 RID: 519
		private const int TRUE_ENCODING = 1;

		// Token: 0x04000208 RID: 520
		private const int FALSE_ENCODING = 0;

		// Token: 0x04000209 RID: 521
		private const object EMPTY_REPRESENTATION = null;
	}
}
