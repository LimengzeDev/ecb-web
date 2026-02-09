using System;
using System.Text;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x02000505 RID: 1285
	public class Ref3DPtg : RefPtgBase, WorkbookDependentFormula, IExternSheetReferenceToken
	{
		// Token: 0x06002C44 RID: 11332 RVA: 0x0008DD88 File Offset: 0x0008BF88
		public Ref3DPtg()
		{
		}

		// Token: 0x06002C45 RID: 11333 RVA: 0x0008DDB0 File Offset: 0x0008BFB0
		public Ref3DPtg(ILittleEndianInput in1)
		{
			this.field_1_index_extern_sheet = (int)in1.ReadShort();
			base.ReadCoordinates(in1);
		}

		// Token: 0x06002C46 RID: 11334 RVA: 0x0008DDEC File Offset: 0x0008BFEC
		public Ref3DPtg(string cellref, int externIdx)
		{
			CellReference cellReference = new CellReference(cellref);
			base.Row = cellReference.Row;
			base.Column = (int)cellReference.Col;
			base.IsColRelative = !cellReference.IsColAbsolute;
			base.IsRowRelative = !cellReference.IsRowAbsolute;
			this.ExternSheetIndex = externIdx;
		}

		// Token: 0x06002C47 RID: 11335 RVA: 0x0008DE63 File Offset: 0x0008C063
		public Ref3DPtg(CellReference cr, int externIdx) : base(cr)
		{
			this.ExternSheetIndex = externIdx;
		}

		// Token: 0x06002C48 RID: 11336 RVA: 0x0008DE94 File Offset: 0x0008C094
		public override string ToString()
		{
			CellReference cellReference = new CellReference(base.Row, base.Column, !base.IsRowRelative, !base.IsColRelative);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(base.GetType().Name);
			stringBuilder.Append(" [");
			stringBuilder.Append("sheetIx=").Append(this.ExternSheetIndex);
			stringBuilder.Append(" ! ");
			stringBuilder.Append(cellReference.FormatAsString());
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x06002C49 RID: 11337 RVA: 0x0008DF2B File Offset: 0x0008C12B
		public override void Write(ILittleEndianOutput out1)
		{
			out1.WriteByte((int)(58 + base.PtgClass));
			out1.WriteShort(this.ExternSheetIndex);
			base.WriteCoordinates(out1);
		}

		// Token: 0x17000C63 RID: 3171
		// (get) Token: 0x06002C4A RID: 11338 RVA: 0x0008DF4F File Offset: 0x0008C14F
		public override int Size
		{
			get
			{
				return 7;
			}
		}

		// Token: 0x17000C64 RID: 3172
		// (get) Token: 0x06002C4B RID: 11339 RVA: 0x0008DF52 File Offset: 0x0008C152
		// (set) Token: 0x06002C4C RID: 11340 RVA: 0x0008DF5A File Offset: 0x0008C15A
		public int ExternSheetIndex
		{
			get
			{
				return this.field_1_index_extern_sheet;
			}
			set
			{
				this.field_1_index_extern_sheet = value;
			}
		}

		// Token: 0x06002C4D RID: 11341 RVA: 0x0008DF63 File Offset: 0x0008C163
		public string ToFormulaString(IFormulaRenderingWorkbook book)
		{
			return ExternSheetNameResolver.PrependSheetName(book, this.field_1_index_extern_sheet, base.FormatReferenceAsString());
		}

		// Token: 0x06002C4E RID: 11342 RVA: 0x0008DF77 File Offset: 0x0008C177
		public override string ToFormulaString()
		{
			throw new NotImplementedException("3D references need a workbook to determine formula text");
		}

		// Token: 0x17000C65 RID: 3173
		// (get) Token: 0x06002C4F RID: 11343 RVA: 0x0008DF83 File Offset: 0x0008C183
		public override byte DefaultOperandClass
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x040014AC RID: 5292
		public const byte sid = 58;

		// Token: 0x040014AD RID: 5293
		private const int SIZE = 7;

		// Token: 0x040014AE RID: 5294
		private int field_1_index_extern_sheet;

		// Token: 0x040014AF RID: 5295
		private BitField rowRelative = BitFieldFactory.GetInstance(32768);

		// Token: 0x040014B0 RID: 5296
		private BitField colRelative = BitFieldFactory.GetInstance(16384);
	}
}
