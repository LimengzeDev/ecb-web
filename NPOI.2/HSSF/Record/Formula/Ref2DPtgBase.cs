using System;
using System.Text;
using NPOI.SS.Util;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x020000C1 RID: 193
	[Serializable]
	public abstract class Ref2DPtgBase : RefPtgBase
	{
		// Token: 0x06000677 RID: 1655 RVA: 0x0000EBB3 File Offset: 0x0000CDB3
		protected Ref2DPtgBase(string cellref) : base(cellref)
		{
		}

		// Token: 0x06000678 RID: 1656 RVA: 0x0000EBBC File Offset: 0x0000CDBC
		protected Ref2DPtgBase(CellReference cr) : base(cr)
		{
		}

		// Token: 0x06000679 RID: 1657 RVA: 0x0000EBC5 File Offset: 0x0000CDC5
		protected Ref2DPtgBase(int row, int column, bool isRowRelative, bool isColumnRelative)
		{
			base.Row = row;
			base.Column = column;
			base.IsRowRelative = isRowRelative;
			base.IsColRelative = isColumnRelative;
		}

		// Token: 0x0600067A RID: 1658 RVA: 0x0000EBEA File Offset: 0x0000CDEA
		protected Ref2DPtgBase(LittleEndianInput in1)
		{
			base.ReadCoordinates(in1);
		}

		// Token: 0x0600067B RID: 1659 RVA: 0x0000EBF9 File Offset: 0x0000CDF9
		public override void Write(LittleEndianOutput out1)
		{
			out1.WriteByte((int)(this.Sid + base.PtgClass));
			base.WriteCoordinates(out1);
		}

		// Token: 0x0600067C RID: 1660 RVA: 0x0000EC15 File Offset: 0x0000CE15
		public override void WriteBytes(byte[] array, int offset)
		{
			LittleEndian.PutByte(array, offset, (int)(this.Sid + base.PtgClass));
			base.WriteCoordinates(array, offset + 1);
		}

		// Token: 0x0600067D RID: 1661 RVA: 0x0000EC35 File Offset: 0x0000CE35
		public override string ToFormulaString()
		{
			return base.FormatReferenceAsString();
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x0600067E RID: 1662
		protected abstract byte Sid { get; }

		// Token: 0x1700023C RID: 572
		// (get) Token: 0x0600067F RID: 1663 RVA: 0x0000EC3D File Offset: 0x0000CE3D
		public override int Size
		{
			get
			{
				return Ref2DPtgBase.SIZE;
			}
		}

		// Token: 0x06000680 RID: 1664 RVA: 0x0000EC44 File Offset: 0x0000CE44
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(base.GetType().Name);
			stringBuilder.Append(" [");
			stringBuilder.Append(base.FormatReferenceAsString());
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x040002D2 RID: 722
		private static int SIZE = 5;
	}
}
