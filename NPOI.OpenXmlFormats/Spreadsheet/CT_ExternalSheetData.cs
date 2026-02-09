using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000580 RID: 1408
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_ExternalSheetData
	{
		// Token: 0x060037DD RID: 14301 RVA: 0x00087798 File Offset: 0x00085998
		public CT_ExternalSheetData()
		{
			this.rowField = new List<CT_ExternalRow>();
		}

		// Token: 0x170014B8 RID: 5304
		// (get) Token: 0x060037DE RID: 14302 RVA: 0x000877AB File Offset: 0x000859AB
		// (set) Token: 0x060037DF RID: 14303 RVA: 0x000877B8 File Offset: 0x000859B8
		[XmlElement("row")]
		public CT_ExternalRow[] row
		{
			get
			{
				return this.rowField.ToArray();
			}
			set
			{
				this.rowField.Clear();
				this.rowField.AddRange(value);
			}
		}

		// Token: 0x170014B9 RID: 5305
		// (get) Token: 0x060037E0 RID: 14304 RVA: 0x000877D1 File Offset: 0x000859D1
		// (set) Token: 0x060037E1 RID: 14305 RVA: 0x000877D9 File Offset: 0x000859D9
		[XmlAttribute]
		public uint sheetId
		{
			get
			{
				return this.sheetIdField;
			}
			set
			{
				this.sheetIdField = value;
			}
		}

		// Token: 0x170014BA RID: 5306
		// (get) Token: 0x060037E2 RID: 14306 RVA: 0x000877E2 File Offset: 0x000859E2
		// (set) Token: 0x060037E3 RID: 14307 RVA: 0x000877EA File Offset: 0x000859EA
		[XmlAttribute]
		[DefaultValue(false)]
		public bool refreshError
		{
			get
			{
				return this.refreshErrorField;
			}
			set
			{
				this.refreshErrorField = value;
			}
		}

		// Token: 0x060037E4 RID: 14308 RVA: 0x000877F4 File Offset: 0x000859F4
		internal static CT_ExternalSheetData Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			CT_ExternalSheetData ct_ExternalSheetData = new CT_ExternalSheetData();
			ct_ExternalSheetData.refreshErrorField = XmlHelper.ReadBool(node.Attributes["refreshError"]);
			ct_ExternalSheetData.sheetIdField = XmlHelper.ReadUInt(node.Attributes["sheetId"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "row")
				{
					ct_ExternalSheetData.rowField.Add(CT_ExternalRow.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_ExternalSheetData;
		}

		// Token: 0x060037E5 RID: 14309 RVA: 0x000878A8 File Offset: 0x00085AA8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "sheetId", this.sheetIdField, true);
			if (this.refreshError)
			{
				XmlHelper.WriteAttribute(sw, "refreshError", this.refreshErrorField);
			}
			sw.Write(">");
			foreach (CT_ExternalRow ct_ExternalRow in this.rowField)
			{
				ct_ExternalRow.Write(sw, "row");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04002361 RID: 9057
		private List<CT_ExternalRow> rowField;

		// Token: 0x04002362 RID: 9058
		private uint sheetIdField;

		// Token: 0x04002363 RID: 9059
		private bool refreshErrorField;
	}
}
