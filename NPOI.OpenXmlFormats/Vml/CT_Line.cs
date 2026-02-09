using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml.Serialization;
using NPOI.OpenXmlFormats.Vml.Presentation;
using NPOI.OpenXmlFormats.Vml.Spreadsheet;
using NPOI.OpenXmlFormats.Vml.Wordprocessing;

namespace NPOI.OpenXmlFormats.Vml
{
	// Token: 0x020005C1 RID: 1473
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:vml", IsNullable = true)]
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml")]
	[Serializable]
	public class CT_Line
	{
		// Token: 0x1700163F RID: 5695
		// (get) Token: 0x06003B86 RID: 15238 RVA: 0x0008E783 File Offset: 0x0008C983
		// (set) Token: 0x06003B87 RID: 15239 RVA: 0x0008E78B File Offset: 0x0008C98B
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

		// Token: 0x17001640 RID: 5696
		// (get) Token: 0x06003B88 RID: 15240 RVA: 0x0008E794 File Offset: 0x0008C994
		// (set) Token: 0x06003B89 RID: 15241 RVA: 0x0008E79C File Offset: 0x0008C99C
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

		// Token: 0x17001641 RID: 5697
		// (get) Token: 0x06003B8A RID: 15242 RVA: 0x0008E7A5 File Offset: 0x0008C9A5
		// (set) Token: 0x06003B8B RID: 15243 RVA: 0x0008E7AD File Offset: 0x0008C9AD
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

		// Token: 0x17001642 RID: 5698
		// (get) Token: 0x06003B8C RID: 15244 RVA: 0x0008E7B6 File Offset: 0x0008C9B6
		// (set) Token: 0x06003B8D RID: 15245 RVA: 0x0008E7BE File Offset: 0x0008C9BE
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

		// Token: 0x17001643 RID: 5699
		// (get) Token: 0x06003B8E RID: 15246 RVA: 0x0008E7C7 File Offset: 0x0008C9C7
		// (set) Token: 0x06003B8F RID: 15247 RVA: 0x0008E7CF File Offset: 0x0008C9CF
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

		// Token: 0x17001644 RID: 5700
		// (get) Token: 0x06003B90 RID: 15248 RVA: 0x0008E7D8 File Offset: 0x0008C9D8
		// (set) Token: 0x06003B91 RID: 15249 RVA: 0x0008E7E0 File Offset: 0x0008C9E0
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

		// Token: 0x17001645 RID: 5701
		// (get) Token: 0x06003B92 RID: 15250 RVA: 0x0008E7E9 File Offset: 0x0008C9E9
		// (set) Token: 0x06003B93 RID: 15251 RVA: 0x0008E7F1 File Offset: 0x0008C9F1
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

		// Token: 0x17001646 RID: 5702
		// (get) Token: 0x06003B94 RID: 15252 RVA: 0x0008E7FA File Offset: 0x0008C9FA
		// (set) Token: 0x06003B95 RID: 15253 RVA: 0x0008E802 File Offset: 0x0008CA02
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

		// Token: 0x17001647 RID: 5703
		// (get) Token: 0x06003B96 RID: 15254 RVA: 0x0008E80B File Offset: 0x0008CA0B
		// (set) Token: 0x06003B97 RID: 15255 RVA: 0x0008E813 File Offset: 0x0008CA13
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

		// Token: 0x17001648 RID: 5704
		// (get) Token: 0x06003B98 RID: 15256 RVA: 0x0008E81C File Offset: 0x0008CA1C
		// (set) Token: 0x06003B99 RID: 15257 RVA: 0x0008E824 File Offset: 0x0008CA24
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

		// Token: 0x17001649 RID: 5705
		// (get) Token: 0x06003B9A RID: 15258 RVA: 0x0008E82D File Offset: 0x0008CA2D
		// (set) Token: 0x06003B9B RID: 15259 RVA: 0x0008E835 File Offset: 0x0008CA35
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

