using System;
using NPOI.HSSF.UserModel;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020004EA RID: 1258
	public class ErrPtg : ScalarConstantPtg
	{
		// Token: 0x06002B97 RID: 11159 RVA: 0x0008C920 File Offset: 0x0008AB20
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

		// Token: 0x06002B98 RID: 11160 RVA: 0x0008C9A4 File Offset: 0x0008ABA4
		public ErrPtg(int errorCode)
		{
			if (!HSSFErrorConstants.IsValidCode(errorCode))
			{
				throw new ArgumentException("Invalid error code (" + errorCode + ")");
			}
			this.field_1_error_code = errorCode;
		}

		// Token: 0x06002B99 RID: 11161 RVA: 0x0008C9D6 File Offset: 0x0008ABD6
		public ErrPtg(ILittleEndianInput in1) : this(in1.ReadByte())
		{
		}

		// Token: 0x06002B9A RID: 11162 RVA: 0x0008C9E4 File Offset: 0x0008ABE4
		public override void Write(ILittleEndianOutput out1)
		{
			out1.WriteByte((int)(28 + base.PtgClass));
			out1.WriteByte((int)((byte)this.field_1_error_code));
		}

		// Token: 0x06002B9B RID: 11163 RVA: 0x0008CA02 File Offset: 0x0008AC02
		public override string ToFormulaString()
		{
			return HSSFErrorConstants.GetText(this.field_1_error_code);
		}

		// Token: 0x17000C2F RID: 3119
		// (get) Token: 0x06002B9C RID: 11164 RVA: 0x0008CA0F File Offset: 0x0008AC0F
		public override int Size
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x17000C30 RID: 3120
		// (get) Token: 0x06002B9D RID: 11165 RVA: 0x0008CA12 File Offset: 0x0008AC12
		public int ErrorCode
		{
			get
			{
				return this.field_1_error_code;
			}
		}

		// Token: 0x04001453 RID: 5203
		public const byte sid = 28;

		// Token: 0x04001454 RID: 5204
		private const int SIZE = 2;

		// Token: 0x04001455 RID: 5205
		public static readonly ErrPtg NULL_INTERSECTION = new ErrPtg(0);

		// Token: 0x04001456 RID: 5206
		public static readonly ErrPtg DIV_ZERO = new ErrPtg(7);

		// Token: 0x04001457 RID: 5207
		public static readonly ErrPtg VALUE_INVALID = new ErrPtg(15);

		// Token: 0x04001458 RID: 5208
		public static readonly ErrPtg REF_INVALID = new ErrPtg(23);

		// Token: 0x04001459 RID: 5209
		public static readonly ErrPtg NAME_INVALID = new ErrPtg(29);

		// Token: 0x0400145A RID: 5210
		public static readonly ErrPtg NUM_ERROR = new ErrPtg(36);

		// Token: 0x0400145B RID: 5211
		public static readonly ErrPtg N_A = new ErrPtg(42);

		// Token: 0x0400145C RID: 5212
		private int field_1_error_code;
	}
}
