using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004A3 RID: 1187
	public class CT_SortState
	{
		// Token: 0x06002E5E RID: 11870 RVA: 0x00077AA0 File Offset: 0x00075CA0
		public CT_SortState()
		{
			this.columnSortField = false;
			this.caseSensitiveField = false;
			this.sortMethodField = ST_SortMethod.none;
		}

		// Token: 0x06002E5F RID: 11871 RVA: 0x00077AC0 File Offset: 0x00075CC0
		public static CT_SortState Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SortState ct_SortState = new CT_SortState();
			if (node.Attributes["columnSort"] != null)
			{
				ct_SortState.columnSort = XmlHelper.ReadBool(node.Attributes["columnSort"]);
			}
			if (node.Attributes["caseSensitive"] != null)
			{
				ct_SortState.caseSensitive = XmlHelper.ReadBool(node.Attributes["caseSensitive"]);
			}
			if (node.Attributes["sortMethod"] != null)
			{
				ct_SortState.sortMethod = (ST_SortMethod)Enum.Parse(typeof(ST_SortMethod), node.Attributes["sortMethod"].Value);
			}
			ct_SortState.@ref = XmlHelper.ReadString(node.Attributes["ref"]);
			ct_SortState.sortCondition = new List<CT_SortCondition>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "extLst")
				{
					ct_SortState.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sortCondition")
				{
					ct_SortState.sortCondition.Add(CT_SortCondition.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_SortState;
		}

		// Token: 0x06002E60 RID: 11872 RVA: 0x00077C24 File Offset: 0x00075E24
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "columnSort", this.columnSort);
			XmlHelper.WriteAttribute(sw, "caseSensitive", this.caseSensitive);
			XmlHelper.WriteAttribute(sw, "sortMethod", this.sortMethod.ToString());
			XmlHelper.WriteAttribute(sw, "ref", this.@ref);
			sw.Write(">");
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			if (this.sortCondition != null)
			{
				foreach (CT_SortCondition ct_SortCondition in this.sortCondition)
				{
					ct_SortCondition.Write(sw, "sortCondition");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x170010CC RID: 4300
		// (get) Token: 0x06002E61 RID: 11873 RVA: 0x00077D18 File Offset: 0x00075F18
		// (set) Token: 0x06002E62 RID: 11874 RVA: 0x00077D20 File Offset: 0x00075F20
		[XmlElement]
		public List<CT_SortCondition> sortCondition
		{
			get
			{
				return this.sortConditionField;
			}
			set
			{
				this.sortConditionField = value;
			}
		}

		// Token: 0x170010CD RID: 4301
		// (get) Token: 0x06002E63 RID: 11875 RVA: 0x00077D29 File Offset: 0x00075F29
		// (set) Token: 0x06002E64 RID: 11876 RVA: 0x00077D31 File Offset: 0x00075F31
		[XmlElement]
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

		// Token: 0x170010CE RID: 4302
		// (get) Token: 0x06002E65 RID: 11877 RVA: 0x00077D3A File Offset: 0x00075F3A
		// (set) Token: 0x06002E66 RID: 11878 RVA: 0x00077D42 File Offset: 0x00075F42
		[XmlAttribute]
		[DefaultValue(false)]
		public bool columnSort
		{
			get
			{
				return this.columnSortField;
			}
			set
			{
				this.columnSortField = value;
			}
		}

		// Token: 0x170010CF RID: 4303
		// (get) Token: 0x06002E67 RID: 11879 RVA: 0x00077D4B File Offset: 0x00075F4B
		// (set) Token: 0x06002E68 RID: 11880 RVA: 0x00077D53 File Offset: 0x00075F53
		[DefaultValue(false)]
		[XmlAttribute]
		public bool caseSensitive
		{
			get
			{
				return this.caseSensitiveField;
			}
			set
			{
				this.caseSensitiveField = value;
			}
		}

		// Token: 0x170010D0 RID: 4304
		// (get) Token: 0x06002E69 RID: 11881 RVA: 0x00077D5C File Offset: 0x00075F5C
		// (set) Token: 0x06002E6A RID: 11882 RVA: 0x00077D64 File Offset: 0x00075F64
		[XmlAttribute]
		[DefaultValue(ST_SortMethod.none)]
		public ST_SortMethod sortMethod
		{
			get
			{
				return this.sortMethodField;
			}
			set
			{
				this.sortMethodField = value;
			}
		}

		// Token: 0x170010D1 RID: 4305
		// (get) Token: 0x06002E6B RID: 11883 RVA: 0x00077D6D File Offset: 0x00075F6D
		// (set) Token: 0x06002E6C RID: 11884 RVA: 0x00077D75 File Offset: 0x00075F75
		[XmlAttribute]
		public string @ref
		{
			get
			{
				return this.refField;
			}
			set
			{
				this.refField = value;
			}
		}

		// Token: 0x04001DF7 RID: 7671
		private List<CT_SortCondition> sortConditionField;

		// Token: 0x04001DF8 RID: 7672
		private CT_ExtensionList extLstField;

		// Token: 0x04001DF9 RID: 7673
		private bool columnSortField;

		// Token: 0x04001DFA RID: 7674
		private bool caseSensitiveField;

		// Token: 0x04001DFB RID: 7675
		private ST_SortMethod sortMethodField;

		// Token: 0x04001DFC RID: 7676
		private string refField;
	}
}
