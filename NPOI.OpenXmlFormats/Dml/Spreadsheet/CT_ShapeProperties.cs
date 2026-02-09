using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Spreadsheet
{
	// Token: 0x02000421 RID: 1057
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing")]
	[Serializable]
	public class CT_ShapeProperties
	{
		// Token: 0x06002962 RID: 10594 RVA: 0x0006F38A File Offset: 0x0006D58A
		public CT_PresetGeometry2D AddNewPrstGeom()
		{
			this.prstGeomField = new CT_PresetGeometry2D();
			return this.prstGeomField;
		}

		// Token: 0x06002963 RID: 10595 RVA: 0x0006F39D File Offset: 0x0006D59D
		public CT_Transform2D AddNewXfrm()
		{
			this.xfrmField = new CT_Transform2D();
			return this.xfrmField;
		}

		// Token: 0x06002964 RID: 10596 RVA: 0x0006F3B0 File Offset: 0x0006D5B0
		public CT_SolidColorFillProperties AddNewSolidFill()
		{
			this.solidFillField = new CT_SolidColorFillProperties();
			return this.solidFillField;
		}

		// Token: 0x06002965 RID: 10597 RVA: 0x0006F3C3 File Offset: 0x0006D5C3
		public bool IsSetPattFill()
		{
			return this.pattFillField != null;
		}

		// Token: 0x06002966 RID: 10598 RVA: 0x0006F3D1 File Offset: 0x0006D5D1
		public bool IsSetSolidFill()
		{
			return this.solidFillField != null;
		}

		// Token: 0x06002967 RID: 10599 RVA: 0x0006F3DF File Offset: 0x0006D5DF
		public bool IsSetLn()
		{
			return this.lnField != null;
		}

		// Token: 0x06002968 RID: 10600 RVA: 0x0006F3ED File Offset: 0x0006D5ED
		public CT_LineProperties AddNewLn()
		{
			this.lnField = new CT_LineProperties();
			return this.lnField;
		}

		// Token: 0x06002969 RID: 10601 RVA: 0x0006F400 File Offset: 0x0006D600
		public void unsetPattFill()
		{
			this.pattFill = null;
		}

		// Token: 0x0600296A RID: 10602 RVA: 0x0006F409 File Offset: 0x0006D609
		public void unsetSolidFill()
		{
			this.solidFill = null;
		}

		// Token: 0x17000EE7 RID: 3815
		// (get) Token: 0x0600296B RID: 10603 RVA: 0x0006F412 File Offset: 0x0006D612
		// (set) Token: 0x0600296C RID: 10604 RVA: 0x0006F41A File Offset: 0x0006D61A
		[XmlElement(Order = 0)]
		public CT_Transform2D xfrm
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

		// Token: 0x17000EE8 RID: 3816
		// (get) Token: 0x0600296D RID: 10605 RVA: 0x0006F423 File Offset: 0x0006D623
		// (set) Token: 0x0600296E RID: 10606 RVA: 0x0006F42B File Offset: 0x0006D62B
		[XmlElement(Order = 1)]
		public CT_CustomGeometry2D custGeom
		{
			get
			{
				return this.custGeomField;
			}
			set
			{
				this.custGeomField = value;
			}
		}

		// Token: 0x17000EE9 RID: 3817
		// (get) Token: 0x0600296F RID: 10607 RVA: 0x0006F434 File Offset: 0x0006D634
		// (set) Token: 0x06002970 RID: 10608 RVA: 0x0006F43C File Offset: 0x0006D63C
		[XmlElement(Order = 2)]
		public CT_PresetGeometry2D prstGeom
		{
			get
			{
				return this.prstGeomField;
			}
			set
			{
				this.prstGeomField = value;
			}
		}

		// Token: 0x17000EEA RID: 3818
		// (get) Token: 0x06002971 RID: 10609 RVA: 0x0006F445 File Offset: 0x0006D645
		// (set) Token: 0x06002972 RID: 10610 RVA: 0x0006F44D File Offset: 0x0006D64D
		[XmlElement(Order = 3)]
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

		// Token: 0x17000EEB RID: 3819
		// (get) Token: 0x06002973 RID: 10611 RVA: 0x0006F456 File Offset: 0x0006D656
		// (set) Token: 0x06002974 RID: 10612 RVA: 0x0006F45E File Offset: 0x0006D65E
		[XmlElement(Order = 4)]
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

		// Token: 0x17000EEC RID: 3820
		// (get) Token: 0x06002975 RID: 10613 RVA: 0x0006F467 File Offset: 0x0006D667
		// (set) Token: 0x06002976 RID: 10614 RVA: 0x0006F46F File Offset: 0x0006D66F
		[XmlElement(Order = 5)]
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

		// Token: 0x17000EED RID: 3821
		// (get) Token: 0x06002977 RID: 10615 RVA: 0x0006F478 File Offset: 0x0006D678
		// (set) Token: 0x06002978 RID: 10616 RVA: 0x0006F480 File Offset: 0x0006D680
		[XmlElement(Order = 6)]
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

		// Token: 0x17000EEE RID: 3822
		// (get) Token: 0x06002979 RID: 10617 RVA: 0x0006F489 File Offset: 0x0006D689
		// (set) Token: 0x0600297A RID: 10618 RVA: 0x0006F491 File Offset: 0x0006D691
		[XmlElement(Order = 7)]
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

		// Token: 0x17000EEF RID: 3823
		// (get) Token: 0x0600297B RID: 10619 RVA: 0x0006F49A File Offset: 0x0006D69A
		// (set) Token: 0x0600297C RID: 10620 RVA: 0x0006F4A2 File Offset: 0x0006D6A2
		[XmlElement(Order = 8)]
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

		// Token: 0x17000EF0 RID: 3824
		// (get) Token: 0x0600297D RID: 10621 RVA: 0x0006F4AB File Offset: 0x0006D6AB
		// (set) Token: 0x0600297E RID: 10622 RVA: 0x0006F4B3 File Offset: 0x0006D6B3
		[XmlElement(Order = 9)]
		public CT_LineProperties ln
		{
			get
			{
				return this.lnField;
			}
			set
			{
				this.lnField = value;
			}
		}

		// Token: 0x17000EF1 RID: 3825
		// (get) Token: 0x0600297F RID: 10623 RVA: 0x0006F4BC File Offset: 0x0006D6BC
		// (set) Token: 0x06002980 RID: 10624 RVA: 0x0006F4C4 File Offset: 0x0006D6C4
		[XmlElement(Order = 10)]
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

		// Token: 0x17000EF2 RID: 3826
		// (get) Token: 0x06002981 RID: 10625 RVA: 0x0006F4CD File Offset: 0x0006D6CD
		// (set) Token: 0x06002982 RID: 10626 RVA: 0x0006F4D5 File Offset: 0x0006D6D5
		[XmlElement(Order = 11)]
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

		// Token: 0x17000EF3 RID: 3827
		// (get) Token: 0x06002983 RID: 10627 RVA: 0x0006F4DE File Offset: 0x0006D6DE
		// (set) Token: 0x06002984 RID: 10628 RVA: 0x0006F4E6 File Offset: 0x0006D6E6
		[XmlElement(Order = 12)]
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

		// Token: 0x17000EF4 RID: 3828
		// (get) Token: 0x06002985 RID: 10629 RVA: 0x0006F4EF File Offset: 0x0006D6EF
		// (set) Token: 0x06002986 RID: 10630 RVA: 0x0006F4F7 File Offset: 0x0006D6F7
		[XmlElement(Order = 13)]
		public CT_Shape3D sp3d
		{
			get
			{
				return this.sp3dField;
			}
			set
			{
				this.sp3dField = value;
			}
		}

		// Token: 0x17000EF5 RID: 3829
		// (get) Token: 0x06002987 RID: 10631 RVA: 0x0006F500 File Offset: 0x0006D700
		// (set) Token: 0x06002988 RID: 10632 RVA: 0x0006F508 File Offset: 0x0006D708
		[XmlElement(Order = 14)]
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

		// Token: 0x17000EF6 RID: 3830
		// (get) Token: 0x06002989 RID: 10633 RVA: 0x0006F511 File Offset: 0x0006D711
		// (set) Token: 0x0600298A RID: 10634 RVA: 0x0006F519 File Offset: 0x0006D719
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

		// Token: 0x17000EF7 RID: 3831
		// (get) Token: 0x0600298B RID: 10635 RVA: 0x0006F522 File Offset: 0x0006D722
		[XmlIgnore]
		public bool bwModeSpecified
		{
			get
			{
				return ST_BlackWhiteMode.none != this.bwModeField;
			}
		}

		// Token: 0x0600298C RID: 10636 RVA: 0x0006F530 File Offset: 0x0006D730
		public static CT_ShapeProperties Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ShapeProperties ct_ShapeProperties = new CT_ShapeProperties();
			if (node.Attributes["bwMode"] != null)
			{
				ct_ShapeProperties.bwMode = (ST_BlackWhiteMode)Enum.Parse(typeof(ST_BlackWhiteMode), node.Attributes["bwMode"].Value);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "xfrm")
				{
					ct_ShapeProperties.xfrm = CT_Transform2D.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "custGeom")
				{
					ct_ShapeProperties.custGeom = CT_CustomGeometry2D.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "prstGeom")
				{
					ct_ShapeProperties.prstGeom = CT_PresetGeometry2D.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "noFill")
				{
					ct_ShapeProperties.noFill = new CT_NoFillProperties();
				}
				else if (xmlNode.LocalName == "solidFill")
				{
					ct_ShapeProperties.solidFill = CT_SolidColorFillProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "gradFill")
				{
					ct_ShapeProperties.gradFill = CT_GradientFillProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "blipFill")
				{
					ct_ShapeProperties.blipFill = CT_BlipFillProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pattFill")
				{
					ct_ShapeProperties.pattFill = CT_PatternFillProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "grpFill")
				{
					ct_ShapeProperties.grpFill = new CT_GroupFillProperties();
				}
				else if (xmlNode.LocalName == "ln")
				{
					ct_ShapeProperties.ln = CT_LineProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "effectLst")
				{
					ct_ShapeProperties.effectLst = CT_EffectList.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "effectDag")
				{
					ct_ShapeProperties.effectDag = CT_EffectContainer.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "scene3d")
				{
					ct_ShapeProperties.scene3d = CT_Scene3D.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sp3d")
				{
					ct_ShapeProperties.sp3d = CT_Shape3D.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_ShapeProperties.extLst = CT_OfficeArtExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_ShapeProperties;
		}

		// Token: 0x0600298D RID: 10637 RVA: 0x0006F7EC File Offset: 0x0006D9EC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<xdr:{0}", nodeName));
			if (this.bwMode != ST_BlackWhiteMode.none)
			{
				XmlHelper.WriteAttribute(sw, "bwMode", this.bwMode.ToString());
			}
			sw.Write(">");
			if (this.xfrm != null)
			{
				this.xfrm.Write(sw, "a:xfrm");
			}
			if (this.custGeom != null)
			{
				this.custGeom.Write(sw, "custGeom");
			}
			if (this.prstGeom != null)
			{
				this.prstGeom.Write(sw, "prstGeom");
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
				this.blipFill.Write(sw, "blipFill");
			}
			if (this.pattFill != null)
			{
				this.pattFill.Write(sw, "pattFill");
			}
			if (this.grpFill != null)
			{
				sw.Write("<a:grpFill/>");
			}
			if (this.ln != null)
			{
				this.ln.Write(sw, "ln");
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
			if (this.sp3d != null)
			{
				this.sp3d.Write(sw, "sp3d");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</xdr:{0}>", nodeName));
		}

		// Token: 0x04001ADF RID: 6879
		private CT_Transform2D xfrmField;

		// Token: 0x04001AE0 RID: 6880
		private CT_CustomGeometry2D custGeomField;

		// Token: 0x04001AE1 RID: 6881
		private CT_PresetGeometry2D prstGeomField;

		// Token: 0x04001AE2 RID: 6882
		private CT_NoFillProperties noFillField;

		// Token: 0x04001AE3 RID: 6883
		private CT_SolidColorFillProperties solidFillField;

		// Token: 0x04001AE4 RID: 6884
		private CT_GradientFillProperties gradFillField;

		// Token: 0x04001AE5 RID: 6885
		private CT_BlipFillProperties blipFillField;

		// Token: 0x04001AE6 RID: 6886
		private CT_PatternFillProperties pattFillField;

		// Token: 0x04001AE7 RID: 6887
		private CT_GroupFillProperties grpFillField;

		// Token: 0x04001AE8 RID: 6888
		private CT_LineProperties lnField;

		// Token: 0x04001AE9 RID: 6889
		private CT_EffectList effectLstField;

		// Token: 0x04001AEA RID: 6890
		private CT_EffectContainer effectDagField;

		// Token: 0x04001AEB RID: 6891
		private CT_Scene3D scene3dField;

		// Token: 0x04001AEC RID: 6892
		private CT_Shape3D sp3dField;

		// Token: 0x04001AED RID: 6893
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x04001AEE RID: 6894
		private ST_BlackWhiteMode bwModeField;
	}
}
