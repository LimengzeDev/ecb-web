using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020001ED RID: 493
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_PCDSCPage
	{
		// Token: 0x06001250 RID: 4688 RVA: 0x0002BA04 File Offset: 0x00029C04
		public static CT_PCDSCPage Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PCDSCPage ct_PCDSCPage = new CT_PCDSCPage();
			if (node.Attributes["count"] != null)
			{
				ct_PCDSCPage.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			ct_PCDSCPage.pageItem = new List<CT_PageItem>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "pageItem")
				{
					ct_PCDSCPage.pageItem.Add(CT_PageItem.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_PCDSCPage;
		}

		// Token: 0x06001251 RID: 4689 RVA: 0x0002BAC0 File Offset: 0x00029CC0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.pageItem != null)
			{
				foreach (CT_PageItem ct_PageItem in this.pageItem)
				{
					ct_PageItem.Write(sw, "pageItem");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001252 RID: 4690 RVA: 0x0002BB60 File Offset: 0x00029D60
		public CT_PCDSCPage()
		{
			this.pageItemField = new List<CT_PageItem>();
		}

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x06001253 RID: 4691 RVA: 0x0002BB73 File Offset: 0x00029D73
		// (set) Token: 0x06001254 RID: 4692 RVA: 0x0002BB7B File Offset: 0x00029D7B
		[XmlElement("pageItem", Order = 0)]
		public List<CT_PageItem> pageItem
		{
			get
			{
				return this.pageItemField;
			}
			set
			{
				this.pageItemField = value;
			}
		}

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x06001255 RID: 4693 RVA: 0x0002BB84 File Offset: 0x00029D84
		// (set) Token: 0x06001256 RID: 4694 RVA: 0x0002BB8C File Offset: 0x00029D8C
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

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x06001257 RID: 4695 RVA: 0x0002BB95 File Offset: 0x00029D95
		// (set) Token: 0x06001258 RID: 4696 RVA: 0x0002BB9D File Offset: 0x00029D9D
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

		// Token: 0x04000A45 RID: 2629
		private List<CT_PageItem> pageItemField;

		// Token: 0x04000A46 RID: 2630
		private uint countField;

		// Token: 0x04000A47 RID: 2631
		private bool countFieldSpecified;
	}
}
