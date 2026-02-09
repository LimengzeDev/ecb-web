using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000471 RID: 1137
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_ColorSchemeAndMapping
	{
		// Token: 0x06002CD6 RID: 11478 RVA: 0x000760FC File Offset: 0x000742FC
		public static CT_ColorSchemeAndMapping Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ColorSchemeAndMapping ct_ColorSchemeAndMapping = new CT_ColorSchemeAndMapping();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "clrScheme")
				{
					ct_ColorSchemeAndMapping.clrScheme = CT_ColorScheme.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "clrMap")
				{
					ct_ColorSchemeAndMapping.clrMap = CT_ColorMapping.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_ColorSchemeAndMapping;
		}

		// Token: 0x06002CD7 RID: 11479 RVA: 0x0007619C File Offset: 0x0007439C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			sw.Write(">");
			if (this.clrScheme != null)
			{
				this.clrScheme.Write(sw, "clrScheme");
			}
			if (this.clrMap != null)
			{
				this.clrMap.Write(sw, "clrMap");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17001033 RID: 4147
		// (get) Token: 0x06002CD9 RID: 11481 RVA: 0x00076210 File Offset: 0x00074410
		// (set) Token: 0x06002CDA RID: 11482 RVA: 0x00076218 File Offset: 0x00074418
		[XmlElement(Order = 0)]
		public CT_ColorScheme clrScheme
		{
			get
			{
				return this.clrSchemeField;
			}
			set
			{
				this.clrSchemeField = value;
			}
		}

		// Token: 0x17001034 RID: 4148
		// (get) Token: 0x06002CDB RID: 11483 RVA: 0x00076221 File Offset: 0x00074421
		// (set) Token: 0x06002CDC RID: 11484 RVA: 0x00076229 File Offset: 0x00074429
		[XmlElement(Order = 1)]
		public CT_ColorMapping clrMap
		{
			get
			{
				return this.clrMapField;
			}
			set
			{
				this.clrMapField = value;
			}
		}

		// Token: 0x04001CA5 RID: 7333
		private CT_ColorScheme clrSchemeField;

		// Token: 0x04001CA6 RID: 7334
		private CT_ColorMapping clrMapField;
	}
}
