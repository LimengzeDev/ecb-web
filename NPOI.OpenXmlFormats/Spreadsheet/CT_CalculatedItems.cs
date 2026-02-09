using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200021B RID: 539
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_CalculatedItems
	{
		// Token: 0x0600152D RID: 5421 RVA: 0x00032A4C File Offset: 0x00030C4C
		public static CT_CalculatedItems Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CalculatedItems ct_CalculatedItems = new CT_CalculatedItems();
			if (node.Attributes["count"] != null)
			{
				ct_CalculatedItems.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			ct_CalculatedItems.calculatedItem = new List<CT_CalculatedItem>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "calculatedItem")
				{
					ct_CalculatedItems.calculatedItem.Add(CT_CalculatedItem.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_CalculatedItems;
		}

		// Token: 0x0600152E RID: 5422 RVA: 0x00032B08 File Offset: 0x00030D08
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.calculatedItem != null)
			{
				foreach (CT_CalculatedItem ct_CalculatedItem in this.calculatedItem)
				{
					ct_CalculatedItem.Write(sw, "calculatedItem");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x0600152F RID: 5423 RVA: 0x00032BA8 File Offset: 0x00030DA8
		public CT_CalculatedItems()
		{
			this.calculatedItemField = new List<CT_CalculatedItem>();
		}

		// Token: 0x17000802 RID: 2050
		// (get) Token: 0x06001530 RID: 5424 RVA: 0x00032BBB File Offset: 0x00030DBB
		// (set) Token: 0x06001531 RID: 5425 RVA: 0x00032BC3 File Offset: 0x00030DC3
		[XmlElement("calculatedItem", Order = 0)]
		public List<CT_CalculatedItem> calculatedItem
		{
			get
			{
				return this.calculatedItemField;
			}
			set
			{
				this.calculatedItemField = value;
			}
		}

		// Token: 0x17000803 RID: 2051
		// (get) Token: 0x06001532 RID: 5426 RVA: 0x00032BCC File Offset: 0x00030DCC
		// (set) Token: 0x06001533 RID: 5427 RVA: 0x00032BD4 File Offset: 0x00030DD4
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

		// Token: 0x17000804 RID: 2052
		// (get) Token: 0x06001534 RID: 5428 RVA: 0x00032BDD File Offset: 0x00030DDD
		// (set) Token: 0x06001535 RID: 5429 RVA: 0x00032BE5 File Offset: 0x00030DE5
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

		// Token: 0x04000B87 RID: 2951
		private List<CT_CalculatedItem> calculatedItemField;

		// Token: 0x04000B88 RID: 2952
		private uint countField;

		// Token: 0x04000B89 RID: 2953
		private bool countFieldSpecified;
	}
}
