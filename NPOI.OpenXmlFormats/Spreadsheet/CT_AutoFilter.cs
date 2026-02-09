using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000494 RID: 1172
	public class CT_AutoFilter
	{
		// Token: 0x06002DF8 RID: 11768 RVA: 0x0007746C File Offset: 0x0007566C
		public static CT_AutoFilter Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_AutoFilter ct_AutoFilter = new CT_AutoFilter();
			ct_AutoFilter.@ref = XmlHelper.ReadString(node.Attributes["ref"]);
			ct_AutoFilter.filterColumn = new List<CT_FilterColumn>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "sortState")
				{
					ct_AutoFilter.sortState = CT_SortState.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_AutoFilter.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "filterColumn")
				{
					ct_AutoFilter.filterColumn.Add(CT_FilterColumn.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_AutoFilter;
		}

		// Token: 0x06002DF9 RID: 11769 RVA: 0x00077558 File Offset: 0x00075758
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "ref", this.@ref);
			sw.Write(">");
			if (this.sortState != null)
			{
				this.sortState.Write(sw, "sortState");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			if (this.filterColumn != null)
			{
				foreach (CT_FilterColumn ct_FilterColumn in this.filterColumn)
				{
					ct_FilterColumn.Write(sw, "filterColumn");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x170010A0 RID: 4256
		// (get) Token: 0x06002DFA RID: 11770 RVA: 0x00077628 File Offset: 0x00075828
		// (set) Token: 0x06002DFB RID: 11771 RVA: 0x00077630 File Offset: 0x00075830
		[XmlElement]
		public List<CT_FilterColumn> filterColumn
		{
			get
			{
				return this.filterColumnField;
			}
			set
			{
				this.filterColumnField = value;
			}
		}

		// Token: 0x170010A1 RID: 4257
		// (get) Token: 0x06002DFC RID: 11772 RVA: 0x00077639 File Offset: 0x00075839
		// (set) Token: 0x06002DFD RID: 11773 RVA: 0x00077641 File Offset: 0x00075841
		[XmlElement]
		public CT_SortState sortState
		{
			get
			{
				return this.sortStateField;
			}
			set
			{
				this.sortStateField = value;
			}
		}

		// Token: 0x170010A2 RID: 4258
		// (get) Token: 0x06002DFE RID: 11774 RVA: 0x0007764A File Offset: 0x0007584A
		// (set) Token: 0x06002DFF RID: 11775 RVA: 0x00077652 File Offset: 0x00075852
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

		// Token: 0x170010A3 RID: 4259
		// (get) Token: 0x06002E00 RID: 11776 RVA: 0x0007765B File Offset: 0x0007585B
		// (set) Token: 0x06002E01 RID: 11777 RVA: 0x00077663 File Offset: 0x00075863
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

		// Token: 0x04001D87 RID: 7559
		private List<CT_FilterColumn> filterColumnField;

		// Token: 0x04001D88 RID: 7560
		private CT_SortState sortStateField;

		// Token: 0x04001D89 RID: 7561
		private CT_ExtensionList extLstField;

		// Token: 0x04001D8A RID: 7562
		private string refField;
	}
}
