using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml.Serialization;
using NPOI.OpenXmlFormats.Vml.Presentation;
using NPOI.OpenXmlFormats.Vml.Spreadsheet;
using NPOI.OpenXmlFormats.Vml.Wordprocessing;

namespace NPOI.OpenXmlFormats.Vml
{
	// Token: 0x020005BE RID: 1470
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:vml", IsNullable = true)]
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml")]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_Arc
	{
		// Token: 0x170015F8 RID: 5624
		// (get) Token: 0x06003AF5 RID: 15093 RVA: 0x0008E2B4 File Offset: 0x0008C4B4
		// (set) Token: 0x06003AF6 RID: 15094 RVA: 0x0008E2BC File Offset: 0x0008C4BC
		[XmlElement("path")]
		public List<CT_Path> path
		{
			get
			{
				return this.pathField;
			}
			set
			{
				this.pathField = value;
			}
		}

		// Token: 0x170015F9 RID: 5625
		// (get) Token: 0x06003AF7 RID: 15095 RVA: 0x0008E2C5 File Offset: 0x0008C4C5
		// (set) Token: 0x06003AF8 RID: 15096 RVA: 0x0008E2CD File Offset: 0x0008C4CD
		[XmlElement("formulas")]
		public List<CT_Formulas> formulas
		{
			get
			{
				return this.formulasField;
			}
			set
			{
				this.formulasField = value;
			}
		}

		// Token: 0x170015FA RID: 5626
		// (get) Token: 0x06003AF9 RID: 15097 RVA: 0x0008E2D6 File Offset: 0x0008C4D6
		// (set) Token: 0x06003AFA RID: 15098 RVA: 0x0008E2DE File Offset: 0x0008C4DE
		[XmlElement("handles")]
		public List<CT_Handles> handles
		{
			get
			{
				return this.handlesField;
			}
			set
			{
				this.handlesField = value;
			}
		}

		// Token: 0x170015FB RID: 5627
		// (get) Token: 0x06003AFB RID: 15099 RVA: 0x0008E2E7 File Offset: 0x0008C4E7
		// (set) Token: 0x06003AFC RID: 15100 RVA: 0x0008E2EF File Offset: 0x0008C4EF
		[XmlElement("fill")]
		public List<CT_Fill> fill
		{
			get
			{
				return this.fillField;
			}
			set
			{
				this.fillField = value;
			}
		}

		// Token: 0x170015FC RID: 5628
		// (get) Token: 0x06003AFD RID: 15101 RVA: 0x0008E2F8 File Offset: 0x0008C4F8
		// (set) Token: 0x06003AFE RID: 15102 RVA: 0x0008E300 File Offset: 0x0008C500
		[XmlElement("stroke")]
		public List<CT_Stroke> stroke
		{
			get
			{
				return this.strokeField;
			}
			set
			{
				this.strokeField = value;
			}
		}

		// Token: 0x170015FD RID: 5629
		// (get) Token: 0x06003AFF RID: 15103 RVA: 0x0008E309 File Offset: 0x0008C509
		// (set) Token: 0x06003B00 RID: 15104 RVA: 0x0008E311 File Offset: 0x0008C511
		[XmlElement("shadow")]
		public List<CT_Shadow> shadow
		{
			get
			{
				return this.shadowField;
			}
			set
			{
				this.shadowField = value;
			}
		}

		// Token: 0x170015FE RID: 5630
		// (get) Token: 0x06003B01 RID: 15105 RVA: 0x0008E31A File Offset: 0x0008C51A
		// (set) Token: 0x06003B02 RID: 15106 RVA: 0x0008E322 File Offset: 0x0008C522
		[XmlElement("textbox")]
		public List<CT_Textbox> textbox
		{
			get
			{
				return this.textboxField;
			}
			set
			{
				this.textboxField = value;
			}
		}

		// Token: 0x170015FF RID: 5631
		// (get) Token: 0x06003B03 RID: 15107 RVA: 0x0008E32B File Offset: 0x0008C52B
		// (set) Token: 0x06003B04 RID: 15108 RVA: 0x0008E333 File Offset: 0x0008C533
		[XmlElement("textpath")]
		public List<CT_TextPath> textpath
		{
			get
			{
				return this.textpathField;
			}
			set
			{
				this.textpathField = value;
			}
		}

		// Token: 0x17001600 RID: 5632
		// (get) Token: 0x06003B05 RID: 15109 RVA: 0x0008E33C File Offset: 0x0008C53C
		// (set) Token: 0x06003B06 RID: 15110 RVA: 0x0008E344 File Offset: 0x0008C544
		[XmlElement("imagedata")]
		public List<CT_ImageData> imagedata
		{
			get
			{
				return this.imagedataField;
			}
			set
			{
				this.imagedataField = value;
			}
		}

		// Token: 0x17001601 RID: 5633
		// (get) Token: 0x06003B07 RID: 15111 RVA: 0x0008E34D File Offset: 0x0008C54D
		// (set) Token: 0x06003B08 RID: 15112 RVA: 0x0008E355 File Offset: 0x0008C555
		[XmlElement("wrap", Namespace = "urn:schemas-microsoft-com:office:word")]
		public List<CT_Wrap> wrap
		{
			get
			{
				return this.wrapField;
			}
			set
			{
				this.wrapField = value;
			}
		}

		// Token: 0x17001602 RID: 5634
		// (get) Token: 0x06003B09 RID: 15113 RVA: 0x0008E35E File Offset: 0x0008C55E
		// (set) Token: 0x06003B0A RID: 15114 RVA: 0x0008E366 File Offset: 0x0008C566
		[XmlElement("anchorlock", Namespace = "urn:schemas-microsoft-com:office:word")]
		public List<CT_AnchorLock> anchorlock
		{
			get
			{
				return this.anchorlockField;
			}
			set
			{
				this.anchorlockField = value;
			}
		}

		// Token: 0x17001603 RID: 5635
		// (get) Token: 0x06003B0B RID: 15115 RVA: 0x0008E36F File Offset: 0x0008C56F
		// (set) Token: 0x06003B0C RID: 15116 RVA: 0x0008E377 File Offset: 0x0008C577
		[XmlElement("bordertop", Namespace = "urn:schemas-microsoft-com:office:word")]
		public List<CT_Border> bordertop
		{
			get
			{
				return this.bordertopField;
			}
			set
			{
				this.bordertopField = value;
			}
		}

		// Token: 0x17001604 RID: 5636
		// (get) Token: 0x06003B0D RID: 15117 RVA: 0x0008E380 File Offset: 0x0008C580
		// (set) Token: 0x06003B0E RID: 15118 RVA: 0x0008E388 File Offset: 0x0008C588
		[XmlElement("borderbottom", Namespace = "urn:schemas-microsoft-com:office:word")]
		public List<CT_Border> borderbottom
		{
			get
			{
				return this.borderbottomField;
			}
			set
			{
				this.borderbottomField = value;
			}
		}

		// Token: 0x17001605 RID: 5637
		// (get) Token: 0x06003B0F RID: 15119 RVA: 0x0008E391 File Offset: 0x0008C591
		// (set) Token: 0x06003B10 RID: 15120 RVA: 0x0008E399 File Offset: 0x0008C599
		[XmlElement("borderleft", Namespace = "urn:schemas-microsoft-com:office:word")]
		public List<CT_Border> borderleft
		{
			get
			{
				return this.borderleftField;
			}
			set
			{
				this.borderleftField = value;
			}
		}

		// Token: 0x17001606 RID: 5638
		// (get) Token: 0x06003B11 RID: 15121 RVA: 0x0008E3A2 File Offset: 0x0008C5A2
		// (set) Token: 0x06003B12 RID: 15122 RVA: 0x0008E3AA File Offset: 0x0008C5AA
		[XmlElement("borderright", Namespace = "urn:schemas-microsoft-com:office:word")]
		public List<CT_Border> borderright
		{
			get
			{
				return this.borderrightField;
			}
			set
			{
				this.borderrightField = value;
			}
		}

		// Token: 0x17001607 RID: 5639
		// (get) Token: 0x06003B13 RID: 15123 RVA: 0x0008E3B3 File Offset: 0x0008C5B3
		// (set) Token: 0x06003B14 RID: 15124 RVA: 0x0008E3BB File Offset: 0x0008C5BB
		[XmlElement("ClientData", Namespace = "urn:schemas-microsoft-com:office:excel")]
		public List<CT_ClientData> ClientData
		{
			get
			{
				return this.clientDataField;
			}
			set
			{
				this.clientDataField = value;
			}
		}

		// Token: 0x17001608 RID: 5640
		// (get) Token: 0x06003B15 RID: 15125 RVA: 0x0008E3C4 File Offset: 0x0008C5C4
		// (set) Token: 0x06003B16 RID: 15126 RVA: 0x0008E3CC File Offset: 0x0008C5CC
		[XmlElement("textdata", Namespace = "urn:schemas-microsoft-com:office:powerpoint")]
		public List<CT_Rel> textdata
		{
			get
			{
				return this.textdataField;
			}
			set
			{
				this.textdataField = value;
			}
		}

		// Token: 0x17001609 RID: 5641
		// (get) Token: 0x06003B17 RID: 15127 RVA: 0x0008E3D5 File Offset: 0x0008C5D5
		// (set) Token: 0x06003B18 RID: 15128 RVA: 0x0008E3DD File Offset: 0x0008C5DD
		[XmlAttribute]
		public decimal startAngle
		{
			get
			{
				return this.startAngleField;
			}
			set
			{
				this.startAngleField = value;
			}
		}

		// Token: 0x1700160A RID: 5642
		// (get) Token: 0x06003B19 RID: 15129 RVA: 0x0008E3E6 File Offset: 0x0008C5E6
		// (set) Token: 0x06003B1A RID: 15130 RVA: 0x0008E3EE File Offset: 0x0008C5EE
		[XmlIgnore]
		public bool startAngleSpecified
		{
			get
			{
				return this.startAngleFieldSpecified;
			}
			set
			{
				this.startAngleFieldSpecified = value;
			}
		}

		// Token: 0x1700160B RID: 5643
		// (get) Token: 0x06003B1B RID: 15131 RVA: 0x0008E3F7 File Offset: 0x0008C5F7
		// (set) Token: 0x06003B1C RID: 15132 RVA: 0x0008E3FF File Offset: 0x0008C5FF
		[XmlAttribute]
		public decimal endAngle
		{
			get
			{
				return this.endAngleField;
			}
			set
			{
				this.endAngleField = value;
			}
		}

		// Token: 0x1700160C RID: 5644
		// (get) Token: 0x06003B1D RID: 15133 RVA: 0x0008E408 File Offset: 0x0008C608
		// (set) Token: 0x06003B1E RID: 15134 RVA: 0x0008E410 File Offset: 0x0008C610
		[XmlIgnore]
		public bool endAngleSpecified
		{
			get
			{
				return this.endAngleFieldSpecified;
			}
			set
			{
				this.endAngleFieldSpecified = value;
			}
		}

		// Token: 0x04002507 RID: 9479
		private List<CT_Path> pathField;

		// Token: 0x04002508 RID: 9480
		private List<CT_Formulas> formulasField;

		// Token: 0x04002509 RID: 9481
		private List<CT_Handles> handlesField;

		// Token: 0x0400250A RID: 9482
		private List<CT_Fill> fillField;

		// Token: 0x0400250B RID: 9483
		private List<CT_Stroke> strokeField;

		// Token: 0x0400250C RID: 9484
		private List<CT_Shadow> shadowField;

		// Token: 0x0400250D RID: 9485
		private List<CT_Textbox> textboxField;

		// Token: 0x0400250E RID: 9486
		private List<CT_TextPath> textpathField;

		// Token: 0x0400250F RID: 9487
		private List<CT_ImageData> imagedataField;

		// Token: 0x04002510 RID: 9488
		private List<CT_Wrap> wrapField;

		// Token: 0x04002511 RID: 9489
		private List<CT_AnchorLock> anchorlockField;

		// Token: 0x04002512 RID: 9490
		private List<CT_Border> bordertopField;

		// Token: 0x04002513 RID: 9491
		private List<CT_Border> borderbottomField;

		// Token: 0x04002514 RID: 9492
		private List<CT_Border> borderleftField;

		// Token: 0x04002515 RID: 9493
		private List<CT_Border> borderrightField;

		// Token: 0x04002516 RID: 9494
		private List<CT_ClientData> clientDataField;

		// Token: 0x04002517 RID: 9495
		private List<CT_Rel> textdataField;

		// Token: 0x04002518 RID: 9496
		private decimal startAngleField;

		// Token: 0x04002519 RID: 9497
		private bool startAngleFieldSpecified;

		// Token: 0x0400251A RID: 9498
		private decimal endAngleField;

		// Token: 0x0400251B RID: 9499
		private bool endAngleFieldSpecified;
	}
}
