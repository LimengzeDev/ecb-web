using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200022A RID: 554
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_Items
	{
		// Token: 0x060016F0 RID: 5872 RVA: 0x00036E34 File Offset: 0x00035034
		public static CT_Items Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Items ct_Items = new CT_Items();
			if (node.Attributes["count"] != null)
			{
				ct_Items.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			ct_Items.item = new List<CT_Item>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "item")
				{
					ct_Items.item.Add(CT_Item.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Items;
		}

		// Token: 0x060016F1 RID: 5873 RVA: 0x00036EF0 File Offset: 0x000350F0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.item != null)
			{
				foreach (CT_Item ct_Item in this.item)
				{
					ct_Item.Write(sw, "item");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x060016F2 RID: 5874 RVA: 0x00036F90 File Offset: 0x00035190
		public CT_Items()
		{
			this.itemField = new List<CT_Item>();
		}

		// Token: 0x170008C6 RID: 2246
		// (get) Token: 0x060016F3 RID: 5875 RVA: 0x00036FA3 File Offset: 0x000351A3
		// (set) Token: 0x060016F4 RID: 5876 RVA: 0x00036FAB File Offset: 0x000351AB
		[XmlElement("item", Order = 0)]
		public List<CT_Item> item
		{
			get
			{
				return this.itemField;
			}
			set
			{
				this.itemField = value;
			}
		}

		// Token: 0x170008C7 RID: 2247
		// (get) Token: 0x060016F5 RID: 5877 RVA: 0x00036FB4 File Offset: 0x000351B4
		// (set) Token: 0x060016F6 RID: 5878 RVA: 0x00036FBC File Offset: 0x000351BC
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

		// Token: 0x170008C8 RID: 2248
		// (get) Token: 0x060016F7 RID: 5879 RVA: 0x00036FC5 File Offset: 0x000351C5
		// (set) Token: 0x060016F8 RID: 5880 RVA: 0x00036FCD File Offset: 0x000351CD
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

		// Token: 0x060016F9 RID: 5881 RVA: 0x00036FD8 File Offset: 0x000351D8
		public CT_Item AddNewItem()
		{
			if (this.itemField == null)
			{
				this.itemField = new List<CT_Item>();
			}
			CT_Item ct_Item = new CT_Item();
			this.itemField.Add(ct_Item);
			return ct_Item;
		}

		// Token: 0x060016FA RID: 5882 RVA: 0x0003700B File Offset: 0x0003520B
		public uint SizeOfItemArray()
		{
			if (this.itemField == null)
			{
				this.itemField = new List<CT_Item>();
			}
			return (uint)this.itemField.Count;
		}

		// Token: 0x04000C4B RID: 3147
		private List<CT_Item> itemField;

		// Token: 0x04000C4C RID: 3148
		private uint countField;

		// Token: 0x04000C4D RID: 3149
		private bool countFieldSpecified;
	}
}
