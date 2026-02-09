using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200022D RID: 557
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_AutoSortScope
	{
		// Token: 0x06001716 RID: 5910 RVA: 0x00037458 File Offset: 0x00035658
		public static CT_AutoSortScope Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_AutoSortScope ct_AutoSortScope = new CT_AutoSortScope();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "pivotArea")
				{
					ct_AutoSortScope.pivotArea = CT_PivotArea.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_AutoSortScope;
		}

		// Token: 0x06001717 RID: 5911 RVA: 0x000374D8 File Offset: 0x000356D8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			sw.Write(">");
			if (this.pivotArea != null)
			{
				this.pivotArea.Write(sw, "pivotArea");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001718 RID: 5912 RVA: 0x0003752B File Offset: 0x0003572B
		public CT_AutoSortScope()
		{
			this.pivotAreaField = new CT_PivotArea();
		}

		// Token: 0x170008D5 RID: 2261
		// (get) Token: 0x06001719 RID: 5913 RVA: 0x0003753E File Offset: 0x0003573E
		// (set) Token: 0x0600171A RID: 5914 RVA: 0x00037546 File Offset: 0x00035746
		[XmlElement(Order = 0)]
		public CT_PivotArea pivotArea
		{
			get
			{
				return this.pivotAreaField;
			}
			set
			{
				this.pivotAreaField = value;
			}
		}

		// Token: 0x04000C6A RID: 3178
		private CT_PivotArea pivotAreaField;
	}
}
