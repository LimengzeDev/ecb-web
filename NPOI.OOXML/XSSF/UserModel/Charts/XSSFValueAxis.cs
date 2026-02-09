using System;
using NPOI.OpenXmlFormats.Dml.Chart;
using NPOI.SS.UserModel.Charts;

namespace NPOI.XSSF.UserModel.Charts
{
	// Token: 0x0200002D RID: 45
	public class XSSFValueAxis : XSSFChartAxis, IValueAxis, IChartAxis
	{
		// Token: 0x06000208 RID: 520 RVA: 0x0000A820 File Offset: 0x00008A20
		public XSSFValueAxis(XSSFChart chart, long id, AxisPosition pos) : base(chart)
		{
			this.CreateAxis(id, pos);
		}

		// Token: 0x06000209 RID: 521 RVA: 0x0000A831 File Offset: 0x00008A31
		public XSSFValueAxis(XSSFChart chart, CT_ValAx ctValAx) : base(chart)
		{
			this.ctValAx = ctValAx;
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x0600020A RID: 522 RVA: 0x0000A841 File Offset: 0x00008A41
		public override long Id
		{
			get
			{
				return (long)((ulong)this.ctValAx.axId.val);
			}
		}

		// Token: 0x0600020B RID: 523 RVA: 0x0000A854 File Offset: 0x00008A54
		public void SetCrossBetween(AxisCrossBetween crossBetween)
		{
			this.ctValAx.crossBetween.val = XSSFValueAxis.fromCrossBetween(crossBetween);
		}

		// Token: 0x0600020C RID: 524 RVA: 0x0000A86C File Offset: 0x00008A6C
		public AxisCrossBetween GetCrossBetween()
		{
			return XSSFValueAxis.ToCrossBetween(this.ctValAx.crossBetween.val);
		}

		// Token: 0x0600020D RID: 525 RVA: 0x0000A883 File Offset: 0x00008A83
		protected override CT_Boolean GetDelete()
		{
			return this.ctValAx.delete;
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0000A890 File Offset: 0x00008A90
		protected override CT_TickMark GetMajorCTTickMark()
		{
			return this.ctValAx.majorTickMark;
		}

		// Token: 0x0600020F RID: 527 RVA: 0x0000A89D File Offset: 0x00008A9D
		protected override CT_TickMark GetMinorCTTickMark()
		{
			return this.ctValAx.minorTickMark;
		}

		// Token: 0x06000210 RID: 528 RVA: 0x0000A8AA File Offset: 0x00008AAA
		protected override CT_AxPos GetCTAxPos()
		{
			return this.ctValAx.axPos;
		}

		// Token: 0x06000211 RID: 529 RVA: 0x0000A8B7 File Offset: 0x00008AB7
		protected override CT_NumFmt GetCTNumFmt()
		{
			if (this.ctValAx.IsSetNumFmt())
			{
				return this.ctValAx.numFmt;
			}
			return this.ctValAx.AddNewNumFmt();
		}

		// Token: 0x06000212 RID: 530 RVA: 0x0000A8DD File Offset: 0x00008ADD
		protected override CT_Scaling GetCTScaling()
		{
			return this.ctValAx.scaling;
		}

		// Token: 0x06000213 RID: 531 RVA: 0x0000A8EA File Offset: 0x00008AEA
		protected override CT_Crosses GetCTCrosses()
		{
			return this.ctValAx.crosses;
		}

		// Token: 0x06000214 RID: 532 RVA: 0x0000A8F7 File Offset: 0x00008AF7
		public override void CrossAxis(IChartAxis axis)
		{
			this.ctValAx.crossAx.val = (uint)axis.Id;
		}

		// Token: 0x06000215 RID: 533 RVA: 0x0000A910 File Offset: 0x00008B10
		private void CreateAxis(long id, AxisPosition pos)
		{
			this.ctValAx = this.chart.GetCTChart().plotArea.AddNewValAx();
			this.ctValAx.AddNewAxId().val = (uint)id;
			this.ctValAx.AddNewAxPos();
			this.ctValAx.AddNewScaling();
			this.ctValAx.AddNewCrossBetween();
			this.ctValAx.AddNewCrosses();
			this.ctValAx.AddNewCrossAx();
			this.ctValAx.AddNewTickLblPos().val = ST_TickLblPos.nextTo;
			this.ctValAx.AddNewDelete();
			this.ctValAx.AddNewMajorTickMark();
			this.ctValAx.AddNewMinorTickMark();
			base.Position = pos;
			base.Orientation = 1;
			this.SetCrossBetween(1);
			base.Crosses = 0;
			base.IsVisible = true;
			base.MajorTickMark = 1;
			base.MinorTickMark = 0;
		}

		// Token: 0x06000216 RID: 534 RVA: 0x0000A9EC File Offset: 0x00008BEC
		private static ST_CrossBetween fromCrossBetween(AxisCrossBetween crossBetween)
		{
			switch (crossBetween)
			{
			case 0:
				return ST_CrossBetween.between;
			case 1:
				return ST_CrossBetween.midCat;
			default:
				throw new ArgumentException();
			}
		}

		// Token: 0x06000217 RID: 535 RVA: 0x0000AA14 File Offset: 0x00008C14
		private static AxisCrossBetween ToCrossBetween(ST_CrossBetween ctCrossBetween)
		{
			switch (ctCrossBetween)
			{
			case ST_CrossBetween.between:
				return 0;
			case ST_CrossBetween.midCat:
				return 1;
			default:
				throw new ArgumentException();
			}
		}

		// Token: 0x040000AA RID: 170
		private CT_ValAx ctValAx;
	}
}
