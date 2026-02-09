using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml.Serialization;
using NPOI.OpenXmlFormats.Vml.Presentation;
using NPOI.OpenXmlFormats.Vml.Spreadsheet;
using NPOI.OpenXmlFormats.Vml.Wordprocessing;

namespace NPOI.OpenXmlFormats.Vml
{
	// Token: 0x020005BF RID: 1471
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:vml", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_Curve
	{
		// Token: 0x1700160D RID: 5645
		// (get) Token: 0x06003B20 RID: 15136 RVA: 0x0008E421 File Offset: 0x0008C621
		// (set) Token: 0x06003B21 RID: 15137 RVA: 0x0008E429 File Offset: 0x0008C629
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

		// Token: 0x1700160E RID: 5646
		// (get) Token: 0x06003B22 RID: 15138 RVA: 0x0008E432 File Offset: 0x0008C632
		// (set) Token: 0x06003B23 RID: 15139 RVA: 0x0008E43A File Offset: 0x0008C63A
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

		// Token: 0x1700160F RID: 5647
		// (get) Token: 0x06003B24 RID: 15140 RVA: 0x0008E443 File Offset: 0x0008C643
		// (set) Token: 0x06003B25 RID: 15141 RVA: 0x0008E44B File Offset: 0x0008C64B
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

		// Token: 0x17001610 RID: 5648
		// (get) Token: 0x06003B26 RID: 15142 RVA: 0x0008E454 File Offset: 0x0008C654
		// (set) Token: 0x06003B27 RID: 15143 RVA: 0x0008E45C File Offset: 0x0008C65C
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

		// Token: 0x17001611 RID: 5649
		// (get) Token: 0x06003B28 RID: 15144 RVA: 0x0008E465 File Offset: 0x0008C665
		// (set) Token: 0x06003B29 RID: 15145 RVA: 0x0008E46D File Offset: 0x0008C66D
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

		// Token: 0x17001612 RID: 5650
		// (get) Token: 0x06003B2A RID: 15146 RVA: 0x0008E476 File Offset: 0x0008C676
		// (set) Token: 0x06003B2B RID: 15147 RVA: 0x0008E47E File Offset: 0x0008C67E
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

		// Token: 0x17001613 RID: 5651
		// (get) Token: 0x06003B2C RID: 15148 RVA: 0x0008E487 File Offset: 0x0008C687
		// (set) Token: 0x06003B2D RID: 15149 RVA: 0x0008E48F File Offset: 0x0008C68F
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

		// Token: 0x17001614 RID: 5652
		// (get) Token: 0x06003B2E RID: 15150 RVA: 0x0008E498 File Offset: 0x0008C698
		// (set) Token: 0x06003B2F RID: 15151 RVA: 0x0008E4A0 File Offset: 0x0008C6A0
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

		// Token: 0x17001615 RID: 5653
		// (get) Token: 0x06003B30 RID: 15152 RVA: 0x0008E4A9 File Offset: 0x0008C6A9
		// (set) Token: 0x06003B31 RID: 15153 RVA: 0x0008E4B1 File Offset: 0x0008C6B1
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

		// Token: 0x17001616 RID: 5654
		// (get) Token: 0x06003B32 RID: 15154 RVA: 0x0008E4BA File Offset: 0x0008C6BA
		// (set) Token: 0x06003B33 RID: 15155 RVA: 0x0008E4C2 File Offset: 0x0008C6C2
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

		// Token: 0x17001617 RID: 5655
		// (get) Token: 0x06003B34 RID: 15156 RVA: 0x0008E4CB File Offset: 0x0008C6CB
		// (set) Token: 0x06003B35 RID: 15157 RVA: 0x0008E4D3 File Offset: 0x0008C6D3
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

		// Token: 0x17001618 RID: 5656
		// (get) Token: 0x06003B36 RID: 15158 RVA: 0x0008E4DC File Offset: 0x0008C6DC
		// (set) Token: 0x06003B37 RID: 15159 RVA: 0x0008E4E4 File Offset: 0x0008C6E4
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

		// Token: 0x17001619 RID: 5657
		// (get) Token: 0x06003B38 RID: 15160 RVA: 0x0008E4ED File Offset: 0x0008C6ED
		// (set) Token: 0x06003B39 RID: 15161 RVA: 0x0008E4F5 File Offset: 0x0008C6F5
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

		// Token: 0x1700161A RID: 5658
		// (get) Token: 0x06003B3A RID: 15162 RVA: 0x0008E4FE File Offset: 0x0008C6FE
		// (set) Token: 0x06003B3B RID: 15163 RVA: 0x0008E506 File Offset: 0x0008C706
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

		// Token: 0x1700161B RID: 5659
		// (get) Token: 0x06003B3C RID: 15164 RVA: 0x0008E50F File Offset: 0x0008C70F
		// (set) Token: 0x06003B3D RID: 15165 RVA: 0x0008E517 File Offset: 0x0008C717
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

		// Token: 0x1700161C RID: 5660
		// (get) Token: 0x06003B3E RID: 15166 RVA: 0x0008E520 File Offset: 0x0008C720
		// (set) Token: 0x06003B3F RID: 15167 RVA: 0x0008E528 File Offset: 0x0008C728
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

		// Token: 0x1700161D RID: 5661
		// (get) Token: 0x06003B40 RID: 15168 RVA: 0x0008E531 File Offset: 0x0008C731
		// (set) Token: 0x06003B41 RID: 15169 RVA: 0x0008E539 File Offset: 0x0008C739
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

		// Token: 0x1700161E RID: 5662
		// (get) Token: 0x06003B42 RID: 15170 RVA: 0x0008E542 File Offset: 0x0008C742
		// (set) Token: 0x06003B43 RID: 15171 RVA: 0x0008E54A File Offset: 0x0008C74A
		[XmlAttribute]
		public string from
		{
			get
			{
				return this.fromField;
			}
			set
			{
				this.fromField = value;
			}
		}

		// Token: 0x1700161F RID: 5663
		// (get) Token: 0x06003B44 RID: 15172 RVA: 0x0008E553 File Offset: 0x0008C753
		// (set) Token: 0x06003B45 RID: 15173 RVA: 0x0008E55B File Offset: 0x0008C75B
		[XmlAttribute]
		public string control1
		{
			get
			{
				return this.control1Field;
			}
			set
			{
				this.control1Field = value;
			}
		}

		// Token: 0x17001620 RID: 5664
		// (get) Token: 0x06003B46 RID: 15174 RVA: 0x0008E564 File Offset: 0x0008C764
		// (set) Token: 0x06003B47 RID: 15175 RVA: 0x0008E56C File Offset: 0x0008C76C
		[XmlAttribute]
		public string control2
		{
			get
			{
				return this.control2Field;
			}
			set
			{
				this.control2Field = value;
			}
		}

		// Token: 0x17001621 RID: 5665
		// (get) Token: 0x06003B48 RID: 15176 RVA: 0x0008E575 File Offset: 0x0008C775
		// (set) Token: 0x06003B49 RID: 15177 RVA: 0x0008E57D File Offset: 0x0008C77D
		[XmlAttribute]
		public string to
		{
			get
			{
				return this.toField;
			}
			set
			{
				this.toField = value;
			}
		}

		// Token: 0x0400251C RID: 9500
		private List<CT_Path> pathField;

		// Token: 0x0400251D RID: 9501
		private List<CT_Formulas> formulasField;

		// Token: 0x0400251E RID: 9502
		private List<CT_Handles> handlesField;

		// Token: 0x0400251F RID: 9503
		private List<CT_Fill> fillField;

		// Token: 0x04002520 RID: 9504
		private List<CT_Stroke> strokeField;

		// Token: 0x04002521 RID: 9505
		private List<CT_Shadow> shadowField;

		// Token: 0x04002522 RID: 9506
		private List<CT_Textbox> textboxField;

		// Token: 0x04002523 RID: 9507
		private List<CT_TextPath> textpathField;

		// Token: 0x04002524 RID: 9508
		private List<CT_ImageData> imagedataField;

		// Token: 0x04002525 RID: 9509
		private List<CT_Wrap> wrapField;

		// Token: 0x04002526 RID: 9510
		private List<CT_AnchorLock> anchorlockField;

		// Token: 0x04002527 RID: 9511
		private List<CT_Border> bordertopField;

		// Token: 0x04002528 RID: 9512
		private List<CT_Border> borderbottomField;

		// Token: 0x04002529 RID: 9513
		private List<CT_Border> borderleftField;

		// Token: 0x0400252A RID: 9514
		private List<CT_Border> borderrightField;

		// Token: 0x0400252B RID: 9515
		private List<CT_ClientData> clientDataField;

		// Token: 0x0400252C RID: 9516
		private List<CT_Rel> textdataField;

		// Token: 0x0400252D RID: 9517
		private string fromField;

		// Token: 0x0400252E RID: 9518
		private string control1Field;

		// Token: 0x0400252F RID: 9519
		private string control2Field;

		// Token: 0x04002530 RID: 9520
		private string toField;
	}
}
