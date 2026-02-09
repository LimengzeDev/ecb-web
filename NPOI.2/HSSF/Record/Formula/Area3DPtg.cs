using System;
using System.Text;
using NPOI.SS.Formula;
using NPOI.SS.Util;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x02000368 RID: 872
	[Serializable]
	public class Area3DPtg : AreaPtgBase, WorkbookDependentFormula, ExternSheetReferenceToken
	{
		// Token: 0x06002040 RID: 8256 RVA: 0x0005DA14 File Offset: 0x0005BC14
		public Area3DPtg(string arearef, int externIdx) : base(arearef)
		{
			this.ExternSheetIndex = externIdx;
		}

		// Token: 0x06002041 RID: 8257 RVA: 0x0005DA44 File Offset: 0x0005BC44
		public Area3DPtg(AreaReference arearef, int externIdx) : base(arearef)
		{
			this.ExternSheetIndex = externIdx;
		}

		// Token: 0x06002042 RID: 8258 RVA: 0x0005DA74 File Offset: 0x0005BC74
		public Area3DPtg(LittleEndianInput in1)
		{
			this.field_1_index_extern_sheet = (int)in1.ReadShort();
			base.ReadCoordinates(in1);
		}

		// Token: 0x06002043 RID: 8259 RVA: 0x0005DAB0 File Offset: 0x0005BCB0
		public Area3DPtg(int firstRow, int lastRow, int firstColumn, int lastColumn, bool firstRowRelative, bool lastRowRelative, bool firstColRelative, bool lastColRelative, int externalSheetIndex) : base(firstRow, lastRow, firstColumn, lastColumn, firstRowRelative, lastRowRelative, firstColRelative, lastColRelative)
		{
			this.ExternSheetIndex = externalSheetIndex;
		}

		// Token: 0x06002044 RID: 8260 RVA: 0x0005DAF8 File Offset: 0x0005BCF8
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(base.GetType().Name);
			stringBuilder.Append(" [");
			stringBuilder.Append("sheetIx=").Append(this.ExternSheetIndex);
			stringBuilder.Append(" ! ");
			stringBuilder.Append(base.FormatReferenceAsString());
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x06002045 RID: 8261 RVA: 0x0005DB6B File Offset: 0x0005BD6B
		public override void Write(LittleEndianOutput out1)
		{
			out1.WriteByte((int)(59 + base.PtgClass));
			out1.WriteShort(this.field_1_index_extern_sheet);
			base.WriteCoordinates(out1);
		}

		// Token: 0x06002046 RID: 8262 RVA: 0x0005DB8F File Offset: 0x0005BD8F
		public override void WriteBytes(byte[] array, int offset)
		{
			array[offset] = 59 + base.PtgClass;
			LittleEndian.PutUShort(array, 1 + offset, this.ExternSheetIndex);
			base.WriteCoordinates(array, offset + 3);
		}

		// Token: 0x1700092D RID: 2349
		// (get) Token: 0x06002047 RID: 8263 RVA: 0x0005DBB7 File Offset: 0x0005BDB7
		public override int Size
		{
			get
			{
				return Area3DPtg.SIZE;
			}
		}

		// Token: 0x1700092E RID: 2350
		// (get) Token: 0x06002048 RID: 8264 RVA: 0x0005DBBE File Offset: 0x0005BDBE
		// (set) Token: 0x06002049 RID: 8265 RVA: 0x0005DBC6 File Offset: 0x0005BDC6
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

		// Token: 0x0600204A RID: 8266 RVA: 0x0005DBD0 File Offset: 0x0005BDD0
		public void SetArea(string ref1)
		{
			AreaReference areaReference = new AreaReference(ref1);
			CellReference firstCell = areaReference.FirstCell;
			CellReference lastCell = areaReference.LastCell;
			this.FirstRow = (int)((short)firstCell.Row);
			this.FirstColumn = (int)firstCell.Col;
			this.LastRow = (int)((short)lastCell.Row);
			this.LastColumn = (int)lastCell.Col;
			this.IsFirstColRelative = !firstCell.IsColAbsolute;
			this.IsLastColRelative = !lastCell.IsColAbsolute;
			this.IsFirstRowRelative = !firstCell.IsRowAbsolute;
			this.IsLastRowRelative = !lastCell.IsRowAbsolute;
		}

		// Token: 0x0600204B RID: 8267 RVA: 0x0005DC60 File Offset: 0x0005BE60
		public override string ToFormulaString()
		{
			throw new NotImplementedException("3D references need a workbook to determine formula text");
		}

		// Token: 0x0600204C RID: 8268 RVA: 0x0005DC6C File Offset: 0x0005BE6C
		public string ToFormulaString(FormulaRenderingWorkbook book)
		{
			return ExternSheetNameResolver.PrependSheetName(book, this.field_1_index_extern_sheet, base.FormatReferenceAsString());
		}

		// Token: 0x1700092F RID: 2351
		// (get) Token: 0x0600204D RID: 8269 RVA: 0x0005DC80 File Offset: 0x0005BE80
		public override byte DefaultOperandClass
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x04000F83 RID: 3971
		public const byte sid = 59;

		// Token: 0x04000F84 RID: 3972
		private static int SIZE = 11;

		// Token: 0x04000F85 RID: 3973
		private int field_1_index_extern_sheet;

		// Token: 0x04000F86 RID: 3974
		private BitField rowRelative = BitFieldFactory.GetInstance(32768);

		// Token: 0x04000F87 RID: 3975
		private BitField colRelative = BitFieldFactory.GetInstance(16384);
	}
}
