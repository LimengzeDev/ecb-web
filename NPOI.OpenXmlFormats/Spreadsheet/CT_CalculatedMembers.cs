using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200021D RID: 541
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_CalculatedMembers
	{
		// Token: 0x06001543 RID: 5443 RVA: 0x00032DDC File Offset: 0x00030FDC
		public static CT_CalculatedMembers Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CalculatedMembers ct_CalculatedMembers = new CT_CalculatedMembers();
			if (node.Attributes["count"] != null)
			{
				ct_CalculatedMembers.count = XmlHelper.ReadUInt(node.Attributes["count"]);
			}
			ct_CalculatedMembers.calculatedMember = new List<CT_CalculatedMember>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "calculatedMember")
				{
					ct_CalculatedMembers.calculatedMember.Add(CT_CalculatedMember.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_CalculatedMembers;
		}

		// Token: 0x06001544 RID: 5444 RVA: 0x00032E98 File Offset: 0x00031098
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "count", this.count);
			sw.Write(">");
			if (this.calculatedMember != null)
			{
				foreach (CT_CalculatedMember ct_CalculatedMember in this.calculatedMember)
				{
					ct_CalculatedMember.Write(sw, "calculatedMember");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001545 RID: 5445 RVA: 0x00032F38 File Offset: 0x00031138
		public CT_CalculatedMembers()
		{
			this.calculatedMemberField = new List<CT_CalculatedMember>();
		}

		// Token: 0x1700080A RID: 2058
		// (get) Token: 0x06001546 RID: 5446 RVA: 0x00032F4B File Offset: 0x0003114B
		// (set) Token: 0x06001547 RID: 5447 RVA: 0x00032F53 File Offset: 0x00031153
		[XmlElement("calculatedMember", Order = 0)]
		public List<CT_CalculatedMember> calculatedMember
		{
			get
			{
				return this.calculatedMemberField;
			}
			set
			{
				this.calculatedMemberField = value;
			}
		}

		// Token: 0x1700080B RID: 2059
		// (get) Token: 0x06001548 RID: 5448 RVA: 0x00032F5C File Offset: 0x0003115C
		// (set) Token: 0x06001549 RID: 5449 RVA: 0x00032F64 File Offset: 0x00031164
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

		// Token: 0x1700080C RID: 2060
		// (get) Token: 0x0600154A RID: 5450 RVA: 0x00032F6D File Offset: 0x0003116D
		// (set) Token: 0x0600154B RID: 5451 RVA: 0x00032F75 File Offset: 0x00031175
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

		// Token: 0x04000B8F RID: 2959
		private List<CT_CalculatedMember> calculatedMemberField;

		// Token: 0x04000B90 RID: 2960
		private uint countField;

		// Token: 0x04000B91 RID: 2961
		private bool countFieldSpecified;
	}
}
