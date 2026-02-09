using System;
using NPOI.HSSF.Record;
using NPOI.SS.UserModel;

namespace NPOI.HSSF.UserModel
{
	// Token: 0x020003B0 RID: 944
	public class HSSFPrintSetup : IPrintSetup
	{
		// Token: 0x06002444 RID: 9284 RVA: 0x00075650 File Offset: 0x00073850
		public HSSFPrintSetup(PrintSetupRecord printSetupRecord)
		{
			this.printSetupRecord = printSetupRecord;
		}

		// Token: 0x17000AD8 RID: 2776
		// (get) Token: 0x06002445 RID: 9285 RVA: 0x0007565F File Offset: 0x0007385F
		// (set) Token: 0x06002446 RID: 9286 RVA: 0x0007566C File Offset: 0x0007386C
		public short PaperSize
		{
			get
			{
				return this.printSetupRecord.PaperSize;
			}
			set
			{
				this.printSetupRecord.PaperSize = value;
			}
		}

		// Token: 0x17000AD9 RID: 2777
		// (get) Token: 0x06002447 RID: 9287 RVA: 0x0007567A File Offset: 0x0007387A
		// (set) Token: 0x06002448 RID: 9288 RVA: 0x00075687 File Offset: 0x00073887
		public short Scale
		{
			get
			{
				return this.printSetupRecord.Scale;
			}
			set
			{
				this.printSetupRecord.Scale = value;
			}
		}

		// Token: 0x17000ADA RID: 2778
		// (get) Token: 0x06002449 RID: 9289 RVA: 0x00075695 File Offset: 0x00073895
		// (set) Token: 0x0600244A RID: 9290 RVA: 0x000756A2 File Offset: 0x000738A2
		public short PageStart
		{
			get
			{
				return this.printSetupRecord.PageStart;
			}
			set
			{
				this.printSetupRecord.PageStart = value;
			}
		}

		// Token: 0x17000ADB RID: 2779
		// (get) Token: 0x0600244B RID: 9291 RVA: 0x000756B0 File Offset: 0x000738B0
		// (set) Token: 0x0600244C RID: 9292 RVA: 0x000756BD File Offset: 0x000738BD
		public short FitWidth
		{
			get
			{
				return this.printSetupRecord.FitWidth;
			}
			set
			{
				this.printSetupRecord.FitWidth = value;
			}
		}

		// Token: 0x17000ADC RID: 2780
		// (get) Token: 0x0600244D RID: 9293 RVA: 0x000756CB File Offset: 0x000738CB
		// (set) Token: 0x0600244E RID: 9294 RVA: 0x000756D8 File Offset: 0x000738D8
		public short FitHeight
		{
			get
			{
				return this.printSetupRecord.FitHeight;
			}
			set
			{
				this.printSetupRecord.FitHeight = value;
			}
		}

		// Token: 0x17000ADD RID: 2781
		// (get) Token: 0x0600244F RID: 9295 RVA: 0x000756E6 File Offset: 0x000738E6
		// (set) Token: 0x06002450 RID: 9296 RVA: 0x000756F3 File Offset: 0x000738F3
		public short Options
		{
			get
			{
				return this.printSetupRecord.Options;
			}
			set
			{
				this.printSetupRecord.Options = value;
			}
		}

		// Token: 0x17000ADE RID: 2782
		// (get) Token: 0x06002451 RID: 9297 RVA: 0x00075701 File Offset: 0x00073901
		// (set) Token: 0x06002452 RID: 9298 RVA: 0x0007570E File Offset: 0x0007390E
		public bool LeftToRight
		{
			get
			{
				return this.printSetupRecord.LeftToRight;
			}
			set
			{
				this.printSetupRecord.LeftToRight = value;
			}
		}

		// Token: 0x17000ADF RID: 2783
		// (get) Token: 0x06002453 RID: 9299 RVA: 0x0007571C File Offset: 0x0007391C
		// (set) Token: 0x06002454 RID: 9300 RVA: 0x0007572C File Offset: 0x0007392C
		public bool Landscape
		{
			get
			{
				return !this.printSetupRecord.Landscape;
			}
			set
			{
				this.printSetupRecord.Landscape = !value;
			}
		}

		// Token: 0x17000AE0 RID: 2784
		// (get) Token: 0x06002455 RID: 9301 RVA: 0x0007573D File Offset: 0x0007393D
		// (set) Token: 0x06002456 RID: 9302 RVA: 0x0007574A File Offset: 0x0007394A
		public bool ValidSettings
		{
			get
			{
				return this.printSetupRecord.ValidSettings;
			}
			set
			{
				this.printSetupRecord.ValidSettings = value;
			}
		}

		// Token: 0x17000AE1 RID: 2785
		// (get) Token: 0x06002457 RID: 9303 RVA: 0x00075758 File Offset: 0x00073958
		// (set) Token: 0x06002458 RID: 9304 RVA: 0x00075765 File Offset: 0x00073965
		public bool NoColor
		{
			get
			{
				return this.printSetupRecord.NoColor;
			}
			set
			{
				this.printSetupRecord.NoColor = value;
			}
		}

