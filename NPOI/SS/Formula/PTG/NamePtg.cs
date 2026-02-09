using System;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020004FC RID: 1276
	[Serializable]
	public class NamePtg : OperandPtg, WorkbookDependentFormula
	{
		// Token: 0x06002C05 RID: 11269 RVA: 0x0008D98D File Offset: 0x0008BB8D
		public NamePtg(int nameIndex)
		{
			this.field_1_label_index = 1 + nameIndex;
		}

		// Token: 0x06002C06 RID: 11270 RVA: 0x0008D99E File Offset: 0x0008BB9E
		public NamePtg(ILittleEndianInput in1)
		{
			this.field_1_label_index = (int)in1.ReadShort();
			this.field_2_zero = in1.ReadShort();
		}

		// Token: 0x17000C4E RID: 3150
		// (get) Token: 0x06002C07 RID: 11271 RVA: 0x0008D9BE File Offset: 0x0008BBBE
		public int Index
		{
			get
			{
				return this.field_1_label_index - 1;
			}
		}

		// Token: 0x06002C08 RID: 11272 RVA: 0x0008D9C8 File Offset: 0x0008BBC8
		public override void Write(ILittleEndianOutput out1)
		{
			out1.WriteByte((int)(35 + base.PtgClass));
			out1.WriteShort(this.field_1_label_index);
			out1.WriteShort((int)this.field_2_zero);
		}

		// Token: 0x17000C4F RID: 3151
		// (get) Token: 0x06002C09 RID: 11273 RVA: 0x0008D9F1 File Offset: 0x0008BBF1
		public override int Size
		{
			get
			{
				return 5;
			}
		}

		// Token: 0x06002C0A RID: 11274 RVA: 0x0008D9F4 File Offset: 0x0008BBF4
		public string ToFormulaString(IFormulaRenderingWorkbook book)
		{
			return book.GetNameText(this);
		}

		// Token: 0x06002C0B RID: 11275 RVA: 0x0008D9FD File Offset: 0x0008BBFD
		public override string ToFormulaString()
		{
			throw new NotImplementedException("3D references need a workbook to determine formula text");
		}

		// Token: 0x17000C50 RID: 3152
		// (get) Token: 0x06002C0C RID: 11276 RVA: 0x0008DA09 File Offset: 0x0008BC09
		public override byte DefaultOperandClass
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x04001491 RID: 5265
		public const short sid = 35;

		// Token: 0x04001492 RID: 5266
		private const int SIZE = 5;

		// Token: 0x04001493 RID: 5267
		private int field_1_label_index;

		// Token: 0x04001494 RID: 5268
		private short field_2_zero;
	}
}
