using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000585 RID: 1413
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_ExternalSheetNames
	{
		// Token: 0x0600380A RID: 14346 RVA: 0x00087D7D File Offset: 0x00085F7D
		public CT_ExternalSheetNames()
		{
			this.sheetNameField = new List<CT_ExternalSheetName>();
		}

		// Token: 0x170014C8 RID: 5320
		// (get) Token: 0x0600380B RID: 14347 RVA: 0x00087D90 File Offset: 0x00085F90
		// (set) Token: 0x0600380C RID: 14348 RVA: 0x00087D9D File Offset: 0x00085F9D
		[XmlElement("sheetName")]
		public CT_ExternalSheetName[] sheetName
		{
			get
			{
				return this.sheetNameField.ToArray();
			}
			set
			{
				this.sheetNameField.Clear();
				this.sheetNameField.AddRange(value);
			}
		}

		// Token: 0x0600380D RID: 14349 RVA: 0x00087DB8 File Offset: 0x00085FB8
		internal static CT_ExternalSheetNames Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			CT_ExternalSheetNames ct_ExternalSheetNames = new CT_ExternalSheetNames();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode node2 = (XmlNode)obj;
				ct_ExternalSheetNames.sheetNameField.Add(CT_ExternalSheetName.Parse(node2, namespaceManager));
			}
			return ct_ExternalSheetNames;
		}

		// Token: 0x0600380E RID: 14350 RVA: 0x00087E24 File Offset: 0x00086024
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			sw.Write(">");
			foreach (CT_ExternalSheetName ct_ExternalSheetName in this.sheetNameField)
			{
				ct_ExternalSheetName.Write(sw, "sheetName");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04002371 RID: 9073
		private List<CT_ExternalSheetName> sheetNameField;
	}
}
