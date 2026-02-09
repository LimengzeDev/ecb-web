using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000038 RID: 56
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_UpDownBar
	{
		// Token: 0x06000283 RID: 643 RVA: 0x00008EF0 File Offset: 0x000070F0
		public static CT_UpDownBar Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_UpDownBar ct_UpDownBar = new CT_UpDownBar();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "spPr")
				{
					ct_UpDownBar.spPr = CT_ShapeProperties.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_UpDownBar;
		}

		// Token: 0x06000284 RID: 644 RVA: 0x00008F70 File Offset: 0x00007170
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.spPr != null)
			{
				this.spPr.Write(sw, "spPr");
			}
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000285 RID: 645 RVA: 0x00008FC3 File Offset: 0x000071C3
		// (set) Token: 0x06000286 RID: 646 RVA: 0x00008FCB File Offset: 0x000071CB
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

		// Token: 0x0400011A RID: 282
		private CT_ShapeProperties spPrField;
	}
}
