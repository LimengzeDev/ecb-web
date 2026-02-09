using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000105 RID: 261
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_ShapeProperties
	{
		// Token: 0x060009BC RID: 2492 RVA: 0x00017C89 File Offset: 0x00015E89
		public CT_PresetGeometry2D AddNewPrstGeom()
		{
			this.prstGeomField = new CT_PresetGeometry2D();
			return this.prstGeomField;
		}

		// Token: 0x060009BD RID: 2493 RVA: 0x00017C9C File Offset: 0x00015E9C
		public CT_Transform2D AddNewXfrm()
		{
			this.xfrmField = new CT_Transform2D();
			return this.xfrmField;
		}

		// Token: 0x060009BE RID: 2494 RVA: 0x00017CAF File Offset: 0x00015EAF
		public CT_SolidColorFillProperties AddNewSolidFill()
		{
			this.solidFillField = new CT_SolidColorFillProperties();
			return this.solidFillField;
		}

		// Token: 0x060009BF RID: 2495 RVA: 0x00017CC2 File Offset: 0x00015EC2
		public bool IsSetPattFill()
		{
			return this.pattFillField != null;
		}

		// Token: 0x060009C0 RID: 2496 RVA: 0x00017CD0 File Offset: 0x00015ED0
		public bool IsSetSolidFill()
		{
			return this.solidFillField != null;
		}

		// Token: 0x060009C1 RID: 2497 RVA: 0x00017CDE File Offset: 0x00015EDE
		public bool IsSetLn()
		{
			return this.lnField != null;
		}

		// Token: 0x060009C2 RID: 2498 RVA: 0x00017CEC File Offset: 0x00015EEC
		public CT_LineProperties AddNewLn()
		{
			this.lnField = new CT_LineProperties();
			return this.lnField;
		}

		// Token: 0x060009C3 RID: 2499 RVA: 0x00017CFF File Offset: 0x00015EFF
		public void unsetPattFill()
		{
			this.pattFill = null;
		}

		// Token: 0x060009C4 RID: 2500 RVA: 0x00017D08 File Offset: 0x00015F08
		public void unsetSolidFill()
		{
			this.solidFill = null;
		}

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x060009C5 RID: 2501 RVA: 0x00017D11 File Offset: 0x00015F11
		// (set) Token: 0x060009C6 RID: 2502 RVA: 0x00017D19 File Offset: 0x00015F19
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

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x060009C7 RID: 2503 RVA: 0x00017D22 File Offset: 0x00015F22
		// (set) Token: 0x060009C8 RID: 2504 RVA: 0x00017D2A File Offset: 0x00015F2A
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

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x060009C9 RID: 2505 RVA: 0x00017D33 File Offset: 0x00015F33
		// (set) Token: 0x060009CA RID: 2506 RVA: 0x00017D3B File Offset: 0x00015F3B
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

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x060009CB RID: 2507 RVA: 0x00017D44 File Offset: 0x00015F44
		// (set) Token: 0x060009CC RID: 2508 RVA: 0x00017D4C File Offset: 0x00015F4C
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

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x060009CD RID: 2509 RVA: 0x00017D55 File Offset: 0x00015F55
		// (set) Token: 0x060009CE RID: 2510 RVA: 0x00017D5D File Offset: 0x00015F5D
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

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x060009CF RID: 2511 RVA: 0x00017D66 File Offset: 0x00015F66
		// (set) Token: 0x060009D0 RID: 2512 RVA: 0x00017D6E File Offset: 0x00015F6E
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

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x060009D1 RID: 2513 RVA: 0x00017D77 File Offset: 0x00015F77
		// (set) Token: 0x060009D2 RID: 2514 RVA: 0x00017D7F File Offset: 0x00015F7F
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

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x060009D3 RID: 2515 RVA: 0x00017D88 File Offset: 0x00015F88
		// (set) Token: 0x060009D4 RID: 2516 RVA: 0x00017D90 File Offset: 0x00015F90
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

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x060009D5 RID: 2517 RVA: 0x00017D99 File Offset: 0x00015F99
		// (set) Token: 0x060009D6 RID: 2518 RVA: 0x00017DA1 File Offset: 0x00015FA1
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

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x060009D7 RID: 2519 RVA: 0x00017DAA File Offset: 0x00015FAA
		// (set) Token: 0x060009D8 RID: 2520 RVA: 0x00017DB2 File Offset: 0x00015FB2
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

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x060009D9 RID: 2521 RVA: 0x00017DBB File Offset: 0x00015FBB
		// (set) Token: 0x060009DA RID: 2522 RVA: 0x00017DC3 File Offset: 0x00015FC3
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

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x060009DB RID: 2523 RVA: 0x00017DCC File Offset: 0x00015FCC
		// (set) Token: 0x060009DC RID: 2524 RVA: 0x00017DD4 File Offset: 0x00015FD4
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

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x060009DD RID: 2525 RVA: 0x00017DDD File Offset: 0x00015FDD
		// (set) Token: 0x060009DE RID: 2526 RVA: 0x00017DE5 File Offset: 0x00015FE5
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

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x060009DF RID: 2527 RVA: 0x00017DEE File Offset: 0x00015FEE
		// (set) Token: 0x060009E0 RID: 2528 RVA: 0x00017DF6 File Offset: 0x00015FF6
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

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x060009E1 RID: 2529 RVA: 0x00017DFF File Offset: 0x00015FFF
		// (set) Token: 0x060009E2 RID: 2530 RVA: 0x00017E07 File Offset: 0x00016007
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

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x060009E3 RID: 2531 RVA: 0x00017E10 File Offset: 0x00016010
		// (set) Token: 0x060009E4 RID: 2532 RVA: 0x00017E18 File Offset: 0x00016018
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

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x060009E5 RID: 2533 RVA: 0x00017E21 File Offset: 0x00016021
		[XmlIgnore]
		public bool bwModeSpecified
		{
			get
			{
				return ST_BlackWhiteMode.none != this.bwModeField;
			}
		}

		// Token: 0x060009E6 RID: 2534 RVA: 0x00017E30 File Offset: 0x00016030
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

		// Token: 0x060009E7 RID: 2535 RVA: 0x000180EC File Offset: 0x000162EC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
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
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x04000530 RID: 1328
		private CT_Transform2D xfrmField;

		// Token: 0x04000531 RID: 1329
		private CT_CustomGeometry2D custGeomField;

		// Token: 0x04000532 RID: 1330
		private CT_PresetGeometry2D prstGeomField;

		// Token: 0x04000533 RID: 1331
		private CT_NoFillProperties noFillField;

		// Token: 0x04000534 RID: 1332
		private CT_SolidColorFillProperties solidFillField;

		// Token: 0x04000535 RID: 1333
		private CT_GradientFillProperties gradFillField;

		// Token: 0x04000536 RID: 1334
		private CT_BlipFillProperties blipFillField;

		// Token: 0x04000537 RID: 1335
		private CT_PatternFillProperties pattFillField;

		// Token: 0x04000538 RID: 1336
		private CT_GroupFillProperties grpFillField;

		// Token: 0x04000539 RID: 1337
		private CT_LineProperties lnField;

		// Token: 0x0400053A RID: 1338
		private CT_EffectList effectLstField;

		// Token: 0x0400053B RID: 1339
		private CT_EffectContainer effectDagField;

		// Token: 0x0400053C RID: 1340
		private CT_Scene3D scene3dField;

		// Token: 0x0400053D RID: 1341
		private CT_Shape3D sp3dField;

		// Token: 0x0400053E RID: 1342
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x0400053F RID: 1343
		private ST_BlackWhiteMode bwModeField;
	}
}
