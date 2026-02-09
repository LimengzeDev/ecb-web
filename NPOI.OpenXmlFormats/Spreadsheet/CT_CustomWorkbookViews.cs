using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200028D RID: 653
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_CustomWorkbookViews
	{
		// Token: 0x06001DDF RID: 7647 RVA: 0x00047200 File Offset: 0x00045400
		public static CT_CustomWorkbookViews Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CustomWorkbookViews ct_CustomWorkbookViews = new CT_CustomWorkbookViews();
			ct_CustomWorkbookViews.customWorkbookView = new List<CT_CustomWorkbookView>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "customWorkbookView")
				{
					ct_CustomWorkbookViews.customWorkbookView.Add(CT_CustomWorkbookView.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_CustomWorkbookViews;
		}

		// Token: 0x06001DE0 RID: 7648 RVA: 0x00047290 File Offset: 0x00045490
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			sw.Write(">");
			if (this.customWorkbookView != null)
			{
				foreach (CT_CustomWorkbookView ct_CustomWorkbookView in this.customWorkbookView)
				{
					ct_CustomWorkbookView.Write(sw, "customWorkbookView");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x17000B13 RID: 2835
		// (get) Token: 0x06001DE2 RID: 7650 RVA: 0x00047328 File Offset: 0x00045528
		// (set) Token: 0x06001DE3 RID: 7651 RVA: 0x00047330 File Offset: 0x00045530
		[XmlElement]
		public List<CT_CustomWorkbookView> customWorkbookView
		{
			get
			{
				return this.customWorkbookViewField;
			}
			set
			{
				this.customWorkbookViewField = value;
			}
		}

		// Token: 0x04000F48 RID: 3912
		private List<CT_CustomWorkbookView> customWorkbookViewField;
	}
}
