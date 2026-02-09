using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000134 RID: 308
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_ObjectStyleDefaults
	{
		// Token: 0x06000BD8 RID: 3032 RVA: 0x0001A470 File Offset: 0x00018670
		public static CT_ObjectStyleDefaults Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ObjectStyleDefaults ct_ObjectStyleDefaults = new CT_ObjectStyleDefaults();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "spDef")
				{
					ct_ObjectStyleDefaults.spDef = CT_DefaultShapeDefinition.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lnDef")
				{
					ct_ObjectStyleDefaults.lnDef = CT_DefaultShapeDefinition.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "txDef")
				{
					ct_ObjectStyleDefaults.txDef = CT_DefaultShapeDefinition.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_ObjectStyleDefaults.extLst = CT_OfficeArtExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_ObjectStyleDefaults;
		}

		// Token: 0x06000BD9 RID: 3033 RVA: 0x0001A558 File Offset: 0x00018758
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			sw.Write(">");
			if (this.spDef != null)
			{
				this.spDef.Write(sw, "spDef");
			}
			if (this.lnDef != null)
			{
				this.lnDef.Write(sw, "lnDef");
			}
			if (this.txDef != null)
			{
				this.txDef.Write(sw, "txDef");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x06000BDA RID: 3034 RVA: 0x0001A5F6 File Offset: 0x000187F6
		// (set) Token: 0x06000BDB RID: 3035 RVA: 0x0001A5FE File Offset: 0x000187FE
		[XmlElement(Order = 0)]
		public CT_DefaultShapeDefinition spDef
		{
			get
			{
				return this.spDefField;
			}
			set
			{
				this.spDefField = value;
			}
		}

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x06000BDC RID: 3036 RVA: 0x0001A607 File Offset: 0x00018807
		// (set) Token: 0x06000BDD RID: 3037 RVA: 0x0001A60F File Offset: 0x0001880F
		[XmlElement(Order = 1)]
		public CT_DefaultShapeDefinition lnDef
		{
			get
			{
				return this.lnDefField;
			}
			set
			{
				this.lnDefField = value;
			}
		}

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x06000BDE RID: 3038 RVA: 0x0001A618 File Offset: 0x00018818
		// (set) Token: 0x06000BDF RID: 3039 RVA: 0x0001A620 File Offset: 0x00018820
		[XmlElement(Order = 2)]
		public CT_DefaultShapeDefinition txDef
		{
			get
			{
				return this.txDefField;
			}
			set
			{
				this.txDefField = value;
			}
		}

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x06000BE0 RID: 3040 RVA: 0x0001A629 File Offset: 0x00018829
		// (set) Token: 0x06000BE1 RID: 3041 RVA: 0x0001A631 File Offset: 0x00018831
		[XmlElement(Order = 3)]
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

		// Token: 0x0400060F RID: 1551
		private CT_DefaultShapeDefinition spDefField;

		// Token: 0x04000610 RID: 1552
		private CT_DefaultShapeDefinition lnDefField;

		// Token: 0x04000611 RID: 1553
		private CT_DefaultShapeDefinition txDefField;

		// Token: 0x04000612 RID: 1554
		private CT_OfficeArtExtensionList extLstField;
	}
}
