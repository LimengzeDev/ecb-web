using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000245 RID: 581
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_PivotHierarchy
	{
		// Token: 0x060017DB RID: 6107 RVA: 0x000397D4 File Offset: 0x000379D4
		public static CT_PivotHierarchy Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PivotHierarchy ct_PivotHierarchy = new CT_PivotHierarchy();
			if (node.Attributes["outline"] != null)
			{
				ct_PivotHierarchy.outline = XmlHelper.ReadBool(node.Attributes["outline"]);
			}
			if (node.Attributes["multipleItemSelectionAllowed"] != null)
			{
				ct_PivotHierarchy.multipleItemSelectionAllowed = XmlHelper.ReadBool(node.Attributes["multipleItemSelectionAllowed"]);
			}
			if (node.Attributes["subtotalTop"] != null)
			{
				ct_PivotHierarchy.subtotalTop = XmlHelper.ReadBool(node.Attributes["subtotalTop"]);
			}
			if (node.Attributes["showInFieldList"] != null)
			{
				ct_PivotHierarchy.showInFieldList = XmlHelper.ReadBool(node.Attributes["showInFieldList"]);
			}
			if (node.Attributes["dragToRow"] != null)
			{
				ct_PivotHierarchy.dragToRow = XmlHelper.ReadBool(node.Attributes["dragToRow"]);
			}
			if (node.Attributes["dragToCol"] != null)
			{
				ct_PivotHierarchy.dragToCol = XmlHelper.ReadBool(node.Attributes["dragToCol"]);
			}
			if (node.Attributes["dragToPage"] != null)
			{
				ct_PivotHierarchy.dragToPage = XmlHelper.ReadBool(node.Attributes["dragToPage"]);
			}
			if (node.Attributes["dragToData"] != null)
			{
				ct_PivotHierarchy.dragToData = XmlHelper.ReadBool(node.Attributes["dragToData"]);
			}
			if (node.Attributes["dragOff"] != null)
			{
				ct_PivotHierarchy.dragOff = XmlHelper.ReadBool(node.Attributes["dragOff"]);
			}
			if (node.Attributes["includeNewItemsInFilter"] != null)
			{
				ct_PivotHierarchy.includeNewItemsInFilter = XmlHelper.ReadBool(node.Attributes["includeNewItemsInFilter"]);
			}
			ct_PivotHierarchy.caption = XmlHelper.ReadString(node.Attributes["caption"]);
			ct_PivotHierarchy.members = new List<CT_Members>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "mps")
				{
					ct_PivotHierarchy.mps = CT_MemberProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_PivotHierarchy.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "members")
				{
					ct_PivotHierarchy.members.Add(CT_Members.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_PivotHierarchy;
		}

		// Token: 0x060017DC RID: 6108 RVA: 0x00039A80 File Offset: 0x00037C80
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "outline", this.outline);
			XmlHelper.WriteAttribute(sw, "multipleItemSelectionAllowed", this.multipleItemSelectionAllowed);
			XmlHelper.WriteAttribute(sw, "subtotalTop", this.subtotalTop);
			XmlHelper.WriteAttribute(sw, "showInFieldList", this.showInFieldList);
			XmlHelper.WriteAttribute(sw, "dragToRow", this.dragToRow);
			XmlHelper.WriteAttribute(sw, "dragToCol", this.dragToCol);
			XmlHelper.WriteAttribute(sw, "dragToPage", this.dragToPage);
			XmlHelper.WriteAttribute(sw, "dragToData", this.dragToData);
			XmlHelper.WriteAttribute(sw, "dragOff", this.dragOff);
			XmlHelper.WriteAttribute(sw, "includeNewItemsInFilter", this.includeNewItemsInFilter);
			XmlHelper.WriteAttribute(sw, "caption", this.caption);
			sw.Write(">");
			if (this.mps != null)
			{
				this.mps.Write(sw, "mps");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			if (this.members != null)
			{
				foreach (CT_Members ct_Members in this.members)
				{
					ct_Members.Write(sw, "members");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x060017DD RID: 6109 RVA: 0x00039BFC File Offset: 0x00037DFC
		public CT_PivotHierarchy()
		{
			this.extLstField = new CT_ExtensionList();
			this.membersField = new List<CT_Members>();
			this.mpsField = new CT_MemberProperties();
			this.outlineField = false;
			this.multipleItemSelectionAllowedField = false;
			this.subtotalTopField = false;
			this.showInFieldListField = true;
			this.dragToRowField = true;
			this.dragToColField = true;
			this.dragToPageField = true;
			this.dragToDataField = false;
			this.dragOffField = true;
			this.includeNewItemsInFilterField = false;
		}

		// Token: 0x17000916 RID: 2326
		// (get) Token: 0x060017DE RID: 6110 RVA: 0x00039C76 File Offset: 0x00037E76
		// (set) Token: 0x060017DF RID: 6111 RVA: 0x00039C7E File Offset: 0x00037E7E
		[XmlElement(Order = 0)]
		public CT_MemberProperties mps
		{
			get
			{
				return this.mpsField;
			}
			set
			{
				this.mpsField = value;
			}
		}

		// Token: 0x17000917 RID: 2327
		// (get) Token: 0x060017E0 RID: 6112 RVA: 0x00039C87 File Offset: 0x00037E87
		// (set) Token: 0x060017E1 RID: 6113 RVA: 0x00039C8F File Offset: 0x00037E8F
		[XmlElement("members", Order = 1)]
		public List<CT_Members> members
		{
			get
			{
				return this.membersField;
			}
			set
			{
				this.membersField = value;
			}
		}

		// Token: 0x17000918 RID: 2328
		// (get) Token: 0x060017E2 RID: 6114 RVA: 0x00039C98 File Offset: 0x00037E98
		// (set) Token: 0x060017E3 RID: 6115 RVA: 0x00039CA0 File Offset: 0x00037EA0
		[XmlElement(Order = 2)]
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

		// Token: 0x17000919 RID: 2329
		// (get) Token: 0x060017E4 RID: 6116 RVA: 0x00039CA9 File Offset: 0x00037EA9
		// (set) Token: 0x060017E5 RID: 6117 RVA: 0x00039CB1 File Offset: 0x00037EB1
		[XmlAttribute]
		[DefaultValue(false)]
		public bool outline
		{
			get
			{
				return this.outlineField;
			}
			set
			{
				this.outlineField = value;
			}
		}

		// Token: 0x1700091A RID: 2330
		// (get) Token: 0x060017E6 RID: 6118 RVA: 0x00039CBA File Offset: 0x00037EBA
		// (set) Token: 0x060017E7 RID: 6119 RVA: 0x00039CC2 File Offset: 0x00037EC2
		[DefaultValue(false)]
		[XmlAttribute]
		public bool multipleItemSelectionAllowed
		{
			get
			{
				return this.multipleItemSelectionAllowedField;
			}
			set
			{
				this.multipleItemSelectionAllowedField = value;
			}
		}

		// Token: 0x1700091B RID: 2331
		// (get) Token: 0x060017E8 RID: 6120 RVA: 0x00039CCB File Offset: 0x00037ECB
		// (set) Token: 0x060017E9 RID: 6121 RVA: 0x00039CD3 File Offset: 0x00037ED3
		[DefaultValue(false)]
		[XmlAttribute]
		public bool subtotalTop
		{
			get
			{
				return this.subtotalTopField;
			}
			set
			{
				this.subtotalTopField = value;
			}
		}

		// Token: 0x1700091C RID: 2332
		// (get) Token: 0x060017EA RID: 6122 RVA: 0x00039CDC File Offset: 0x00037EDC
		// (set) Token: 0x060017EB RID: 6123 RVA: 0x00039CE4 File Offset: 0x00037EE4
		[XmlAttribute]
		[DefaultValue(true)]
		public bool showInFieldList
		{
			get
			{
				return this.showInFieldListField;
			}
			set
			{
				this.showInFieldListField = value;
			}
		}

		// Token: 0x1700091D RID: 2333
		// (get) Token: 0x060017EC RID: 6124 RVA: 0x00039CED File Offset: 0x00037EED
		// (set) Token: 0x060017ED RID: 6125 RVA: 0x00039CF5 File Offset: 0x00037EF5
		[XmlAttribute]
		[DefaultValue(true)]
		public bool dragToRow
		{
			get
			{
				return this.dragToRowField;
			}
			set
			{
				this.dragToRowField = value;
			}
		}

		// Token: 0x1700091E RID: 2334
		// (get) Token: 0x060017EE RID: 6126 RVA: 0x00039CFE File Offset: 0x00037EFE
		// (set) Token: 0x060017EF RID: 6127 RVA: 0x00039D06 File Offset: 0x00037F06
		[XmlAttribute]
		[DefaultValue(true)]
		public bool dragToCol
		{
			get
			{
				return this.dragToColField;
			}
			set
			{
				this.dragToColField = value;
			}
		}

		// Token: 0x1700091F RID: 2335
		// (get) Token: 0x060017F0 RID: 6128 RVA: 0x00039D0F File Offset: 0x00037F0F
		// (set) Token: 0x060017F1 RID: 6129 RVA: 0x00039D17 File Offset: 0x00037F17
		[DefaultValue(true)]
		[XmlAttribute]
		public bool dragToPage
		{
			get
			{
				return this.dragToPageField;
			}
			set
			{
				this.dragToPageField = value;
			}
		}

		// Token: 0x17000920 RID: 2336
		// (get) Token: 0x060017F2 RID: 6130 RVA: 0x00039D20 File Offset: 0x00037F20
		// (set) Token: 0x060017F3 RID: 6131 RVA: 0x00039D28 File Offset: 0x00037F28
		[DefaultValue(false)]
		[XmlAttribute]
		public bool dragToData
		{
			get
			{
				return this.dragToDataField;
			}
			set
			{
				this.dragToDataField = value;
			}
		}

		// Token: 0x17000921 RID: 2337
		// (get) Token: 0x060017F4 RID: 6132 RVA: 0x00039D31 File Offset: 0x00037F31
		// (set) Token: 0x060017F5 RID: 6133 RVA: 0x00039D39 File Offset: 0x00037F39
		[XmlAttribute]
		[DefaultValue(true)]
		public bool dragOff
		{
			get
			{
				return this.dragOffField;
			}
			set
			{
				this.dragOffField = value;
			}
		}

		// Token: 0x17000922 RID: 2338
		// (get) Token: 0x060017F6 RID: 6134 RVA: 0x00039D42 File Offset: 0x00037F42
		// (set) Token: 0x060017F7 RID: 6135 RVA: 0x00039D4A File Offset: 0x00037F4A
		[DefaultValue(false)]
		[XmlAttribute]
		public bool includeNewItemsInFilter
		{
			get
			{
				return this.includeNewItemsInFilterField;
			}
			set
			{
				this.includeNewItemsInFilterField = value;
			}
		}

		// Token: 0x17000923 RID: 2339
		// (get) Token: 0x060017F8 RID: 6136 RVA: 0x00039D53 File Offset: 0x00037F53
		// (set) Token: 0x060017F9 RID: 6137 RVA: 0x00039D5B File Offset: 0x00037F5B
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

		// Token: 0x04000CC7 RID: 3271
		private CT_MemberProperties mpsField;

		// Token: 0x04000CC8 RID: 3272
		private List<CT_Members> membersField;

		// Token: 0x04000CC9 RID: 3273
		private CT_ExtensionList extLstField;

		// Token: 0x04000CCA RID: 3274
		private bool outlineField;

		// Token: 0x04000CCB RID: 3275
		private bool multipleItemSelectionAllowedField;

		// Token: 0x04000CCC RID: 3276
		private bool subtotalTopField;

		// Token: 0x04000CCD RID: 3277
		private bool showInFieldListField;

		// Token: 0x04000CCE RID: 3278
		private bool dragToRowField;

		// Token: 0x04000CCF RID: 3279
		private bool dragToColField;

		// Token: 0x04000CD0 RID: 3280
		private bool dragToPageField;

		// Token: 0x04000CD1 RID: 3281
		private bool dragToDataField;

		// Token: 0x04000CD2 RID: 3282
		private bool dragOffField;

		// Token: 0x04000CD3 RID: 3283
		private bool includeNewItemsInFilterField;

		// Token: 0x04000CD4 RID: 3284
		private string captionField;
	}
}
