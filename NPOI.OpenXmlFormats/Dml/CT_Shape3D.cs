using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000174 RID: 372
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_Shape3D
	{
		// Token: 0x06000E6E RID: 3694 RVA: 0x0001FE14 File Offset: 0x0001E014
		public static CT_Shape3D Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Shape3D ct_Shape3D = new CT_Shape3D();
			ct_Shape3D.z = XmlHelper.ReadLong(node.Attributes["z"]);
			ct_Shape3D.extrusionH = XmlHelper.ReadLong(node.Attributes["extrusionH"]);
			ct_Shape3D.contourW = XmlHelper.ReadLong(node.Attributes["contourW"]);
			if (node.Attributes["prstMaterial"] != null)
			{
				ct_Shape3D.prstMaterial = (ST_PresetMaterialType)Enum.Parse(typeof(ST_PresetMaterialType), node.Attributes["prstMaterial"].Value);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "bevelT")
				{
					ct_Shape3D.bevelT = CT_Bevel.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "bevelB")
				{
					ct_Shape3D.bevelB = CT_Bevel.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extrusionClr")
				{
					ct_Shape3D.extrusionClr = CT_Color.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "contourClr")
				{
					ct_Shape3D.contourClr = CT_Color.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_Shape3D.extLst = CT_OfficeArtExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Shape3D;
		}

		// Token: 0x06000E6F RID: 3695 RVA: 0x0001FFB0 File Offset: 0x0001E1B0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "z", (double)this.z);
			XmlHelper.WriteAttribute(sw, "extrusionH", (double)this.extrusionH);
			XmlHelper.WriteAttribute(sw, "contourW", (double)this.contourW);
			XmlHelper.WriteAttribute(sw, "prstMaterial", this.prstMaterial.ToString());
			sw.Write(">");
			if (this.bevelT != null)
			{
				this.bevelT.Write(sw, "bevelT");
			}
			if (this.bevelB != null)
			{
				this.bevelB.Write(sw, "bevelB");
			}
			if (this.extrusionClr != null)
			{
				this.extrusionClr.Write(sw, "extrusionClr");
			}
			if (this.contourClr != null)
			{
				this.contourClr.Write(sw, "contourClr");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x06000E70 RID: 3696 RVA: 0x000200B8 File Offset: 0x0001E2B8
		public CT_Shape3D()
		{
			this.zField = 0L;
			this.extrusionHField = 0L;
			this.contourWField = 0L;
			this.prstMaterialField = ST_PresetMaterialType.warmMatte;
		}

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x06000E71 RID: 3697 RVA: 0x000200DF File Offset: 0x0001E2DF
		// (set) Token: 0x06000E72 RID: 3698 RVA: 0x000200E7 File Offset: 0x0001E2E7
		[XmlElement(Order = 0)]
		public CT_Bevel bevelT
		{
			get
			{
				return this.bevelTField;
			}
			set
			{
				this.bevelTField = value;
			}
		}

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x06000E73 RID: 3699 RVA: 0x000200F0 File Offset: 0x0001E2F0
		// (set) Token: 0x06000E74 RID: 3700 RVA: 0x000200F8 File Offset: 0x0001E2F8
		[XmlElement(Order = 1)]
		public CT_Bevel bevelB
		{
			get
			{
				return this.bevelBField;
			}
			set
			{
				this.bevelBField = value;
			}
		}

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x06000E75 RID: 3701 RVA: 0x00020101 File Offset: 0x0001E301
		// (set) Token: 0x06000E76 RID: 3702 RVA: 0x00020109 File Offset: 0x0001E309
		[XmlElement(Order = 2)]
		public CT_Color extrusionClr
		{
			get
			{
				return this.extrusionClrField;
			}
			set
			{
				this.extrusionClrField = value;
			}
		}

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x06000E77 RID: 3703 RVA: 0x00020112 File Offset: 0x0001E312
		// (set) Token: 0x06000E78 RID: 3704 RVA: 0x0002011A File Offset: 0x0001E31A
		[XmlElement(Order = 3)]
		public CT_Color contourClr
		{
			get
			{
				return this.contourClrField;
			}
			set
			{
				this.contourClrField = value;
			}
		}

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x06000E79 RID: 3705 RVA: 0x00020123 File Offset: 0x0001E323
		// (set) Token: 0x06000E7A RID: 3706 RVA: 0x0002012B File Offset: 0x0001E32B
		[XmlElement(Order = 4)]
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

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x06000E7B RID: 3707 RVA: 0x00020134 File Offset: 0x0001E334
		// (set) Token: 0x06000E7C RID: 3708 RVA: 0x0002013C File Offset: 0x0001E33C
		[DefaultValue(typeof(long), "0")]
		[XmlAttribute]
		public long z
		{
			get
			{
				return this.zField;
			}
			set
			{
				this.zField = value;
			}
		}

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x06000E7D RID: 3709 RVA: 0x00020145 File Offset: 0x0001E345
		// (set) Token: 0x06000E7E RID: 3710 RVA: 0x0002014D File Offset: 0x0001E34D
		[XmlAttribute]
		[DefaultValue(typeof(long), "0")]
		public long extrusionH
		{
			get
			{
				return this.extrusionHField;
			}
			set
			{
				this.extrusionHField = value;
			}
		}

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x06000E7F RID: 3711 RVA: 0x00020156 File Offset: 0x0001E356
		// (set) Token: 0x06000E80 RID: 3712 RVA: 0x0002015E File Offset: 0x0001E35E
		[XmlAttribute]
		[DefaultValue(typeof(long), "0")]
		public long contourW
		{
			get
			{
				return this.contourWField;
			}
			set
			{
				this.contourWField = value;
			}
		}

		// Token: 0x17000580 RID: 1408
		// (get) Token: 0x06000E81 RID: 3713 RVA: 0x00020167 File Offset: 0x0001E367
		// (set) Token: 0x06000E82 RID: 3714 RVA: 0x0002016F File Offset: 0x0001E36F
		[DefaultValue(ST_PresetMaterialType.warmMatte)]
		[XmlAttribute]
		public ST_PresetMaterialType prstMaterial
		{
			get
			{
				return this.prstMaterialField;
			}
			set
			{
				this.prstMaterialField = value;
			}
		}

		// Token: 0x04000797 RID: 1943
		private CT_Bevel bevelTField;

		// Token: 0x04000798 RID: 1944
		private CT_Bevel bevelBField;

		// Token: 0x04000799 RID: 1945
		private CT_Color extrusionClrField;

		// Token: 0x0400079A RID: 1946
		private CT_Color contourClrField;

		// Token: 0x0400079B RID: 1947
		private CT_OfficeArtExtensionList extLstField;

		// Token: 0x0400079C RID: 1948
		private long zField;

		// Token: 0x0400079D RID: 1949
		private long extrusionHField;

		// Token: 0x0400079E RID: 1950
		private long contourWField;

		// Token: 0x0400079F RID: 1951
		private ST_PresetMaterialType prstMaterialField;
	}
}
