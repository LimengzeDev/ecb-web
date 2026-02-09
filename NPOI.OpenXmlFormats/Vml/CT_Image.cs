using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml.Serialization;
using NPOI.OpenXmlFormats.Vml.Presentation;
using NPOI.OpenXmlFormats.Vml.Spreadsheet;
using NPOI.OpenXmlFormats.Vml.Wordprocessing;

namespace NPOI.OpenXmlFormats.Vml
{
	// Token: 0x020005C0 RID: 1472
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:vml", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:schemas-microsoft-com:vml")]
	[Serializable]
	public class CT_Image
	{
		// Token: 0x17001622 RID: 5666
		// (get) Token: 0x06003B4B RID: 15179 RVA: 0x0008E58E File Offset: 0x0008C78E
		// (set) Token: 0x06003B4C RID: 15180 RVA: 0x0008E596 File Offset: 0x0008C796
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

		// Token: 0x17001623 RID: 5667
		// (get) Token: 0x06003B4D RID: 15181 RVA: 0x0008E59F File Offset: 0x0008C79F
		// (set) Token: 0x06003B4E RID: 15182 RVA: 0x0008E5A7 File Offset: 0x0008C7A7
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

		// Token: 0x17001624 RID: 5668
		// (get) Token: 0x06003B4F RID: 15183 RVA: 0x0008E5B0 File Offset: 0x0008C7B0
		// (set) Token: 0x06003B50 RID: 15184 RVA: 0x0008E5B8 File Offset: 0x0008C7B8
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

		// Token: 0x17001625 RID: 5669
		// (get) Token: 0x06003B51 RID: 15185 RVA: 0x0008E5C1 File Offset: 0x0008C7C1
		// (set) Token: 0x06003B52 RID: 15186 RVA: 0x0008E5C9 File Offset: 0x0008C7C9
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

		// Token: 0x17001626 RID: 5670
		// (get) Token: 0x06003B53 RID: 15187 RVA: 0x0008E5D2 File Offset: 0x0008C7D2
		// (set) Token: 0x06003B54 RID: 15188 RVA: 0x0008E5DA File Offset: 0x0008C7DA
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

		// Token: 0x17001627 RID: 5671
		// (get) Token: 0x06003B55 RID: 15189 RVA: 0x0008E5E3 File Offset: 0x0008C7E3
		// (set) Token: 0x06003B56 RID: 15190 RVA: 0x0008E5EB File Offset: 0x0008C7EB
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

		// Token: 0x17001628 RID: 5672
		// (get) Token: 0x06003B57 RID: 15191 RVA: 0x0008E5F4 File Offset: 0x0008C7F4
		// (set) Token: 0x06003B58 RID: 15192 RVA: 0x0008E5FC File Offset: 0x0008C7FC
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

		// Token: 0x17001629 RID: 5673
		// (get) Token: 0x06003B59 RID: 15193 RVA: 0x0008E605 File Offset: 0x0008C805
		// (set) Token: 0x06003B5A RID: 15194 RVA: 0x0008E60D File Offset: 0x0008C80D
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

		// Token: 0x1700162A RID: 5674
		// (get) Token: 0x06003B5B RID: 15195 RVA: 0x0008E616 File Offset: 0x0008C816
		// (set) Token: 0x06003B5C RID: 15196 RVA: 0x0008E61E File Offset: 0x0008C81E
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

		// Token: 0x1700162B RID: 5675
		// (get) Token: 0x06003B5D RID: 15197 RVA: 0x0008E627 File Offset: 0x0008C827
		// (set) Token: 0x06003B5E RID: 15198 RVA: 0x0008E62F File Offset: 0x0008C82F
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

		// Token: 0x1700162C RID: 5676
		// (get) Token: 0x06003B5F RID: 15199 RVA: 0x0008E638 File Offset: 0x0008C838
		// (set) Token: 0x06003B60 RID: 15200 RVA: 0x0008E640 File Offset: 0x0008C840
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

		// Token: 0x1700162D RID: 5677
		// (get) Token: 0x06003B61 RID: 15201 RVA: 0x0008E649 File Offset: 0x0008C849
		// (set) Token: 0x06003B62 RID: 15202 RVA: 0x0008E651 File Offset: 0x0008C851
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

		// Token: 0x1700162E RID: 5678
		// (get) Token: 0x06003B63 RID: 15203 RVA: 0x0008E65A File Offset: 0x0008C85A
		// (set) Token: 0x06003B64 RID: 15204 RVA: 0x0008E662 File Offset: 0x0008C862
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

		// Token: 0x1700162F RID: 5679
		// (get) Token: 0x06003B65 RID: 15205 RVA: 0x0008E66B File Offset: 0x0008C86B
		// (set) Token: 0x06003B66 RID: 15206 RVA: 0x0008E673 File Offset: 0x0008C873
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

		// Token: 0x17001630 RID: 5680
		// (get) Token: 0x06003B67 RID: 15207 RVA: 0x0008E67C File Offset: 0x0008C87C
		// (set) Token: 0x06003B68 RID: 15208 RVA: 0x0008E684 File Offset: 0x0008C884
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

		// Token: 0x17001631 RID: 5681
		// (get) Token: 0x06003B69 RID: 15209 RVA: 0x0008E68D File Offset: 0x0008C88D
		// (set) Token: 0x06003B6A RID: 15210 RVA: 0x0008E695 File Offset: 0x0008C895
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

		// Token: 0x17001632 RID: 5682
		// (get) Token: 0x06003B6B RID: 15211 RVA: 0x0008E69E File Offset: 0x0008C89E
		// (set) Token: 0x06003B6C RID: 15212 RVA: 0x0008E6A6 File Offset: 0x0008C8A6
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

		// Token: 0x17001633 RID: 5683
		// (get) Token: 0x06003B6D RID: 15213 RVA: 0x0008E6AF File Offset: 0x0008C8AF
		// (set) Token: 0x06003B6E RID: 15214 RVA: 0x0008E6B7 File Offset: 0x0008C8B7
		[XmlAttribute]
		public string src
		{
			get
			{
				return this.srcField;
			}
			set
			{
				this.srcField = value;
			}
		}

		// Token: 0x17001634 RID: 5684
		// (get) Token: 0x06003B6F RID: 15215 RVA: 0x0008E6C0 File Offset: 0x0008C8C0
		// (set) Token: 0x06003B70 RID: 15216 RVA: 0x0008E6C8 File Offset: 0x0008C8C8
		[XmlAttribute]
		public string cropleft
		{
			get
			{
				return this.cropleftField;
			}
			set
			{
				this.cropleftField = value;
			}
		}

		// Token: 0x17001635 RID: 5685
		// (get) Token: 0x06003B71 RID: 15217 RVA: 0x0008E6D1 File Offset: 0x0008C8D1
		// (set) Token: 0x06003B72 RID: 15218 RVA: 0x0008E6D9 File Offset: 0x0008C8D9
		[XmlAttribute]
		public string croptop
		{
			get
			{
				return this.croptopField;
			}
			set
			{
				this.croptopField = value;
			}
		}

		// Token: 0x17001636 RID: 5686
		// (get) Token: 0x06003B73 RID: 15219 RVA: 0x0008E6E2 File Offset: 0x0008C8E2
		// (set) Token: 0x06003B74 RID: 15220 RVA: 0x0008E6EA File Offset: 0x0008C8EA
		[XmlAttribute]
		public string cropright
		{
			get
			{
				return this.croprightField;
			}
			set
			{
				this.croprightField = value;
			}
		}

		// Token: 0x17001637 RID: 5687
		// (get) Token: 0x06003B75 RID: 15221 RVA: 0x0008E6F3 File Offset: 0x0008C8F3
		// (set) Token: 0x06003B76 RID: 15222 RVA: 0x0008E6FB File Offset: 0x0008C8FB
		[XmlAttribute]
		public string cropbottom
		{
			get
			{
				return this.cropbottomField;
			}
			set
			{
				this.cropbottomField = value;
			}
		}

		// Token: 0x17001638 RID: 5688
		// (get) Token: 0x06003B77 RID: 15223 RVA: 0x0008E704 File Offset: 0x0008C904
		// (set) Token: 0x06003B78 RID: 15224 RVA: 0x0008E70C File Offset: 0x0008C90C
		[XmlAttribute]
		public string gain
		{
			get
			{
				return this.gainField;
			}
			set
			{
				this.gainField = value;
			}
		}

		// Token: 0x17001639 RID: 5689
		// (get) Token: 0x06003B79 RID: 15225 RVA: 0x0008E715 File Offset: 0x0008C915
		// (set) Token: 0x06003B7A RID: 15226 RVA: 0x0008E71D File Offset: 0x0008C91D
		[XmlAttribute]
		public string blacklevel
		{
			get
			{
				return this.blacklevelField;
			}
			set
			{
				this.blacklevelField = value;
			}
		}

		// Token: 0x1700163A RID: 5690
		// (get) Token: 0x06003B7B RID: 15227 RVA: 0x0008E726 File Offset: 0x0008C926
		// (set) Token: 0x06003B7C RID: 15228 RVA: 0x0008E72E File Offset: 0x0008C92E
		[XmlAttribute]
		public string gamma
		{
			get
			{
				return this.gammaField;
			}
			set
			{
				this.gammaField = value;
			}
		}

		// Token: 0x1700163B RID: 5691
		// (get) Token: 0x06003B7D RID: 15229 RVA: 0x0008E737 File Offset: 0x0008C937
		// (set) Token: 0x06003B7E RID: 15230 RVA: 0x0008E73F File Offset: 0x0008C93F
		[XmlAttribute]
		public ST_TrueFalse grayscale
		{
			get
			{
				return this.grayscaleField;
			}
			set
			{
				this.grayscaleField = value;
			}
		}

		// Token: 0x1700163C RID: 5692
		// (get) Token: 0x06003B7F RID: 15231 RVA: 0x0008E748 File Offset: 0x0008C948
		// (set) Token: 0x06003B80 RID: 15232 RVA: 0x0008E750 File Offset: 0x0008C950
		[XmlIgnore]
		public bool grayscaleSpecified
		{
			get
			{
				return this.grayscaleFieldSpecified;
			}
			set
			{
				this.grayscaleFieldSpecified = value;
			}
		}

		// Token: 0x1700163D RID: 5693
		// (get) Token: 0x06003B81 RID: 15233 RVA: 0x0008E759 File Offset: 0x0008C959
		// (set) Token: 0x06003B82 RID: 15234 RVA: 0x0008E761 File Offset: 0x0008C961
		[XmlAttribute]
		public ST_TrueFalse bilevel
		{
			get
			{
				return this.bilevelField;
			}
			set
			{
				this.bilevelField = value;
			}
		}

		// Token: 0x1700163E RID: 5694
		// (get) Token: 0x06003B83 RID: 15235 RVA: 0x0008E76A File Offset: 0x0008C96A
		// (set) Token: 0x06003B84 RID: 15236 RVA: 0x0008E772 File Offset: 0x0008C972
		[XmlIgnore]
		public bool bilevelSpecified
		{
			get
			{
				return this.bilevelFieldSpecified;
			}
			set
			{
				this.bilevelFieldSpecified = value;
			}
		}

		// Token: 0x04002531 RID: 9521
		private List<CT_Path> pathField;

		// Token: 0x04002532 RID: 9522
		private List<CT_Formulas> formulasField;

		// Token: 0x04002533 RID: 9523
		private List<CT_Handles> handlesField;

		// Token: 0x04002534 RID: 9524
		private List<CT_Fill> fillField;

		// Token: 0x04002535 RID: 9525
		private List<CT_Stroke> strokeField;

		// Token: 0x04002536 RID: 9526
		private List<CT_Shadow> shadowField;

		// Token: 0x04002537 RID: 9527
		private List<CT_Textbox> textboxField;

		// Token: 0x04002538 RID: 9528
		private List<CT_TextPath> textpathField;

		// Token: 0x04002539 RID: 9529
		private List<CT_ImageData> imagedataField;

		// Token: 0x0400253A RID: 9530
		private List<CT_Wrap> wrapField;

		// Token: 0x0400253B RID: 9531
		private List<CT_AnchorLock> anchorlockField;

		// Token: 0x0400253C RID: 9532
		private List<CT_Border> bordertopField;

		// Token: 0x0400253D RID: 9533
		private List<CT_Border> borderbottomField;

		// Token: 0x0400253E RID: 9534
		private List<CT_Border> borderleftField;

		// Token: 0x0400253F RID: 9535
		private List<CT_Border> borderrightField;

		// Token: 0x04002540 RID: 9536
		private List<CT_ClientData> clientDataField;

		// Token: 0x04002541 RID: 9537
		private List<CT_Rel> textdataField;

		// Token: 0x04002542 RID: 9538
		private string srcField;

		// Token: 0x04002543 RID: 9539
		private string cropleftField;

		// Token: 0x04002544 RID: 9540
		private string croptopField;

		// Token: 0x04002545 RID: 9541
		private string croprightField;

		// Token: 0x04002546 RID: 9542
		private string cropbottomField;

		// Token: 0x04002547 RID: 9543
		private string gainField;

		// Token: 0x04002548 RID: 9544
		private string blacklevelField;

		// Token: 0x04002549 RID: 9545
		private string gammaField;

		// Token: 0x0400254A RID: 9546
		private ST_TrueFalse grayscaleField;

		// Token: 0x0400254B RID: 9547
		private bool grayscaleFieldSpecified;

		// Token: 0x0400254C RID: 9548
		private ST_TrueFalse bilevelField;

		// Token: 0x0400254D RID: 9549
		private bool bilevelFieldSpecified;
	}
}
