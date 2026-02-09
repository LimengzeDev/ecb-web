using System;
using NPOI.HSSF.Record;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x0200050F RID: 1295
	public class UnknownPtg : Ptg
	{
		// Token: 0x06002C86 RID: 11398 RVA: 0x0008E49C File Offset: 0x0008C69C
		public UnknownPtg()
		{
		}

		// Token: 0x06002C87 RID: 11399 RVA: 0x0008E4AB File Offset: 0x0008C6AB
		public UnknownPtg(RecordInputStream in1)
		{
		}

		// Token: 0x17000C79 RID: 3193
		// (get) Token: 0x06002C88 RID: 11400 RVA: 0x0008E4BA File Offset: 0x0008C6BA
		public override bool IsBaseToken
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06002C89 RID: 11401 RVA: 0x0008E4BD File Offset: 0x0008C6BD
		public override void Write(ILittleEndianOutput out1)
		{
		}

		// Token: 0x17000C7A RID: 3194
		// (get) Token: 0x06002C8A RID: 11402 RVA: 0x0008E4BF File Offset: 0x0008C6BF
		public override int Size
		{
			get
			{
				return (int)this.size;
			}
		}

		// Token: 0x06002C8B RID: 11403 RVA: 0x0008E4C7 File Offset: 0x0008C6C7
		public override string ToFormulaString()
		{
			return "UNKNOWN";
		}

		// Token: 0x17000C7B RID: 3195
		// (get) Token: 0x06002C8C RID: 11404 RVA: 0x0008E4CE File Offset: 0x0008C6CE
		public override byte DefaultOperandClass
		{
			get
			{
				return 32;
			}
		}

		// Token: 0x06002C8D RID: 11405 RVA: 0x0008E4D2 File Offset: 0x0008C6D2
		public override object Clone()
		{
			return new UnknownPtg();
		}

		// Token: 0x040014CB RID: 5323
		private short size = 1;
	}
}
