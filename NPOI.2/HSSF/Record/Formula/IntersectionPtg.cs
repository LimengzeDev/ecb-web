using System;
using System.Text;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x0200038C RID: 908
	public class IntersectionPtg : OperationPtg
	{
		// Token: 0x06002199 RID: 8601 RVA: 0x0006272C File Offset: 0x0006092C
		private IntersectionPtg()
		{
		}

		// Token: 0x1700096A RID: 2410
		// (get) Token: 0x0600219A RID: 8602 RVA: 0x00062734 File Offset: 0x00060934
		public override bool IsBaseToken
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700096B RID: 2411
		// (get) Token: 0x0600219B RID: 8603 RVA: 0x00062737 File Offset: 0x00060937
		public override int Size
		{
			get
			{
				return 1;
			}
		}

		// Token: 0x0600219C RID: 8604 RVA: 0x0006273A File Offset: 0x0006093A
		public override void Write(LittleEndianOutput out1)
		{
			out1.WriteByte((int)(15 + base.PtgClass));
		}

		// Token: 0x0600219D RID: 8605 RVA: 0x0006274B File Offset: 0x0006094B
		public override void WriteBytes(byte[] array, int offset)
		{
			array[offset] = 15;
		}

		// Token: 0x0600219E RID: 8606 RVA: 0x00062752 File Offset: 0x00060952
		public override string ToFormulaString()
		{
			return " ";
		}

		// Token: 0x0600219F RID: 8607 RVA: 0x0006275C File Offset: 0x0006095C
		public override string ToFormulaString(string[] operands)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(operands[0]);
			stringBuilder.Append(" ");
			stringBuilder.Append(operands[1]);
			return stringBuilder.ToString();
		}

		// Token: 0x1700096C RID: 2412
		// (get) Token: 0x060021A0 RID: 8608 RVA: 0x00062795 File Offset: 0x00060995
		public override int NumberOfOperands
		{
			get
			{
				return 2;
			}
		}

		// Token: 0x04000FFA RID: 4090
		public const byte sid = 15;

		// Token: 0x04000FFB RID: 4091
		public static OperationPtg instance = new IntersectionPtg();
	}
}