		// Token: 0x1700164A RID: 5706
		// (get) Token: 0x06003B9C RID: 15260 RVA: 0x0008E83E File Offset: 0x0008CA3E
		// (set) Token: 0x06003B9D RID: 15261 RVA: 0x0008E846 File Offset: 0x0008CA46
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

		// Token: 0x1700164B RID: 5707
		// (get) Token: 0x06003B9E RID: 15262 RVA: 0x0008E84F File Offset: 0x0008CA4F
		// (set) Token: 0x06003B9F RID: 15263 RVA: 0x0008E857 File Offset: 0x0008CA57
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

		// Token: 0x1700164C RID: 5708
		// (get) Token: 0x06003BA0 RID: 15264 RVA: 0x0008E860 File Offset: 0x0008CA60
		// (set) Token: 0x06003BA1 RID: 15265 RVA: 0x0008E868 File Offset: 0x0008CA68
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

		// Token: 0x1700164D RID: 5709
		// (get) Token: 0x06003BA2 RID: 15266 RVA: 0x0008E871 File Offset: 0x0008CA71
		// (set) Token: 0x06003BA3 RID: 15267 RVA: 0x0008E879 File Offset: 0x0008CA79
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

		// Token: 0x1700164E RID: 5710
		// (get) Token: 0x06003BA4 RID: 15268 RVA: 0x0008E882 File Offset: 0x0008CA82
		// (set) Token: 0x06003BA5 RID: 15269 RVA: 0x0008E88A File Offset: 0x0008CA8A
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

		// Token: 0x1700164F RID: 5711
		// (get) Token: 0x06003BA6 RID: 15270 RVA: 0x0008E893 File Offset: 0x0008CA93
		// (set) Token: 0x06003BA7 RID: 15271 RVA: 0x0008E89B File Offset: 0x0008CA9B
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

		// Token: 0x17001650 RID: 5712
		// (get) Token: 0x06003BA8 RID: 15272 RVA: 0x0008E8A4 File Offset: 0x0008CAA4
		// (set) Token: 0x06003BA9 RID: 15273 RVA: 0x0008E8AC File Offset: 0x0008CAAC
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

		// Token: 0x17001651 RID: 5713
		// (get) Token: 0x06003BAA RID: 15274 RVA: 0x0008E8B5 File Offset: 0x0008CAB5
		// (set) Token: 0x06003BAB RID: 15275 RVA: 0x0008E8BD File Offset: 0x0008CABD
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

		// Token: 0x0400254E RID: 9550
		private List<CT_Path> pathField;

		// Token: 0x0400254F RID: 9551
		private List<CT_Formulas> formulasField;

		// Token: 0x04002550 RID: 9552
		private List<CT_Handles> handlesField;

		// Token: 0x04002551 RID: 9553
		private List<CT_Fill> fillField;

		// Token: 0x04002552 RID: 9554
		private List<CT_Stroke> strokeField;

		// Token: 0x04002553 RID: 9555
		private List<CT_Shadow> shadowField;

		// Token: 0x04002554 RID: 9556
		private List<CT_Textbox> textboxField;

		// Token: 0x04002555 RID: 9557
		private List<CT_TextPath> textpathField;

		// Token: 0x04002556 RID: 9558
		private List<CT_ImageData> imagedataField;

		// Token: 0x04002557 RID: 9559
		private List<CT_Wrap> wrapField;

		// Token: 0x04002558 RID: 9560
		private List<CT_AnchorLock> anchorlockField;

		// Token: 0x04002559 RID: 9561
		private List<CT_Border> bordertopField;

		// Token: 0x0400255A RID: 9562
		private List<CT_Border> borderbottomField;

		// Token: 0x0400255B RID: 9563
		private List<CT_Border> borderleftField;

		// Token: 0x0400255C RID: 9564
		private List<CT_Border> borderrightField;

		// Token: 0x0400255D RID: 9565
		private List<CT_ClientData> clientDataField;

		// Token: 0x0400255E RID: 9566
		private List<CT_Rel> textdataField;

		// Token: 0x0400255F RID: 9567
		private string fromField;

		// Token: 0x04002560 RID: 9568
		private string toField;
	}
}
