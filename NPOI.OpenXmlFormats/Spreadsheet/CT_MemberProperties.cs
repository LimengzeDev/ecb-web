using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000246 RID: 582
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_MemberProperties
	{
		// Token: 0x060017FA RID: 6138 RVA: 0x00039D64 File Offset: 0x00037F64
		public static CT_MemberProperties Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_MemberProperties ct_MemberProperties = new CT_MemberProperties();
			if (node.Attributes["count"] != null)
			{
				ct_MemberProperties.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			ct_MemberProperties.mp = new List<CT_MemberProperty>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "mp")
				{
					ct_MemberProperties.mp.Add(CT_MemberProperty.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_MemberProperties;
		}

		// Token: 0x060017FB RID: 6139 RVA: 0x00039E20 File Offset: 0x00038020
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.mp != null)
			{
				foreach (CT_MemberProperty ct_MemberProperty in this.mp)
				{
					ct_MemberProperty.Write(sw, "mp");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x060017FC RID: 6140 RVA: 0x00039EC0 File Offset: 0x000380C0
		public CT_MemberProperties()
		{
			this.mpField = new List<CT_MemberProperty>();
		}

		// Token: 0x17000924 RID: 2340
		// (get) Token: 0x060017FD RID: 6141 RVA: 0x00039ED3 File Offset: 0x000380D3
		// (set) Token: 0x060017FE RID: 6142 RVA: 0x00039EDB File Offset: 0x000380DB
		[XmlElement("mp", Order = 0)]
		public List<CT_MemberProperty> mp
		{
			get
			{
				return this.mpField;
			}
			set
			{
				this.mpField = value;
			}
		}

		// Token: 0x17000925 RID: 2341
		// (get) Token: 0x060017FF RID: 6143 RVA: 0x00039EE4 File Offset: 0x000380E4
		// (set) Token: 0x06001800 RID: 6144 RVA: 0x00039EEC File Offset: 0x000380EC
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

		// Token: 0x17000926 RID: 2342
		// (get) Token: 0x06001801 RID: 6145 RVA: 0x00039EF5 File Offset: 0x000380F5
		// (set) Token: 0x06001802 RID: 6146 RVA: 0x00039EFD File Offset: 0x000380FD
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

		// Token: 0x04000CD5 RID: 3285
		private List<CT_MemberProperty> mpField;

		// Token: 0x04000CD6 RID: 3286
		private uint countField;

		// Token: 0x04000CD7 RID: 3287
		private bool countFieldSpecified;
	}
}
