using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200041A RID: 1050
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_ShapeProperties
	{
		// Token: 0x060028D4 RID: 10452 RVA: 0x0006DF36 File Offset: 0x0006C136
		public CT_PresetGeometry2D AddNewPrstGeom()
		{
			this.prstGeomField = new CT_PresetGeometry2D();
			return this.prstGeomField;
		}

		// Token: 0x060028D5 RID: 10453 RVA: 0x0006DF49 File Offset: 0x0006C149
		public CT_Transform2D AddNewXfrm()
		{
			this.xfrmField = new CT_Transform2D();
			return this.xfrmField;
		}

		// Token: 0x060028D6 RID: 10454 RVA: 0x0006DF5C File Offset: 0x0006C15C
		public CT_SolidColorFillProperties AddNewSolidFill()
		{
			this.solidFillField = new CT_SolidColorFillProperties();
			return this.solidFillField;
		}

		// Token: 0x060028D7 RID: 10455 RVA: 0x0006DF6F File Offset: 0x0006C16F
		public bool IsSetPattFill()
		{
			return this.pattFillField != null;
		}

		// Token: 0x060028D8 RID: 10456 RVA: 0x0006DF7D File Offset: 0x0006C17D
		public bool IsSetSolidFill()
		{
			return this.solidFillField != null;
		}

		// Token: 0x060028D9 RID: 10457 RVA: 0x0006DF8B File Offset: 0x0006C18B
		public bool IsSetLn()
		{
			return this.lnField != null;
		}

		// Token: 0x060028DA RID: 10458 RVA: 0x0006DF99 File Offset: 0x0006C199
		public CT_LineProperties AddNewLn()
		{
			this.lnField = new CT_LineProperties();
			return this.lnField;
		}

		// Token: 0x060028DB RID: 10459 RVA: 0x0006DFAC File Offset: 0x0006C1AC
		public void unsetPattFill()
		{
			this.pattFill = null;
		}

		// Token: 0x060028DC RID: 10460 RVA: 0x0006DFB5 File Offset: 0x0006C1B5
		public void unsetSolidFill()
		{
			this.solidFill = null;
		}

		// Token: 0x17000EB1 RID: 3761
		// (get) Token: 0x060028DD RID: 10461 RVA: 0x0006DFBE File Offset: 0x0006C1BE
		// (set) Token: 0x060028DE RID: 10462 RVA: 0x0006DFC6 File Offset: 0x0006C1C6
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

		// Token: 0x17000EB2 RID: 3762
		// (get) Token: 0x060028DF RID: 10463 RVA: 0x0006DFCF File Offset: 0x0006C1CF
		// (set) Token: 0x060028E0 RID: 10464 RVA: 0x0006DFD7 File Offset: 0x0006C1D7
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

		// Token: 0x17000EB3 RID: 3763
		// (get) Token: 0x060028E1 RID: 10465 RVA: 0x0006DFE0 File Offset: 0x0006C1E0
		// (set) Token: 0x060028E2 RID: 10466 RVA: 0x0006DFE8 File Offset: 0x0006C1E8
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

		// Token: 0x17000EB4 RID: 3764
		// (get) Token: 0x060028E3 RID: 10467 RVA: 0x0006DFF1 File Offset: 0x0006C1F1
		// (set) Token: 0x060028E4 RID: 10468 RVA: 0x0006DFF9 File Offset: 0x0006C1F9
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

		// Token: 0x17000EB5 RID: 3765
		// (get) Token: 0x060028E5 RID: 10469 RVA: 0x0006E002 File Offset: 0x0006C202
		// (set) Token: 0x060028E6 RID: 10470 RVA: 0x0006E00A File Offset: 0x0006C20A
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

		// Token: 0x17000EB6 RID: 3766
		// (get) Token: 0x060028E7 RID: 10471 RVA: 0x0006E013 File Offset: 0x0006C213
		// (set) Token: 0x060028E8 RID: 10472 RVA: 0x0006E01B File Offset: 0x0006C21B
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

		// Token: 0x17000EB7 RID: 3767
		// (get) Token: 0x060028E9 RID: 10473 RVA: 0x0006E024 File Offset: 0x0006C224
		// (set) Token: 0x060028EA RID: 10474 RVA: 0x0006E02C File Offset: 0x0006C22C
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

		// Token: 0x17000EB8 RID: 3768
		// (get) Token: 0x060028EB RID: 10475 RVA: 0x0006E035 File Offset: 0x0006C235
		// (set) Token: 0x060028EC RID: 10476 RVA: 0x0006E03D File Offset: 0x0006C23D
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

		// Token: 0x17000EB9 RID: 3769
		// (get) Token: 0x060028ED RID: 10477 RVA: 0x0006E046 File Offset: 0x0006C246
		// (set) Token: 0x060028EE RID: 10478 RVA: 0x0006E04E File Offset: 0x0006C24E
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

		// Token: 0x17000EBA RID: 3770
		// (get) Token: 0x060028EF RID: 10479 RVA: 0x0006E057 File Offset: 0x0006C257
		// (set) Token: 0x060028F0 RID: 10480 RVA: 0x0006E05F File Offset: 0x0006C25F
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

		// Token: 0x17000EBB RID: 3771
		// (get) Token: 0x060028F1 RID: 10481 RVA: 0x0006E068 File Offset: 0x0006C268
		// (set) Token: 0x060028F2 RID: 10482 RVA: 0x0006E070 File Offset: 0x0006C270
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

		// Token: 0x17000EBC RID: 3772
		// (get) Token: 0x060028F3 RID: 10483 RVA: 0x0006E079 File Offset: 0x0006C279
		// (set) Token: 0x060028F4 RID: 10484 RVA: 0x0006E081 File Offset: 0x0006C281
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

		// Token: 0x17000EBD RID: 3773
		// (get) Token: 0x060028F5 RID: 10485 RVA: 0x0006E08A File Offset: 0x0006C28A
		// (set) Token: 0x060028F6 RID: 10486 RVA: 0x0006E092 File Offset: 0x0006C292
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

		// Token: 0x17000EBE RID: 3774
		// (get) Token: 0x060028F7 RID: 10487 RVA: 0x0006E09B File Offset: 0x0006C29B
		// (set) Token: 0x060028F8 RID: 10488 RVA: 0x0006E0A3 File Offset: 0x0006C2A3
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

		// Token: 0x17000EBF RID: 3775
		// (get) Token: 0x060028F9 RID: 10489 RVA: 0x0006E0AC File Offset: 0x0006C2AC
		// (set) Token: 0x060028FA RID: 10490 RVA: 0x0006E0B4 File Offset: 0x0006C2B4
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

		// Token: 0x17000EC0 RID: 3776
		// (get) Token: 0x060028FB RID: 10491 RVA: 0x0006E0BD File Offset: 0x0006C2BD
		// (set) Token: 0x060028FC RID: 10492 RVA: 0x0006E0C5 File Offset: 0x0006C2C5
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

		// Token: 0x17000EC1 RID: 3777
		// (get) Token: 0x060028FD RID: 10493 RVA: 0x0006E0CE File Offset: 0x0006C2CE
		[XmlIgnore]
		public bool bwModeSpecified
		{
			get
			{
				return ST_BlackWhiteMode.none != this.bwModeField;
			}
		}

		// Token: 0x060028FE RID: 10494 RVA: 0x0006E0DC File Offset: 0x0006C2DC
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

		// Token: 0x060028FF RID: 10495 RVA: 0x0006E398 File Offset: 0x0006C598
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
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
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04001AAC RID: 6828
		private CT_Transform2D xfrmField;

		// Token: 0x04001AAD RID: 6829
		private CT_CustomGeometry2D custGeomField;

		// Token: 0x04001AAE RID: 6830
		private CT_PresetGeometry2D prstGeomField;

		// Token: 0x04001AAF RID: 6831
		private CT_NoFillProperties noFillField;

		// Token: 0x04001AB0 RID: 6832
		private CT_SolidColorFillProperties solidFillField;

		// Token: 0x04001AB1 RID: 6833
		private CT_GradientFillProperties gradFillField;

		// Token: 0x04001AB2 RID: 6834
		private CT_BlipFillProperties blipFillField;

		// Token: 0x04001AB3 RID: 6835
		private CT_PatternFillProperties pattFillField;

		// Token: 0x04001AB4 RID: 6836
		private CT_GroupFillProperties grpFillField;

		// Token: 0x04001AB5 RID: 6837
		private CT_LineProperties lnField;

		// Token: 0x04001AB6 RID: 6838
		private CT_EffectList effectLstField;

		// Token: 0x04001AB7 RID: 6839
		private CT_EffectContainer effectDagField;

		// Token: 0x04001AB8 RID: 6840
		private CT_Scene3D scene3dField;

		// Token: 0x04001AB9 RID: 6841
		private CT_Shape3D sp3dField;

		// Token: 0x04001ABA RID: 6842
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x04001ABB RID: 6843
		private ST_BlackWhiteMode bwModeField;
	}
}
