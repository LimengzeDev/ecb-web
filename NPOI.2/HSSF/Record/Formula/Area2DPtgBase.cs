using System;
using System.Text;
using NPOI.SS.Util;
using NPOI.Util;
using NPOI.Util.IO;

namespace NPOI.HSSF.Record.Formula
{
	// Token: 0x0200003B RID: 59
	public abstract class Area2DPtgBase : AreaPtgBase
	{
		// Token: 0x060001BD RID: 445 RVA: 0x000052B0 File Offset: 0x000034B0
		protected Area2DPtgBase(int firstRow, int lastRow, int firstColumn, int lastColumn, bool firstRowRelative, bool lastRowRelative, bool firstColRelative, bool lastColRelative) : base(firstRow, lastRow, firstColumn, lastColumn, firstRowRelative, lastRowRelative, firstColRelative, lastColRelative)
		{
		}

		// Token: 0x060001BE RID: 446 RVA: 0x000052D0 File Offset: 0x000034D0
		protected Area2DPtgBase(AreaReference ar) : base(ar)
		{
		}

		// Token: 0x060001BF RID: 447 RVA: 0x000052D9 File Offset: 0x000034D9
		protected Area2DPtgBase(LittleEndianInput in1)
		{
			base.ReadCoordinates(in1);
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060001C0 RID: 448
		protected abstract byte Sid { get; }

		// Token: 0x060001C1 RID: 449 RVA: 0x000052E8 File Offset: 0x000034E8
		public override void Write(LittleEndianOutput out1)
		{
			out1.WriteByte((int)(this.Sid + base.PtgClass));
			base.WriteCoordinates(out1);
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00005304 File Offset: 0x00003504
		public override void WriteBytes(byte[] array, int offset)
		{
			LittleEndian.PutByte(array, offset, (int)(this.Sid + base.PtgClass));
			base.WriteCoordinates(array, offset + 1);
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00005324 File Offset: 0x00003524
		public Area2DPtgBase(string arearef) : base(arearef)
		{
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060001C4 RID: 452 RVA: 0x0000532D File Offset: 0x0000352D
		public override int Size
		{
			get
			{
				return Area2DPtgBase.SIZE;
			}
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x00005334 File Offset: 0x00003534
		public override string ToFormulaString()
		{
			return base.FormatReferenceAsString();
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0000533C File Offset: 0x0000353C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(base.GetType().Name);
			stringBuilder.Append(" [");
			stringBuilder.Append(base.FormatReferenceAsString());
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x040000D9 RID: 217
		private static int SIZE = 9;
	}
}
