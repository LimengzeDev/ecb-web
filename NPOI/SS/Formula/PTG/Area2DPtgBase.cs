using System;
using System.Text;
using NPOI.SS.Util;
using NPOI.Util;

namespace NPOI.SS.Formula.PTG
{
	// Token: 0x020004D7 RID: 1239
	[Serializable]
	public abstract class Area2DPtgBase : AreaPtgBase
	{
		// Token: 0x06002B12 RID: 11026 RVA: 0x0008B710 File Offset: 0x00089910
		protected Area2DPtgBase(int firstRow, int lastRow, int firstColumn, int lastColumn, bool firstRowRelative, bool lastRowRelative, bool firstColRelative, bool lastColRelative) : base(firstRow, lastRow, firstColumn, lastColumn, firstRowRelative, lastRowRelative, firstColRelative, lastColRelative)
		{
		}

		// Token: 0x06002B13 RID: 11027 RVA: 0x0008B730 File Offset: 0x00089930
		protected Area2DPtgBase(AreaReference ar) : base(ar)
		{
		}

		// Token: 0x06002B14 RID: 11028 RVA: 0x0008B739 File Offset: 0x00089939
		protected Area2DPtgBase(ILittleEndianInput in1)
		{
			base.ReadCoordinates(in1);
		}

		// Token: 0x17000BFD RID: 3069
		// (get) Token: 0x06002B15 RID: 11029
		protected abstract byte Sid { get; }

		// Token: 0x06002B16 RID: 11030 RVA: 0x0008B748 File Offset: 0x00089948
		public override void Write(ILittleEndianOutput out1)
		{
			out1.WriteByte((int)(this.Sid + base.PtgClass));
			base.WriteCoordinates(out1);
		}

		// Token: 0x06002B17 RID: 11031 RVA: 0x0008B764 File Offset: 0x00089964
		public Area2DPtgBase(string arearef) : base(arearef)
		{
		}

		// Token: 0x17000BFE RID: 3070
		// (get) Token: 0x06002B18 RID: 11032 RVA: 0x0008B76D File Offset: 0x0008996D
		public override int Size
		{
			get
			{
				return 9;
			}
		}

		// Token: 0x06002B19 RID: 11033 RVA: 0x0008B771 File Offset: 0x00089971
		public override string ToFormulaString()
		{
			return base.FormatReferenceAsString();
		}

		// Token: 0x06002B1A RID: 11034 RVA: 0x0008B77C File Offset: 0x0008997C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(base.GetType().Name);
			stringBuilder.Append(" [");
			stringBuilder.Append(base.FormatReferenceAsString());
			stringBuilder.Append("]");
			return stringBuilder.ToString();
		}

		// Token: 0x04001411 RID: 5137
		private const int SIZE = 9;
	}
}
