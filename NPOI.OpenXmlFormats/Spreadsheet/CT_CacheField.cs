using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020001F7 RID: 503
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_CacheField
	{
		// Token: 0x060012DC RID: 4828 RVA: 0x0002CF90 File Offset: 0x0002B190
		public static CT_CacheField Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CacheField ct_CacheField = new CT_CacheField();
			ct_CacheField.name = XmlHelper.ReadString(node.Attributes["name"]);
			ct_CacheField.caption = XmlHelper.ReadString(node.Attributes["caption"]);
			ct_CacheField.propertyName = XmlHelper.ReadString(node.Attributes["propertyName"]);
			if (node.Attributes["serverField"] != null)
			{
				ct_CacheField.serverField = XmlHelper.ReadBool(node.Attributes["serverField"]);
			}
			if (node.Attributes["uniqueList"] != null)
			{
				ct_CacheField.uniqueList = XmlHelper.ReadBool(node.Attributes["uniqueList"]);
			}
			if (node.Attributes["numFmtId"] != null)
			{
				ct_CacheField.numFmtId = XmlHelper.ReadUInt(node.Attributes["numFmtId"]);
			}
			ct_CacheField.formula = XmlHelper.ReadString(node.Attributes["formula"]);
			if (node.Attributes["sqlType"] != null)
			{
				ct_CacheField.sqlType = XmlHelper.ReadInt(node.Attributes["sqlType"]);
			}
			if (node.Attributes["hierarchy"] != null)
			{
				ct_CacheField.hierarchy = XmlHelper.ReadInt(node.Attributes["hierarchy"]);
			}
			if (node.Attributes["level"] != null)
			{
				ct_CacheField.level = XmlHelper.ReadUInt(node.Attributes["level"]);
			}
			if (node.Attributes["databaseField"] != null)
			{
				ct_CacheField.databaseField = XmlHelper.ReadBool(node.Attributes["databaseField"]);
			}
			if (node.Attributes["mappingCount"] != null)
			{
				ct_CacheField.mappingCount = XmlHelper.ReadUInt(node.Attributes["mappingCount"]);
			}
			if (node.Attributes["memberPropertyField"] != null)
			{
				ct_CacheField.memberPropertyField = XmlHelper.ReadBool(node.Attributes["memberPropertyField"]);
			}
			ct_CacheField.mpMap = new List<CT_X>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "sharedItems")
				{
					ct_CacheField.sharedItems = CT_SharedItems.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "fieldGroup")
				{
					ct_CacheField.fieldGroup = CT_FieldGroup.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_CacheField.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "mpMap")
				{
					ct_CacheField.mpMap.Add(CT_X.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_CacheField;
		}

		// Token: 0x060012DD RID: 4829 RVA: 0x0002D288 File Offset: 0x0002B488
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "name", this.name);
			XmlHelper.WriteAttribute(sw, "caption", this.caption);
			XmlHelper.WriteAttribute(sw, "propertyName", this.propertyName);
			XmlHelper.WriteAttribute(sw, "serverField", this.serverField);
			XmlHelper.WriteAttribute(sw, "uniqueList", this.uniqueList);
			XmlHelper.WriteAttribute(sw, "numFmtId", this.numFmtId);
			XmlHelper.WriteAttribute(sw, "formula", this.formula);
			XmlHelper.WriteAttribute(sw, "sqlType", this.sqlType);
			XmlHelper.WriteAttribute(sw, "hierarchy", this.hierarchy);
			XmlHelper.WriteAttribute(sw, "level", this.level);
			XmlHelper.WriteAttribute(sw, "databaseField", this.databaseField);
			XmlHelper.WriteAttribute(sw, "mappingCount", this.mappingCount);
			XmlHelper.WriteAttribute(sw, "memberPropertyField", this.memberPropertyField);
			sw.Write(">");
			if (this.sharedItems != null)
			{
				this.sharedItems.Write(sw, "sharedItems");
			}
			if (this.fieldGroup != null)
			{
				this.fieldGroup.Write(sw, "fieldGroup");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			if (this.mpMap != null)
			{
				foreach (CT_X ct_X in this.mpMap)
				{
					ct_X.Write(sw, "mpMap");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x060012DE RID: 4830 RVA: 0x0002D440 File Offset: 0x0002B640
		public CT_CacheField()
		{
			this.extLstField = new CT_ExtensionList();
			this.mpMapField = new List<CT_X>();
			this.fieldGroupField = new CT_FieldGroup();
			this.sharedItemsField = new CT_SharedItems();
			this.serverFieldField = false;
			this.uniqueListField = true;
			this.sqlTypeField = 0;
			this.hierarchyField = 0;
			this.levelField = 0U;
			this.databaseFieldField = true;
			this.memberPropertyFieldField = false;
		}

		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x060012DF RID: 4831 RVA: 0x0002D4B0 File Offset: 0x0002B6B0
		// (set) Token: 0x060012E0 RID: 4832 RVA: 0x0002D4B8 File Offset: 0x0002B6B8
		[XmlElement(Order = 0)]
		public CT_SharedItems sharedItems
		{
			get
			{
				return this.sharedItemsField;
			}
			set
			{
				this.sharedItemsField = value;
			}
		}

		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x060012E1 RID: 4833 RVA: 0x0002D4C1 File Offset: 0x0002B6C1
		// (set) Token: 0x060012E2 RID: 4834 RVA: 0x0002D4C9 File Offset: 0x0002B6C9
		[XmlElement(Order = 1)]
		public CT_FieldGroup fieldGroup
		{
			get
			{
				return this.fieldGroupField;
			}
			set
			{
				this.fieldGroupField = value;
			}
		}

		// Token: 0x1700070F RID: 1807
		// (get) Token: 0x060012E3 RID: 4835 RVA: 0x0002D4D2 File Offset: 0x0002B6D2
		// (set) Token: 0x060012E4 RID: 4836 RVA: 0x0002D4DA File Offset: 0x0002B6DA
		[XmlElement("mpMap", Order = 2)]
		public List<CT_X> mpMap
		{
			get
			{
				return this.mpMapField;
			}
			set
			{
				this.mpMapField = value;
			}
		}

		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x060012E5 RID: 4837 RVA: 0x0002D4E3 File Offset: 0x0002B6E3
		// (set) Token: 0x060012E6 RID: 4838 RVA: 0x0002D4EB File Offset: 0x0002B6EB
		[XmlElement(Order = 3)]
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

		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x060012E7 RID: 4839 RVA: 0x0002D4F4 File Offset: 0x0002B6F4
		// (set) Token: 0x060012E8 RID: 4840 RVA: 0x0002D4FC File Offset: 0x0002B6FC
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

		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x060012E9 RID: 4841 RVA: 0x0002D505 File Offset: 0x0002B705
		// (set) Token: 0x060012EA RID: 4842 RVA: 0x0002D50D File Offset: 0x0002B70D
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

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x060012EB RID: 4843 RVA: 0x0002D516 File Offset: 0x0002B716
		// (set) Token: 0x060012EC RID: 4844 RVA: 0x0002D51E File Offset: 0x0002B71E
		[XmlAttribute]
		public string propertyName
		{
			get
			{
				return this.propertyNameField;
			}
			set
			{
				this.propertyNameField = value;
			}
		}

		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x060012ED RID: 4845 RVA: 0x0002D527 File Offset: 0x0002B727
		// (set) Token: 0x060012EE RID: 4846 RVA: 0x0002D52F File Offset: 0x0002B72F
		[DefaultValue(false)]
		[XmlAttribute]
		public bool serverField
		{
			get
			{
				return this.serverFieldField;
			}
			set
			{
				this.serverFieldField = value;
			}
		}

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x060012EF RID: 4847 RVA: 0x0002D538 File Offset: 0x0002B738
		// (set) Token: 0x060012F0 RID: 4848 RVA: 0x0002D540 File Offset: 0x0002B740
		[XmlAttribute]
		[DefaultValue(true)]
		public bool uniqueList
		{
			get
			{
				return this.uniqueListField;
			}
			set
			{
				this.uniqueListField = value;
			}
		}

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x060012F1 RID: 4849 RVA: 0x0002D549 File Offset: 0x0002B749
		// (set) Token: 0x060012F2 RID: 4850 RVA: 0x0002D551 File Offset: 0x0002B751
		[XmlAttribute]
		public uint numFmtId
		{
			get
			{
				return this.numFmtIdField;
			}
			set
			{
				this.numFmtIdField = value;
			}
		}

		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x060012F3 RID: 4851 RVA: 0x0002D55A File Offset: 0x0002B75A
		// (set) Token: 0x060012F4 RID: 4852 RVA: 0x0002D562 File Offset: 0x0002B762
		[XmlIgnore]
		public bool numFmtIdSpecified
		{
			get
			{
				return this.numFmtIdFieldSpecified;
			}
			set
			{
				this.numFmtIdFieldSpecified = value;
			}
		}

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x060012F5 RID: 4853 RVA: 0x0002D56B File Offset: 0x0002B76B
		// (set) Token: 0x060012F6 RID: 4854 RVA: 0x0002D573 File Offset: 0x0002B773
		[XmlAttribute]
		public string formula
		{
			get
			{
				return this.formulaField;
			}
			set
			{
				this.formulaField = value;
			}
		}

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x060012F7 RID: 4855 RVA: 0x0002D57C File Offset: 0x0002B77C
		// (set) Token: 0x060012F8 RID: 4856 RVA: 0x0002D584 File Offset: 0x0002B784
		[DefaultValue(0)]
		[XmlAttribute]
		public int sqlType
		{
			get
			{
				return this.sqlTypeField;
			}
			set
			{
				this.sqlTypeField = value;
			}
		}

		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x060012F9 RID: 4857 RVA: 0x0002D58D File Offset: 0x0002B78D
		// (set) Token: 0x060012FA RID: 4858 RVA: 0x0002D595 File Offset: 0x0002B795
		[DefaultValue(0)]
		[XmlAttribute]
		public int hierarchy
		{
			get
			{
				return this.hierarchyField;
			}
			set
			{
				this.hierarchyField = value;
			}
		}

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x060012FB RID: 4859 RVA: 0x0002D59E File Offset: 0x0002B79E
		// (set) Token: 0x060012FC RID: 4860 RVA: 0x0002D5A6 File Offset: 0x0002B7A6
		[XmlAttribute]
		[DefaultValue(typeof(uint), "0")]
		public uint level
		{
			get
			{
				return this.levelField;
			}
			set
			{
				this.levelField = value;
			}
		}

		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x060012FD RID: 4861 RVA: 0x0002D5AF File Offset: 0x0002B7AF
		// (set) Token: 0x060012FE RID: 4862 RVA: 0x0002D5B7 File Offset: 0x0002B7B7
		[XmlAttribute]
		[DefaultValue(true)]
		public bool databaseField
		{
			get
			{
				return this.databaseFieldField;
			}
			set
			{
				this.databaseFieldField = value;
			}
		}

		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x060012FF RID: 4863 RVA: 0x0002D5C0 File Offset: 0x0002B7C0
		// (set) Token: 0x06001300 RID: 4864 RVA: 0x0002D5C8 File Offset: 0x0002B7C8
		[XmlAttribute]
		public uint mappingCount
		{
			get
			{
				return this.mappingCountField;
			}
			set
			{
				this.mappingCountField = value;
			}
		}

		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x06001301 RID: 4865 RVA: 0x0002D5D1 File Offset: 0x0002B7D1
		// (set) Token: 0x06001302 RID: 4866 RVA: 0x0002D5D9 File Offset: 0x0002B7D9
		[XmlIgnore]
		public bool mappingCountSpecified
		{
			get
			{
				return this.mappingCountFieldSpecified;
			}
			set
			{
				this.mappingCountFieldSpecified = value;
			}
		}

		// Token: 0x1700071F RID: 1823
		// (get) Token: 0x06001303 RID: 4867 RVA: 0x0002D5E2 File Offset: 0x0002B7E2
		// (set) Token: 0x06001304 RID: 4868 RVA: 0x0002D5EA File Offset: 0x0002B7EA
		[XmlAttribute]
		[DefaultValue(false)]
		public bool memberPropertyField
		{
			get
			{
				return this.memberPropertyFieldField;
			}
			set
			{
				this.memberPropertyFieldField = value;
			}
		}

		// Token: 0x06001305 RID: 4869 RVA: 0x0002D5F3 File Offset: 0x0002B7F3
		public CT_SharedItems AddNewSharedItems()
		{
			this.sharedItemsField = new CT_SharedItems();
			return this.sharedItemsField;
		}

		// Token: 0x04000A81 RID: 2689
		private CT_SharedItems sharedItemsField;

		// Token: 0x04000A82 RID: 2690
		private CT_FieldGroup fieldGroupField;

		// Token: 0x04000A83 RID: 2691
		private List<CT_X> mpMapField;

		// Token: 0x04000A84 RID: 2692
		private CT_ExtensionList extLstField;

		// Token: 0x04000A85 RID: 2693
		private string nameField;

		// Token: 0x04000A86 RID: 2694
		private string captionField;

		// Token: 0x04000A87 RID: 2695
		private string propertyNameField;

		// Token: 0x04000A88 RID: 2696
		private bool serverFieldField;

		// Token: 0x04000A89 RID: 2697
		private bool uniqueListField;

		// Token: 0x04000A8A RID: 2698
		private uint numFmtIdField;

		// Token: 0x04000A8B RID: 2699
		private bool numFmtIdFieldSpecified;

		// Token: 0x04000A8C RID: 2700
		private string formulaField;

		// Token: 0x04000A8D RID: 2701
		private int sqlTypeField;

		// Token: 0x04000A8E RID: 2702
		private int hierarchyField;

		// Token: 0x04000A8F RID: 2703
		private uint levelField;

		// Token: 0x04000A90 RID: 2704
		private bool databaseFieldField;

		// Token: 0x04000A91 RID: 2705
		private uint mappingCountField;

		// Token: 0x04000A92 RID: 2706
		private bool mappingCountFieldSpecified;

		// Token: 0x04000A93 RID: 2707
		private bool memberPropertyFieldField;
	}
}
