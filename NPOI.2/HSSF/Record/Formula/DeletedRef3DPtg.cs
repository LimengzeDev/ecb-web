using System;
using NPOI.HSSF.UserModel;
using NPOI.SS.Formula;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x02000304 RID: 772
	public class DeletedRef3DPtg : OperandPtg, WorkbookDependentFormula
	{
		// Token: 0x06001C5F RID: 7263 RVA: 0x00050C0D File Offset: 0x0004EE0D
		public DeletedRef3DPtg(LittleEndianInput in1)
		{
			this.field_1_index_extern_sheet = in1.ReadUShort();
			this.unused1 = in1.ReadInt();
		}

		// Token: 0x06001C60 RID: 7264 RVA: 0x00050C2D File Offset: 0x0004EE2D
		public DeletedRef3DPtg(int externSheetIndex)
		{
			this.field_1_index_extern_sheet = externSheetIndex;
			this.unused1 = 0;
		}

		// Token: 0x06001C61 RID: 7265 RVA: 0x00050C43 File Offset: 0x0004EE43
		public string ToFormulaString(FormulaRenderingWorkbook book)
		{
			return ExternSheetNameResolver.PrependSheetName(book, this.field_1_index_extern_sheet, HSSFErrorConstants.GetText(23));
		}

		// Token: 0x06001C62 RID: 7266 RVA: 0x00050C58 File Offset: 0x0004EE58
		public override string ToFormulaString()
		{
			throw new Exception("3D references need a workbook to determine formula text");
		}

		// Token: 0x17000814 RID: 2068
		// (get) Token: 0x06001C63 RID: 7267 RVA: 0x00050C64 File Offset: 0x0004EE64
		public override byte DefaultOperandClass
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000815 RID: 2069
		// (get) Token: 0x06001C64 RID: 7268 RVA: 0x00050C67 File Offset: 0x0004EE67
		public override int Size
		{
			get
			{
				return 7;
			}
		}

		// Token: 0x06001C65 RID: 7269 RVA: 0x00050C6A File Offset: 0x0004EE6A
		public override void Write(LittleEndianOutput out1)
		{
			out1.WriteByte((int)(60 + base.PtgClass));
			out1.WriteShort(this.field_1_index_extern_sheet);
			out1.WriteInt(this.unused1);
		}

		// Token: 0x06001C66 RID: 7270 RVA: 0x00050C93 File Offset: 0x0004EE93
		public override void WriteBytes(byte[] data, int offset)
		{
			LittleEndian.PutByte(data, offset, (int)(60 + base.PtgClass));
			LittleEndian.PutUShort(data, 1 + offset, this.field_1_index_extern_sheet);
			LittleEndian.PutInt(data, 3 + offset, this.unused1);
		}

		// Token: 0x04000D6B RID: 3435
		public const byte sid = 60;

		// Token: 0x04000D6C RID: 3436
		private int field_1_index_extern_sheet;

		// Token: 0x04000D6D RID: 3437
		private int unused1;
	}
}
