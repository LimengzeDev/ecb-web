using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200057D RID: 1405
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_ExternalBook
	{
		// Token: 0x170014AF RID: 5295
		// (get) Token: 0x060037C1 RID: 14273 RVA: 0x000873F7 File Offset: 0x000855F7
		// (set) Token: 0x060037C2 RID: 14274 RVA: 0x000873FF File Offset: 0x000855FF
		[XmlArrayItem("sheetName", IsNullable = false)]
		public CT_ExternalSheetNames sheetNames
		{
			get
			{
				return this.sheetNamesField;
			}
			set
			{
				this.sheetNamesField = value;
			}
		}

		// Token: 0x170014B0 RID: 5296
		// (get) Token: 0x060037C3 RID: 14275 RVA: 0x00087408 File Offset: 0x00085608
		// (set) Token: 0x060037C4 RID: 14276 RVA: 0x00087410 File Offset: 0x00085610
		[XmlArrayItem("definedName", IsNullable = false)]
		public CT_ExternalDefinedNames definedNames
		{
			get
			{
				return this.definedNamesField;
			}
			set
			{
				this.definedNamesField = value;
			}
		}

		// Token: 0x170014B1 RID: 5297
		// (get) Token: 0x060037C5 RID: 14277 RVA: 0x00087419 File Offset: 0x00085619
		// (set) Token: 0x060037C6 RID: 14278 RVA: 0x00087421 File Offset: 0x00085621
		[XmlArrayItem("sheetData", IsNullable = false)]
		public CT_ExternalSheetDataSet sheetDataSet
		{
			get
			{
				return this.sheetDataSetField;
			}
			set
			{
				this.sheetDataSetField = value;
			}
		}

		// Token: 0x170014B2 RID: 5298
		// (get) Token: 0x060037C7 RID: 14279 RVA: 0x0008742A File Offset: 0x0008562A
		// (set) Token: 0x060037C8 RID: 14280 RVA: 0x00087432 File Offset: 0x00085632
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships")]
		public string id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x060037C9 RID: 14281 RVA: 0x0008743C File Offset: 0x0008563C
		internal static CT_ExternalBook Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ExternalBook ct_ExternalBook = new CT_ExternalBook();
			ct_ExternalBook.idField = XmlHelper.ReadString(node.Attributes["id", namespaceManager.LookupNamespace("r")]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "sheetNames")
				{
					ct_ExternalBook.sheetNamesField = CT_ExternalSheetNames.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "definedNames")
				{
					ct_ExternalBook.definedNamesField = CT_ExternalDefinedNames.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sheetDataSet")
				{
					ct_ExternalBook.sheetDataSetField = CT_ExternalSheetDataSet.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_ExternalBook;
		}

		// Token: 0x060037CA RID: 14282 RVA: 0x00087524 File Offset: 0x00085724
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "r:id", this.idField);
			sw.Write(">");
			if (this.sheetNamesField != null)
			{
				this.sheetNamesField.Write(sw, "sheetNames");
			}
			if (this.definedNamesField != null)
			{
				this.definedNamesField.Write(sw, "definedNames");
			}
			if (this.sheetDataSetField != null)
			{
				this.sheetDataSetField.Write(sw, "sheetDataSet");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04002358 RID: 9048
		private CT_ExternalSheetNames sheetNamesField;

		// Token: 0x04002359 RID: 9049
		private CT_ExternalDefinedNames definedNamesField;

		// Token: 0x0400235A RID: 9050
		private CT_ExternalSheetDataSet sheetDataSetField;

		// Token: 0x0400235B RID: 9051
		private string idField;
	}
}
