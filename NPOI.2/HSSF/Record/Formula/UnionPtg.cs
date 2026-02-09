using System;
using System.Text;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x020001A7 RID: 423
	public class UnionPtg : OperationPtg
	{
		// Token: 0x0600105C RID: 4188 RVA: 0x0002B7F2 File Offset: 0x000299F2
		private UnionPtg()
		{
		}

		// Token: 0x170004FC RID: 1276
		// (get) Token: 0x0600105D RID: 4189 RVA: 0x0002B7FA File Offset: 0x000299FA
		public override bool IsBaseToken
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170004FD RID: 1277
		// (get) Token: 0x0600105E RID: 4190 RVA: 0x0002B7FD File Offset: 0x000299FD
		public override int Size
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x0600105F RID: 4191 RVA: 0x0002B800 File Offset: 0x00029A00
		public override void Write(LittleEndianOutput out1)
		{
			out1.WriteByte((int)(16 + base.PtgClass));
		}

		// Token: 0x06001060 RID: 4192 RVA: 0x0002B811 File Offset: 0x00029A11
		public override void WriteBytes(byte[] array, int offset)
		{
			array[offset] = 16;
		}

		// Token: 0x06001061 RID: 4193 RVA: 0x0002B818 File Offset: 0x00029A18
		public override string ToFormulaString()
		{
			return ",";
		}

		// Token: 0x06001062 RID: 4194 RVA: 0x0002B820 File Offset: 0x00029A20
		public override string ToFormulaString(string[] operands)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(operands[0]);
			stringBuilder.Append(",");
			stringBuilder.Append(operands[1]);
			return stringBuilder.ToString();
		}

		// Token: 0x170004FE RID: 1278
		// (get) Token: 0x06001063 RID: 4195 RVA: 0x0002B859 File Offset: 0x00029A59
		public override int NumberOfOperands
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x04000725 RID: 1829
		public const byte sid = 16;

		// Token: 0x04000726 RID: 1830
		public static OperationPtg instance = new UnionPtg();
	}
}
