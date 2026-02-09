using System;
using NPOI.HSSF.UserModel;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020004E6 RID: 1254
	public class DeletedArea3DPtg : OperandPtg, WorkbookDependentFormula
	{
		// Token: 0x06002B7F RID: 11135 RVA: 0x0008C749 File Offset: 0x0008A949
		public DeletedArea3DPtg(int externSheetIndex)
		{
			this.field_1_index_extern_sheet = externSheetIndex;
			this.unused1 = 0;
			this.unused2 = 0;
		}

		// Token: 0x06002B80 RID: 11136 RVA: 0x0008C766 File Offset: 0x0008A966
		public DeletedArea3DPtg(ILittleEndianInput in1)
		{
			this.field_1_index_extern_sheet = in1.ReadUShort();
			this.unused1 = in1.ReadInt();
			this.unused2 = in1.ReadInt();
		}

		// Token: 0x06002B81 RID: 11137 RVA: 0x0008C792 File Offset: 0x0008A992
		public string ToFormulaString(IFormulaRenderingWorkbook book)
		{
			return ExternSheetNameResolver.PrependSheetName(book, this.field_1_index_extern_sheet, HSSFErrorConstants.GetText(23));
		}

		// Token: 0x06002B82 RID: 11138 RVA: 0x0008C7A7 File Offset: 0x0008A9A7
		public override string ToFormulaString()
		{
			throw new Exception("3D references need a workbook to determine formula text");
		}

		// Token: 0x17000C27 RID: 3111
		// (get) Token: 0x06002B83 RID: 11139 RVA: 0x0008C7B3 File Offset: 0x0008A9B3
		public override byte DefaultOperandClass
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000C28 RID: 3112
		// (get) Token: 0x06002B84 RID: 11140 RVA: 0x0008C7B6 File Offset: 0x0008A9B6
		public override int Size
		{
			get
			{
				return 11;
			}
		}

		// Token: 0x06002B85 RID: 11141 RVA: 0x0008C7BA File Offset: 0x0008A9BA
		public override void Write(ILittleEndianOutput out1)
		{
			out1.WriteByte((int)(61 + base.PtgClass));
			out1.WriteShort(this.field_1_index_extern_sheet);
			out1.WriteInt(this.unused1);
			out1.WriteInt(this.unused2);
		}

		// Token: 0x04001448 RID: 5192
		public const byte sid = 61;

		// Token: 0x04001449 RID: 5193
		private int field_1_index_extern_sheet;

		// Token: 0x0400144A RID: 5194
		private int unused1;

		// Token: 0x0400144B RID: 5195
		private int unused2;
	}
}
