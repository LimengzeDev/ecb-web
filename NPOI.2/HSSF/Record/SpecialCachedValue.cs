using System;
using System.Text;
using NPOI.HSSF.Record.Formula.Eval;
using NPOI.SS.UserModel;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record
{
	// Token: 0x020002CD RID: 717
	internal class SpecialCachedValue
	{
		// Token: 0x060019FD RID: 6653 RVA: 0x00048F01 File Offset: 0x00047101
		private SpecialCachedValue(byte[] data)
		{
			this._variableData = data;
		}

		// Token: 0x060019FE RID: 6654 RVA: 0x00048F10 File Offset: 0x00047110
		public int GetTypeCode()
		{
			return (int)this._variableData[0];
		}

		// Token: 0x060019FF RID: 6655 RVA: 0x00048F1C File Offset: 0x0004711C
		public static SpecialCachedValue Create(long valueLongBits)
		{
			if ((-281474976710656L & valueLongBits) != -281474976710656L)
			{
				return null;
			}
			byte[] array = new byte[6];
			long num = valueLongBits;
			for (int i = 0; i < 6; i++)
			{
				array[i] = (byte)num;
				num >>= 8;
			}
			switch (array[0])
			{
			case 0:
			case 1:
			case 2:
			case 3:
				return new SpecialCachedValue(array);
			default:
				throw new RecordFormatException("Bad special value code (" + array[0] + ")");
			}
		}

		// Token: 0x06001A00 RID: 6656 RVA: 0x00048F9C File Offset: 0x0004719C
		public void Serialize(LittleEndianOutput out1)
		{
			out1.Write(this._variableData);
			out1.WriteShort(65535);
		}

		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x06001A01 RID: 6657 RVA: 0x00048FB5 File Offset: 0x000471B5
		public string FormatDebugString
		{
			get
			{
				return this.FormatValue + ' ' + HexDump.ToHex(this._variableData);
			}
		}

		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x06001A02 RID: 6658 RVA: 0x00048FD4 File Offset: 0x000471D4
		private string FormatValue
		{
			get
			{
				int typeCode = this.GetTypeCode();
				switch (typeCode)
				{
				case 0:
					return "<string>";
				case 1:
					if (this.DataValue != 0)
					{
						return "TRUE";
					}
					return "FALSE";
				case 2:
					return ErrorEval.GetText(this.DataValue);
				case 3:
					return "<empty>";
				default:
					return "#error(type=" + typeCode + ")#";
				}
			}
		}

		// Token: 0x17000770 RID: 1904
		// (get) Token: 0x06001A03 RID: 6659 RVA: 0x00049043 File Offset: 0x00047243
		private int DataValue
		{
			get
			{
				return (int)this._variableData[2];
			}
		}

		// Token: 0x06001A04 RID: 6660 RVA: 0x0004904D File Offset: 0x0004724D
		public static SpecialCachedValue CreateCachedEmptyValue()
		{
			return SpecialCachedValue.Create(3, 0);
		}

		// Token: 0x06001A05 RID: 6661 RVA: 0x00049056 File Offset: 0x00047256
		public static SpecialCachedValue CreateForString()
		{
			return SpecialCachedValue.Create(0, 0);
		}

		// Token: 0x06001A06 RID: 6662 RVA: 0x0004905F File Offset: 0x0004725F
		public static SpecialCachedValue CreateCachedBoolean(bool b)
		{
			return SpecialCachedValue.Create(1, b ? 1 : 0);
		}

		// Token: 0x06001A07 RID: 6663 RVA: 0x0004906E File Offset: 0x0004726E
		public static SpecialCachedValue CreateCachedErrorCode(int errorCode)
		{
			return SpecialCachedValue.Create(2, errorCode);
		}

		// Token: 0x06001A08 RID: 6664 RVA: 0x00049078 File Offset: 0x00047278
		private static SpecialCachedValue Create(int code, int data)
		{
			byte[] array = new byte[6];
			array[0] = (byte)code;
			array[2] = (byte)data;
			byte[] data2 = array;
			return new SpecialCachedValue(data2);
		}

		// Token: 0x06001A09 RID: 6665 RVA: 0x000490A0 File Offset: 0x000472A0
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name);
			stringBuilder.Append('[').Append(this.FormatValue).Append(']');
			return stringBuilder.ToString();
		}

		// Token: 0x06001A0A RID: 6666 RVA: 0x000490E8 File Offset: 0x000472E8
		public CellType GetValueType()
		{
			int typeCode = this.GetTypeCode();
			switch (typeCode)
			{
			case 0:
				return CellType.STRING;
			case 1:
				return CellType.BOOLEAN;
			case 2:
				return CellType.ERROR;
			case 3:
				return CellType.STRING;
			default:
				throw new InvalidOperationException("Unexpected type id (" + typeCode + ")");
			}
		}

		// Token: 0x06001A0B RID: 6667 RVA: 0x00049138 File Offset: 0x00047338
		public bool GetBooleanValue()
		{
			if (this.GetTypeCode() != 1)
			{
				throw new InvalidOperationException("Not a bool cached value - " + this.FormatValue);
			}
			return this.DataValue != 0;
		}

		// Token: 0x06001A0C RID: 6668 RVA: 0x00049165 File Offset: 0x00047365
		public int GetErrorValue()
		{
			if (this.GetTypeCode() != 2)
			{
				throw new InvalidOperationException("Not an error cached value - " + this.FormatValue);
			}
			return this.DataValue;
		}

		// Token: 0x04000C47 RID: 3143
		private const long BIT_MARKER = -281474976710656L;

		// Token: 0x04000C48 RID: 3144
		private const int VARIABLE_DATA_LENGTH = 6;

		// Token: 0x04000C49 RID: 3145
		private const int DATA_INDEX = 2;

		// Token: 0x04000C4A RID: 3146
		public const int STRING = 0;

		// Token: 0x04000C4B RID: 3147
		public const int BOOLEAN = 1;

		// Token: 0x04000C4C RID: 3148
		public const int ERROR_CODE = 2;

		// Token: 0x04000C4D RID: 3149
		public const int EMPTY = 3;

		// Token: 0x04000C4E RID: 3150
		private byte[] _variableData;
	}
}
