using System;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x02000025 RID: 37
	public class MemErrPtg : MemAreaPtg
	{
		// Token: 0x0600014C RID: 332 RVA: 0x0000471C File Offset: 0x0000291C
		public MemErrPtg(LittleEndianInput in1) : base(in1)
		{
		}

		// Token: 0x0600014D RID: 333 RVA: 0x00004725 File Offset: 0x00002925
		public override void Write(LittleEndianOutput out1)
		{
			out1.WriteByte((int)(39 + base.PtgClass));
			out1.WriteInt(this.field_1_reserved);
			out1.WriteShort((int)this.field_2_subex_len);
		}

		// Token: 0x0600014E RID: 334 RVA: 0x0000474E File Offset: 0x0000294E
		public override void WriteBytes(byte[] array, int offset)
		{
			base.WriteBytes(array, offset);
			array[offset] = 39 + base.PtgClass;
		}

		// Token: 0x0600014F RID: 335 RVA: 0x00004765 File Offset: 0x00002965
		public override string ToFormulaString()
		{
			return "ERR#";
		}

		// Token: 0x040000C2 RID: 194
		public new const short sid = 39;

		// Token: 0x040000C3 RID: 195
		private static int SIZE = 7;

		// Token: 0x040000C4 RID: 196
		private int field_1_reserved;

		// Token: 0x040000C5 RID: 197
		private short field_2_subex_len;
	}
}
