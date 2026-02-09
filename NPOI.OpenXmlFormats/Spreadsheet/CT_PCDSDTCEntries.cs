using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000213 RID: 531
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_PCDSDTCEntries
	{
		// Token: 0x060014E8 RID: 5352 RVA: 0x00031DDC File Offset: 0x0002FFDC
		public static CT_PCDSDTCEntries Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PCDSDTCEntries ct_PCDSDTCEntries = new CT_PCDSDTCEntries();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "m")
				{
					ct_PCDSDTCEntries.Items.Add(CT_Missing.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "n")
				{
					ct_PCDSDTCEntries.Items.Add(CT_Number.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "e")
				{
					ct_PCDSDTCEntries.Items.Add(CT_Error.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "s")
				{
					ct_PCDSDTCEntries.Items.Add(CT_String.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_PCDSDTCEntries;
		}

		// Token: 0x060014E9 RID: 5353 RVA: 0x00031ED8 File Offset: 0x000300D8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			sw.Write(">");
			foreach (object obj in this.Items)
			{
				if (obj is CT_Missing)
				{
					((CT_Missing)obj).Write(sw, "m");
				}
				else if (obj is CT_Number)
				{
					((CT_Number)obj).Write(sw, "n");
				}
				else if (obj is CT_Error)
				{
					((CT_Error)obj).Write(sw, "e");
				}
				else if (obj is CT_String)
				{
					((CT_String)obj).Write(sw, "s");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x060014EA RID: 5354 RVA: 0x00031FBC File Offset: 0x000301BC
		public CT_PCDSDTCEntries()
		{
			this.itemsField = new List<object>();
		}

		// Token: 0x170007EA RID: 2026
		// (get) Token: 0x060014EB RID: 5355 RVA: 0x00031FCF File Offset: 0x000301CF
		// (set) Token: 0x060014EC RID: 5356 RVA: 0x00031FD7 File Offset: 0x000301D7
		[XmlElement("e", typeof(CT_Error), Order = 0)]
		[XmlElement("m", typeof(CT_Missing), Order = 0)]
		[XmlElement("s", typeof(CT_String), Order = 0)]
		[XmlElement("n", typeof(CT_Number), Order = 0)]
		public List<object> Items
		{
			get
			{
				return this.itemsField;
			}
			set
			{
				this.itemsField = value;
			}
		}

		// Token: 0x170007EB RID: 2027
		// (get) Token: 0x060014ED RID: 5357 RVA: 0x00031FE0 File Offset: 0x000301E0
		// (set) Token: 0x060014EE RID: 5358 RVA: 0x00031FE8 File Offset: 0x000301E8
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

		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x060014EF RID: 5359 RVA: 0x00031FF1 File Offset: 0x000301F1
		// (set) Token: 0x060014F0 RID: 5360 RVA: 0x00031FF9 File Offset: 0x000301F9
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

		// Token: 0x04000B67 RID: 2919
		private List<object> itemsField;

		// Token: 0x04000B68 RID: 2920
		private uint countField;

		// Token: 0x04000B69 RID: 2921
		private bool countFieldSpecified;
	}
}
