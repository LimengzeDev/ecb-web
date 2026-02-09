using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000206 RID: 518
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_GroupItems
	{
		// Token: 0x06001423 RID: 5155 RVA: 0x0002FED0 File Offset: 0x0002E0D0
		public static CT_GroupItems Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_GroupItems ct_GroupItems = new CT_GroupItems();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "e")
				{
					ct_GroupItems.Items.Add(CT_Error.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "b")
				{
					ct_GroupItems.Items.Add(CT_Boolean.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "d")
				{
					ct_GroupItems.Items.Add(CT_DateTime.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "n")
				{
					ct_GroupItems.Items.Add(CT_Number.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "m")
				{
					ct_GroupItems.Items.Add(CT_Missing.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "s")
				{
					ct_GroupItems.Items.Add(CT_String.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_GroupItems;
		}

		// Token: 0x06001424 RID: 5156 RVA: 0x00030028 File Offset: 0x0002E228
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			sw.Write(">");
			foreach (object obj in this.Items)
			{
				if (obj is CT_Error)
				{
					((CT_Error)obj).Write(sw, "e");
				}
				else if (obj is CT_Boolean)
				{
					((CT_Boolean)obj).Write(sw, "b");
				}
				else if (obj is CT_DateTime)
				{
					((CT_DateTime)obj).Write(sw, "d");
				}
				else if (obj is CT_Number)
				{
					((CT_Number)obj).Write(sw, "n");
				}
				else if (obj is CT_Missing)
				{
					((CT_Missing)obj).Write(sw, "m");
				}
				else if (obj is CT_String)
				{
					((CT_String)obj).Write(sw, "s");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001425 RID: 5157 RVA: 0x0003014C File Offset: 0x0002E34C
		public CT_GroupItems()
		{
			this.itemsField = new List<object>();
		}

		// Token: 0x1700079B RID: 1947
		// (get) Token: 0x06001426 RID: 5158 RVA: 0x0003015F File Offset: 0x0002E35F
		// (set) Token: 0x06001427 RID: 5159 RVA: 0x00030167 File Offset: 0x0002E367
		[XmlElement("n", typeof(CT_Number), Order = 0)]
		[XmlElement("e", typeof(CT_Error), Order = 0)]
		[XmlElement("b", typeof(CT_Boolean), Order = 0)]
		[XmlElement("s", typeof(CT_String), Order = 0)]
		[XmlElement("m", typeof(CT_Missing), Order = 0)]
		[XmlElement("d", typeof(CT_DateTime), Order = 0)]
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

		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x06001428 RID: 5160 RVA: 0x00030170 File Offset: 0x0002E370
		// (set) Token: 0x06001429 RID: 5161 RVA: 0x00030178 File Offset: 0x0002E378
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

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x0600142A RID: 5162 RVA: 0x00030181 File Offset: 0x0002E381
		// (set) Token: 0x0600142B RID: 5163 RVA: 0x00030189 File Offset: 0x0002E389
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

		// Token: 0x04000B18 RID: 2840
		private List<object> itemsField;

		// Token: 0x04000B19 RID: 2841
		private uint countField;

		// Token: 0x04000B1A RID: 2842
		private bool countFieldSpecified;
	}
}
