using System;
using System.Text;
using NPOI.SS.Formula.Eval;
using NPOI.SS.UserModel;
using NPOI.Util;

namespace NPOI.HSSF.Record
{
	// Token: 0x02000267 RID: 615
	internal class SpecialCachedValue
	{
		// Token: 0x060016C8 RID: 5832 RVA: 0x000519EB File Offset: 0x0004FBEB
		private SpecialCachedValue(byte[] data)
		{
			this._variableData = data;
		}

		// Token: 0x060016C9 RID: 5833 RVA: 0x000519FA File Offset: 0x0004FBFA
		public int GetTypeCode()
		{
			return (int)this._variableData[0];
		}

		// Token: 0x060016CA RID: 5834 RVA: 0x00051A04 File Offset: 0x0004FC04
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

		// Token: 0x060016CB RID: 5835 RVA: 0x00051A84 File Offset: 0x0004FC84
		public void Serialize(ILittleEndianOutput out1)
		{
			out1.Write(this._variableData);
			out1.WriteShort(65535);
		}

		// Token: 0x17000664 RID: 1636
		// (get) Token: 0x060016CC RID: 5836 RVA: 0x00051A9D File Offset: 0x0004FC9D
		public string FormatDebugString
		{
			get
			{
				return this.FormatValue + ' ' + HexDump.ToHex(this._variableData);
			}
		}

		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x060016CD RID: 5837 RVA: 0x00051ABC File Offset: 0x0004FCBC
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

		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x060016CE RID: 5838 RVA: 0x00051B2B File Offset: 0x0004FD2B
		private int DataValue
		{
			get
			{
				return (int)this._variableData[2];
			}
		}

		// Token: 0x060016CF RID: 5839 RVA: 0x00051B35 File Offset: 0x0004FD35
		public static SpecialCachedValue CreateCachedEmptyValue()
		{
			return SpecialCachedValue.Create(3, 0);
		}

		// Token: 0x060016D0 RID: 5840 RVA: 0x00051B3E File Offset: 0x0004FD3E
		public static SpecialCachedValue CreateForString()
		{
			return SpecialCachedValue.Create(0, 0);
		}

		// Token: 0x060016D1 RID: 5841 RVA: 0x00051B47 File Offset: 0x0004FD47
		public static SpecialCachedValue CreateCachedBoolean(bool b)
		{
			return SpecialCachedValue.Create(1, b ? 1 : 0);
		}

		// Token: 0x060016D2 RID: 5842 RVA: 0x00051B56 File Offset: 0x0004FD56
		public static SpecialCachedValue CreateCachedErrorCode(int errorCode)
		{
			return SpecialCachedValue.Create(2, errorCode);
		}

		// Token: 0x060016D3 RID: 5843 RVA: 0x00051B60 File Offset: 0x0004FD60
		private static SpecialCachedValue Create(int code, int data)
		{
			byte[] array = new byte[6];
			array[0] = (byte)code;
			array[2] = (byte)data;
			byte[] data2 = array;
			return new SpecialCachedValue(data2);
		}

		// Token: 0x060016D4 RID: 5844 RVA: 0x00051B88 File Offset: 0x0004FD88
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(64);
			stringBuilder.Append(base.GetType().Name);
			stringBuilder.Append('[').Append(this.FormatValue).Append(']');
			return stringBuilder.ToString();
		}

		// Token: 0x060016D5 RID: 5845 RVA: 0x00051BD0 File Offset: 0x0004FDD0
		public CellType GetValueType()
		{
			int typeCode = this.GetTypeCode();
			switch (typeCode)
			{
			case 0:
				return CellType.String;
			case 1:
				return CellType.Boolean;
			case 2:
				return CellType.Error;
			case 3:
				return CellType.String;
			default:
				throw new InvalidOperationException("Unexpected type id (" + typeCode + ")");
			}
		}

		// Token: 0x060016D6 RID: 5846 RVA: 0x00051C20 File Offset: 0x0004FE20
		public bool GetBooleanValue()
		{
			if (this.GetTypeCode() != 1)
			{
				throw new InvalidOperationException("Not a bool cached value - " + this.FormatValue);
			}
			return this.DataValue != 0;
		}

		// Token: 0x060016D7 RID: 5847 RVA: 0x00051C4D File Offset: 0x0004FE4D
		public int GetErrorValue()
		{
			if (this.GetTypeCode() != 2)
			{
				throw new InvalidOperationException("Not an error cached value - " + this.FormatValue);
			}
			return this.DataValue;
		}

		// Token: 0x04000D77 RID: 3447
		private const long BIT_MARKER = -281474976710656L;

		// Token: 0x04000D78 RID: 3448
		private const int VARIABLE_DATA_LENGTH = 6;

		// Token: 0x04000D79 RID: 3449
		private const int DATA_INDEX = 2;

		// Token: 0x04000D7A RID: 3450
		public const int STRING = 0;

		// Token: 0x04000D7B RID: 3451
		public const int BOOLEAN = 1;

		// Token: 0x04000D7C RID: 3452
		public const int ERROR_CODE = 2;

		// Token: 0x04000D7D RID: 3453
		public const int EMPTY = 3;

		// Token: 0x04000D7E RID: 3454
		private byte[] _variableData;
	}
}
