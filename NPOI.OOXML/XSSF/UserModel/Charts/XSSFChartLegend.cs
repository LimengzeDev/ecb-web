using System;
using NPOI.OpenXmlFormats.Dml.Chart;
using NPOI.SS.UserModel.Charts;

namespace NPOI.XSSF.UserModel.Charts
{
	// Token: 0x02000026 RID: 38
	public class XSSFChartLegend : IChartLegend, ManuallyPositionable
	{
		// Token: 0x060001C8 RID: 456 RVA: 0x00009CD0 File Offset: 0x00007ED0
		public XSSFChartLegend(XSSFChart chart)
		{
			CT_Chart ctchart = chart.GetCTChart();
			this.legend = (ctchart.IsSetLegend() ? ctchart.legend : ctchart.AddNewLegend());
			this.SetDefaults();
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x00009D0C File Offset: 0x00007F0C
		private void SetDefaults()
		{
			if (!this.legend.IsSetOverlay())
			{
				this.legend.AddNewOverlay();
			}
			this.legend.overlay.val = 0;
		}

		// Token: 0x060001CA RID: 458 RVA: 0x00009D37 File Offset: 0x00007F37
		internal CT_Legend GetCTLegend()
		{
			return this.legend;
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060001CB RID: 459 RVA: 0x00009D3F File Offset: 0x00007F3F
		// (set) Token: 0x060001CC RID: 460 RVA: 0x00009D61 File Offset: 0x00007F61
		public LegendPosition Position
		{
			get
			{
				if (this.legend.IsSetLegendPos())
				{
					return this.ToLegendPosition(this.legend.legendPos);
				}
				return 2;
			}
			set
			{
				if (!this.legend.IsSetLegendPos())
				{
					this.legend.AddNewLegendPos();
				}
				this.legend.legendPos.val = this.FromLegendPosition(value);
				this.legend.legendPosSpecified = true;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060001CD RID: 461 RVA: 0x00009D9F File Offset: 0x00007F9F
		// (set) Token: 0x060001CE RID: 462 RVA: 0x00009DB7 File Offset: 0x00007FB7
		public bool IsOverlay
		{
			get
			{
				return this.legend.overlay.val != 0;
			}
			set
			{
				this.legend.overlay.val = (value ? 1 : 0);
			}
		}

		// Token: 0x060001CF RID: 463 RVA: 0x00009DD0 File Offset: 0x00007FD0
		public IManualLayout GetManualLayout()
		{
			if (!this.legend.IsSetLayout())
			{
				this.legend.AddNewLayout();
			}
			return new XSSFManualLayout(this.legend.layout);
		}

		// Token: 0x060001D0 RID: 464 RVA: 0x00009DFC File Offset: 0x00007FFC
		private ST_LegendPos FromLegendPosition(LegendPosition position)
		{
			switch (position)
			{
			case 0:
				return ST_LegendPos.b;
			case 1:
				return ST_LegendPos.l;
			case 2:
				return ST_LegendPos.r;
			case 3:
				return ST_LegendPos.t;
			case 4:
				return ST_LegendPos.tr;
			default:
				throw new ArgumentException();
			}
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x00009E38 File Offset: 0x00008038
		private LegendPosition ToLegendPosition(CT_LegendPos ctLegendPos)
		{
			switch (ctLegendPos.val)
			{
			case ST_LegendPos.b:
				return 0;
			case ST_LegendPos.tr:
				return 4;
			case ST_LegendPos.l:
				return 1;
			case ST_LegendPos.r:
				return 2;
			case ST_LegendPos.t:
				return 3;
			default:
				throw new ArgumentException();
			}
		}

		// Token: 0x0400009B RID: 155
		private CT_Legend legend;
	}
}
