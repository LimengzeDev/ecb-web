using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200021C RID: 540
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	public class CT_CalculatedItem
	{
		// Token: 0x06001536 RID: 5430 RVA: 0x00032BF0 File Offset: 0x00030DF0
		public static CT_CalculatedItem Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CalculatedItem ct_CalculatedItem = new CT_CalculatedItem();
			if (node.Attributes["field"] != null)
			{
				ct_CalculatedItem.field = XmlHelper.ReadUInt(node.Attributes["field"]);
			}
			ct_CalculatedItem.formula = XmlHelper.ReadString(node.Attributes["formula"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "pivotArea")
				{
					ct_CalculatedItem.pivotArea = CT_PivotArea.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_CalculatedItem.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_CalculatedItem;
		}

		// Token: 0x06001537 RID: 5431 RVA: 0x00032CD8 File Offset: 0x00030ED8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "field", this.field);
			XmlHelper.WriteAttribute(sw, "formula", this.formula);
			sw.Write(">");
			if (this.pivotArea != null)
			{
				this.pivotArea.Write(sw, "pivotArea");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001538 RID: 5432 RVA: 0x00032D66 File Offset: 0x00030F66
		public CT_CalculatedItem()
		{
			this.extLstField = new CT_ExtensionList();
			this.pivotAreaField = new CT_PivotArea();
		}

		// Token: 0x17000805 RID: 2053
		// (get) Token: 0x06001539 RID: 5433 RVA: 0x00032D84 File Offset: 0x00030F84
		// (set) Token: 0x0600153A RID: 5434 RVA: 0x00032D8C File Offset: 0x00030F8C
		[XmlElement(Order = 0)]
		public CT_PivotArea pivotArea
		{
			get
			{
				return this.pivotAreaField;
			}
			set
			{
				this.pivotAreaField = value;
			}
		}

		// Token: 0x17000806 RID: 2054
		// (get) Token: 0x0600153B RID: 5435 RVA: 0x00032D95 File Offset: 0x00030F95
		// (set) Token: 0x0600153C RID: 5436 RVA: 0x00032D9D File Offset: 0x00030F9D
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

		// Token: 0x17000807 RID: 2055
		// (get) Token: 0x0600153D RID: 5437 RVA: 0x00032DA6 File Offset: 0x00030FA6
		// (set) Token: 0x0600153E RID: 5438 RVA: 0x00032DAE File Offset: 0x00030FAE
		[XmlAttribute]
		public uint field
		{
			get
			{
				return this.fieldField;
			}
			set
			{
				this.fieldField = value;
			}
		}

		// Token: 0x17000808 RID: 2056
		// (get) Token: 0x0600153F RID: 5439 RVA: 0x00032DB7 File Offset: 0x00030FB7
		// (set) Token: 0x06001540 RID: 5440 RVA: 0x00032DBF File Offset: 0x00030FBF
		[XmlIgnore]
		public bool fieldSpecified
		{
			get
			{
				return this.fieldFieldSpecified;
			}
			set
			{
				this.fieldFieldSpecified = value;
			}
		}

		// Token: 0x17000809 RID: 2057
		// (get) Token: 0x06001541 RID: 5441 RVA: 0x00032DC8 File Offset: 0x00030FC8
		// (set) Token: 0x06001542 RID: 5442 RVA: 0x00032DD0 File Offset: 0x00030FD0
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

		// Token: 0x04000B8A RID: 2954
		private CT_PivotArea pivotAreaField;

		// Token: 0x04000B8B RID: 2955
		private CT_ExtensionList extLstField;

		// Token: 0x04000B8C RID: 2956
		private uint fieldField;

		// Token: 0x04000B8D RID: 2957
		private bool fieldFieldSpecified;

		// Token: 0x04000B8E RID: 2958
		private string formulaField;
	}
}
