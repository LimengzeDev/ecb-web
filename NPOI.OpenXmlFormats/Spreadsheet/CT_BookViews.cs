using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200028B RID: 651
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_BookViews
	{
		// Token: 0x06001DA1 RID: 7585 RVA: 0x000468B8 File Offset: 0x00044AB8
		public static CT_BookViews Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_BookViews ct_BookViews = new CT_BookViews();
			ct_BookViews.workbookView = new List<CT_BookView>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "workbookView")
				{
					ct_BookViews.workbookView.Add(CT_BookView.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_BookViews;
		}

		// Token: 0x06001DA2 RID: 7586 RVA: 0x00046948 File Offset: 0x00044B48
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			sw.Write(">");
			if (this.workbookView != null)
			{
				foreach (CT_BookView ct_BookView in this.workbookView)
				{
					ct_BookView.Write(sw, "workbookView");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001DA4 RID: 7588 RVA: 0x000469E0 File Offset: 0x00044BE0
		public CT_BookView AddNewWorkbookView()
		{
			if (this.workbookViewField == null)
			{
				this.workbookViewField = new List<CT_BookView>();
			}
			CT_BookView ct_BookView = new CT_BookView();
			this.workbookViewField.Add(ct_BookView);
			return ct_BookView;
		}

		// Token: 0x06001DA5 RID: 7589 RVA: 0x00046A13 File Offset: 0x00044C13
		public CT_BookView GetWorkbookViewArray(int index)
		{
			if (this.workbookViewField == null)
			{
				return null;
			}
			return this.workbookViewField[index];
		}

		// Token: 0x17000AF8 RID: 2808
		// (get) Token: 0x06001DA6 RID: 7590 RVA: 0x00046A2B File Offset: 0x00044C2B
		// (set) Token: 0x06001DA7 RID: 7591 RVA: 0x00046A33 File Offset: 0x00044C33
		[XmlElement("workbookView")]
		public List<CT_BookView> workbookView
		{
			get
			{
				return this.workbookViewField;
			}
			set
			{
				this.workbookViewField = value;
			}
		}

		// Token: 0x04000F2D RID: 3885
		private List<CT_BookView> workbookViewField;
	}
}
