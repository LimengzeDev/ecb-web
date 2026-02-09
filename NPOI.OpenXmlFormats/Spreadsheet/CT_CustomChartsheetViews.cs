using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000532 RID: 1330
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_CustomChartsheetViews
	{
		// Token: 0x17001376 RID: 4982
		// (get) Token: 0x060034FA RID: 13562 RVA: 0x00084CAD File Offset: 0x00082EAD
		// (set) Token: 0x060034FB RID: 13563 RVA: 0x00084CB5 File Offset: 0x00082EB5
		public List<CT_CustomChartsheetView> customSheetView
		{
			get
			{
				return this.customSheetViewField;
			}
			set
			{
				this.customSheetViewField = value;
			}
		}

		// Token: 0x060034FC RID: 13564 RVA: 0x00084CC0 File Offset: 0x00082EC0
		public static CT_CustomChartsheetViews Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CustomChartsheetViews ct_CustomChartsheetViews = new CT_CustomChartsheetViews();
			ct_CustomChartsheetViews.customSheetView = new List<CT_CustomChartsheetView>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "customSheetView")
				{
					ct_CustomChartsheetViews.customSheetView.Add(CT_CustomChartsheetView.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_CustomChartsheetViews;
		}

		// Token: 0x060034FD RID: 13565 RVA: 0x00084D50 File Offset: 0x00082F50
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			sw.Write(">");
			if (this.customSheetView != null)
			{
				foreach (CT_CustomChartsheetView ct_CustomChartsheetView in this.customSheetView)
				{
					ct_CustomChartsheetView.Write(sw, "customSheetView");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x0400219D RID: 8605
		private List<CT_CustomChartsheetView> customSheetViewField;
	}
}
