using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000133 RID: 307
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_DefaultShapeDefinition
	{
		// Token: 0x06000BCA RID: 3018 RVA: 0x0001A248 File Offset: 0x00018448
		public static CT_DefaultShapeDefinition Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_DefaultShapeDefinition ct_DefaultShapeDefinition = new CT_DefaultShapeDefinition();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "spPr")
				{
					ct_DefaultShapeDefinition.spPr = CT_ShapeProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "bodyPr")
				{
					ct_DefaultShapeDefinition.bodyPr = CT_TextBodyProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lstStyle")
				{
					ct_DefaultShapeDefinition.lstStyle = CT_TextListStyle.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "style")
				{
					ct_DefaultShapeDefinition.style = CT_ShapeStyle.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_DefaultShapeDefinition.extLst = CT_OfficeArtExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_DefaultShapeDefinition;
		}

		// Token: 0x06000BCB RID: 3019 RVA: 0x0001A354 File Offset: 0x00018554
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			sw.Write(">");
			if (this.spPr != null)
			{
				this.spPr.Write(sw, "a:spPr");
			}
			if (this.bodyPr != null)
			{
				this.bodyPr.Write(sw, "bodyPr");
			}
			if (this.lstStyle != null)
			{
				this.lstStyle.Write(sw, "lstStyle");
			}
			if (this.style != null)
			{
				this.style.Write(sw, "style");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x06000BCD RID: 3021 RVA: 0x0001A413 File Offset: 0x00018613
		// (set) Token: 0x06000BCE RID: 3022 RVA: 0x0001A41B File Offset: 0x0001861B
		[XmlElement(Order = 0)]
		public CT_ShapeProperties spPr
		{
			get
			{
				return this.spPrField;
			}
			set
			{
				this.spPrField = value;
			}
		}

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x06000BCF RID: 3023 RVA: 0x0001A424 File Offset: 0x00018624
		// (set) Token: 0x06000BD0 RID: 3024 RVA: 0x0001A42C File Offset: 0x0001862C
		[XmlElement(Order = 1)]
		public CT_TextBodyProperties bodyPr
		{
			get
			{
				return this.bodyPrField;
			}
			set
			{
				this.bodyPrField = value;
			}
		}

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x06000BD1 RID: 3025 RVA: 0x0001A435 File Offset: 0x00018635
		// (set) Token: 0x06000BD2 RID: 3026 RVA: 0x0001A43D File Offset: 0x0001863D
		[XmlElement(Order = 2)]
		public CT_TextListStyle lstStyle
		{
			get
			{
				return this.lstStyleField;
			}
			set
			{
				this.lstStyleField = value;
			}
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x06000BD3 RID: 3027 RVA: 0x0001A446 File Offset: 0x00018646
		// (set) Token: 0x06000BD4 RID: 3028 RVA: 0x0001A44E File Offset: 0x0001864E
		[XmlElement(Order = 3)]
		public CT_ShapeStyle style
		{
			get
			{
				return this.styleField;
			}
			set
			{
				this.styleField = value;
			}
		}

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x06000BD5 RID: 3029 RVA: 0x0001A457 File Offset: 0x00018657
		// (set) Token: 0x06000BD6 RID: 3030 RVA: 0x0001A45F File Offset: 0x0001865F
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

		// Token: 0x0400060A RID: 1546
		private CT_ShapeProperties spPrField;

		// Token: 0x0400060B RID: 1547
		private CT_TextBodyProperties bodyPrField;

		// Token: 0x0400060C RID: 1548
		private CT_TextListStyle lstStyleField;

		// Token: 0x0400060D RID: 1549
		private CT_ShapeStyle styleField;

		// Token: 0x0400060E RID: 1550
		private CT_OfficeArtExtensionList extLstField;
	}
}
