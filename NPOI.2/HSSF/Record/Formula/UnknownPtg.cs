using System;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x02000211 RID: 529
	public class UnknownPtg : Ptg
	{
		// Token: 0x06001307 RID: 4871 RVA: 0x00031678 File Offset: 0x0002F878
		public UnknownPtg()
		{
		}

		// Token: 0x06001308 RID: 4872 RVA: 0x00031687 File Offset: 0x0002F887
		public UnknownPtg(RecordInputStream in1)
		{
		}

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x06001309 RID: 4873 RVA: 0x00031696 File Offset: 0x0002F896
		public override bool IsBaseToken
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600130A RID: 4874 RVA: 0x00031699 File Offset: 0x0002F899
		public override void Write(LittleEndianOutput out1)
		{
		}

		// Token: 0x0600130B RID: 4875 RVA: 0x0003169B File Offset: 0x0002F89B
		public override void WriteBytes(byte[] array, int offset)
		{
		}

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x0600130C RID: 4876 RVA: 0x0003169D File Offset: 0x0002F89D
		public override int Size
		{
			get
			{
				return (int)this.size;
			}
		}

		// Token: 0x0600130D RID: 4877 RVA: 0x000316A5 File Offset: 0x0002F8A5
		public override string ToFormulaString()
		{
			return "UNKNOWN";
		}

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x0600130E RID: 4878 RVA: 0x000316AC File Offset: 0x0002F8AC
		public override byte DefaultOperandClass
		{
			get
			{
				return 32;
			}
		}

		// Token: 0x0600130F RID: 4879 RVA: 0x000316B0 File Offset: 0x0002F8B0
		public override object Clone()
		{
			return new UnknownPtg();
		}

		// Token: 0x04000870 RID: 2160
		private short size = 1;
	}
}
