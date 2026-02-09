using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000231 RID: 561
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_rowItems
	{
		// Token: 0x0600172B RID: 5931 RVA: 0x000377CC File Offset: 0x000359CC
		public static CT_rowItems Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_rowItems ct_rowItems = new CT_rowItems();
			if (node.Attributes["count"] != null)
			{
				ct_rowItems.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			ct_rowItems.i = new List<CT_I>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "i")
				{
					ct_rowItems.i.Add(CT_I.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_rowItems;
		}

		// Token: 0x0600172C RID: 5932 RVA: 0x00037888 File Offset: 0x00035A88
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.i != null)
			{
				foreach (CT_I ct_I in this.i)
				{
					ct_I.Write(sw, "i");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x0600172D RID: 5933 RVA: 0x00037928 File Offset: 0x00035B28
		public CT_rowItems()
		{
			this.iField = new List<CT_I>();
		}

		// Token: 0x170008D9 RID: 2265
		// (get) Token: 0x0600172E RID: 5934 RVA: 0x0003793B File Offset: 0x00035B3B
		// (set) Token: 0x0600172F RID: 5935 RVA: 0x00037943 File Offset: 0x00035B43
		[XmlElement("i", Order = 0)]
		public List<CT_I> i
		{
			get
			{
				return this.iField;
			}
			set
			{
				this.iField = value;
			}
		}

		// Token: 0x170008DA RID: 2266
		// (get) Token: 0x06001730 RID: 5936 RVA: 0x0003794C File Offset: 0x00035B4C
		// (set) Token: 0x06001731 RID: 5937 RVA: 0x00037954 File Offset: 0x00035B54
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

		// Token: 0x170008DB RID: 2267
		// (get) Token: 0x06001732 RID: 5938 RVA: 0x0003795D File Offset: 0x00035B5D
		// (set) Token: 0x06001733 RID: 5939 RVA: 0x00037965 File Offset: 0x00035B65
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

		// Token: 0x04000C72 RID: 3186
		private List<CT_I> iField;

		// Token: 0x04000C73 RID: 3187
		private uint countField;

		// Token: 0x04000C74 RID: 3188
		private bool countFieldSpecified;
	}
}
