using System;
using NPOI.HSSF.UserModel;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020004E7 RID: 1255
	public class DeletedRef3DPtg : OperandPtg, WorkbookDependentFormula
	{
		// Token: 0x06002B86 RID: 11142 RVA: 0x0008C7EF File Offset: 0x0008A9EF
		public DeletedRef3DPtg(ILittleEndianInput in1)
		{
			this.field_1_index_extern_sheet = in1.ReadUShort();
			this.unused1 = in1.ReadInt();
		}

		// Token: 0x06002B87 RID: 11143 RVA: 0x0008C80F File Offset: 0x0008AA0F
		public DeletedRef3DPtg(int externSheetIndex)
		{
			this.field_1_index_extern_sheet = externSheetIndex;
			this.unused1 = 0;
		}

		// Token: 0x06002B88 RID: 11144 RVA: 0x0008C825 File Offset: 0x0008AA25
		public string ToFormulaString(IFormulaRenderingWorkbook book)
		{
			return ExternSheetNameResolver.PrependSheetName(book, this.field_1_index_extern_sheet, HSSFErrorConstants.GetText(23));
		}

		// Token: 0x06002B89 RID: 11145 RVA: 0x0008C83A File Offset: 0x0008AA3A
		public override string ToFormulaString()
		{
			throw new Exception("3D references need a workbook to determine formula text");
		}

		// Token: 0x17000C29 RID: 3113
		// (get) Token: 0x06002B8A RID: 11146 RVA: 0x0008C846 File Offset: 0x0008AA46
		public override byte DefaultOperandClass
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000C2A RID: 3114
		// (get) Token: 0x06002B8B RID: 11147 RVA: 0x0008C849 File Offset: 0x0008AA49
		public override int Size
		{
			get
			{
				return 7;
			}
		}

		// Token: 0x06002B8C RID: 11148 RVA: 0x0008C84C File Offset: 0x0008AA4C
		public override void Write(ILittleEndianOutput out1)
		{
			out1.WriteByte((int)(60 + base.PtgClass));
			out1.WriteShort(this.field_1_index_extern_sheet);
			out1.WriteInt(this.unused1);
		}

		// Token: 0x0400144C RID: 5196
		public const byte sid = 60;

		// Token: 0x0400144D RID: 5197
		private int field_1_index_extern_sheet;

		// Token: 0x0400144E RID: 5198
		private int unused1;
	}
}
