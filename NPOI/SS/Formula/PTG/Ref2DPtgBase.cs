using System;
using System.Text;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x02000504 RID: 1284
	[Serializable]
	public abstract class Ref2DPtgBase : RefPtgBase
	{
		// Token: 0x06002C3B RID: 11323 RVA: 0x0008DCC8 File Offset: 0x0008BEC8
		protected Ref2DPtgBase(string cellref) : base(cellref)
		{
		}

		// Token: 0x06002C3C RID: 11324 RVA: 0x0008DCD1 File Offset: 0x0008BED1
		protected Ref2DPtgBase(CellReference cr) : base(cr)
		{
		}

		// Token: 0x06002C3D RID: 11325 RVA: 0x0008DCDA File Offset: 0x0008BEDA
		protected Ref2DPtgBase(int row, int column, bool isRowRelative, bool isColumnRelative)
		{
			base.Row = row;
			base.Column = column;
			base.IsRowRelative = isRowRelative;
			base.IsColRelative = isColumnRelative;
		}

		// Token: 0x06002C3E RID: 11326 RVA: 0x0008DCFF File Offset: 0x0008BEFF
		protected Ref2DPtgBase(ILittleEndianInput in1)
		{
			base.ReadCoordinates(in1);
		}

		// Token: 0x06002C3F RID: 11327 RVA: 0x0008DD0E File Offset: 0x0008BF0E
		public override void Write(ILittleEndianOutput out1)
		{
			out1.WriteByte((int)(this.Sid + base.PtgClass));
			base.WriteCoordinates(out1);
		}

		// Token: 0x06002C40 RID: 11328 RVA: 0x0008DD2A File Offset: 0x0008BF2A
		public override string ToFormulaString()
		{
			return base.FormatReferenceAsString();
		}

		// Token: 0x17000C61 RID: 3169
		// (get) Token: 0x06002C41 RID: 11329
		protected abstract byte Sid { get; }

		// Token: 0x17000C62 RID: 3170
		// (get) Token: 0x06002C42 RID: 11330 RVA: 0x0008DD32 File Offset: 0x0008BF32
		public override int Size
		{
			get
			{
				return 5;
			}
		}

		// Token: 0x06002C43 RID: 11331 RVA: 0x0008DD38 File Offset: 0x0008BF38
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(base.GetType().Name);
			stringBuilder.Append(" [");
			stringBuilder.Append(base.FormatReferenceAsString());
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x040014AB RID: 5291
		private const int SIZE = 5;
	}
}
