using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200020B RID: 523
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_Groups
	{
		// Token: 0x06001452 RID: 5202 RVA: 0x000307F0 File Offset: 0x0002E9F0
		public static CT_Groups Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Groups ct_Groups = new CT_Groups();
			if (node.Attributes["count"] != null)
			{
				ct_Groups.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			ct_Groups.group = new List<CT_LevelGroup>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "group")
				{
					ct_Groups.group.Add(CT_LevelGroup.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Groups;
		}

		// Token: 0x06001453 RID: 5203 RVA: 0x000308AC File Offset: 0x0002EAAC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.group != null)
			{
				foreach (CT_LevelGroup ct_LevelGroup in this.group)
				{
					ct_LevelGroup.Write(sw, "group");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001454 RID: 5204 RVA: 0x0003094C File Offset: 0x0002EB4C
		public CT_Groups()
		{
			this.groupField = new List<CT_LevelGroup>();
		}

		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x06001455 RID: 5205 RVA: 0x0003095F File Offset: 0x0002EB5F
		// (set) Token: 0x06001456 RID: 5206 RVA: 0x00030967 File Offset: 0x0002EB67
		[XmlElement("group", Order = 0)]
		public List<CT_LevelGroup> group
		{
			get
			{
				return this.groupField;
			}
			set
			{
				this.groupField = value;
			}
		}

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x06001457 RID: 5207 RVA: 0x00030970 File Offset: 0x0002EB70
		// (set) Token: 0x06001458 RID: 5208 RVA: 0x00030978 File Offset: 0x0002EB78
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

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x06001459 RID: 5209 RVA: 0x00030981 File Offset: 0x0002EB81
		// (set) Token: 0x0600145A RID: 5210 RVA: 0x00030989 File Offset: 0x0002EB89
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

		// Token: 0x04000B28 RID: 2856
		private List<CT_LevelGroup> groupField;

		// Token: 0x04000B29 RID: 2857
		private uint countField;

		// Token: 0x04000B2A RID: 2858
		private bool countFieldSpecified;
	}
}
