using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200020D RID: 525
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_GroupMembers
	{
		// Token: 0x0600146C RID: 5228 RVA: 0x00030BE0 File Offset: 0x0002EDE0
		public static CT_GroupMembers Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_GroupMembers ct_GroupMembers = new CT_GroupMembers();
			if (node.Attributes["count"] != null)
			{
				ct_GroupMembers.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			ct_GroupMembers.groupMember = new List<CT_GroupMember>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "groupMember")
				{
					ct_GroupMembers.groupMember.Add(CT_GroupMember.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_GroupMembers;
		}

		// Token: 0x0600146D RID: 5229 RVA: 0x00030C9C File Offset: 0x0002EE9C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.groupMember != null)
			{
				foreach (CT_GroupMember ct_GroupMember in this.groupMember)
				{
					ct_GroupMember.Write(sw, "groupMember");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x0600146E RID: 5230 RVA: 0x00030D3C File Offset: 0x0002EF3C
		public CT_GroupMembers()
		{
			this.groupMemberField = new List<CT_GroupMember>();
		}

		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x0600146F RID: 5231 RVA: 0x00030D4F File Offset: 0x0002EF4F
		// (set) Token: 0x06001470 RID: 5232 RVA: 0x00030D57 File Offset: 0x0002EF57
		[XmlElement("groupMember", Order = 0)]
		public List<CT_GroupMember> groupMember
		{
			get
			{
				return this.groupMemberField;
			}
			set
			{
				this.groupMemberField = value;
			}
		}

		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x06001471 RID: 5233 RVA: 0x00030D60 File Offset: 0x0002EF60
		// (set) Token: 0x06001472 RID: 5234 RVA: 0x00030D68 File Offset: 0x0002EF68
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

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x06001473 RID: 5235 RVA: 0x00030D71 File Offset: 0x0002EF71
		// (set) Token: 0x06001474 RID: 5236 RVA: 0x00030D79 File Offset: 0x0002EF79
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

		// Token: 0x04000B32 RID: 2866
		private List<CT_GroupMember> groupMemberField;

		// Token: 0x04000B33 RID: 2867
		private uint countField;

		// Token: 0x04000B34 RID: 2868
		private bool countFieldSpecified;
	}
}
