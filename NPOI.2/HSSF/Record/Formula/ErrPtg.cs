using System;
using NPOI.HSSF.UserModel;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x020002A4 RID: 676
	public class ErrPtg : ScalarConstantPtg
	{
		// Token: 0x06001828 RID: 6184 RVA: 0x00043B80 File Offset: 0x00041D80
		public static ErrPtg ValueOf(int code)
		{
			if (code <= 15)
			{
				if (code == 0)
				{
					return ErrPtg.NULL_INTERSECTION;
				}
				if (code == 7)
				{
					return ErrPtg.DIV_ZERO;
				}
				if (code == 15)
				{
					return ErrPtg.VALUE_INVALID;
				}
			}
			else if (code <= 29)
			{
				if (code == 23)
				{
					return ErrPtg.REF_INVALID;
				}
				if (code == 29)
				{
					return ErrPtg.NAME_INVALID;
				}
			}
			else
			{
				if (code == 36)
				{
					return ErrPtg.NUM_ERROR;
				}
				if (code == 42)
				{
					return ErrPtg.N_A;
				}
			}
			throw new InvalidOperationException("Unexpected error code (" + code + ")");
		}

		// Token: 0x06001829 RID: 6185 RVA: 0x00043C04 File Offset: 0x00041E04
		public ErrPtg(int errorCode)
		{
			if (!HSSFErrorConstants.IsValidCode(errorCode))
			{
				throw new ArgumentException("Invalid error code (" + errorCode + ")");
			}
			this.field_1_error_code = errorCode;
		}

		// Token: 0x0600182A RID: 6186 RVA: 0x00043C36 File Offset: 0x00041E36
		public ErrPtg(LittleEndianInput in1) : this(in1.ReadByte())
		{
		}

		// Token: 0x0600182B RID: 6187 RVA: 0x00043C44 File Offset: 0x00041E44
		public override void Write(LittleEndianOutput out1)
		{
			out1.WriteByte((int)(28 + base.PtgClass));
			out1.WriteByte((int)((byte)this.field_1_error_code));
		}

		// Token: 0x0600182C RID: 6188 RVA: 0x00043C62 File Offset: 0x00041E62
		public override void WriteBytes(byte[] array, int offset)
		{
			array[offset] = 28 + base.PtgClass;
			array[offset + 1] = (byte)this.field_1_error_code;
		}

		// Token: 0x0600182D RID: 6189 RVA: 0x00043C7D File Offset: 0x00041E7D
		public override string ToFormulaString()
		{
			return HSSFErrorConstants.GetText(this.field_1_error_code);
		}

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x0600182E RID: 6190 RVA: 0x00043C8A File Offset: 0x00041E8A
		public override int Size
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x0600182F RID: 6191 RVA: 0x00043C8D File Offset: 0x00041E8D
		public int ErrorCode
		{
			get
			{
				return this.field_1_error_code;
			}
		}

		// Token: 0x04000B7C RID: 2940
		public const byte sid = 28;

		// Token: 0x04000B7D RID: 2941
		private const int SIZE = 2;

		// Token: 0x04000B7E RID: 2942
		public static ErrPtg NULL_INTERSECTION = new ErrPtg(0);

		// Token: 0x04000B7F RID: 2943
		public static ErrPtg DIV_ZERO = new ErrPtg(7);

		// Token: 0x04000B80 RID: 2944
		public static ErrPtg VALUE_INVALID = new ErrPtg(15);

		// Token: 0x04000B81 RID: 2945
		public static ErrPtg REF_INVALID = new ErrPtg(23);

		// Token: 0x04000B82 RID: 2946
		public static ErrPtg NAME_INVALID = new ErrPtg(29);

		// Token: 0x04000B83 RID: 2947
		public static ErrPtg NUM_ERROR = new ErrPtg(36);

		// Token: 0x04000B84 RID: 2948
		public static ErrPtg N_A = new ErrPtg(42);

		// Token: 0x04000B85 RID: 2949
		private int field_1_error_code;
	}
}
