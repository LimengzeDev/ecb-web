using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200020C RID: 524
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_LevelGroup
	{
		// Token: 0x0600145B RID: 5211 RVA: 0x00030994 File Offset: 0x0002EB94
		public static CT_LevelGroup Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_LevelGroup ct_LevelGroup = new CT_LevelGroup();
			ct_LevelGroup.name = XmlHelper.ReadString(node.Attributes["name"]);
			ct_LevelGroup.uniqueName = XmlHelper.ReadString(node.Attributes["uniqueName"]);
			ct_LevelGroup.caption = XmlHelper.ReadString(node.Attributes["caption"]);
			ct_LevelGroup.uniqueParent = XmlHelper.ReadString(node.Attributes["uniqueParent"]);
			if (node.Attributes["id"] != null)
			{
				ct_LevelGroup.id = XmlHelper.ReadInt(node.Attributes["id"]);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "groupMembers")
				{
					ct_LevelGroup.groupMembers = CT_GroupMembers.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_LevelGroup;
		}

		// Token: 0x0600145C RID: 5212 RVA: 0x00030AAC File Offset: 0x0002ECAC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "name", this.name);
			XmlHelper.WriteAttribute(sw, "uniqueName", this.uniqueName);
			XmlHelper.WriteAttribute(sw, "caption", this.caption);
			XmlHelper.WriteAttribute(sw, "uniqueParent", this.uniqueParent);
			XmlHelper.WriteAttribute(sw, "id", this.id);
			sw.Write(">");
			if (this.groupMembers != null)
			{
				this.groupMembers.Write(sw, "groupMembers");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x0600145D RID: 5213 RVA: 0x00030B54 File Offset: 0x0002ED54
		public CT_LevelGroup()
		{
			this.groupMembersField = new CT_GroupMembers();
		}

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x0600145E RID: 5214 RVA: 0x00030B67 File Offset: 0x0002ED67
		// (set) Token: 0x0600145F RID: 5215 RVA: 0x00030B6F File Offset: 0x0002ED6F
		[XmlElement(Order = 0)]
		public CT_GroupMembers groupMembers
		{
			get
			{
				return this.groupMembersField;
			}
			set
			{
				this.groupMembersField = value;
			}
		}

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x06001460 RID: 5216 RVA: 0x00030B78 File Offset: 0x0002ED78
		// (set) Token: 0x06001461 RID: 5217 RVA: 0x00030B80 File Offset: 0x0002ED80
		[XmlAttribute]
		public string name
		{
			get
			{
				return this.nameField;
			}
			set
			{
				this.nameField = value;
			}
		}

		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x06001462 RID: 5218 RVA: 0x00030B89 File Offset: 0x0002ED89
		// (set) Token: 0x06001463 RID: 5219 RVA: 0x00030B91 File Offset: 0x0002ED91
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

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x06001464 RID: 5220 RVA: 0x00030B9A File Offset: 0x0002ED9A
		// (set) Token: 0x06001465 RID: 5221 RVA: 0x00030BA2 File Offset: 0x0002EDA2
		[XmlAttribute]
		public string caption
		{
			get
			{
				return this.captionField;
			}
			set
			{
				this.captionField = value;
			}
		}

		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x06001466 RID: 5222 RVA: 0x00030BAB File Offset: 0x0002EDAB
		// (set) Token: 0x06001467 RID: 5223 RVA: 0x00030BB3 File Offset: 0x0002EDB3
		[XmlAttribute]
		public string uniqueParent
		{
			get
			{
				return this.uniqueParentField;
			}
			set
			{
				this.uniqueParentField = value;
			}
		}

		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x06001468 RID: 5224 RVA: 0x00030BBC File Offset: 0x0002EDBC
		// (set) Token: 0x06001469 RID: 5225 RVA: 0x00030BC4 File Offset: 0x0002EDC4
		[XmlAttribute]
		public int id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x0600146A RID: 5226 RVA: 0x00030BCD File Offset: 0x0002EDCD
		// (set) Token: 0x0600146B RID: 5227 RVA: 0x00030BD5 File Offset: 0x0002EDD5
		[XmlIgnore]
		public bool idSpecified
		{
			get
			{
				return this.idFieldSpecified;
			}
			set
			{
				this.idFieldSpecified = value;
			}
		}

		// Token: 0x04000B2B RID: 2859
		private CT_GroupMembers groupMembersField;

		// Token: 0x04000B2C RID: 2860
		private string nameField;

		// Token: 0x04000B2D RID: 2861
		private string uniqueNameField;

		// Token: 0x04000B2E RID: 2862
		private string captionField;

		// Token: 0x04000B2F RID: 2863
		private string uniqueParentField;

		// Token: 0x04000B30 RID: 2864
		private int idField;

		// Token: 0x04000B31 RID: 2865
		private bool idFieldSpecified;
	}
}
