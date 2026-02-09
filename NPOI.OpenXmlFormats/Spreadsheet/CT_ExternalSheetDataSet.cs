using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000587 RID: 1415
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_ExternalSheetDataSet
	{
		// Token: 0x06003814 RID: 14356 RVA: 0x00087FDC File Offset: 0x000861DC
		public CT_ExternalSheetDataSet()
		{
			this.sheetDataField = new List<CT_ExternalSheetData>();
		}

		// Token: 0x170014CA RID: 5322
		// (get) Token: 0x06003815 RID: 14357 RVA: 0x00087FEF File Offset: 0x000861EF
		// (set) Token: 0x06003816 RID: 14358 RVA: 0x00087FFC File Offset: 0x000861FC
		[XmlElement("sheetData")]
		public CT_ExternalSheetData[] sheetData
		{
			get
			{
				return this.sheetDataField.ToArray();
			}
			set
			{
				this.sheetDataField.Clear();
				this.sheetDataField.AddRange(value);
			}
		}

		// Token: 0x06003817 RID: 14359 RVA: 0x00088018 File Offset: 0x00086218
		internal static CT_ExternalSheetDataSet Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			CT_ExternalSheetDataSet ct_ExternalSheetDataSet = new CT_ExternalSheetDataSet();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode node2 = (XmlNode)obj;
				ct_ExternalSheetDataSet.sheetDataField.Add(CT_ExternalSheetData.Parse(node2, namespaceManager));
			}
			return ct_ExternalSheetDataSet;
		}

		// Token: 0x06003818 RID: 14360 RVA: 0x00088084 File Offset: 0x00086284
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			sw.Write(">");
			foreach (CT_ExternalSheetData ct_ExternalSheetData in this.sheetDataField)
			{
				ct_ExternalSheetData.Write(sw, "sheetData");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04002373 RID: 9075
		private List<CT_ExternalSheetData> sheetDataField;
	}
}
