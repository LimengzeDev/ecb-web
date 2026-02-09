using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000219 RID: 537
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_ServerFormats
	{
		// Token: 0x0600151D RID: 5405 RVA: 0x000327D0 File Offset: 0x000309D0
		public static CT_ServerFormats Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ServerFormats ct_ServerFormats = new CT_ServerFormats();
			if (node.Attributes["count"] != null)
			{
				ct_ServerFormats.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			ct_ServerFormats.serverFormat = new List<CT_ServerFormat>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "serverFormat")
				{
					ct_ServerFormats.serverFormat.Add(CT_ServerFormat.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_ServerFormats;
		}

		// Token: 0x0600151E RID: 5406 RVA: 0x0003288C File Offset: 0x00030A8C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.serverFormat != null)
			{
				foreach (CT_ServerFormat ct_ServerFormat in this.serverFormat)
				{
					ct_ServerFormat.Write(sw, "serverFormat");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x0600151F RID: 5407 RVA: 0x0003292C File Offset: 0x00030B2C
		public CT_ServerFormats()
		{
			this.serverFormatField = new List<CT_ServerFormat>();
		}

		// Token: 0x170007FD RID: 2045
		// (get) Token: 0x06001520 RID: 5408 RVA: 0x0003293F File Offset: 0x00030B3F
		// (set) Token: 0x06001521 RID: 5409 RVA: 0x00032947 File Offset: 0x00030B47
		[XmlElement("serverFormat", Order = 0)]
		public List<CT_ServerFormat> serverFormat
		{
			get
			{
				return this.serverFormatField;
			}
			set
			{
				this.serverFormatField = value;
			}
		}

		// Token: 0x170007FE RID: 2046
		// (get) Token: 0x06001522 RID: 5410 RVA: 0x00032950 File Offset: 0x00030B50
		// (set) Token: 0x06001523 RID: 5411 RVA: 0x00032958 File Offset: 0x00030B58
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

		// Token: 0x170007FF RID: 2047
		// (get) Token: 0x06001524 RID: 5412 RVA: 0x00032961 File Offset: 0x00030B61
		// (set) Token: 0x06001525 RID: 5413 RVA: 0x00032969 File Offset: 0x00030B69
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

		// Token: 0x04000B82 RID: 2946
		private List<CT_ServerFormat> serverFormatField;

		// Token: 0x04000B83 RID: 2947
		private uint countField;

		// Token: 0x04000B84 RID: 2948
		private bool countFieldSpecified;
	}
}
