using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003F9 RID: 1017
	[DebuggerStepThrough]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_GeomGuideList
	{
		// Token: 0x17000E27 RID: 3623
		// (get) Token: 0x0600276B RID: 10091 RVA: 0x0006ACB7 File Offset: 0x00068EB7
		// (set) Token: 0x0600276C RID: 10092 RVA: 0x0006ACBF File Offset: 0x00068EBF
		[XmlElement("gd", Order = 0)]
		public List<CT_GeomGuide> gd
		{
			get
			{
				return this.gdField;
			}
			set
			{
				this.gdField = value;
			}
		}

		// Token: 0x0600276D RID: 10093 RVA: 0x0006ACC8 File Offset: 0x00068EC8
		internal static CT_GeomGuideList Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			CT_GeomGuideList ct_GeomGuideList = new CT_GeomGuideList();
			ct_GeomGuideList.gdField = new List<CT_GeomGuide>();
			if (node.ChildNodes != null)
			{
				foreach (object obj in node.ChildNodes)
				{
					XmlNode xmlNode = (XmlNode)obj;
					if (xmlNode.LocalName == "gd")
					{
						ct_GeomGuideList.gdField.Add(CT_GeomGuide.Parse(xmlNode, namespaceManager));
					}
				}
			}
			return ct_GeomGuideList;
		}

		// Token: 0x0600276E RID: 10094 RVA: 0x0006AD58 File Offset: 0x00068F58
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write("<a:{0}>", nodeName);
			if (this.gdField != null)
			{
				foreach (CT_GeomGuide ct_GeomGuide in this.gdField)
				{
					ct_GeomGuide.Write(sw, "gd");
				}
			}
			sw.Write("</a:{0}>", nodeName);
		}

		// Token: 0x04001A16 RID: 6678
		private List<CT_GeomGuide> gdField;
	}
}
