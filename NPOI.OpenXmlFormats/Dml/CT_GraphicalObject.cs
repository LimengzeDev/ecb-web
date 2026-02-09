using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003F0 RID: 1008
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_GraphicalObject
	{
		// Token: 0x0600272F RID: 10031 RVA: 0x0006A525 File Offset: 0x00068725
		public CT_GraphicalObjectData AddNewGraphicData()
		{
			this.graphicDataField = new CT_GraphicalObjectData();
			return this.graphicDataField;
		}

		// Token: 0x06002730 RID: 10032 RVA: 0x0006A538 File Offset: 0x00068738
		public static CT_GraphicalObject Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_GraphicalObject ct_GraphicalObject = new CT_GraphicalObject();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "graphicData")
				{
					ct_GraphicalObject.graphicData = CT_GraphicalObjectData.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_GraphicalObject;
		}

		// Token: 0x06002731 RID: 10033 RVA: 0x0006A5B8 File Offset: 0x000687B8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			sw.Write(">");
			if (this.graphicData != null)
			{
				this.graphicData.Write(sw, "graphicData");
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000E15 RID: 3605
		// (get) Token: 0x06002732 RID: 10034 RVA: 0x0006A60B File Offset: 0x0006880B
		// (set) Token: 0x06002733 RID: 10035 RVA: 0x0006A613 File Offset: 0x00068813
		[XmlElement(Order = 0)]
		public CT_GraphicalObjectData graphicData
		{
			get
			{
				return this.graphicDataField;
			}
			set
			{
				this.graphicDataField = value;
			}
		}

		// Token: 0x0400191D RID: 6429
		private CT_GraphicalObjectData graphicDataField;
	}
}
