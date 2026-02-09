using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000437 RID: 1079
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_TextBodyProperties
	{
		// Token: 0x06002A4F RID: 10831 RVA: 0x0007163E File Offset: 0x0006F83E
		public CT_TextBodyProperties()
		{
			this.uprightField = false;
			this.vertField = ST_TextVerticalType.horz;
			this.wrapField = ST_TextWrappingType.none;
			this.spcFirstLastParaField = false;
		}

		// Token: 0x06002A50 RID: 10832 RVA: 0x00071664 File Offset: 0x0006F864
		public static CT_TextBodyProperties Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TextBodyProperties ct_TextBodyProperties = new CT_TextBodyProperties();
			ct_TextBodyProperties.rot = XmlHelper.ReadInt(node.Attributes["rot"]);
			ct_TextBodyProperties.spcFirstLastPara = XmlHelper.ReadBool(node.Attributes["spcFirstLastPara"]);
			if (node.Attributes["vertOverflow"] != null)
			{
				ct_TextBodyProperties.vertOverflow = (ST_TextVertOverflowType)Enum.Parse(typeof(ST_TextVertOverflowType), node.Attributes["vertOverflow"].Value);
			}
			if (node.Attributes["horzOverflow"] != null)
			{
				ct_TextBodyProperties.horzOverflow = (ST_TextHorzOverflowType)Enum.Parse(typeof(ST_TextHorzOverflowType), node.Attributes["horzOverflow"].Value);
			}
			if (node.Attributes["vert"] != null)
			{
				ct_TextBodyProperties.vert = (ST_TextVerticalType)Enum.Parse(typeof(ST_TextVerticalType), node.Attributes["vert"].Value);
			}
			if (node.Attributes["wrap"] != null)
			{
				ct_TextBodyProperties.wrap = (ST_TextWrappingType)Enum.Parse(typeof(ST_TextWrappingType), node.Attributes["wrap"].Value);
			}
			ct_TextBodyProperties.lIns = XmlHelper.ReadInt(node.Attributes["lIns"]);
			ct_TextBodyProperties.tIns = XmlHelper.ReadInt(node.Attributes["tIns"]);
			ct_TextBodyProperties.rIns = XmlHelper.ReadInt(node.Attributes["rIns"]);
			ct_TextBodyProperties.bIns = XmlHelper.ReadInt(node.Attributes["bIns"]);
			ct_TextBodyProperties.numCol = XmlHelper.ReadInt(node.Attributes["numCol"]);
			ct_TextBodyProperties.spcCol = XmlHelper.ReadInt(node.Attributes["spcCol"]);
			ct_TextBodyProperties.rtlCol = XmlHelper.ReadBool(node.Attributes["rtlCol"]);
			ct_TextBodyProperties.fromWordArt = XmlHelper.ReadBool(node.Attributes["fromWordArt"]);
			if (node.Attributes["anchor"] != null)
			{
				ct_TextBodyProperties.anchor = (ST_TextAnchoringType)Enum.Parse(typeof(ST_TextAnchoringType), node.Attributes["anchor"].Value);
			}
			ct_TextBodyProperties.anchorCtr = XmlHelper.ReadBool(node.Attributes["anchorCtr"]);
			ct_TextBodyProperties.forceAA = XmlHelper.ReadBool(node.Attributes["forceAA"]);
			ct_TextBodyProperties.upright = XmlHelper.ReadBool(node.Attributes["upright"]);
			ct_TextBodyProperties.compatLnSpc = XmlHelper.ReadBool(node.Attributes["compatLnSpc"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "prstTxWarp")
				{
					ct_TextBodyProperties.prstTxWarp = CT_PresetTextShape.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "noAutofit")
				{
					ct_TextBodyProperties.noAutofit = new CT_TextNoAutofit();
				}
				else if (xmlNode.LocalName == "normAutofit")
				{
					ct_TextBodyProperties.normAutofit = CT_TextNormalAutofit.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "spAutoFit")
				{
					ct_TextBodyProperties.spAutoFit = new CT_TextShapeAutofit();
				}
				else if (xmlNode.LocalName == "scene3d")
				{
					ct_TextBodyProperties.scene3d = CT_Scene3D.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sp3d")
				{
					ct_TextBodyProperties.sp3d = CT_Shape3D.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "flatTx")
				{
					ct_TextBodyProperties.flatTx = CT_FlatText.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_TextBodyProperties.extLst = CT_OfficeArtExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_TextBodyProperties;
		}

		// Token: 0x06002A51 RID: 10833 RVA: 0x00071AA4 File Offset: 0x0006FCA4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "rot", this.rot, true);
			if (this.spcFirstLastPara)
			{
				XmlHelper.WriteAttribute(sw, "spcFirstLastPara", this.spcFirstLastPara);
			}
			XmlHelper.WriteAttribute(sw, "vertOverflow", this.vertOverflow.ToString());
			if (this.horzOverflow != ST_TextHorzOverflowType.overflow)
			{
				XmlHelper.WriteAttribute(sw, "horzOverflow", this.horzOverflow.ToString());
			}
			if (this.vert != ST_TextVerticalType.vert)
			{
				XmlHelper.WriteAttribute(sw, "vert", this.vert.ToString());
			}
			if (this.wrap != ST_TextWrappingType.none)
			{
				XmlHelper.WriteAttribute(sw, "wrap", this.wrap.ToString());
			}
			XmlHelper.WriteAttribute(sw, "lIns", this.lIns);
			XmlHelper.WriteAttribute(sw, "tIns", this.tIns);
			XmlHelper.WriteAttribute(sw, "rIns", this.rIns);
			XmlHelper.WriteAttribute(sw, "bIns", this.bIns);
			XmlHelper.WriteAttribute(sw, "numCol", this.numCol);
			XmlHelper.WriteAttribute(sw, "spcCol", this.spcCol);
			XmlHelper.WriteAttribute(sw, "rtlCol", this.rtlCol);
			XmlHelper.WriteAttribute(sw, "fromWordArt", this.fromWordArt, false);
			XmlHelper.WriteAttribute(sw, "anchor", this.anchor.ToString());
			XmlHelper.WriteAttribute(sw, "anchorCtr", this.anchorCtr, false);
			XmlHelper.WriteAttribute(sw, "forceAA", this.forceAA, false);
			if (this.upright)
			{
				XmlHelper.WriteAttribute(sw, "upright", this.upright);
			}
			if (this.compatLnSpc)
			{
				XmlHelper.WriteAttribute(sw, "compatLnSpc", this.compatLnSpc);
			}
			sw.Write(">");
			if (this.prstTxWarp != null)
			{
				this.prstTxWarp.Write(sw, "prstTxWarp");
			}
			if (this.noAutofit != null)
			{
				sw.Write("<a:noAutofit/>");
			}
			if (this.normAutofit != null)
			{
				this.normAutofit.Write(sw, "normAutofit");
			}
			if (this.spAutoFit != null)
			{
				sw.Write("<a:spAutoFit/>");
			}
			if (this.scene3d != null)
			{
				this.scene3d.Write(sw, "scene3d");
			}
			if (this.sp3d != null)
			{
				this.sp3d.Write(sw, "sp3d");
			}
			if (this.flatTx != null)
			{
				this.flatTx.Write(sw, "flatTx");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000F39 RID: 3897
		// (get) Token: 0x06002A52 RID: 10834 RVA: 0x00071D44 File Offset: 0x0006FF44
		// (set) Token: 0x06002A53 RID: 10835 RVA: 0x00071D4C File Offset: 0x0006FF4C
		public CT_PresetTextShape prstTxWarp
		{
			get
			{
				return this.prstTxWarpField;
			}
			set
			{
				this.prstTxWarpField = value;
			}
		}

		// Token: 0x17000F3A RID: 3898
		// (get) Token: 0x06002A54 RID: 10836 RVA: 0x00071D55 File Offset: 0x0006FF55
		// (set) Token: 0x06002A55 RID: 10837 RVA: 0x00071D5D File Offset: 0x0006FF5D
		public CT_TextNoAutofit noAutofit
		{
			get
			{
				return this.noAutofitField;
			}
			set
			{
				this.noAutofitField = value;
			}
		}

		// Token: 0x17000F3B RID: 3899
		// (get) Token: 0x06002A56 RID: 10838 RVA: 0x00071D66 File Offset: 0x0006FF66
		// (set) Token: 0x06002A57 RID: 10839 RVA: 0x00071D6E File Offset: 0x0006FF6E
		public CT_TextNormalAutofit normAutofit
		{
			get
			{
				return this.normAutofitField;
			}
			set
			{
				this.normAutofitField = value;
			}
		}

		// Token: 0x17000F3C RID: 3900
		// (get) Token: 0x06002A58 RID: 10840 RVA: 0x00071D77 File Offset: 0x0006FF77
		// (set) Token: 0x06002A59 RID: 10841 RVA: 0x00071D7F File Offset: 0x0006FF7F
		public CT_TextShapeAutofit spAutoFit
		{
			get
			{
				return this.spAutoFitField;
			}
			set
			{
				this.spAutoFitField = value;
			}
		}

		// Token: 0x17000F3D RID: 3901
		// (get) Token: 0x06002A5A RID: 10842 RVA: 0x00071D88 File Offset: 0x0006FF88
		// (set) Token: 0x06002A5B RID: 10843 RVA: 0x00071D90 File Offset: 0x0006FF90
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

		// Token: 0x17000F3E RID: 3902
		// (get) Token: 0x06002A5C RID: 10844 RVA: 0x00071D99 File Offset: 0x0006FF99
		// (set) Token: 0x06002A5D RID: 10845 RVA: 0x00071DA1 File Offset: 0x0006FFA1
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

		// Token: 0x17000F3F RID: 3903
		// (get) Token: 0x06002A5E RID: 10846 RVA: 0x00071DAA File Offset: 0x0006FFAA
		// (set) Token: 0x06002A5F RID: 10847 RVA: 0x00071DB2 File Offset: 0x0006FFB2
		public CT_FlatText flatTx
		{
			get
			{
				return this.flatTxField;
			}
			set
			{
				this.flatTxField = value;
			}
		}

		// Token: 0x17000F40 RID: 3904
		// (get) Token: 0x06002A60 RID: 10848 RVA: 0x00071DBB File Offset: 0x0006FFBB
		// (set) Token: 0x06002A61 RID: 10849 RVA: 0x00071DC3 File Offset: 0x0006FFC3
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

		// Token: 0x17000F41 RID: 3905
		// (get) Token: 0x06002A62 RID: 10850 RVA: 0x00071DCC File Offset: 0x0006FFCC
		// (set) Token: 0x06002A63 RID: 10851 RVA: 0x00071DD4 File Offset: 0x0006FFD4
		[XmlAttribute]
		public int rot
		{
			get
			{
				return this.rotField;
			}
			set
			{
				this.rotField = value;
				this.rotFieldSpecified = true;
			}
		}

		// Token: 0x17000F42 RID: 3906
		// (get) Token: 0x06002A64 RID: 10852 RVA: 0x00071DE4 File Offset: 0x0006FFE4
		// (set) Token: 0x06002A65 RID: 10853 RVA: 0x00071DEC File Offset: 0x0006FFEC
		[XmlIgnore]
		public bool rotSpecified
		{
			get
			{
				return this.rotFieldSpecified;
			}
			set
			{
				this.rotFieldSpecified = value;
			}
		}

		// Token: 0x17000F43 RID: 3907
		// (get) Token: 0x06002A66 RID: 10854 RVA: 0x00071DF5 File Offset: 0x0006FFF5
		// (set) Token: 0x06002A67 RID: 10855 RVA: 0x00071DFD File Offset: 0x0006FFFD
		[XmlAttribute]
		public bool spcFirstLastPara
		{
			get
			{
				return this.spcFirstLastParaField;
			}
			set
			{
				this.spcFirstLastParaField = value;
				this.spcFirstLastParaFieldSpecified = value;
			}
		}

		// Token: 0x17000F44 RID: 3908
		// (get) Token: 0x06002A68 RID: 10856 RVA: 0x00071E0D File Offset: 0x0007000D
		// (set) Token: 0x06002A69 RID: 10857 RVA: 0x00071E15 File Offset: 0x00070015
		[XmlIgnore]
		public bool spcFirstLastParaSpecified
		{
			get
			{
				return this.spcFirstLastParaFieldSpecified;
			}
			set
			{
				this.spcFirstLastParaFieldSpecified = value;
			}
		}

		// Token: 0x17000F45 RID: 3909
		// (get) Token: 0x06002A6A RID: 10858 RVA: 0x00071E1E File Offset: 0x0007001E
		// (set) Token: 0x06002A6B RID: 10859 RVA: 0x00071E26 File Offset: 0x00070026
		[XmlAttribute]
		public ST_TextVertOverflowType vertOverflow
		{
			get
			{
				return this.vertOverflowField;
			}
			set
			{
				this.vertOverflowField = value;
				this.vertOverflowFieldSpecified = true;
			}
		}

		// Token: 0x17000F46 RID: 3910
		// (get) Token: 0x06002A6C RID: 10860 RVA: 0x00071E36 File Offset: 0x00070036
		// (set) Token: 0x06002A6D RID: 10861 RVA: 0x00071E3E File Offset: 0x0007003E
		[XmlIgnore]
		public bool vertOverflowSpecified
		{
			get
			{
				return this.vertOverflowFieldSpecified;
			}
			set
			{
				this.vertOverflowFieldSpecified = value;
			}
		}

		// Token: 0x17000F47 RID: 3911
		// (get) Token: 0x06002A6E RID: 10862 RVA: 0x00071E47 File Offset: 0x00070047
		// (set) Token: 0x06002A6F RID: 10863 RVA: 0x00071E4F File Offset: 0x0007004F
		[XmlAttribute]
		public ST_TextHorzOverflowType horzOverflow
		{
			get
			{
				return this.horzOverflowField;
			}
			set
			{
				this.horzOverflowField = value;
				this.horzOverflowFieldSpecified = true;
			}
		}

		// Token: 0x17000F48 RID: 3912
		// (get) Token: 0x06002A70 RID: 10864 RVA: 0x00071E5F File Offset: 0x0007005F
		// (set) Token: 0x06002A71 RID: 10865 RVA: 0x00071E67 File Offset: 0x00070067
		[XmlIgnore]
		public bool horzOverflowSpecified
		{
			get
			{
				return this.horzOverflowFieldSpecified;
			}
			set
			{
				this.horzOverflowFieldSpecified = value;
			}
		}

		// Token: 0x17000F49 RID: 3913
		// (get) Token: 0x06002A72 RID: 10866 RVA: 0x00071E70 File Offset: 0x00070070
		// (set) Token: 0x06002A73 RID: 10867 RVA: 0x00071E78 File Offset: 0x00070078
		[XmlAttribute]
		public ST_TextVerticalType vert
		{
			get
			{
				return this.vertField;
			}
			set
			{
				this.vertField = value;
				this.vertFieldSpecified = true;
			}
		}

		// Token: 0x17000F4A RID: 3914
		// (get) Token: 0x06002A74 RID: 10868 RVA: 0x00071E88 File Offset: 0x00070088
		// (set) Token: 0x06002A75 RID: 10869 RVA: 0x00071E90 File Offset: 0x00070090
		[XmlIgnore]
		public bool vertSpecified
		{
			get
			{
				return this.vertFieldSpecified;
			}
			set
			{
				this.vertFieldSpecified = value;
			}
		}

		// Token: 0x17000F4B RID: 3915
		// (get) Token: 0x06002A76 RID: 10870 RVA: 0x00071E99 File Offset: 0x00070099
		// (set) Token: 0x06002A77 RID: 10871 RVA: 0x00071EA1 File Offset: 0x000700A1
		[XmlAttribute]
		public ST_TextWrappingType wrap
		{
			get
			{
				return this.wrapField;
			}
			set
			{
				this.wrapField = value;
				this.wrapFieldSpecified = true;
			}
		}

		// Token: 0x17000F4C RID: 3916
		// (get) Token: 0x06002A78 RID: 10872 RVA: 0x00071EB1 File Offset: 0x000700B1
		// (set) Token: 0x06002A79 RID: 10873 RVA: 0x00071EB9 File Offset: 0x000700B9
		[XmlIgnore]
		public bool wrapSpecified
		{
			get
			{
				return this.wrapFieldSpecified;
			}
			set
			{
				this.wrapFieldSpecified = value;
			}
		}

		// Token: 0x17000F4D RID: 3917
		// (get) Token: 0x06002A7A RID: 10874 RVA: 0x00071EC2 File Offset: 0x000700C2
		// (set) Token: 0x06002A7B RID: 10875 RVA: 0x00071ECA File Offset: 0x000700CA
		[XmlAttribute]
		public int lIns
		{
			get
			{
				return this.lInsField;
			}
			set
			{
				this.lInsField = value;
				this.lInsFieldSpecified = true;
			}
		}

		// Token: 0x17000F4E RID: 3918
		// (get) Token: 0x06002A7C RID: 10876 RVA: 0x00071EDA File Offset: 0x000700DA
		// (set) Token: 0x06002A7D RID: 10877 RVA: 0x00071EE2 File Offset: 0x000700E2
		[XmlIgnore]
		public bool lInsSpecified
		{
			get
			{
				return this.lInsFieldSpecified;
			}
			set
			{
				this.lInsFieldSpecified = value;
			}
		}

		// Token: 0x17000F4F RID: 3919
		// (get) Token: 0x06002A7E RID: 10878 RVA: 0x00071EEB File Offset: 0x000700EB
		// (set) Token: 0x06002A7F RID: 10879 RVA: 0x00071EF3 File Offset: 0x000700F3
		[XmlAttribute]
		public int tIns
		{
			get
			{
				return this.tInsField;
			}
			set
			{
				this.tInsField = value;
				this.tInsFieldSpecified = true;
			}
		}

		// Token: 0x17000F50 RID: 3920
		// (get) Token: 0x06002A80 RID: 10880 RVA: 0x00071F03 File Offset: 0x00070103
		// (set) Token: 0x06002A81 RID: 10881 RVA: 0x00071F0B File Offset: 0x0007010B
		[XmlIgnore]
		public bool tInsSpecified
		{
			get
			{
				return this.tInsFieldSpecified;
			}
			set
			{
				this.tInsFieldSpecified = value;
			}
		}

		// Token: 0x17000F51 RID: 3921
		// (get) Token: 0x06002A82 RID: 10882 RVA: 0x00071F14 File Offset: 0x00070114
		// (set) Token: 0x06002A83 RID: 10883 RVA: 0x00071F1C File Offset: 0x0007011C
		[XmlAttribute]
		public int rIns
		{
			get
			{
				return this.rInsField;
			}
			set
			{
				this.rInsField = value;
				this.rInsFieldSpecified = true;
			}
		}

		// Token: 0x17000F52 RID: 3922
		// (get) Token: 0x06002A84 RID: 10884 RVA: 0x00071F2C File Offset: 0x0007012C
		// (set) Token: 0x06002A85 RID: 10885 RVA: 0x00071F34 File Offset: 0x00070134
		[XmlIgnore]
		public bool rInsSpecified
		{
			get
			{
				return this.rInsFieldSpecified;
			}
			set
			{
				this.rInsFieldSpecified = value;
			}
		}

		// Token: 0x17000F53 RID: 3923
		// (get) Token: 0x06002A86 RID: 10886 RVA: 0x00071F3D File Offset: 0x0007013D
		// (set) Token: 0x06002A87 RID: 10887 RVA: 0x00071F45 File Offset: 0x00070145
		[XmlAttribute]
		public int bIns
		{
			get
			{
				return this.bInsField;
			}
			set
			{
				this.bInsField = value;
				this.bInsFieldSpecified = true;
			}
		}

		// Token: 0x17000F54 RID: 3924
		// (get) Token: 0x06002A88 RID: 10888 RVA: 0x00071F55 File Offset: 0x00070155
		// (set) Token: 0x06002A89 RID: 10889 RVA: 0x00071F5D File Offset: 0x0007015D
		[XmlIgnore]
		public bool bInsSpecified
		{
			get
			{
				return this.bInsFieldSpecified;
			}
			set
			{
				this.bInsFieldSpecified = value;
			}
		}

		// Token: 0x17000F55 RID: 3925
		// (get) Token: 0x06002A8A RID: 10890 RVA: 0x00071F66 File Offset: 0x00070166
		// (set) Token: 0x06002A8B RID: 10891 RVA: 0x00071F6E File Offset: 0x0007016E
		[XmlAttribute]
		public int numCol
		{
			get
			{
				return this.numColField;
			}
			set
			{
				this.numColField = value;
				this.numColFieldSpecified = true;
			}
		}

		// Token: 0x17000F56 RID: 3926
		// (get) Token: 0x06002A8C RID: 10892 RVA: 0x00071F7E File Offset: 0x0007017E
		// (set) Token: 0x06002A8D RID: 10893 RVA: 0x00071F86 File Offset: 0x00070186
		[XmlIgnore]
		public bool numColSpecified
		{
			get
			{
				return this.numColFieldSpecified;
			}
			set
			{
				this.numColFieldSpecified = value;
			}
		}

		// Token: 0x17000F57 RID: 3927
		// (get) Token: 0x06002A8E RID: 10894 RVA: 0x00071F8F File Offset: 0x0007018F
		// (set) Token: 0x06002A8F RID: 10895 RVA: 0x00071F97 File Offset: 0x00070197
		[XmlAttribute]
		public int spcCol
		{
			get
			{
				return this.spcColField;
			}
			set
			{
				this.spcColField = value;
				this.spcColFieldSpecified = true;
			}
		}

		// Token: 0x17000F58 RID: 3928
		// (get) Token: 0x06002A90 RID: 10896 RVA: 0x00071FA7 File Offset: 0x000701A7
		// (set) Token: 0x06002A91 RID: 10897 RVA: 0x00071FAF File Offset: 0x000701AF
		[XmlIgnore]
		public bool spcColSpecified
		{
			get
			{
				return this.spcColFieldSpecified;
			}
			set
			{
				this.spcColFieldSpecified = value;
			}
		}

		// Token: 0x17000F59 RID: 3929
		// (get) Token: 0x06002A92 RID: 10898 RVA: 0x00071FB8 File Offset: 0x000701B8
		// (set) Token: 0x06002A93 RID: 10899 RVA: 0x00071FC0 File Offset: 0x000701C0
		[XmlAttribute]
		public bool rtlCol
		{
			get
			{
				return this.rtlColField;
			}
			set
			{
				this.rtlColField = value;
				this.rtlColFieldSpecified = value;
			}
		}

		// Token: 0x17000F5A RID: 3930
		// (get) Token: 0x06002A94 RID: 10900 RVA: 0x00071FD0 File Offset: 0x000701D0
		// (set) Token: 0x06002A95 RID: 10901 RVA: 0x00071FD8 File Offset: 0x000701D8
		[XmlIgnore]
		public bool rtlColSpecified
		{
			get
			{
				return this.rtlColFieldSpecified;
			}
			set
			{
				this.rtlColFieldSpecified = value;
			}
		}

		// Token: 0x17000F5B RID: 3931
		// (get) Token: 0x06002A96 RID: 10902 RVA: 0x00071FE1 File Offset: 0x000701E1
		// (set) Token: 0x06002A97 RID: 10903 RVA: 0x00071FE9 File Offset: 0x000701E9
		[XmlAttribute]
		public bool fromWordArt
		{
			get
			{
				return this.fromWordArtField;
			}
			set
			{
				this.fromWordArtField = value;
				this.fromWordArtFieldSpecified = value;
			}
		}

		// Token: 0x17000F5C RID: 3932
		// (get) Token: 0x06002A98 RID: 10904 RVA: 0x00071FF9 File Offset: 0x000701F9
		// (set) Token: 0x06002A99 RID: 10905 RVA: 0x00072001 File Offset: 0x00070201
		[XmlIgnore]
		public bool fromWordArtSpecified
		{
			get
			{
				return this.fromWordArtFieldSpecified;
			}
			set
			{
				this.fromWordArtFieldSpecified = value;
			}
		}

		// Token: 0x17000F5D RID: 3933
		// (get) Token: 0x06002A9A RID: 10906 RVA: 0x0007200A File Offset: 0x0007020A
		// (set) Token: 0x06002A9B RID: 10907 RVA: 0x00072012 File Offset: 0x00070212
		[XmlAttribute]
		public ST_TextAnchoringType anchor
		{
			get
			{
				return this.anchorField;
			}
			set
			{
				this.anchorField = value;
				this.anchorFieldSpecified = true;
			}
		}

		// Token: 0x17000F5E RID: 3934
		// (get) Token: 0x06002A9C RID: 10908 RVA: 0x00072022 File Offset: 0x00070222
		// (set) Token: 0x06002A9D RID: 10909 RVA: 0x0007202A File Offset: 0x0007022A
		[XmlIgnore]
		public bool anchorSpecified
		{
			get
			{
				return this.anchorFieldSpecified;
			}
			set
			{
				this.anchorFieldSpecified = value;
			}
		}

		// Token: 0x17000F5F RID: 3935
		// (get) Token: 0x06002A9E RID: 10910 RVA: 0x00072033 File Offset: 0x00070233
		// (set) Token: 0x06002A9F RID: 10911 RVA: 0x0007203B File Offset: 0x0007023B
		[XmlAttribute]
		public bool anchorCtr
		{
			get
			{
				return this.anchorCtrField;
			}
			set
			{
				this.anchorCtrField = value;
				this.anchorCtrFieldSpecified = value;
			}
		}

		// Token: 0x17000F60 RID: 3936
		// (get) Token: 0x06002AA0 RID: 10912 RVA: 0x0007204B File Offset: 0x0007024B
		// (set) Token: 0x06002AA1 RID: 10913 RVA: 0x00072053 File Offset: 0x00070253
		[XmlIgnore]
		public bool anchorCtrSpecified
		{
			get
			{
				return this.anchorCtrFieldSpecified;
			}
			set
			{
				this.anchorCtrFieldSpecified = value;
			}
		}

		// Token: 0x17000F61 RID: 3937
		// (get) Token: 0x06002AA2 RID: 10914 RVA: 0x0007205C File Offset: 0x0007025C
		// (set) Token: 0x06002AA3 RID: 10915 RVA: 0x00072064 File Offset: 0x00070264
		[XmlAttribute]
		public bool forceAA
		{
			get
			{
				return this.forceAAField;
			}
			set
			{
				this.forceAAField = value;
				this.forceAAFieldSpecified = value;
			}
		}

		// Token: 0x17000F62 RID: 3938
		// (get) Token: 0x06002AA4 RID: 10916 RVA: 0x00072074 File Offset: 0x00070274
		// (set) Token: 0x06002AA5 RID: 10917 RVA: 0x0007207C File Offset: 0x0007027C
		[XmlIgnore]
		public bool forceAASpecified
		{
			get
			{
				return this.forceAAFieldSpecified;
			}
			set
			{
				this.forceAAFieldSpecified = value;
			}
		}

		// Token: 0x17000F63 RID: 3939
		// (get) Token: 0x06002AA6 RID: 10918 RVA: 0x00072085 File Offset: 0x00070285
		// (set) Token: 0x06002AA7 RID: 10919 RVA: 0x0007208D File Offset: 0x0007028D
		[XmlAttribute]
		[DefaultValue(false)]
		public bool upright
		{
			get
			{
				return this.uprightField;
			}
			set
			{
				this.uprightField = value;
			}
		}

		// Token: 0x17000F64 RID: 3940
		// (get) Token: 0x06002AA8 RID: 10920 RVA: 0x00072096 File Offset: 0x00070296
		// (set) Token: 0x06002AA9 RID: 10921 RVA: 0x0007209E File Offset: 0x0007029E
		[XmlAttribute]
		public bool compatLnSpc
		{
			get
			{
				return this.compatLnSpcField;
			}
			set
			{
				this.compatLnSpcField = value;
				this.compatLnSpcFieldSpecified = value;
			}
		}

		// Token: 0x17000F65 RID: 3941
		// (get) Token: 0x06002AAA RID: 10922 RVA: 0x000720AE File Offset: 0x000702AE
		// (set) Token: 0x06002AAB RID: 10923 RVA: 0x000720B6 File Offset: 0x000702B6
		[XmlIgnore]
		public bool compatLnSpcSpecified
		{
			get
			{
				return this.compatLnSpcFieldSpecified;
			}
			set
			{
				this.compatLnSpcFieldSpecified = value;
			}
		}

		// Token: 0x06002AAC RID: 10924 RVA: 0x000720BF File Offset: 0x000702BF
		public void UnsetTIns()
		{
			this.tInsFieldSpecified = false;
		}

		// Token: 0x06002AAD RID: 10925 RVA: 0x000720C8 File Offset: 0x000702C8
		public void UnsetVertOverflow()
		{
			this.vertOverflowFieldSpecified = false;
		}

		// Token: 0x06002AAE RID: 10926 RVA: 0x000720D1 File Offset: 0x000702D1
		public void UnsetVert()
		{
			this.vertFieldSpecified = false;
		}

		// Token: 0x06002AAF RID: 10927 RVA: 0x000720DA File Offset: 0x000702DA
		public bool IsSetVert()
		{
			return this.vertFieldSpecified;
		}

		// Token: 0x06002AB0 RID: 10928 RVA: 0x000720E2 File Offset: 0x000702E2
		public bool IsSetBIns()
		{
			return this.bInsFieldSpecified;
		}

		// Token: 0x06002AB1 RID: 10929 RVA: 0x000720EA File Offset: 0x000702EA
		public bool IsSetLIns()
		{
			return this.lInsFieldSpecified;
		}

		// Token: 0x06002AB2 RID: 10930 RVA: 0x000720F2 File Offset: 0x000702F2
		public bool IsSetRIns()
		{
			return this.rInsFieldSpecified;
		}

		// Token: 0x06002AB3 RID: 10931 RVA: 0x000720FA File Offset: 0x000702FA
		public bool IsSetTIns()
		{
			return this.tInsFieldSpecified;
		}

		// Token: 0x06002AB4 RID: 10932 RVA: 0x00072102 File Offset: 0x00070302
		public void UnsetBIns()
		{
			this.bInsFieldSpecified = false;
		}

		// Token: 0x06002AB5 RID: 10933 RVA: 0x0007210B File Offset: 0x0007030B
		public void UnsetLIns()
		{
			this.lInsFieldSpecified = false;
		}

		// Token: 0x06002AB6 RID: 10934 RVA: 0x00072114 File Offset: 0x00070314
		public void UnsetRIns()
		{
			this.rInsFieldSpecified = false;
		}

		// Token: 0x06002AB7 RID: 10935 RVA: 0x0007211D File Offset: 0x0007031D
		public bool IsSetSpAutoFit()
		{
			return this.spAutoFitField != null;
		}

		// Token: 0x06002AB8 RID: 10936 RVA: 0x0007212B File Offset: 0x0007032B
		public bool IsSetNoAutofit()
		{
			return this.noAutofitField != null;
		}

		// Token: 0x06002AB9 RID: 10937 RVA: 0x00072139 File Offset: 0x00070339
		public bool IsSetNormAutofit()
		{
			return this.normAutofitField != null;
		}

		// Token: 0x06002ABA RID: 10938 RVA: 0x00072147 File Offset: 0x00070347
		public void UnsetSpAutoFit()
		{
			this.spAutoFitField = null;
		}

		// Token: 0x06002ABB RID: 10939 RVA: 0x00072150 File Offset: 0x00070350
		public void UnsetNoAutofit()
		{
			this.noAutofitField = null;
		}

		// Token: 0x06002ABC RID: 10940 RVA: 0x00072159 File Offset: 0x00070359
		public void UnsetNormAutofit()
		{
			this.normAutofitField = null;
		}

		// Token: 0x06002ABD RID: 10941 RVA: 0x00072162 File Offset: 0x00070362
		public CT_TextNoAutofit AddNewNoAutofit()
		{
			this.noAutofitField = new CT_TextNoAutofit();
			return this.noAutofitField;
		}

		// Token: 0x06002ABE RID: 10942 RVA: 0x00072175 File Offset: 0x00070375
		public CT_TextNormalAutofit AddNewNormAutofit()
		{
			this.normAutofitField = new CT_TextNormalAutofit();
			return this.normAutofitField;
		}

		// Token: 0x06002ABF RID: 10943 RVA: 0x00072188 File Offset: 0x00070388
		public CT_TextShapeAutofit AddNewSpAutoFit()
		{
			this.spAutoFitField = new CT_TextShapeAutofit();
			return this.spAutoFitField;
		}

		// Token: 0x06002AC0 RID: 10944 RVA: 0x0007219B File Offset: 0x0007039B
		public void UnsetHorzOverflow()
		{
			this.horzOverflowFieldSpecified = false;
		}

		// Token: 0x06002AC1 RID: 10945 RVA: 0x000721A4 File Offset: 0x000703A4
		public bool IsSetHorzOverflow()
		{
			return this.horzOverflowFieldSpecified;
		}

		// Token: 0x06002AC2 RID: 10946 RVA: 0x000721AC File Offset: 0x000703AC
		public bool IsSetVertOverflow()
		{
			return this.vertOverflowFieldSpecified;
		}

		// Token: 0x06002AC3 RID: 10947 RVA: 0x000721B4 File Offset: 0x000703B4
		public bool IsSetAnchor()
		{
			return this.anchorFieldSpecified;
		}

		// Token: 0x06002AC4 RID: 10948 RVA: 0x000721BC File Offset: 0x000703BC
		public void UnsetAnchor()
		{
			this.anchorFieldSpecified = false;
		}

		// Token: 0x06002AC5 RID: 10949 RVA: 0x000721C5 File Offset: 0x000703C5
		public bool IsSetWrap()
		{
			return this.wrapFieldSpecified;
		}

		// Token: 0x06002AC6 RID: 10950 RVA: 0x000721CD File Offset: 0x000703CD
		public void UnsetWrap()
		{
			this.wrapFieldSpecified = false;
		}

		// Token: 0x04001B47 RID: 6983
		private CT_PresetTextShape prstTxWarpField;

		// Token: 0x04001B48 RID: 6984
		private CT_TextNoAutofit noAutofitField;

		// Token: 0x04001B49 RID: 6985
		private CT_TextNormalAutofit normAutofitField;

		// Token: 0x04001B4A RID: 6986
		private CT_TextShapeAutofit spAutoFitField;

		// Token: 0x04001B4B RID: 6987
		private CT_Scene3D scene3dField;

		// Token: 0x04001B4C RID: 6988
		private CT_Shape3D sp3dField;

		// Token: 0x04001B4D RID: 6989
		private CT_FlatText flatTxField;

		// Token: 0x04001B4E RID: 6990
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x04001B4F RID: 6991
		private int rotField;

		// Token: 0x04001B50 RID: 6992
		private bool rotFieldSpecified;

		// Token: 0x04001B51 RID: 6993
		private bool spcFirstLastParaField;

		// Token: 0x04001B52 RID: 6994
		private bool spcFirstLastParaFieldSpecified;

		// Token: 0x04001B53 RID: 6995
		private ST_TextVertOverflowType vertOverflowField;

		// Token: 0x04001B54 RID: 6996
		private bool vertOverflowFieldSpecified;

		// Token: 0x04001B55 RID: 6997
		private ST_TextHorzOverflowType horzOverflowField;

		// Token: 0x04001B56 RID: 6998
		private bool horzOverflowFieldSpecified;

		// Token: 0x04001B57 RID: 6999
		private ST_TextVerticalType vertField;

		// Token: 0x04001B58 RID: 7000
		private bool vertFieldSpecified;

		// Token: 0x04001B59 RID: 7001
		private ST_TextWrappingType wrapField;

		// Token: 0x04001B5A RID: 7002
		private bool wrapFieldSpecified;

		// Token: 0x04001B5B RID: 7003
		private int lInsField;

		// Token: 0x04001B5C RID: 7004
		private bool lInsFieldSpecified;

		// Token: 0x04001B5D RID: 7005
		private int tInsField;

		// Token: 0x04001B5E RID: 7006
		private bool tInsFieldSpecified;

		// Token: 0x04001B5F RID: 7007
		private int rInsField;

		// Token: 0x04001B60 RID: 7008
		private bool rInsFieldSpecified;

		// Token: 0x04001B61 RID: 7009
		private int bInsField;

		// Token: 0x04001B62 RID: 7010
		private bool bInsFieldSpecified;

		// Token: 0x04001B63 RID: 7011
		private int numColField;

		// Token: 0x04001B64 RID: 7012
		private bool numColFieldSpecified;

		// Token: 0x04001B65 RID: 7013
		private int spcColField;

		// Token: 0x04001B66 RID: 7014
		private bool spcColFieldSpecified;

		// Token: 0x04001B67 RID: 7015
		private bool rtlColField;

		// Token: 0x04001B68 RID: 7016
		private bool rtlColFieldSpecified;

		// Token: 0x04001B69 RID: 7017
		private bool fromWordArtField;

		// Token: 0x04001B6A RID: 7018
		private bool fromWordArtFieldSpecified;

		// Token: 0x04001B6B RID: 7019
		private ST_TextAnchoringType anchorField;

		// Token: 0x04001B6C RID: 7020
		private bool anchorFieldSpecified;

		// Token: 0x04001B6D RID: 7021
		private bool anchorCtrField;

		// Token: 0x04001B6E RID: 7022
		private bool anchorCtrFieldSpecified;

		// Token: 0x04001B6F RID: 7023
		private bool forceAAField;

		// Token: 0x04001B70 RID: 7024
		private bool forceAAFieldSpecified;

		// Token: 0x04001B71 RID: 7025
		private bool uprightField;

		// Token: 0x04001B72 RID: 7026
		private bool compatLnSpcField;

		// Token: 0x04001B73 RID: 7027
		private bool compatLnSpcFieldSpecified;
	}
}