		// Token: 0x17000AE2 RID: 2786
		// (get) Token: 0x06002459 RID: 9305 RVA: 0x00075773 File Offset: 0x00073973
		// (set) Token: 0x0600245A RID: 9306 RVA: 0x00075780 File Offset: 0x00073980
		public bool EndNote
		{
			get
			{
				return this.printSetupRecord.EndNote;
			}
			set
			{
				this.printSetupRecord.EndNote = value;
			}
		}

		// Token: 0x17000AE3 RID: 2787
		// (get) Token: 0x0600245B RID: 9307 RVA: 0x0007578E File Offset: 0x0007398E
		// (set) Token: 0x0600245C RID: 9308 RVA: 0x0007579B File Offset: 0x0007399B
		public DisplayCellErrorType CellError
		{
			get
			{
				return (DisplayCellErrorType)this.printSetupRecord.CellError;
			}
			set
			{
				this.printSetupRecord.CellError = (short)value;
			}
		}

		// Token: 0x17000AE4 RID: 2788
		// (get) Token: 0x0600245D RID: 9309 RVA: 0x000757A9 File Offset: 0x000739A9
		// (set) Token: 0x0600245E RID: 9310 RVA: 0x000757B6 File Offset: 0x000739B6
		public bool Draft
		{
			get
			{
				return this.printSetupRecord.Draft;
			}
			set
			{
				this.printSetupRecord.Draft = value;
			}
		}

		// Token: 0x17000AE5 RID: 2789
		// (get) Token: 0x0600245F RID: 9311 RVA: 0x000757C4 File Offset: 0x000739C4
		// (set) Token: 0x06002460 RID: 9312 RVA: 0x000757D1 File Offset: 0x000739D1
		public bool Notes
		{
			get
			{
				return this.printSetupRecord.Notes;
			}
			set
			{
				this.printSetupRecord.Notes = value;
			}
		}

		// Token: 0x17000AE6 RID: 2790
		// (get) Token: 0x06002461 RID: 9313 RVA: 0x000757DF File Offset: 0x000739DF
		// (set) Token: 0x06002462 RID: 9314 RVA: 0x000757EC File Offset: 0x000739EC
		public bool NoOrientation
		{
			get
			{
				return this.printSetupRecord.NoOrientation;
			}
			set
			{
				this.printSetupRecord.NoOrientation = value;
			}
		}

		// Token: 0x17000AE7 RID: 2791
		// (get) Token: 0x06002463 RID: 9315 RVA: 0x000757FA File Offset: 0x000739FA
		// (set) Token: 0x06002464 RID: 9316 RVA: 0x00075807 File Offset: 0x00073A07
		public bool UsePage
		{
			get
			{
				return this.printSetupRecord.UsePage;
			}
			set
			{
				this.printSetupRecord.UsePage = value;
			}
		}

		// Token: 0x17000AE8 RID: 2792
		// (get) Token: 0x06002465 RID: 9317 RVA: 0x00075815 File Offset: 0x00073A15
		// (set) Token: 0x06002466 RID: 9318 RVA: 0x00075822 File Offset: 0x00073A22
		public short HResolution
		{
			get
			{
				return this.printSetupRecord.HResolution;
			}
			set
			{
				this.printSetupRecord.HResolution = value;
			}
		}

		// Token: 0x17000AE9 RID: 2793
		// (get) Token: 0x06002467 RID: 9319 RVA: 0x00075830 File Offset: 0x00073A30
		// (set) Token: 0x06002468 RID: 9320 RVA: 0x0007583D File Offset: 0x00073A3D
		public short VResolution
		{
			get
			{
				return this.printSetupRecord.VResolution;
			}
			set
			{
				this.printSetupRecord.VResolution = value;
			}
		}

		// Token: 0x17000AEA RID: 2794
		// (get) Token: 0x06002469 RID: 9321 RVA: 0x0007584B File Offset: 0x00073A4B
		// (set) Token: 0x0600246A RID: 9322 RVA: 0x00075858 File Offset: 0x00073A58
		public double HeaderMargin
		{
			get
			{
				return this.printSetupRecord.HeaderMargin;
			}
			set
			{
				this.printSetupRecord.HeaderMargin = value;
			}
		}

		// Token: 0x17000AEB RID: 2795
		// (get) Token: 0x0600246B RID: 9323 RVA: 0x00075866 File Offset: 0x00073A66
		// (set) Token: 0x0600246C RID: 9324 RVA: 0x00075873 File Offset: 0x00073A73
		public double FooterMargin
		{
			get
			{
				return this.printSetupRecord.FooterMargin;
			}
			set
			{
				this.printSetupRecord.FooterMargin = value;
			}
		}

		// Token: 0x17000AEC RID: 2796
		// (get) Token: 0x0600246D RID: 9325 RVA: 0x00075881 File Offset: 0x00073A81
		// (set) Token: 0x0600246E RID: 9326 RVA: 0x0007588E File Offset: 0x00073A8E
		public short Copies
		{
			get
			{
				return this.printSetupRecord.Copies;
			}
			set
			{
				this.printSetupRecord.Copies = value;
			}
		}

		// Token: 0x0400126E RID: 4718
		private PrintSetupRecord printSetupRecord;
	}
}
