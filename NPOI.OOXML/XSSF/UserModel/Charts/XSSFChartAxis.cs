using System;
using NPOI.OpenXmlFormats.Dml.Chart;
using NPOI.SS.UserModel.Charts;

namespace NPOI.XSSF.UserModel.Charts
{
	// Token: 0x02000023 RID: 35
	public abstract class XSSFChartAxis : IChartAxis
	{
		// Token: 0x0600018E RID: 398 RVA: 0x000096A2 File Offset: 0x000078A2
		protected XSSFChartAxis(XSSFChart chart)
		{
			this.chart = chart;
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x0600018F RID: 399
		public abstract long Id { get; }

		// Token: 0x06000190 RID: 400
		public abstract void CrossAxis(IChartAxis axis);

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x06000191 RID: 401 RVA: 0x000096B1 File Offset: 0x000078B1
		// (set) Token: 0x06000192 RID: 402 RVA: 0x000096BE File Offset: 0x000078BE
		public AxisPosition Position
		{
			get
			{
				return XSSFChartAxis.toAxisPosition(this.GetCTAxPos());
			}
			set
			{
				this.GetCTAxPos().val = XSSFChartAxis.fromAxisPosition(value);
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x06000193 RID: 403 RVA: 0x000096D1 File Offset: 0x000078D1
		// (set) Token: 0x06000194 RID: 404 RVA: 0x000096DE File Offset: 0x000078DE
		public string NumberFormat
		{
			get
			{
				return this.GetCTNumFmt().formatCode;
			}
			set
			{
				this.GetCTNumFmt().formatCode = value;
				this.GetCTNumFmt().sourceLinked = true;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x06000195 RID: 405 RVA: 0x000096F8 File Offset: 0x000078F8
		public bool IsSetLogBase
		{
			get
			{
				return this.GetCTScaling().IsSetLogBase();
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000196 RID: 406 RVA: 0x00009708 File Offset: 0x00007908
		// (set) Token: 0x06000197 RID: 407 RVA: 0x00009734 File Offset: 0x00007934
		public double LogBase
		{
			get
			{
				CT_LogBase logBase = this.GetCTScaling().logBase;
				if (logBase != null)
				{
					return logBase.val;
				}
				return 0.0;
			}
			set
			{
				if (value < XSSFChartAxis.Min_LOG_BASE || XSSFChartAxis.Max_LOG_BASE < value)
				{
					throw new ArgumentException("Axis log base must be between 2 and 1000 (inclusive), got: " + value);
				}
				CT_Scaling ctscaling = this.GetCTScaling();
				if (ctscaling.IsSetLogBase())
				{
					ctscaling.logBase.val = value;
					return;
				}
				ctscaling.AddNewLogBase().val = value;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000198 RID: 408 RVA: 0x0000978F File Offset: 0x0000798F
		public bool IsSetMinimum
		{
			get
			{
				return this.GetCTScaling().IsSetMin();
			}
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000199 RID: 409 RVA: 0x0000979C File Offset: 0x0000799C
		// (set) Token: 0x0600019A RID: 410 RVA: 0x000097D0 File Offset: 0x000079D0
		public double Minimum
		{
			get
			{
				CT_Scaling ctscaling = this.GetCTScaling();
				if (ctscaling.IsSetMin())
				{
					return ctscaling.min.val;
				}
				return 0.0;
			}
			set
			{
				CT_Scaling ctscaling = this.GetCTScaling();
				if (ctscaling.IsSetMin())
				{
					ctscaling.min.val = value;
					return;
				}
				ctscaling.AddNewMin().val = value;
			}
		}

		// Token: 0x1700005A RID: 90
		// (get) Token: 0x0600019B RID: 411 RVA: 0x00009805 File Offset: 0x00007A05
		public bool IsSetMaximum
		{
			get
			{
				return this.GetCTScaling().IsSetMax();
			}
		}

		// Token: 0x1700005B RID: 91
		// (get) Token: 0x0600019C RID: 412 RVA: 0x00009814 File Offset: 0x00007A14
		// (set) Token: 0x0600019D RID: 413 RVA: 0x00009848 File Offset: 0x00007A48
		public double Maximum
		{
			get
			{
				CT_Scaling ctscaling = this.GetCTScaling();
				if (ctscaling.IsSetMax())
				{
					return ctscaling.max.val;
				}
				return 0.0;
			}
			set
			{
				CT_Scaling ctscaling = this.GetCTScaling();
				if (ctscaling.IsSetMax())
				{
					ctscaling.max.val = value;
					return;
				}
				ctscaling.AddNewMax().val = value;
			}
		}

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x0600019E RID: 414 RVA: 0x0000987D File Offset: 0x00007A7D
		// (set) Token: 0x0600019F RID: 415 RVA: 0x00009890 File Offset: 0x00007A90
		public AxisOrientation Orientation
		{
			get
			{
				return XSSFChartAxis.toAxisOrientation(this.GetCTScaling().orientation);
			}
			set
			{
				CT_Scaling ctscaling = this.GetCTScaling();
				ST_Orientation val = XSSFChartAxis.fromAxisOrientation(value);
				if (ctscaling.IsSetOrientation())
				{
					ctscaling.orientation.val = val;
					return;
				}
				this.GetCTScaling().AddNewOrientation().val = val;
			}
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060001A0 RID: 416 RVA: 0x000098D1 File Offset: 0x00007AD1
		// (set) Token: 0x060001A1 RID: 417 RVA: 0x000098DE File Offset: 0x00007ADE
		public AxisCrosses Crosses
		{
			get
			{
				return XSSFChartAxis.toAxisCrosses(this.GetCTCrosses());
			}
			set
			{
				this.GetCTCrosses().val = XSSFChartAxis.fromAxisCrosses(value);
			}
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060001A2 RID: 418 RVA: 0x000098F1 File Offset: 0x00007AF1
		// (set) Token: 0x060001A3 RID: 419 RVA: 0x00009901 File Offset: 0x00007B01
		public bool IsVisible
		{
			get
			{
				return this.GetDelete().val == 1;
			}
			set
			{
				this.GetDelete().val = (value ? 1 : 0);
			}
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060001A4 RID: 420 RVA: 0x00009915 File Offset: 0x00007B15
		// (set) Token: 0x060001A5 RID: 421 RVA: 0x00009922 File Offset: 0x00007B22
		public AxisTickMark MajorTickMark
		{
			get
			{
				return XSSFChartAxis.toAxisTickMark(this.GetMajorCTTickMark());
			}
			set
			{
				this.GetMajorCTTickMark().val = XSSFChartAxis.fromAxisTickMark(value);
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060001A6 RID: 422 RVA: 0x00009935 File Offset: 0x00007B35
		// (set) Token: 0x060001A7 RID: 423 RVA: 0x00009942 File Offset: 0x00007B42
		public AxisTickMark MinorTickMark
		{
			get
			{
				return XSSFChartAxis.toAxisTickMark(this.GetMinorCTTickMark());
			}
			set
			{
				this.GetMinorCTTickMark().val = XSSFChartAxis.fromAxisTickMark(value);
			}
		}

		// Token: 0x060001A8 RID: 424
		protected abstract CT_AxPos GetCTAxPos();

		// Token: 0x060001A9 RID: 425
		protected abstract CT_NumFmt GetCTNumFmt();

		// Token: 0x060001AA RID: 426
		protected abstract CT_Scaling GetCTScaling();

		// Token: 0x060001AB RID: 427
		protected abstract CT_Crosses GetCTCrosses();

		// Token: 0x060001AC RID: 428
		protected abstract CT_Boolean GetDelete();

		// Token: 0x060001AD RID: 429
		protected abstract CT_TickMark GetMajorCTTickMark();

		// Token: 0x060001AE RID: 430
		protected abstract CT_TickMark GetMinorCTTickMark();

		// Token: 0x060001AF RID: 431 RVA: 0x00009958 File Offset: 0x00007B58
		private static ST_Orientation fromAxisOrientation(AxisOrientation orientation)
		{
			switch (orientation)
			{
			case 0:
				return ST_Orientation.maxMin;
			case 1:
				return ST_Orientation.minMax;
			default:
				throw new ArgumentException();
			}
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00009980 File Offset: 0x00007B80
		private static AxisOrientation toAxisOrientation(CT_Orientation ctOrientation)
		{
			switch (ctOrientation.val)
			{
			case ST_Orientation.maxMin:
				return 0;
			case ST_Orientation.minMax:
				return 1;
			default:
				throw new ArgumentException();
			}
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x000099B0 File Offset: 0x00007BB0
		private static ST_Crosses fromAxisCrosses(AxisCrosses crosses)
		{
			switch (crosses)
			{
			case 0:
				return ST_Crosses.autoZero;
			case 1:
				return ST_Crosses.min;
			case 2:
				return ST_Crosses.max;
			default:
				throw new ArgumentException();
			}
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x000099E0 File Offset: 0x00007BE0
		private static AxisCrosses toAxisCrosses(CT_Crosses ctCrosses)
		{
			switch (ctCrosses.val)
			{
			case ST_Crosses.autoZero:
				return 0;
			case ST_Crosses.max:
				return 2;
			case ST_Crosses.min:
				return 1;
			default:
				throw new ArgumentException();
			}
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x00009A14 File Offset: 0x00007C14
		private static ST_AxPos fromAxisPosition(AxisPosition position)
		{
			switch (position)
			{
			case 0:
				return ST_AxPos.b;
			case 1:
				return ST_AxPos.l;
			case 2:
				return ST_AxPos.r;
			case 3:
				return ST_AxPos.t;
			default:
				throw new ArgumentException();
			}
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x00009A48 File Offset: 0x00007C48
		private static AxisPosition toAxisPosition(CT_AxPos ctAxPos)
		{
			switch (ctAxPos.val)
			{
			case ST_AxPos.b:
				return 0;
			case ST_AxPos.l:
				return 1;
			case ST_AxPos.r:
				return 2;
			case ST_AxPos.t:
				return 3;
			default:
				return 0;
			}
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x00009A80 File Offset: 0x00007C80
		private static ST_TickMark fromAxisTickMark(AxisTickMark tickMark)
		{
			switch (tickMark)
			{
			case 0:
				return ST_TickMark.none;
			case 1:
				return ST_TickMark.cross;
			case 2:
				return ST_TickMark.@in;
			case 3:
				return ST_TickMark.@out;
			default:
				throw new ArgumentException("Unknown AxisTickMark: " + tickMark);
			}
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x00009AC4 File Offset: 0x00007CC4
		private static AxisTickMark toAxisTickMark(CT_TickMark ctTickMark)
		{
			switch (ctTickMark.val)
			{
			case ST_TickMark.cross:
				return 1;
			case ST_TickMark.@in:
				return 2;
			case ST_TickMark.none:
				return 0;
			case ST_TickMark.@out:
				return 3;
			default:
				return 1;
			}
		}

		// Token: 0x04000096 RID: 150
		protected XSSFChart chart;

		// Token: 0x04000097 RID: 151
		private static double Min_LOG_BASE = 2.0;

		// Token: 0x04000098 RID: 152
		private static double Max_LOG_BASE = 1000.0;
	}
}
