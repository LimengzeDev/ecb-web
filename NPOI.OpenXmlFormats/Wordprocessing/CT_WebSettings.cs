using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200064F RID: 1615
	[XmlRoot("webSettings", Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = false)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_WebSettings
	{
		// Token: 0x06004429 RID: 17449 RVA: 0x000A25C8 File Offset: 0x000A07C8
		public CT_WebSettings()
		{
			this.allowPNGField = new CT_OnOff();
			this.optimizeForBrowserField = new CT_OnOff();
		}

		// Token: 0x170019F9 RID: 6649
		// (get) Token: 0x0600442A RID: 17450 RVA: 0x000A25E6 File Offset: 0x000A07E6
		// (set) Token: 0x0600442B RID: 17451 RVA: 0x000A25EE File Offset: 0x000A07EE
		[XmlElement(Order = 0)]
		public CT_Frameset frameset
		{
			get
			{
				return this.framesetField;
			}
			set
			{
				this.framesetField = value;
			}
		}

		// Token: 0x170019FA RID: 6650
		// (get) Token: 0x0600442C RID: 17452 RVA: 0x000A25F7 File Offset: 0x000A07F7
		// (set) Token: 0x0600442D RID: 17453 RVA: 0x000A25FF File Offset: 0x000A07FF
		[XmlElement(Order = 1)]
		public CT_Divs divs
		{
			get
			{
				return this.divsField;
			}
			set
			{
				this.divsField = value;
			}
		}

		// Token: 0x170019FB RID: 6651
		// (get) Token: 0x0600442E RID: 17454 RVA: 0x000A2608 File Offset: 0x000A0808
		// (set) Token: 0x0600442F RID: 17455 RVA: 0x000A2610 File Offset: 0x000A0810
		[XmlElement(Order = 2)]
		public CT_String encoding
		{
			get
			{
				return this.encodingField;
			}
			set
			{
				this.encodingField = value;
			}
		}

		// Token: 0x170019FC RID: 6652
		// (get) Token: 0x06004430 RID: 17456 RVA: 0x000A2619 File Offset: 0x000A0819
		// (set) Token: 0x06004431 RID: 17457 RVA: 0x000A2621 File Offset: 0x000A0821
		[XmlElement(Order = 3)]
		public CT_OnOff optimizeForBrowser
		{
			get
			{
				return this.optimizeForBrowserField;
			}
			set
			{
				this.optimizeForBrowserField = value;
			}
		}

		// Token: 0x170019FD RID: 6653
		// (get) Token: 0x06004432 RID: 17458 RVA: 0x000A262A File Offset: 0x000A082A
		// (set) Token: 0x06004433 RID: 17459 RVA: 0x000A2632 File Offset: 0x000A0832
		[XmlElement(Order = 4)]
		public CT_OnOff relyOnVML
		{
			get
			{
				return this.relyOnVMLField;
			}
			set
			{
				this.relyOnVMLField = value;
			}
		}

		// Token: 0x170019FE RID: 6654
		// (get) Token: 0x06004434 RID: 17460 RVA: 0x000A263B File Offset: 0x000A083B
		// (set) Token: 0x06004435 RID: 17461 RVA: 0x000A2643 File Offset: 0x000A0843
		[XmlElement(Order = 5)]
		public CT_OnOff allowPNG
		{
			get
			{
				return this.allowPNGField;
			}
			set
			{
				this.allowPNGField = value;
			}
		}

		// Token: 0x170019FF RID: 6655
		// (get) Token: 0x06004436 RID: 17462 RVA: 0x000A264C File Offset: 0x000A084C
		// (set) Token: 0x06004437 RID: 17463 RVA: 0x000A2654 File Offset: 0x000A0854
		[XmlElement(Order = 6)]
		public CT_OnOff doNotRelyOnCSS
		{
			get
			{
				return this.doNotRelyOnCSSField;
			}
			set
			{
				this.doNotRelyOnCSSField = value;
			}
		}

		// Token: 0x17001A00 RID: 6656
		// (get) Token: 0x06004438 RID: 17464 RVA: 0x000A265D File Offset: 0x000A085D
		// (set) Token: 0x06004439 RID: 17465 RVA: 0x000A2665 File Offset: 0x000A0865
		[XmlElement(Order = 7)]
		public CT_OnOff doNotSaveAsSingleFile
		{
			get
			{
				return this.doNotSaveAsSingleFileField;
			}
			set
			{
				this.doNotSaveAsSingleFileField = value;
			}
		}

		// Token: 0x17001A01 RID: 6657
		// (get) Token: 0x0600443A RID: 17466 RVA: 0x000A266E File Offset: 0x000A086E
		// (set) Token: 0x0600443B RID: 17467 RVA: 0x000A2676 File Offset: 0x000A0876
		[XmlElement(Order = 8)]
		public CT_OnOff doNotOrganizeInFolder
		{
			get
			{
				return this.doNotOrganizeInFolderField;
			}
			set
			{
				this.doNotOrganizeInFolderField = value;
			}
		}

		// Token: 0x17001A02 RID: 6658
		// (get) Token: 0x0600443C RID: 17468 RVA: 0x000A267F File Offset: 0x000A087F
		// (set) Token: 0x0600443D RID: 17469 RVA: 0x000A2687 File Offset: 0x000A0887
		[XmlElement(Order = 9)]
		public CT_OnOff doNotUseLongFileNames
		{
			get
			{
				return this.doNotUseLongFileNamesField;
			}
			set
			{
				this.doNotUseLongFileNamesField = value;
			}
		}

		// Token: 0x17001A03 RID: 6659
		// (get) Token: 0x0600443E RID: 17470 RVA: 0x000A2690 File Offset: 0x000A0890
		// (set) Token: 0x0600443F RID: 17471 RVA: 0x000A2698 File Offset: 0x000A0898
		[XmlElement(Order = 10)]
		public CT_DecimalNumber pixelsPerInch
		{
			get
			{
				return this.pixelsPerInchField;
			}
			set
			{
				this.pixelsPerInchField = value;
			}
		}

		// Token: 0x17001A04 RID: 6660
		// (get) Token: 0x06004440 RID: 17472 RVA: 0x000A26A1 File Offset: 0x000A08A1
		// (set) Token: 0x06004441 RID: 17473 RVA: 0x000A26A9 File Offset: 0x000A08A9
		[XmlElement(Order = 11)]
		public CT_TargetScreenSz targetScreenSz
		{
			get
			{
				return this.targetScreenSzField;
			}
			set
			{
				this.targetScreenSzField = value;
			}
		}

		// Token: 0x17001A05 RID: 6661
		// (get) Token: 0x06004442 RID: 17474 RVA: 0x000A26B2 File Offset: 0x000A08B2
		// (set) Token: 0x06004443 RID: 17475 RVA: 0x000A26BA File Offset: 0x000A08BA
		[XmlElement(Order = 12)]
		public CT_OnOff saveSmartTagsAsXml
		{
			get
			{
				return this.saveSmartTagsAsXmlField;
			}
			set
			{
				this.saveSmartTagsAsXmlField = value;
			}
		}

		// Token: 0x04002B1A RID: 11034
		private CT_Frameset framesetField;

		// Token: 0x04002B1B RID: 11035
		private CT_Divs divsField;

		// Token: 0x04002B1C RID: 11036
		private CT_String encodingField;

		// Token: 0x04002B1D RID: 11037
		private CT_OnOff optimizeForBrowserField;

		// Token: 0x04002B1E RID: 11038
		private CT_OnOff relyOnVMLField;

		// Token: 0x04002B1F RID: 11039
		private CT_OnOff allowPNGField;

		// Token: 0x04002B20 RID: 11040
		private CT_OnOff doNotRelyOnCSSField;

		// Token: 0x04002B21 RID: 11041
		private CT_OnOff doNotSaveAsSingleFileField;

		// Token: 0x04002B22 RID: 11042
		private CT_OnOff doNotOrganizeInFolderField;

		// Token: 0x04002B23 RID: 11043
		private CT_OnOff doNotUseLongFileNamesField;

		// Token: 0x04002B24 RID: 11044
		private CT_DecimalNumber pixelsPerInchField;

		// Token: 0x04002B25 RID: 11045
		private CT_TargetScreenSz targetScreenSzField;

		// Token: 0x04002B26 RID: 11046
		private CT_OnOff saveSmartTagsAsXmlField;
	}
}
