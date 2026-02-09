using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200052E RID: 1326
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_CustomSheetViews
	{
		// Token: 0x060034E4 RID: 13540 RVA: 0x000847A0 File Offset: 0x000829A0
		public static CT_CustomSheetViews Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CustomSheetViews ct_CustomSheetViews = new CT_CustomSheetViews();
			ct_CustomSheetViews.customSheetView = new List<CT_CustomSheetView>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "customSheetView")
				{
					ct_CustomSheetViews.customSheetView.Add(CT_CustomSheetView.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_CustomSheetViews;
		}

		// Token: 0x060034E5 RID: 13541 RVA: 0x00084830 File Offset: 0x00082A30
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			sw.Write(">");
			if (this.customSheetView != null)
			{
				foreach (CT_CustomSheetView ct_CustomSheetView in this.customSheetView)
				{
					ct_CustomSheetView.Write(sw, "customSheetView");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x17001372 RID: 4978
		// (get) Token: 0x060034E7 RID: 13543 RVA: 0x000848C8 File Offset: 0x00082AC8
		// (set) Token: 0x060034E8 RID: 13544 RVA: 0x000848D0 File Offset: 0x00082AD0
		public List<CT_CustomSheetView> customSheetView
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

		// Token: 0x04002199 RID: 8601
		private List<CT_CustomSheetView> customSheetViewField;
	}
}
