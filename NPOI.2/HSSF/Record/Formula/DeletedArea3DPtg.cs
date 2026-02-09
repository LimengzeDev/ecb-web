using System;
using NPOI.HSSF.UserModel;
using NPOI.SS.Formula;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x0200017F RID: 383
	public class DeletedArea3DPtg : OperandPtg, WorkbookDependentFormula
	{
		// Token: 0x06000E21 RID: 3617 RVA: 0x00024513 File Offset: 0x00022713
		public DeletedArea3DPtg(int externSheetIndex)
		{
			this.field_1_index_extern_sheet = externSheetIndex;
			this.unused1 = 0;
			this.unused2 = 0;
		}

		// Token: 0x06000E22 RID: 3618 RVA: 0x00024530 File Offset: 0x00022730
		public DeletedArea3DPtg(LittleEndianInput in1)
		{
			this.field_1_index_extern_sheet = in1.ReadUShort();
			this.unused1 = in1.ReadInt();
			this.unused2 = in1.ReadInt();
		}

		// Token: 0x06000E23 RID: 3619 RVA: 0x0002455C File Offset: 0x0002275C
		public string ToFormulaString(FormulaRenderingWorkbook book)
		{
			return ExternSheetNameResolver.PrependSheetName(book, this.field_1_index_extern_sheet, HSSFErrorConstants.GetText(23));
		}

		// Token: 0x06000E24 RID: 3620 RVA: 0x00024571 File Offset: 0x00022771
		public override string ToFormulaString()
		{
			throw new Exception("3D references need a workbook to determine formula text");
		}

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x06000E25 RID: 3621 RVA: 0x0002457D File Offset: 0x0002277D
		public override byte DefaultOperandClass
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x06000E26 RID: 3622 RVA: 0x00024580 File Offset: 0x00022780
		public override int Size
		{
			get
			{
				return 11;
			}
		}

		// Token: 0x06000E27 RID: 3623 RVA: 0x00024584 File Offset: 0x00022784
		public override void Write(LittleEndianOutput out1)
		{
			out1.WriteByte((int)(61 + base.PtgClass));
			out1.WriteShort(this.field_1_index_extern_sheet);
			out1.WriteInt(this.unused1);
			out1.WriteInt(this.unused2);
		}

		// Token: 0x06000E28 RID: 3624 RVA: 0x000245B9 File Offset: 0x000227B9
		public override void WriteBytes(byte[] data, int offset)
		{
			LittleEndian.PutByte(data, offset, (int)(61 + base.PtgClass));
			LittleEndian.PutUShort(data, 1 + offset, this.field_1_index_extern_sheet);
			LittleEndian.PutInt(data, 3 + offset, this.unused1);
			LittleEndian.PutInt(data, 7 + offset, this.unused2);
		}

		// Token: 0x04000568 RID: 1384
		public const byte sid = 61;

		// Token: 0x04000569 RID: 1385
		private int field_1_index_extern_sheet;

		// Token: 0x0400056A RID: 1386
		private int unused1;

		// Token: 0x0400056B RID: 1387
		private int unused2;
	}
}
