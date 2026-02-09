using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000234 RID: 564
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_colItems
	{
		// Token: 0x06001748 RID: 5960 RVA: 0x00037DBC File Offset: 0x00035FBC
		public static CT_colItems Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_colItems ct_colItems = new CT_colItems();
			if (node.Attributes["count"] != null)
			{
				ct_colItems.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			ct_colItems.i = new List<CT_I>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "i")
				{
					ct_colItems.i.Add(CT_I.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_colItems;
		}

		// Token: 0x06001749 RID: 5961 RVA: 0x00037E78 File Offset: 0x00036078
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

		// Token: 0x0600174A RID: 5962 RVA: 0x00037F18 File Offset: 0x00036118
		public CT_colItems()
		{
			this.iField = new List<CT_I>();
		}

		// Token: 0x170008E2 RID: 2274
		// (get) Token: 0x0600174B RID: 5963 RVA: 0x00037F2B File Offset: 0x0003612B
		// (set) Token: 0x0600174C RID: 5964 RVA: 0x00037F33 File Offset: 0x00036133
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

		// Token: 0x170008E3 RID: 2275
		// (get) Token: 0x0600174D RID: 5965 RVA: 0x00037F3C File Offset: 0x0003613C
		// (set) Token: 0x0600174E RID: 5966 RVA: 0x00037F44 File Offset: 0x00036144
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

		// Token: 0x170008E4 RID: 2276
		// (get) Token: 0x0600174F RID: 5967 RVA: 0x00037F4D File Offset: 0x0003614D
		// (set) Token: 0x06001750 RID: 5968 RVA: 0x00037F55 File Offset: 0x00036155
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

		// Token: 0x04000C7B RID: 3195
		private List<CT_I> iField;

		// Token: 0x04000C7C RID: 3196
		private uint countField;

		// Token: 0x04000C7D RID: 3197
		private bool countFieldSpecified;
	}
}
