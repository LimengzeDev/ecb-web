using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000254 RID: 596
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_TableColumns
	{
		// Token: 0x060018F4 RID: 6388 RVA: 0x0003BFCC File Offset: 0x0003A1CC
		public static CT_TableColumns Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TableColumns ct_TableColumns = new CT_TableColumns();
			if (node.Attributes["count"] != null)
			{
				ct_TableColumns.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			ct_TableColumns.tableColumn = new List<CT_TableColumn>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "tableColumn")
				{
					ct_TableColumns.tableColumn.Add(CT_TableColumn.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_TableColumns;
		}

		// Token: 0x060018F5 RID: 6389 RVA: 0x0003C088 File Offset: 0x0003A288
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.tableColumn != null)
			{
				foreach (CT_TableColumn ct_TableColumn in this.tableColumn)
				{
					ct_TableColumn.Write(sw, "tableColumn");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x1700098A RID: 2442
		// (get) Token: 0x060018F6 RID: 6390 RVA: 0x0003C128 File Offset: 0x0003A328
		// (set) Token: 0x060018F7 RID: 6391 RVA: 0x0003C130 File Offset: 0x0003A330
		[XmlElement]
		public List<CT_TableColumn> tableColumn
		{
			get
			{
				return this.tableColumnField;
			}
			set
			{
				this.tableColumnField = value;
			}
		}

		// Token: 0x1700098B RID: 2443
		// (get) Token: 0x060018F8 RID: 6392 RVA: 0x0003C139 File Offset: 0x0003A339
		// (set) Token: 0x060018F9 RID: 6393 RVA: 0x0003C141 File Offset: 0x0003A341
		[XmlAttribute]
		public uint count
		{
			get
			{
				return this.countField;
			}
			set
			{
				this.countField = value;
			}
		}

		// Token: 0x1700098C RID: 2444
		// (get) Token: 0x060018FA RID: 6394 RVA: 0x0003C14A File Offset: 0x0003A34A
		// (set) Token: 0x060018FB RID: 6395 RVA: 0x0003C152 File Offset: 0x0003A352
		[XmlIgnore]
		public bool countSpecified
		{
			get
			{
				return this.countFieldSpecified;
			}
			set
			{
				this.countFieldSpecified = value;
			}
		}

		// Token: 0x04000D7E RID: 3454
		private List<CT_TableColumn> tableColumnField;

		// Token: 0x04000D7F RID: 3455
		private uint countField;

		// Token: 0x04000D80 RID: 3456
		private bool countFieldSpecified;
	}
}
