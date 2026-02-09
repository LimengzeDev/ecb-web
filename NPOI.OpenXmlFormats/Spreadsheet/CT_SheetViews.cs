using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004DE RID: 1246
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_SheetViews
	{
		// Token: 0x0600308D RID: 12429 RVA: 0x0007A894 File Offset: 0x00078A94
		public static CT_SheetViews Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SheetViews ct_SheetViews = new CT_SheetViews();
			ct_SheetViews.sheetView = new List<CT_SheetView>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "extLst")
				{
					ct_SheetViews.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sheetView")
				{
					ct_SheetViews.sheetView.Add(CT_SheetView.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_SheetViews;
		}

		// Token: 0x0600308E RID: 12430 RVA: 0x0007A944 File Offset: 0x00078B44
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
				foreach (CT_SheetView ct_SheetView in this.sheetView)
				{
					ct_SheetView.Write(sw, "sheetView");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x0600308F RID: 12431 RVA: 0x0007A9EC File Offset: 0x00078BEC
		public CT_SheetViews()
		{
			this.sheetViewField = new List<CT_SheetView>();
		}

		// Token: 0x06003090 RID: 12432 RVA: 0x0007AA00 File Offset: 0x00078C00
		public CT_SheetView AddNewSheetView()
		{
			CT_SheetView ct_SheetView = new CT_SheetView();
			this.sheetViewField.Add(ct_SheetView);
			return ct_SheetView;
		}

		// Token: 0x06003091 RID: 12433 RVA: 0x0007AA20 File Offset: 0x00078C20
		public CT_SheetView GetSheetViewArray(int index)
		{
			return this.sheetViewField[index];
		}

		// Token: 0x06003092 RID: 12434 RVA: 0x0007AA2E File Offset: 0x00078C2E
		public void SetSheetViewArray(int index, CT_SheetView array)
		{
			this.sheetViewField[index] = array;
		}

		// Token: 0x06003093 RID: 12435 RVA: 0x0007AA3D File Offset: 0x00078C3D
		public int sizeOfSheetViewArray()
		{
			return this.sheetViewField.Count;
		}

		// Token: 0x170011B0 RID: 4528
		// (get) Token: 0x06003094 RID: 12436 RVA: 0x0007AA4A File Offset: 0x00078C4A
		// (set) Token: 0x06003095 RID: 12437 RVA: 0x0007AA52 File Offset: 0x00078C52
		[XmlElement]
		public List<CT_SheetView> sheetView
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

		// Token: 0x170011B1 RID: 4529
		// (get) Token: 0x06003096 RID: 12438 RVA: 0x0007AA5B File Offset: 0x00078C5B
		// (set) Token: 0x06003097 RID: 12439 RVA: 0x0007AA63 File Offset: 0x00078C63
		[XmlElement]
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

		// Token: 0x04001F4A RID: 8010
		private List<CT_SheetView> sheetViewField;

		// Token: 0x04001F4B RID: 8011
		private CT_ExtensionList extLstField;
	}
}
