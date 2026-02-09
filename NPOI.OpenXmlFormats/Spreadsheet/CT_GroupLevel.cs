using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200020A RID: 522
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_GroupLevel
	{
		// Token: 0x06001443 RID: 5187 RVA: 0x0003057C File Offset: 0x0002E77C
		public static CT_GroupLevel Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_GroupLevel ct_GroupLevel = new CT_GroupLevel();
			ct_GroupLevel.uniqueName = XmlHelper.ReadString(node.Attributes["uniqueName"]);
			ct_GroupLevel.caption = XmlHelper.ReadString(node.Attributes["caption"]);
			if (node.Attributes["user"] != null)
			{
				ct_GroupLevel.user = XmlHelper.ReadBool(node.Attributes["user"]);
			}
			if (node.Attributes["customRollUp"] != null)
			{
				ct_GroupLevel.customRollUp = XmlHelper.ReadBool(node.Attributes["customRollUp"]);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "groups")
				{
					ct_GroupLevel.groups = CT_Groups.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_GroupLevel.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_GroupLevel;
		}

		// Token: 0x06001444 RID: 5188 RVA: 0x000306AC File Offset: 0x0002E8AC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "uniqueName", this.uniqueName);
			XmlHelper.WriteAttribute(sw, "caption", this.caption);
			XmlHelper.WriteAttribute(sw, "user", this.user);
			XmlHelper.WriteAttribute(sw, "customRollUp", this.customRollUp);
			sw.Write(">");
			if (this.groups != null)
			{
				this.groups.Write(sw, "groups");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001445 RID: 5189 RVA: 0x0003075C File Offset: 0x0002E95C
		public CT_GroupLevel()
		{
			this.extLstField = new CT_ExtensionList();
			this.groupsField = new CT_Groups();
			this.userField = false;
			this.customRollUpField = false;
		}

		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x06001446 RID: 5190 RVA: 0x00030788 File Offset: 0x0002E988
		// (set) Token: 0x06001447 RID: 5191 RVA: 0x00030790 File Offset: 0x0002E990
		[XmlElement(Order = 0)]
		public CT_Groups groups
		{
			get
			{
				return this.groupsField;
			}
			set
			{
				this.groupsField = value;
			}
		}

		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x06001448 RID: 5192 RVA: 0x00030799 File Offset: 0x0002E999
		// (set) Token: 0x06001449 RID: 5193 RVA: 0x000307A1 File Offset: 0x0002E9A1
		[XmlElement(Order = 1)]
		public CT_ExtensionList extLst
		{
			get
			{
				return this.extLstField;
			}
			set
			{
				this.extLstField = value;
			}
		}

		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x0600144A RID: 5194 RVA: 0x000307AA File Offset: 0x0002E9AA
		// (set) Token: 0x0600144B RID: 5195 RVA: 0x000307B2 File Offset: 0x0002E9B2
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

		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x0600144C RID: 5196 RVA: 0x000307BB File Offset: 0x0002E9BB
		// (set) Token: 0x0600144D RID: 5197 RVA: 0x000307C3 File Offset: 0x0002E9C3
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

		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x0600144E RID: 5198 RVA: 0x000307CC File Offset: 0x0002E9CC
		// (set) Token: 0x0600144F RID: 5199 RVA: 0x000307D4 File Offset: 0x0002E9D4
		[DefaultValue(false)]
		[XmlAttribute]
		public bool user
		{
			get
			{
				return this.userField;
			}
			set
			{
				this.userField = value;
			}
		}

		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x06001450 RID: 5200 RVA: 0x000307DD File Offset: 0x0002E9DD
		// (set) Token: 0x06001451 RID: 5201 RVA: 0x000307E5 File Offset: 0x0002E9E5
		[DefaultValue(false)]
		[XmlAttribute]
		public bool customRollUp
		{
			get
			{
				return this.customRollUpField;
			}
			set
			{
				this.customRollUpField = value;
			}
		}

		// Token: 0x04000B22 RID: 2850
		private CT_Groups groupsField;

		// Token: 0x04000B23 RID: 2851
		private CT_ExtensionList extLstField;

		// Token: 0x04000B24 RID: 2852
		private string uniqueNameField;

		// Token: 0x04000B25 RID: 2853
		private string captionField;

		// Token: 0x04000B26 RID: 2854
		private bool userField;

		// Token: 0x04000B27 RID: 2855
		private bool customRollUpField;
	}
}
