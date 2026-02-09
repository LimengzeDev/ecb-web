using System;
using System.Text;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020004D9 RID: 1241
	[Serializable]
	public class Area3DPtg : AreaPtgBase, WorkbookDependentFormula, IExternSheetReferenceToken
	{
		// Token: 0x06002B1C RID: 11036 RVA: 0x0008B7CC File Offset: 0x000899CC
		public Area3DPtg(string arearef, int externIdx) : base(arearef)
		{
			this.ExternSheetIndex = externIdx;
		}

		// Token: 0x06002B1D RID: 11037 RVA: 0x0008B7FC File Offset: 0x000899FC
		public Area3DPtg(AreaReference arearef, int externIdx) : base(arearef)
		{
			this.ExternSheetIndex = externIdx;
		}

		// Token: 0x06002B1E RID: 11038 RVA: 0x0008B82C File Offset: 0x00089A2C
		public Area3DPtg(ILittleEndianInput in1)
		{
			this.field_1_index_extern_sheet = (int)in1.ReadShort();
			base.ReadCoordinates(in1);
		}

		// Token: 0x06002B1F RID: 11039 RVA: 0x0008B868 File Offset: 0x00089A68
		public Area3DPtg(int firstRow, int lastRow, int firstColumn, int lastColumn, bool firstRowRelative, bool lastRowRelative, bool firstColRelative, bool lastColRelative, int externalSheetIndex) : base(firstRow, lastRow, firstColumn, lastColumn, firstRowRelative, lastRowRelative, firstColRelative, lastColRelative)
		{
			this.ExternSheetIndex = externalSheetIndex;
		}

		// Token: 0x06002B20 RID: 11040 RVA: 0x0008B8B0 File Offset: 0x00089AB0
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

		// Token: 0x06002B21 RID: 11041 RVA: 0x0008B923 File Offset: 0x00089B23
		public override void Write(ILittleEndianOutput out1)
		{
			out1.WriteByte((int)(59 + base.PtgClass));
			out1.WriteShort(this.field_1_index_extern_sheet);
			base.WriteCoordinates(out1);
		}

		// Token: 0x17000BFF RID: 3071
		// (get) Token: 0x06002B22 RID: 11042 RVA: 0x0008B947 File Offset: 0x00089B47
		public override int Size
		{
			get
			{
				return 11;
			}
		}

		// Token: 0x17000C00 RID: 3072
		// (get) Token: 0x06002B23 RID: 11043 RVA: 0x0008B94B File Offset: 0x00089B4B
		// (set) Token: 0x06002B24 RID: 11044 RVA: 0x0008B953 File Offset: 0x00089B53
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

		// Token: 0x06002B25 RID: 11045 RVA: 0x0008B95C File Offset: 0x00089B5C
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

		// Token: 0x06002B26 RID: 11046 RVA: 0x0008B9EC File Offset: 0x00089BEC
		public override string ToFormulaString()
		{
			throw new NotImplementedException("3D references need a workbook to determine formula text");
		}

		// Token: 0x06002B27 RID: 11047 RVA: 0x0008B9F8 File Offset: 0x00089BF8
		public string ToFormulaString(IFormulaRenderingWorkbook book)
		{
			return ExternSheetNameResolver.PrependSheetName(book, this.field_1_index_extern_sheet, base.FormatReferenceAsString());
		}

		// Token: 0x17000C01 RID: 3073
		// (get) Token: 0x06002B28 RID: 11048 RVA: 0x0008BA0C File Offset: 0x00089C0C
		public override byte DefaultOperandClass
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x04001412 RID: 5138
		public const byte sid = 59;

		// Token: 0x04001413 RID: 5139
		private const int SIZE = 11;

		// Token: 0x04001414 RID: 5140
		private int field_1_index_extern_sheet;

		// Token: 0x04001415 RID: 5141
		private BitField rowRelative = BitFieldFactory.GetInstance(32768);

		// Token: 0x04001416 RID: 5142
		private BitField colRelative = BitFieldFactory.GetInstance(16384);
	}
}
