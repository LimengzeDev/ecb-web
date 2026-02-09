using System;
using NPOI.OpenXmlFormats.Dml.Chart;
using NPOI.SS.UserModel.Charts;

namespace NPOI.XSSF.UserModel.Charts
{
	// Token: 0x02000024 RID: 36
	public class XSSFCategoryAxis : XSSFChartAxis
	{
		// Token: 0x060001B8 RID: 440 RVA: 0x00009B17 File Offset: 0x00007D17
		public XSSFCategoryAxis(XSSFChart chart, long id, AxisPosition pos) : base(chart)
		{
			this.createAxis(id, pos);
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x00009B28 File Offset: 0x00007D28
		public XSSFCategoryAxis(XSSFChart chart, CT_CatAx ctCatAx) : base(chart)
		{
			this.ctCatAx = ctCatAx;
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060001BA RID: 442 RVA: 0x00009B38 File Offset: 0x00007D38
		public override long Id
		{
			get
			{
				return (long)((ulong)this.ctCatAx.axId.val);
			}
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00009B4B File Offset: 0x00007D4B
		protected override CT_AxPos GetCTAxPos()
		{
			return this.ctCatAx.axPos;
		}

		// Token: 0x060001BC RID: 444 RVA: 0x00009B58 File Offset: 0x00007D58
		protected override CT_NumFmt GetCTNumFmt()
		{
			if (this.ctCatAx.IsSetNumFmt())
			{
				return this.ctCatAx.numFmt;
			}
			return this.ctCatAx.AddNewNumFmt();
		}

		// Token: 0x060001BD RID: 445 RVA: 0x00009B7E File Offset: 0x00007D7E
		protected override CT_Scaling GetCTScaling()
		{
			return this.ctCatAx.scaling;
		}

		// Token: 0x060001BE RID: 446 RVA: 0x00009B8B File Offset: 0x00007D8B
		protected override CT_Crosses GetCTCrosses()
		{
			return this.ctCatAx.crosses;
		}

		// Token: 0x060001BF RID: 447 RVA: 0x00009B98 File Offset: 0x00007D98
		protected override CT_Boolean GetDelete()
		{
			return this.ctCatAx.delete;
		}

		// Token: 0x060001C0 RID: 448 RVA: 0x00009BA5 File Offset: 0x00007DA5
		protected override CT_TickMark GetMajorCTTickMark()
		{
			return this.ctCatAx.majorTickMark;
		}

		// Token: 0x060001C1 RID: 449 RVA: 0x00009BB2 File Offset: 0x00007DB2
		protected override CT_TickMark GetMinorCTTickMark()
		{
			return this.ctCatAx.minorTickMark;
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x00009BBF File Offset: 0x00007DBF
		public override void CrossAxis(IChartAxis axis)
		{
			this.ctCatAx.crossAx.val = (uint)axis.Id;
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x00009BD8 File Offset: 0x00007DD8
		private void createAxis(long id, AxisPosition pos)
		{
			this.ctCatAx = this.chart.GetCTChart().plotArea.AddNewCatAx();
			this.ctCatAx.AddNewAxId().val = (uint)id;
			this.ctCatAx.AddNewAxPos();
			this.ctCatAx.AddNewScaling();
			this.ctCatAx.AddNewCrosses();
			this.ctCatAx.AddNewCrossAx();
			this.ctCatAx.AddNewTickLblPos().val = ST_TickLblPos.nextTo;
			this.ctCatAx.AddNewDelete();
			this.ctCatAx.AddNewMajorTickMark();
			this.ctCatAx.AddNewMinorTickMark();
			base.Position = pos;
			base.Orientation = 1;
			base.Crosses = 0;
			base.IsVisible = true;
			base.MajorTickMark = 1;
			base.MinorTickMark = 0;
		}

		// Token: 0x04000099 RID: 153
		private CT_CatAx ctCatAx;
	}
}
