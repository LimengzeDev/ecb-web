using System;
using NPOI.HSSF.UserModel;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020004DA RID: 1242
	public class AreaErrPtg : OperandPtg
	{
		// Token: 0x06002B29 RID: 11049 RVA: 0x0008BA0F File Offset: 0x00089C0F
		public AreaErrPtg(ILittleEndianInput in1)
		{
			this.unused1 = in1.ReadInt();
			this.unused2 = in1.ReadInt();
		}

		// Token: 0x06002B2A RID: 11050 RVA: 0x0008BA2F File Offset: 0x00089C2F
		public AreaErrPtg()
		{
			this.unused1 = 0;
			this.unused2 = 0;
		}

		// Token: 0x06002B2B RID: 11051 RVA: 0x0008BA45 File Offset: 0x00089C45
		public override void Write(ILittleEndianOutput out1)
		{
			out1.WriteByte((int)(43 + base.PtgClass));
			out1.WriteInt(this.unused1);
			out1.WriteInt(this.unused2);
		}

		// Token: 0x06002B2C RID: 11052 RVA: 0x0008BA6E File Offset: 0x00089C6E
		public override string ToFormulaString()
		{
			return HSSFErrorConstants.GetText(23);
		}

		// Token: 0x17000C02 RID: 3074
		// (get) Token: 0x06002B2D RID: 11053 RVA: 0x0008BA77 File Offset: 0x00089C77
		public override byte DefaultOperandClass
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000C03 RID: 3075
		// (get) Token: 0x06002B2E RID: 11054 RVA: 0x0008BA7A File Offset: 0x00089C7A
		public override int Size
		{
			get
			{
				return 9;
			}
		}

		// Token: 0x04001417 RID: 5143
		public const byte sid = 43;

		// Token: 0x04001418 RID: 5144
		private int unused1;

		// Token: 0x04001419 RID: 5145
		private int unused2;
	}
}
