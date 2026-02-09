using System;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x02000355 RID: 853
	public class MissingArgPtg : ScalarConstantPtg
	{
		// Token: 0x06001FEB RID: 8171 RVA: 0x0005C9EE File Offset: 0x0005ABEE
		private MissingArgPtg()
		{
		}

		// Token: 0x06001FEC RID: 8172 RVA: 0x0005C9F6 File Offset: 0x0005ABF6
		public override void Write(LittleEndianOutput out1)
		{
			out1.WriteByte((int)(22 + base.PtgClass));
		}

		// Token: 0x06001FED RID: 8173 RVA: 0x0005CA07 File Offset: 0x0005AC07
		public override void WriteBytes(byte[] array, int offset)
		{
			array[offset] = 22;
		}

		// Token: 0x17000927 RID: 2343
		// (get) Token: 0x06001FEE RID: 8174 RVA: 0x0005CA0E File Offset: 0x0005AC0E
		public override int Size
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x06001FEF RID: 8175 RVA: 0x0005CA11 File Offset: 0x0005AC11
		public override string ToFormulaString()
		{
			return " ";
		}

		// Token: 0x04000F75 RID: 3957
		private const int SIZE = 1;

		// Token: 0x04000F76 RID: 3958
		public const byte sid = 22;

		// Token: 0x04000F77 RID: 3959
		public static Ptg instance = new MissingArgPtg();
	}
}
