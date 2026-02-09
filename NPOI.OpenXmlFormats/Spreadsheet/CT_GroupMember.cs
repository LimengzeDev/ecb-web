using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200020E RID: 526
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_GroupMember
	{
		// Token: 0x06001475 RID: 5237 RVA: 0x00030D84 File Offset: 0x0002EF84
		public static CT_GroupMember Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_GroupMember ct_GroupMember = new CT_GroupMember();
			ct_GroupMember.uniqueName = XmlHelper.ReadString(node.Attributes["uniqueName"]);
			if (node.Attributes["group"] != null)
			{
				ct_GroupMember.group = XmlHelper.ReadBool(node.Attributes["group"]);
			}
			return ct_GroupMember;
		}

		// Token: 0x06001476 RID: 5238 RVA: 0x00030DE8 File Offset: 0x0002EFE8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "uniqueName", this.uniqueName);
			XmlHelper.WriteAttribute(sw, "group", this.group);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001477 RID: 5239 RVA: 0x00030E44 File Offset: 0x0002F044
		public CT_GroupMember()
		{
			this.groupField = false;
		}

		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x06001478 RID: 5240 RVA: 0x00030E53 File Offset: 0x0002F053
		// (set) Token: 0x06001479 RID: 5241 RVA: 0x00030E5B File Offset: 0x0002F05B
		[XmlAttribute]
		public string uniqueName
		{
			get
			{
				return this.uniqueNameField;
			}
			set
			{
				this.uniqueNameField = value;
			}
		}

		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x0600147A RID: 5242 RVA: 0x00030E64 File Offset: 0x0002F064
		// (set) Token: 0x0600147B RID: 5243 RVA: 0x00030E6C File Offset: 0x0002F06C
		[DefaultValue(false)]
		[XmlAttribute]
		public bool group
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

		// Token: 0x04000B35 RID: 2869
		private string uniqueNameField;

		// Token: 0x04000B36 RID: 2870
		private bool groupField;
	}
}
