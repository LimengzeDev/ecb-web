using System;
using NPOI.OpenXmlFormats.Spreadsheet;
using NPOI.SS.UserModel;

namespace NPOI.XSSF.UserModel
{
	// Token: 0x02000076 RID: 118
	public class XSSFPrintSetup : IPrintSetup
	{
		// Token: 0x06000727 RID: 1831 RVA: 0x0001AE48 File Offset: 0x00019048
		public XSSFPrintSetup(CT_Worksheet worksheet)
		{
			this.ctWorksheet = worksheet;
			if (this.ctWorksheet.IsSetPageSetup())
			{
				this.pageSetup = this.ctWorksheet.pageSetup;
			}
			else
			{
				this.pageSetup = this.ctWorksheet.AddNewPageSetup();
			}
			if (this.ctWorksheet.IsSetPageMargins())
			{
				this.pageMargins = this.ctWorksheet.pageMargins;
				return;
			}
			this.pageMargins = this.ctWorksheet.AddNewPageMargins();
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x0001AEC3 File Offset: 0x000190C3
		public void SetPaperSize(PaperSize size)
		{
			this.PaperSize = (short)(size + 1);
		}

		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x06000729 RID: 1833 RVA: 0x0001AED0 File Offset: 0x000190D0
		// (set) Token: 0x0600072A RID: 1834 RVA: 0x0001AF0C File Offset: 0x0001910C
		public PrintOrientation Orientation
		{
			get
			{
				ST_Orientation? st_Orientation = new ST_Orientation?(this.pageSetup.orientation);
				if (st_Orientation != null)
				{
					return PrintOrientation.ValueOf((int)st_Orientation.Value);
				}
				return PrintOrientation.DEFAULT;
			}
			set
			{
				ST_Orientation value2 = (ST_Orientation)value.Value;
				this.pageSetup.orientation = value2;
			}
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x0001AF2C File Offset: 0x0001912C
		public PrintCellComments GetCellComment()
		{
			ST_CellComments? st_CellComments = new ST_CellComments?(this.pageSetup.cellComments);
			if (st_CellComments != null)
			{
				return PrintCellComments.ValueOf((int)st_CellComments.Value);
			}
			return PrintCellComments.NONE;
		}

		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x0600072C RID: 1836 RVA: 0x0001AF66 File Offset: 0x00019166
		// (set) Token: 0x0600072D RID: 1837 RVA: 0x0001AF78 File Offset: 0x00019178
		public PageOrder PageOrder
		{
			get
			{
				return PageOrder.ValueOf((int)this.pageSetup.pageOrder);
			}
			set
			{
				ST_PageOrder value2 = (ST_PageOrder)value.Value;
				this.pageSetup.pageOrder = value2;
			}
		}

		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x0600072E RID: 1838 RVA: 0x0001AF98 File Offset: 0x00019198
		// (set) Token: 0x0600072F RID: 1839 RVA: 0x0001AFA6 File Offset: 0x000191A6
		public short PaperSize
		{
			get
			{
				return (short)this.pageSetup.paperSize;
			}
			set
			{
				this.pageSetup.paperSize = (uint)value;
			}
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x0001AFB4 File Offset: 0x000191B4
		public PaperSize GetPaperSizeEnum()
		{
			return (PaperSize)(this.PaperSize - 1);
		}

		// Token: 0x170001B9 RID: 441
		// (get) Token: 0x06000731 RID: 1841 RVA: 0x0001AFBF File Offset: 0x000191BF
		// (set) Token: 0x06000732 RID: 1842 RVA: 0x0001AFCD File Offset: 0x000191CD
		public short Scale
		{
			get
			{
				return (short)this.pageSetup.scale;
			}
			set
			{
				if (value < 10 || value > 400)
				{
					throw new POIXMLException("Scale value not accepted: you must choose a value between 10 and 400.");
				}
				this.pageSetup.scale = (uint)value;
			}
		}

		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000733 RID: 1843 RVA: 0x0001AFF3 File Offset: 0x000191F3
		// (set) Token: 0x06000734 RID: 1844 RVA: 0x0001B001 File Offset: 0x00019201
		public short PageStart
		{
			get
			{
				return (short)this.pageSetup.firstPageNumber;
			}
			set
			{
				this.pageSetup.firstPageNumber = (uint)value;
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000735 RID: 1845 RVA: 0x0001B00F File Offset: 0x0001920F
		// (set) Token: 0x06000736 RID: 1846 RVA: 0x0001B01D File Offset: 0x0001921D
		public short FitWidth
		{
			get
			{
				return (short)this.pageSetup.fitToWidth;
			}
			set
			{
				this.pageSetup.fitToWidth = (uint)value;
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000737 RID: 1847 RVA: 0x0001B02B File Offset: 0x0001922B
		// (set) Token: 0x06000738 RID: 1848 RVA: 0x0001B039 File Offset: 0x00019239
		public short FitHeight
		{
			get
			{
				return (short)this.pageSetup.fitToHeight;
			}
			set
			{
				this.pageSetup.fitToHeight = (uint)value;
			}
		}

		// Token: 0x170001BD RID: 445
		// (get) Token: 0x06000739 RID: 1849 RVA: 0x0001B047 File Offset: 0x00019247
		// (set) Token: 0x0600073A RID: 1850 RVA: 0x0001B056 File Offset: 0x00019256
		public bool LeftToRight
		{
			get
			{
				return this.PageOrder == PageOrder.OVER_THEN_DOWN;
			}
			set
			{
				if (value)
				{
					this.PageOrder = PageOrder.OVER_THEN_DOWN;
				}
			}
		}

		// Token: 0x170001BE RID: 446
		// (get) Token: 0x0600073B RID: 1851 RVA: 0x0001B066 File Offset: 0x00019266
		// (set) Token: 0x0600073C RID: 1852 RVA: 0x0001B075 File Offset: 0x00019275
		public bool Landscape
		{
			get
			{
				return this.Orientation == PrintOrientation.LANDSCAPE;
			}
			set
			{
				if (value)
				{
					this.Orientation = PrintOrientation.LANDSCAPE;
				}
			}
		}

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x0600073D RID: 1853 RVA: 0x0001B085 File Offset: 0x00019285
		// (set) Token: 0x0600073E RID: 1854 RVA: 0x0001B092 File Offset: 0x00019292
		public bool ValidSettings
		{
			get
			{
				return this.pageSetup.usePrinterDefaults;
			}
			set
			{
				this.pageSetup.usePrinterDefaults = value;
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x0600073F RID: 1855 RVA: 0x0001B0A0 File Offset: 0x000192A0
		// (set) Token: 0x06000740 RID: 1856 RVA: 0x0001B0AD File Offset: 0x000192AD
		public bool NoColor
		{
			get
			{
				return this.pageSetup.blackAndWhite;
			}
			set
			{
				this.pageSetup.blackAndWhite = value;
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x06000741 RID: 1857 RVA: 0x0001B0BB File Offset: 0x000192BB
		// (set) Token: 0x06000742 RID: 1858 RVA: 0x0001B0C8 File Offset: 0x000192C8
		public bool Draft
		{
			get
			{
				return this.pageSetup.draft;
			}
			set
			{
				this.pageSetup.draft = value;
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x06000743 RID: 1859 RVA: 0x0001B0D6 File Offset: 0x000192D6
		// (set) Token: 0x06000744 RID: 1860 RVA: 0x0001B0E5 File Offset: 0x000192E5
		public bool Notes
		{
			get
			{
				return this.GetCellComment() == PrintCellComments.AS_DISPLAYED;
			}
			set
			{
				if (value)
				{
					this.pageSetup.cellComments = ST_CellComments.asDisplayed;
				}
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x06000745 RID: 1861 RVA: 0x0001B0F6 File Offset: 0x000192F6
		// (set) Token: 0x06000746 RID: 1862 RVA: 0x0001B105 File Offset: 0x00019305
		public bool NoOrientation
		{
			get
			{
				return this.Orientation == PrintOrientation.DEFAULT;
			}
			set
			{
				if (value)
				{
					this.Orientation = PrintOrientation.DEFAULT;
				}
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x06000747 RID: 1863 RVA: 0x0001B115 File Offset: 0x00019315
		// (set) Token: 0x06000748 RID: 1864 RVA: 0x0001B122 File Offset: 0x00019322
		public bool UsePage
		{
			get
			{
				return this.pageSetup.useFirstPageNumber;
			}
			set
			{
				this.pageSetup.useFirstPageNumber = value;
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x06000749 RID: 1865 RVA: 0x0001B130 File Offset: 0x00019330
		// (set) Token: 0x0600074A RID: 1866 RVA: 0x0001B13E File Offset: 0x0001933E
		public short HResolution
		{
			get
			{
				return (short)this.pageSetup.horizontalDpi;
			}
			set
			{
				this.pageSetup.horizontalDpi = (uint)value;
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x0600074B RID: 1867 RVA: 0x0001B14C File Offset: 0x0001934C
		// (set) Token: 0x0600074C RID: 1868 RVA: 0x0001B15A File Offset: 0x0001935A
		public short VResolution
		{
			get
			{
				return (short)this.pageSetup.verticalDpi;
			}
			set
			{
				this.pageSetup.verticalDpi = (uint)value;
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x0600074D RID: 1869 RVA: 0x0001B168 File Offset: 0x00019368
		// (set) Token: 0x0600074E RID: 1870 RVA: 0x0001B175 File Offset: 0x00019375
		public double HeaderMargin
		{
			get
			{
				return this.pageMargins.header;
			}
			set
			{
				this.pageMargins.header = value;
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x0600074F RID: 1871 RVA: 0x0001B183 File Offset: 0x00019383
		// (set) Token: 0x06000750 RID: 1872 RVA: 0x0001B190 File Offset: 0x00019390
		public double FooterMargin
		{
			get
			{
				return this.pageMargins.footer;
			}
			set
			{
				this.pageMargins.footer = value;
			}
		}

		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x06000751 RID: 1873 RVA: 0x0001B19E File Offset: 0x0001939E
		// (set) Token: 0x06000752 RID: 1874 RVA: 0x0001B1AC File Offset: 0x000193AC
		public short Copies
		{
			get
			{
				return (short)this.pageSetup.copies;
			}
			set
			{
				this.pageSetup.copies = (uint)value;
			}
		}

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x06000753 RID: 1875 RVA: 0x0001B1BA File Offset: 0x000193BA
		// (set) Token: 0x06000754 RID: 1876 RVA: 0x0001B1C8 File Offset: 0x000193C8
		public DisplayCellErrorType CellError
		{
			get
			{
				return (DisplayCellErrorType)this.pageSetup.errors;
			}
			set
			{
				this.pageSetup.errors = (ST_PrintError)value;
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x06000755 RID: 1877 RVA: 0x0001B1D6 File Offset: 0x000193D6
		// (set) Token: 0x06000756 RID: 1878 RVA: 0x0001B1DD File Offset: 0x000193DD
		public bool EndNote
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x0400018D RID: 397
		private CT_Worksheet ctWorksheet;

		// Token: 0x0400018E RID: 398
		private CT_PageSetup pageSetup;

		// Token: 0x0400018F RID: 399
		private CT_PageMargins pageMargins;
	}
}
