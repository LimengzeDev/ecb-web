using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200041B RID: 1051
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_GroupShapeProperties
	{
		// Token: 0x06002901 RID: 10497 RVA: 0x0006E568 File Offset: 0x0006C768
		public static CT_GroupShapeProperties Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_GroupShapeProperties ct_GroupShapeProperties = new CT_GroupShapeProperties();
			if (node.Attributes["bwMode"] != null)
			{
				ct_GroupShapeProperties.bwMode = (ST_BlackWhiteMode)Enum.Parse(typeof(ST_BlackWhiteMode), node.Attributes["bwMode"].Value);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "xfrm")
				{
					ct_GroupShapeProperties.xfrm = CT_GroupTransform2D.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "noFill")
				{
					ct_GroupShapeProperties.noFill = new CT_NoFillProperties();
				}
				else if (xmlNode.LocalName == "solidFill")
				{
					ct_GroupShapeProperties.solidFill = CT_SolidColorFillProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "gradFill")
				{
					ct_GroupShapeProperties.gradFill = CT_GradientFillProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "blipFill")
				{
					ct_GroupShapeProperties.blipFill = CT_BlipFillProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pattFill")
				{
					ct_GroupShapeProperties.pattFill = CT_PatternFillProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "grpFill")
				{
					ct_GroupShapeProperties.grpFill = new CT_GroupFillProperties();
				}
				else if (xmlNode.LocalName == "effectLst")
				{
					ct_GroupShapeProperties.effectLst = CT_EffectList.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "effectDag")
				{
					ct_GroupShapeProperties.effectDag = CT_EffectContainer.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "scene3d")
				{
					ct_GroupShapeProperties.scene3d = CT_Scene3D.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_GroupShapeProperties.extLst = CT_OfficeArtExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_GroupShapeProperties;
		}

		// Token: 0x06002902 RID: 10498 RVA: 0x0006E794 File Offset: 0x0006C994
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			if (this.bwMode != ST_BlackWhiteMode.none)
			{
				XmlHelper.WriteAttribute(sw, "bwMode", this.bwMode.ToString());
			}
			sw.Write(">");
			if (this.xfrm != null)
			{
				this.xfrm.Write(sw, "xfrm");
			}
			if (this.noFill != null)
			{
				sw.Write("<a:noFill/>");
			}
			if (this.solidFill != null)
			{
				this.solidFill.Write(sw, "solidFill");
			}
			if (this.gradFill != null)
			{
				this.gradFill.Write(sw, "gradFill");
			}
			if (this.blipFill != null)
			{
				this.blipFill.Write(sw, "a:blipFill");
			}
			if (this.pattFill != null)
			{
				this.pattFill.Write(sw, "pattFill");
			}
			if (this.grpFill != null)
			{
				sw.Write("<a:grpFill/>");
			}
			if (this.effectLst != null)
			{
				this.effectLst.Write(sw, "effectLst");
			}
			if (this.effectDag != null)
			{
				this.effectDag.Write(sw, "effectDag");
			}
			if (this.scene3d != null)
			{
				this.scene3d.Write(sw, "scene3d");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x06002904 RID: 10500 RVA: 0x0006E900 File Offset: 0x0006CB00
		public CT_GroupTransform2D AddNewXfrm()
		{
			this.xfrmField = new CT_GroupTransform2D();
			return this.xfrmField;
		}

		// Token: 0x17000EC2 RID: 3778
		// (get) Token: 0x06002905 RID: 10501 RVA: 0x0006E913 File Offset: 0x0006CB13
		// (set) Token: 0x06002906 RID: 10502 RVA: 0x0006E91B File Offset: 0x0006CB1B
		[XmlElement(Order = 0)]
		public CT_GroupTransform2D xfrm
		{
			get
			{
				return this.xfrmField;
			}
			set
			{
				this.xfrmField = value;
			}
		}

		// Token: 0x17000EC3 RID: 3779
		// (get) Token: 0x06002907 RID: 10503 RVA: 0x0006E924 File Offset: 0x0006CB24
		// (set) Token: 0x06002908 RID: 10504 RVA: 0x0006E92C File Offset: 0x0006CB2C
		[XmlElement(Order = 1)]
		public CT_NoFillProperties noFill
		{
			get
			{
				return this.noFillField;
			}
			set
			{
				this.noFillField = value;
			}
		}

		// Token: 0x17000EC4 RID: 3780
		// (get) Token: 0x06002909 RID: 10505 RVA: 0x0006E935 File Offset: 0x0006CB35
		// (set) Token: 0x0600290A RID: 10506 RVA: 0x0006E93D File Offset: 0x0006CB3D
		[XmlElement(Order = 2)]
		public CT_SolidColorFillProperties solidFill
		{
			get
			{
				return this.solidFillField;
			}
			set
			{
				this.solidFillField = value;
			}
		}

		// Token: 0x17000EC5 RID: 3781
		// (get) Token: 0x0600290B RID: 10507 RVA: 0x0006E946 File Offset: 0x0006CB46
		// (set) Token: 0x0600290C RID: 10508 RVA: 0x0006E94E File Offset: 0x0006CB4E
		[XmlElement(Order = 3)]
		public CT_GradientFillProperties gradFill
		{
			get
			{
				return this.gradFillField;
			}
			set
			{
				this.gradFillField = value;
			}
		}

		// Token: 0x17000EC6 RID: 3782
		// (get) Token: 0x0600290D RID: 10509 RVA: 0x0006E957 File Offset: 0x0006CB57
		// (set) Token: 0x0600290E RID: 10510 RVA: 0x0006E95F File Offset: 0x0006CB5F
		[XmlElement(Order = 4)]
		public CT_BlipFillProperties blipFill
		{
			get
			{
				return this.blipFillField;
			}
			set
			{
				this.blipFillField = value;
			}
		}

		// Token: 0x17000EC7 RID: 3783
		// (get) Token: 0x0600290F RID: 10511 RVA: 0x0006E968 File Offset: 0x0006CB68
		// (set) Token: 0x06002910 RID: 10512 RVA: 0x0006E970 File Offset: 0x0006CB70
		[XmlElement(Order = 5)]
		public CT_PatternFillProperties pattFill
		{
			get
			{
				return this.pattFillField;
			}
			set
			{
				this.pattFillField = value;
			}
		}

		// Token: 0x17000EC8 RID: 3784
		// (get) Token: 0x06002911 RID: 10513 RVA: 0x0006E979 File Offset: 0x0006CB79
		// (set) Token: 0x06002912 RID: 10514 RVA: 0x0006E981 File Offset: 0x0006CB81
		[XmlElement(Order = 6)]
		public CT_GroupFillProperties grpFill
		{
			get
			{
				return this.grpFillField;
			}
			set
			{
				this.grpFillField = value;
			}
		}

		// Token: 0x17000EC9 RID: 3785
		// (get) Token: 0x06002913 RID: 10515 RVA: 0x0006E98A File Offset: 0x0006CB8A
		// (set) Token: 0x06002914 RID: 10516 RVA: 0x0006E992 File Offset: 0x0006CB92
		[XmlElement(Order = 7)]
		public CT_EffectList effectLst
		{
			get
			{
				return this.effectLstField;
			}
			set
			{
				this.effectLstField = value;
			}
		}

		// Token: 0x17000ECA RID: 3786
		// (get) Token: 0x06002915 RID: 10517 RVA: 0x0006E99B File Offset: 0x0006CB9B
		// (set) Token: 0x06002916 RID: 10518 RVA: 0x0006E9A3 File Offset: 0x0006CBA3
		[XmlElement(Order = 8)]
		public CT_EffectContainer effectDag
		{
			get
			{
				return this.effectDagField;
			}
			set
			{
				this.effectDagField = value;
			}
		}

		// Token: 0x17000ECB RID: 3787
		// (get) Token: 0x06002917 RID: 10519 RVA: 0x0006E9AC File Offset: 0x0006CBAC
		// (set) Token: 0x06002918 RID: 10520 RVA: 0x0006E9B4 File Offset: 0x0006CBB4
		[XmlElement(Order = 9)]
		public CT_Scene3D scene3d
		{
			get
			{
				return this.scene3dField;
			}
			set
			{
				this.scene3dField = value;
			}
		}

		// Token: 0x17000ECC RID: 3788
		// (get) Token: 0x06002919 RID: 10521 RVA: 0x0006E9BD File Offset: 0x0006CBBD
		// (set) Token: 0x0600291A RID: 10522 RVA: 0x0006E9C5 File Offset: 0x0006CBC5
		[XmlElement(Order = 10)]
		public CT_OfficeArtExtensionList extLst
		{
			get
			{
				return this.extLstField;
			}
			set
			{
				this.extLstField = value;
			}
		}

		// Token: 0x17000ECD RID: 3789
		// (get) Token: 0x0600291B RID: 10523 RVA: 0x0006E9CE File Offset: 0x0006CBCE
		// (set) Token: 0x0600291C RID: 10524 RVA: 0x0006E9D6 File Offset: 0x0006CBD6
		[XmlAttribute]
		public ST_BlackWhiteMode bwMode
		{
			get
			{
				return this.bwModeField;
			}
			set
			{
				this.bwModeField = value;
			}
		}

		// Token: 0x17000ECE RID: 3790
		// (get) Token: 0x0600291D RID: 10525 RVA: 0x0006E9DF File Offset: 0x0006CBDF
		// (set) Token: 0x0600291E RID: 10526 RVA: 0x0006E9E7 File Offset: 0x0006CBE7
		[XmlIgnore]
		public bool bwModeSpecified
		{
			get
			{
				return this.bwModeFieldSpecified;
			}
			set
			{
				this.bwModeFieldSpecified = value;
			}
		}

		// Token: 0x04001ABC RID: 6844
		private CT_GroupTransform2D xfrmField;

		// Token: 0x04001ABD RID: 6845
		private CT_NoFillProperties noFillField;

		// Token: 0x04001ABE RID: 6846
		private CT_SolidColorFillProperties solidFillField;

		// Token: 0x04001ABF RID: 6847
		private CT_GradientFillProperties gradFillField;

		// Token: 0x04001AC0 RID: 6848
		private CT_BlipFillProperties blipFillField;

		// Token: 0x04001AC1 RID: 6849
		private CT_PatternFillProperties pattFillField;

		// Token: 0x04001AC2 RID: 6850
		private CT_GroupFillProperties grpFillField;

		// Token: 0x04001AC3 RID: 6851
		private CT_EffectList effectLstField;

		// Token: 0x04001AC4 RID: 6852
		private CT_EffectContainer effectDagField;

		// Token: 0x04001AC5 RID: 6853
		private CT_Scene3D scene3dField;

		// Token: 0x04001AC6 RID: 6854
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x04001AC7 RID: 6855
		private ST_BlackWhiteMode bwModeField;

		// Token: 0x04001AC8 RID: 6856
		private bool bwModeFieldSpecified;
	}
}
