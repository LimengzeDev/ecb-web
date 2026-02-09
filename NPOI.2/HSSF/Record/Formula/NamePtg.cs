using System;
using NPOI.SS.Formula;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x020003EC RID: 1004
	[Serializable]
	public class NamePtg : OperandPtg, WorkbookDependentFormula
	{
		// Token: 0x06002445 RID: 9285 RVA: 0x0006CB93 File Offset: 0x0006AD93
		public NamePtg(int nameIndex)
		{
			this.field_1_label_index = 1 + nameIndex;
		}

		// Token: 0x06002446 RID: 9286 RVA: 0x0006CBA4 File Offset: 0x0006ADA4
		public NamePtg(LittleEndianInput in1)
		{
			this.field_1_label_index = (int)in1.ReadShort();
			this.field_2_zero = in1.ReadShort();
		}

		// Token: 0x17000A09 RID: 2569
		// (get) Token: 0x06002447 RID: 9287 RVA: 0x0006CBC4 File Offset: 0x0006ADC4
		public int Index
		{
			get
			{
				return this.field_1_label_index - 1;
			}
		}

		// Token: 0x06002448 RID: 9288 RVA: 0x0006CBCE File Offset: 0x0006ADCE
		public override void Write(LittleEndianOutput out1)
		{
			out1.WriteByte((int)(35 + base.PtgClass));
			out1.WriteShort(this.field_1_label_index);
			out1.WriteShort((int)this.field_2_zero);
		}

		// Token: 0x06002449 RID: 9289 RVA: 0x0006CBF7 File Offset: 0x0006ADF7
		public override void WriteBytes(byte[] array, int offset)
		{
			LittleEndian.PutByte(array, offset, (int)(35 + base.PtgClass));
			LittleEndian.PutUShort(array, offset + 1, this.field_1_label_index);
			LittleEndian.PutUShort(array, offset + 3, (int)this.field_2_zero);
		}

		// Token: 0x17000A0A RID: 2570
		// (get) Token: 0x0600244A RID: 9290 RVA: 0x0006CC27 File Offset: 0x0006AE27
		public override int Size
		{
			get
			{
				return 5;
			}
		}

		// Token: 0x0600244B RID: 9291 RVA: 0x0006CC2A File Offset: 0x0006AE2A
		public string ToFormulaString(FormulaRenderingWorkbook book)
		{
			return book.GetNameText(this);
		}

		// Token: 0x0600244C RID: 9292 RVA: 0x0006CC33 File Offset: 0x0006AE33
		public override string ToFormulaString()
		{
			throw new NotImplementedException("3D references need a workbook to determine formula text");
		}

		// Token: 0x17000A0B RID: 2571
		// (get) Token: 0x0600244D RID: 9293 RVA: 0x0006CC3F File Offset: 0x0006AE3F
		public override byte DefaultOperandClass
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x0400111B RID: 4379
		public const short sid = 35;

		// Token: 0x0400111C RID: 4380
		private const int SIZE = 5;

		// Token: 0x0400111D RID: 4381
		private int field_1_label_index;

		// Token: 0x0400111E RID: 4382
		private short field_2_zero;
	}
}
