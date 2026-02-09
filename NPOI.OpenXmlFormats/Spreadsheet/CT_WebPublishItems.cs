using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200051D RID: 1309
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_WebPublishItems
	{
		// Token: 0x060033EE RID: 13294 RVA: 0x000828C0 File Offset: 0x00080AC0
		public static CT_WebPublishItems Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_WebPublishItems ct_WebPublishItems = new CT_WebPublishItems();
			if (node.Attributes["count"] != null)
			{
				ct_WebPublishItems.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			ct_WebPublishItems.webPublishItem = new List<CT_WebPublishItem>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "webPublishItem")
				{
					ct_WebPublishItems.webPublishItem.Add(CT_WebPublishItem.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_WebPublishItems;
		}

		// Token: 0x060033EF RID: 13295 RVA: 0x0008297C File Offset: 0x00080B7C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count, true);
			sw.Write(">");
			if (this.webPublishItem != null)
			{
				foreach (CT_WebPublishItem ct_WebPublishItem in this.webPublishItem)
				{
					ct_WebPublishItem.Write(sw, "webPublishItem");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x1700130C RID: 4876
		// (get) Token: 0x060033F0 RID: 13296 RVA: 0x00082A20 File Offset: 0x00080C20
		// (set) Token: 0x060033F1 RID: 13297 RVA: 0x00082A28 File Offset: 0x00080C28
		public List<CT_WebPublishItem> webPublishItem
		{
			get
			{
				return this.webPublishItemField;
			}
			set
			{
				this.webPublishItemField = value;
			}
		}

		// Token: 0x1700130D RID: 4877
		// (get) Token: 0x060033F2 RID: 13298 RVA: 0x00082A31 File Offset: 0x00080C31
		// (set) Token: 0x060033F3 RID: 13299 RVA: 0x00082A39 File Offset: 0x00080C39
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

		// Token: 0x1700130E RID: 4878
		// (get) Token: 0x060033F4 RID: 13300 RVA: 0x00082A42 File Offset: 0x00080C42
		// (set) Token: 0x060033F5 RID: 13301 RVA: 0x00082A4A File Offset: 0x00080C4A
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

		// Token: 0x0400212A RID: 8490
		private List<CT_WebPublishItem> webPublishItemField;

		// Token: 0x0400212B RID: 8491
		private uint countField;

		// Token: 0x0400212C RID: 8492
		private bool countFieldSpecified;
	}
}
