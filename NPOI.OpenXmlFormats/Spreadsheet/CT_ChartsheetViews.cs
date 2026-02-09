using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000524 RID: 1316
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_ChartsheetViews
	{
		// Token: 0x0600343F RID: 13375 RVA: 0x000835A8 File Offset: 0x000817A8
		public static CT_ChartsheetViews Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ChartsheetViews ct_ChartsheetViews = new CT_ChartsheetViews();
			ct_ChartsheetViews.sheetView = new List<CT_ChartsheetView>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "extLst")
				{
					ct_ChartsheetViews.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sheetView")
				{
					ct_ChartsheetViews.sheetView.Add(CT_ChartsheetView.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_ChartsheetViews;
		}

		// Token: 0x06003440 RID: 13376 RVA: 0x00083658 File Offset: 0x00081858
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			sw.Write(">");
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			if (this.sheetView != null)
			{
				foreach (CT_ChartsheetView ct_ChartsheetView in this.sheetView)
				{
					ct_ChartsheetView.Write(sw, "sheetView");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x1700132B RID: 4907
		// (get) Token: 0x06003441 RID: 13377 RVA: 0x00083700 File Offset: 0x00081900
		// (set) Token: 0x06003442 RID: 13378 RVA: 0x00083708 File Offset: 0x00081908
		public List<CT_ChartsheetView> sheetView
		{
			get
			{
				return this.sheetViewField;
			}
			set
			{
				this.sheetViewField = value;
			}
		}

		// Token: 0x1700132C RID: 4908
		// (get) Token: 0x06003443 RID: 13379 RVA: 0x00083711 File Offset: 0x00081911
		// (set) Token: 0x06003444 RID: 13380 RVA: 0x00083719 File Offset: 0x00081919
		public CT_ExtensionList extLst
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

		// Token: 0x04002152 RID: 8530
		private List<CT_ChartsheetView> sheetViewField;

		// Token: 0x04002153 RID: 8531
		private CT_ExtensionList extLstField;
	}
}
