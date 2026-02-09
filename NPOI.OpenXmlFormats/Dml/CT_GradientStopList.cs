using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200046A RID: 1130
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_GradientStopList
	{
		// Token: 0x06002C8B RID: 11403 RVA: 0x000755DC File Offset: 0x000737DC
		public static CT_GradientStopList Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_GradientStopList ct_GradientStopList = new CT_GradientStopList();
			ct_GradientStopList.gs = new List<CT_GradientStop>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "gs")
				{
					ct_GradientStopList.gs.Add(CT_GradientStop.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_GradientStopList;
		}

		// Token: 0x06002C8C RID: 11404 RVA: 0x0007566C File Offset: 0x0007386C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			sw.Write(">");
			if (this.gs != null)
			{
				foreach (CT_GradientStop ct_GradientStop in this.gs)
				{
					ct_GradientStop.Write(sw, "gs");
				}
			}
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x06002C8D RID: 11405 RVA: 0x000756FC File Offset: 0x000738FC
		public CT_GradientStopList()
		{
			this.gsField = new List<CT_GradientStop>();
		}

		// Token: 0x17001014 RID: 4116
		// (get) Token: 0x06002C8E RID: 11406 RVA: 0x0007570F File Offset: 0x0007390F
		// (set) Token: 0x06002C8F RID: 11407 RVA: 0x00075717 File Offset: 0x00073917
		[XmlElement("gs", Order = 0)]
		public List<CT_GradientStop> gs
		{
			get
			{
				return this.gsField;
			}
			set
			{
				this.gsField = value;
			}
		}

		// Token: 0x04001C86 RID: 7302
		private List<CT_GradientStop> gsField;
	}
}
