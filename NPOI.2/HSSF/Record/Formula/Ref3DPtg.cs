using System;
using System.Text;
using NPOI.SS.Formula;
using NPOI.SS.Util;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x02000253 RID: 595
	public class Ref3DPtg : RefPtgBase, WorkbookDependentFormula, ExternSheetReferenceToken
	{
		// Token: 0x06001609 RID: 5641 RVA: 0x0003BE04 File Offset: 0x0003A004
		public Ref3DPtg()
		{
		}

		// Token: 0x0600160A RID: 5642 RVA: 0x0003BE2C File Offset: 0x0003A02C
		public Ref3DPtg(LittleEndianInput in1)
		{
			this.field_1_index_extern_sheet = (int)in1.ReadShort();
			base.ReadCoordinates(in1);
		}

		// Token: 0x0600160B RID: 5643 RVA: 0x0003BE68 File Offset: 0x0003A068
		public Ref3DPtg(string cellref, int externIdx)
		{
			CellReference cellReference = new CellReference(cellref);
			base.Row = cellReference.Row;
			base.Column = (int)cellReference.Col;
			base.IsColRelative = !cellReference.IsColAbsolute;
			base.IsRowRelative = !cellReference.IsRowAbsolute;
			this.ExternSheetIndex = externIdx;
		}

		// Token: 0x0600160C RID: 5644 RVA: 0x0003BEDF File Offset: 0x0003A0DF
		public Ref3DPtg(CellReference cr, int externIdx) : base(cr)
		{
			this.ExternSheetIndex = externIdx;
		}

		// Token: 0x0600160D RID: 5645 RVA: 0x0003BF10 File Offset: 0x0003A110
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

		// Token: 0x0600160E RID: 5646 RVA: 0x0003BFA7 File Offset: 0x0003A1A7
		public override void Write(LittleEndianOutput out1)
		{
			out1.WriteByte((int)(58 + base.PtgClass));
			out1.WriteShort(this.ExternSheetIndex);
			base.WriteCoordinates(out1);
		}

		// Token: 0x0600160F RID: 5647 RVA: 0x0003BFCB File Offset: 0x0003A1CB
		public override void WriteBytes(byte[] array, int offset)
		{
			LittleEndian.PutByte(array, offset, (int)(58 + base.PtgClass));
			LittleEndian.PutUShort(array, 1 + offset, this.ExternSheetIndex);
			base.WriteCoordinates(array, offset + 3);
		}

		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x06001610 RID: 5648 RVA: 0x0003BFF6 File Offset: 0x0003A1F6
		public override int Size
		{
			get
			{
				return Ref3DPtg.SIZE;
			}
		}

		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x06001611 RID: 5649 RVA: 0x0003BFFD File Offset: 0x0003A1FD
		// (set) Token: 0x06001612 RID: 5650 RVA: 0x0003C005 File Offset: 0x0003A205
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

		// Token: 0x06001613 RID: 5651 RVA: 0x0003C00E File Offset: 0x0003A20E
		public string ToFormulaString(FormulaRenderingWorkbook book)
		{
			return ExternSheetNameResolver.PrependSheetName(book, this.field_1_index_extern_sheet, base.FormatReferenceAsString());
		}

		// Token: 0x06001614 RID: 5652 RVA: 0x0003C022 File Offset: 0x0003A222
		public override string ToFormulaString()
		{
			throw new NotImplementedException("3D references need a workbook to determine formula text");
		}

		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x06001615 RID: 5653 RVA: 0x0003C02E File Offset: 0x0003A22E
		public override byte DefaultOperandClass
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x040009CD RID: 2509
		public const byte sid = 58;

		// Token: 0x040009CE RID: 2510
		private static int SIZE = 7;

		// Token: 0x040009CF RID: 2511
		private int field_1_index_extern_sheet;

		// Token: 0x040009D0 RID: 2512
		private BitField rowRelative = BitFieldFactory.GetInstance(32768);

		// Token: 0x040009D1 RID: 2513
		private BitField colRelative = BitFieldFactory.GetInstance(16384);
	}
}
