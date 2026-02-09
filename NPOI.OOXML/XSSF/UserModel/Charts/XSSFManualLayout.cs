using System;
using NPOI.OpenXmlFormats.Dml.Chart;
using NPOI.SS.UserModel.Charts;

namespace NPOI.XSSF.UserModel.Charts
{
	// Token: 0x0200002A RID: 42
	public class XSSFManualLayout : IManualLayout
	{
		// Token: 0x060001E3 RID: 483 RVA: 0x0000A1FF File Offset: 0x000083FF
		public XSSFManualLayout(CT_Layout ctLayout)
		{
			this.InitLayout(ctLayout);
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x0000A210 File Offset: 0x00008410
		public XSSFManualLayout(XSSFChart chart)
		{
			CT_PlotArea plotArea = chart.GetCTChart().plotArea;
			CT_Layout ctLayout = plotArea.IsSetLayout() ? plotArea.layout : plotArea.AddNewLayout();
			this.InitLayout(ctLayout);
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x0000A24D File Offset: 0x0000844D
		public CT_ManualLayout GetCTManualLayout()
		{
			return this.layout;
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x0000A255 File Offset: 0x00008455
		public void SetWidthRatio(double ratio)
		{
			if (!this.layout.IsSetW())
			{
				this.layout.AddNewW();
			}
			this.layout.w.val = ratio;
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0000A281 File Offset: 0x00008481
		public double GetWidthRatio()
		{
			if (!this.layout.IsSetW())
			{
				return 0.0;
			}
			return this.layout.w.val;
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x0000A2AA File Offset: 0x000084AA
		public void SetHeightRatio(double ratio)
		{
			if (!this.layout.IsSetH())
			{
				this.layout.AddNewH();
			}
			this.layout.h.val = ratio;
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x0000A2D6 File Offset: 0x000084D6
		public double GetHeightRatio()
		{
			if (!this.layout.IsSetH())
			{
				return 0.0;
			}
			return this.layout.h.val;
		}

		// Token: 0x060001EA RID: 490 RVA: 0x0000A2FF File Offset: 0x000084FF
		public LayoutTarget GetTarget()
		{
			if (!this.layout.IsSetLayoutTarget())
			{
				return XSSFManualLayout.defaultLayoutTarget;
			}
			return this.toLayoutTarget(this.layout.layoutTarget);
		}

		// Token: 0x060001EB RID: 491 RVA: 0x0000A325 File Offset: 0x00008525
		public void SetTarget(LayoutTarget target)
		{
			if (!this.layout.IsSetLayoutTarget())
			{
				this.layout.AddNewLayoutTarget();
			}
			this.layout.layoutTarget.val = this.fromLayoutTarget(target);
		}

		// Token: 0x060001EC RID: 492 RVA: 0x0000A357 File Offset: 0x00008557
		public LayoutMode GetXMode()
		{
			if (!this.layout.IsSetXMode())
			{
				return XSSFManualLayout.defaultLayoutMode;
			}
			return this.toLayoutMode(this.layout.xMode);
		}

		// Token: 0x060001ED RID: 493 RVA: 0x0000A37D File Offset: 0x0000857D
		public void SetXMode(LayoutMode mode)
		{
			if (!this.layout.IsSetXMode())
			{
				this.layout.AddNewXMode();
			}
			this.layout.xMode.val = this.fromLayoutMode(mode);
		}

		// Token: 0x060001EE RID: 494 RVA: 0x0000A3AF File Offset: 0x000085AF
		public LayoutMode GetYMode()
		{
			if (!this.layout.IsSetYMode())
			{
				return XSSFManualLayout.defaultLayoutMode;
			}
			return this.toLayoutMode(this.layout.yMode);
		}

		// Token: 0x060001EF RID: 495 RVA: 0x0000A3D5 File Offset: 0x000085D5
		public void SetYMode(LayoutMode mode)
		{
			if (!this.layout.IsSetYMode())
			{
				this.layout.AddNewYMode();
			}
			this.layout.yMode.val = this.fromLayoutMode(mode);
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x0000A407 File Offset: 0x00008607
		public double GetX()
		{
			if (!this.layout.IsSetX())
			{
				return 0.0;
			}
			return this.layout.x.val;
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x0000A430 File Offset: 0x00008630
		public void SetX(double x)
		{
			if (!this.layout.IsSetX())
			{
				this.layout.AddNewX();
			}
			this.layout.x.val = x;
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x0000A45C File Offset: 0x0000865C
		public double GetY()
		{
			if (!this.layout.IsSetY())
			{
				return 0.0;
			}
			return this.layout.y.val;
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x0000A485 File Offset: 0x00008685
		public void SetY(double y)
		{
			if (!this.layout.IsSetY())
			{
				this.layout.AddNewY();
			}
			this.layout.y.val = y;
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0000A4B1 File Offset: 0x000086B1
		public LayoutMode GetWidthMode()
		{
			if (!this.layout.IsSetWMode())
			{
				return XSSFManualLayout.defaultLayoutMode;
			}
			return this.toLayoutMode(this.layout.wMode);
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x0000A4D7 File Offset: 0x000086D7
		public void SetWidthMode(LayoutMode mode)
		{
			if (!this.layout.IsSetWMode())
			{
				this.layout.AddNewWMode();
			}
			this.layout.wMode.val = this.fromLayoutMode(mode);
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x0000A509 File Offset: 0x00008709
		public LayoutMode GetHeightMode()
		{
			if (!this.layout.IsSetHMode())
			{
				return XSSFManualLayout.defaultLayoutMode;
			}
			return this.toLayoutMode(this.layout.hMode);
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x0000A52F File Offset: 0x0000872F
		public void SetHeightMode(LayoutMode mode)
		{
			if (!this.layout.IsSetHMode())
			{
				this.layout.AddNewHMode();
			}
			this.layout.hMode.val = this.fromLayoutMode(mode);
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x0000A561 File Offset: 0x00008761
		private void InitLayout(CT_Layout ctLayout)
		{
			if (ctLayout.IsSetManualLayout())
			{
				this.layout = ctLayout.manualLayout;
				return;
			}
			this.layout = ctLayout.AddNewManualLayout();
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x0000A584 File Offset: 0x00008784
		private ST_LayoutMode fromLayoutMode(LayoutMode mode)
		{
			switch (mode)
			{
			case 0:
				return ST_LayoutMode.edge;
			case 1:
				return ST_LayoutMode.factor;
			default:
				throw new ArgumentException();
			}
		}

		// Token: 0x060001FA RID: 506 RVA: 0x0000A5AC File Offset: 0x000087AC
		private LayoutMode toLayoutMode(CT_LayoutMode ctLayoutMode)
		{
			switch (ctLayoutMode.val)
			{
			case ST_LayoutMode.edge:
				return 0;
			case ST_LayoutMode.factor:
				return 1;
			default:
				throw new ArgumentException();
			}
		}

		// Token: 0x060001FB RID: 507 RVA: 0x0000A5DC File Offset: 0x000087DC
		private ST_LayoutTarget fromLayoutTarget(LayoutTarget target)
		{
			switch (target)
			{
			case 0:
				return ST_LayoutTarget.inner;
			case 1:
				return ST_LayoutTarget.outer;
			default:
				throw new ArgumentException();
			}
		}

		// Token: 0x060001FC RID: 508 RVA: 0x0000A604 File Offset: 0x00008804
		private LayoutTarget toLayoutTarget(CT_LayoutTarget ctLayoutTarget)
		{
			switch (ctLayoutTarget.val)
			{
			case ST_LayoutTarget.inner:
				return 0;
			case ST_LayoutTarget.outer:
				return 1;
			default:
				throw new ArgumentException();
			}
		}

		// Token: 0x040000A1 RID: 161
		private CT_ManualLayout layout;

		// Token: 0x040000A2 RID: 162
		private static LayoutMode defaultLayoutMode;

		// Token: 0x040000A3 RID: 163
		private static LayoutTarget defaultLayoutTarget;
	}
}
