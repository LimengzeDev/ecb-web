using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000288 RID: 648
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[DesignerCategory("code")]
	[XmlRoot("sheets", Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = false)]
	[Serializable]
	public class CT_Sheets
	{
		// Token: 0x06001D70 RID: 7536 RVA: 0x000461B9 File Offset: 0x000443B9
		public CT_Sheets()
		{
			this.sheetField = new List<CT_Sheet>();
		}

		// Token: 0x06001D71 RID: 7537 RVA: 0x000461CC File Offset: 0x000443CC
		public static CT_Sheets Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Sheets ct_Sheets = new CT_Sheets();
			ct_Sheets.sheet = new List<CT_Sheet>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "sheet")
				{
					ct_Sheets.sheet.Add(CT_Sheet.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Sheets;
		}

		// Token: 0x06001D72 RID: 7538 RVA: 0x0004625C File Offset: 0x0004445C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			sw.Write(">");
			if (this.sheet != null)
			{
				foreach (CT_Sheet ct_Sheet in this.sheet)
				{
					ct_Sheet.Write(sw, "sheet");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001D73 RID: 7539 RVA: 0x000462EC File Offset: 0x000444EC
		public CT_Sheet AddNewSheet()
		{
			if (this.sheetField == null)
			{
				this.sheetField = new List<CT_Sheet>();
			}
			CT_Sheet ct_Sheet = new CT_Sheet();
			this.sheetField.Add(ct_Sheet);
			return ct_Sheet;
		}

		// Token: 0x06001D74 RID: 7540 RVA: 0x0004631F File Offset: 0x0004451F
		public void RemoveSheet(int index)
		{
			if (this.sheetField == null)
			{
				return;
			}
			this.sheetField.RemoveAt(index);
		}

		// Token: 0x06001D75 RID: 7541 RVA: 0x00046338 File Offset: 0x00044538
		public CT_Sheet InsertNewSheet(int index)
		{
			if (this.sheetField == null)
			{
				this.sheetField = new List<CT_Sheet>();
			}
			CT_Sheet ct_Sheet = new CT_Sheet();
			this.sheetField.Insert(index, ct_Sheet);
			return ct_Sheet;
		}

		// Token: 0x06001D76 RID: 7542 RVA: 0x0004636C File Offset: 0x0004456C
		public CT_Sheet GetSheetArray(int index)
		{
			if (this.sheetField == null)
			{
				return null;
			}
			return this.sheetField[index];
		}

		// Token: 0x17000AE4 RID: 2788
		// (get) Token: 0x06001D77 RID: 7543 RVA: 0x00046384 File Offset: 0x00044584
		// (set) Token: 0x06001D78 RID: 7544 RVA: 0x0004638C File Offset: 0x0004458C
		[XmlElement("sheet")]
		public List<CT_Sheet> sheet
		{
			get
			{
				return this.sheetField;
			}
			set
			{
				this.sheetField = value;
			}
		}

		// Token: 0x04000F16 RID: 3862
		private List<CT_Sheet> sheetField;
	}
}
