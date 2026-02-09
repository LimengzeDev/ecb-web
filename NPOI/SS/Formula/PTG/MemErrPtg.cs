using System;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020004F8 RID: 1272
	public class MemErrPtg : MemAreaPtg
	{
		// Token: 0x06002BF0 RID: 11248 RVA: 0x0008D878 File Offset: 0x0008BA78
		public MemErrPtg(ILittleEndianInput in1) : base(in1)
		{
		}

		// Token: 0x06002BF1 RID: 11249 RVA: 0x0008D881 File Offset: 0x0008BA81
		public override void Write(ILittleEndianOutput out1)
		{
			out1.WriteByte((int)(39 + base.PtgClass));
			out1.WriteInt(this.field_1_reserved);
			out1.WriteShort((int)this.field_2_subex_len);
		}

		// Token: 0x06002BF2 RID: 11250 RVA: 0x0008D8AA File Offset: 0x0008BAAA
		public override string ToFormulaString()
		{
			return "ERR#";
		}

		// Token: 0x04001487 RID: 5255
		public new const short sid = 39;

		// Token: 0x04001488 RID: 5256
		private int field_1_reserved;

		// Token: 0x04001489 RID: 5257
		private short field_2_subex_len;
	}
}
