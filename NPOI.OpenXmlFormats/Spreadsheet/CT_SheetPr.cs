using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000282 RID: 642
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_SheetPr
	{
		// Token: 0x06001CC2 RID: 7362 RVA: 0x00044B08 File Offset: 0x00042D08
		public static CT_SheetPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SheetPr ct_SheetPr = new CT_SheetPr();
			ct_SheetPr.syncHorizontal = XmlHelper.ReadBool(node.Attributes["syncHorizontal"]);
			ct_SheetPr.syncVertical = XmlHelper.ReadBool(node.Attributes["syncVertical"]);
			ct_SheetPr.syncRef = XmlHelper.ReadString(node.Attributes["syncRef"]);
			ct_SheetPr.transitionEvaluation = XmlHelper.ReadBool(node.Attributes["transitionEvaluation"]);
			ct_SheetPr.transitionEntry = XmlHelper.ReadBool(node.Attributes["transitionEntry"]);
			ct_SheetPr.published = XmlHelper.ReadBool(node.Attributes["published"]);
			ct_SheetPr.codeName = XmlHelper.ReadString(node.Attributes["codeName"]);
			ct_SheetPr.filterMode = XmlHelper.ReadBool(node.Attributes["filterMode"]);
			ct_SheetPr.enableFormatConditionsCalculation = XmlHelper.ReadBool(node.Attributes["enableFormatConditionsCalculation"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "tabColor")
				{
					ct_SheetPr.tabColor = CT_Color.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "outlinePr")
				{
					ct_SheetPr.outlinePr = CT_OutlinePr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pageSetUpPr")
				{
					ct_SheetPr.pageSetUpPr = CT_PageSetUpPr.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_SheetPr;
		}

		// Token: 0x06001CC3 RID: 7363 RVA: 0x00044CBC File Offset: 0x00042EBC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "syncHorizontal", this.syncHorizontal, false);
			XmlHelper.WriteAttribute(sw, "syncVertical", this.syncVertical, false);
			XmlHelper.WriteAttribute(sw, "syncRef", this.syncRef);
			XmlHelper.WriteAttribute(sw, "transitionEvaluation", this.transitionEvaluation, false);
			XmlHelper.WriteAttribute(sw, "transitionEntry", this.transitionEntry, false);
			XmlHelper.WriteAttribute(sw, "published", this.published, false);
			XmlHelper.WriteAttribute(sw, "codeName", this.codeName);
			XmlHelper.WriteAttribute(sw, "filterMode", this.filterMode, false);
			XmlHelper.WriteAttribute(sw, "enableFormatConditionsCalculation", this.enableFormatConditionsCalculation, false);
			sw.Write(">");
			if (this.tabColor != null)
			{
				this.tabColor.Write(sw, "tabColor");
			}
			if (this.outlinePr != null)
			{
				this.outlinePr.Write(sw, "outlinePr");
			}
			if (this.pageSetUpPr != null)
			{
				this.pageSetUpPr.Write(sw, "pageSetUpPr");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x06001CC4 RID: 7364 RVA: 0x00044DE1 File Offset: 0x00042FE1
		public CT_SheetPr()
		{
			this.syncHorizontalField = false;
			this.syncVerticalField = false;
			this.transitionEvaluationField = false;
			this.transitionEntryField = false;
			this.publishedField = true;
			this.filterModeField = false;
			this.enableFormatConditionsCalculationField = true;
		}

		// Token: 0x06001CC5 RID: 7365 RVA: 0x00044E1A File Offset: 0x0004301A
		public bool IsSetOutlinePr()
		{
			return this.outlinePrField != null;
		}

		// Token: 0x06001CC6 RID: 7366 RVA: 0x00044E28 File Offset: 0x00043028
		public bool IsSetPageSetUpPr()
		{
			return this.pageSetUpPrField != null;
		}

		// Token: 0x06001CC7 RID: 7367 RVA: 0x00044E36 File Offset: 0x00043036
		public CT_PageSetUpPr AddNewPageSetUpPr()
		{
			this.pageSetUpPrField = new CT_PageSetUpPr();
			return this.pageSetUpPrField;
		}

		// Token: 0x06001CC8 RID: 7368 RVA: 0x00044E49 File Offset: 0x00043049
		public CT_OutlinePr AddNewOutlinePr()
		{
			this.outlinePrField = new CT_OutlinePr();
			return this.outlinePrField;
		}

		// Token: 0x17000AAA RID: 2730
		// (get) Token: 0x06001CC9 RID: 7369 RVA: 0x00044E5C File Offset: 0x0004305C
		// (set) Token: 0x06001CCA RID: 7370 RVA: 0x00044E64 File Offset: 0x00043064
		public CT_Color tabColor
		{
			get
			{
				return this.tabColorField;
			}
			set
			{
				this.tabColorField = value;
			}
		}

		// Token: 0x17000AAB RID: 2731
		// (get) Token: 0x06001CCB RID: 7371 RVA: 0x00044E6D File Offset: 0x0004306D
		// (set) Token: 0x06001CCC RID: 7372 RVA: 0x00044E75 File Offset: 0x00043075
		public CT_OutlinePr outlinePr
		{
			get
			{
				return this.outlinePrField;
			}
			set
			{
				this.outlinePrField = value;
			}
		}

		// Token: 0x17000AAC RID: 2732
		// (get) Token: 0x06001CCD RID: 7373 RVA: 0x00044E7E File Offset: 0x0004307E
		// (set) Token: 0x06001CCE RID: 7374 RVA: 0x00044E86 File Offset: 0x00043086
		public CT_PageSetUpPr pageSetUpPr
		{
			get
			{
				return this.pageSetUpPrField;
			}
			set
			{
				this.pageSetUpPrField = value;
			}
		}

		// Token: 0x17000AAD RID: 2733
		// (get) Token: 0x06001CCF RID: 7375 RVA: 0x00044E8F File Offset: 0x0004308F
		// (set) Token: 0x06001CD0 RID: 7376 RVA: 0x00044E97 File Offset: 0x00043097
		[DefaultValue(false)]
		public bool syncHorizontal
		{
			get
			{
				return this.syncHorizontalField;
			}
			set
			{
				this.syncHorizontalField = value;
			}
		}

		// Token: 0x17000AAE RID: 2734
		// (get) Token: 0x06001CD1 RID: 7377 RVA: 0x00044EA0 File Offset: 0x000430A0
		// (set) Token: 0x06001CD2 RID: 7378 RVA: 0x00044EA8 File Offset: 0x000430A8
		[DefaultValue(false)]
		public bool syncVertical
		{
			get
			{
				return this.syncVerticalField;
			}
			set
			{
				this.syncVerticalField = value;
			}
		}

		// Token: 0x17000AAF RID: 2735
		// (get) Token: 0x06001CD3 RID: 7379 RVA: 0x00044EB1 File Offset: 0x000430B1
		// (set) Token: 0x06001CD4 RID: 7380 RVA: 0x00044EB9 File Offset: 0x000430B9
		public string syncRef
		{
			get
			{
				return this.syncRefField;
			}
			set
			{
				this.syncRefField = value;
			}
		}

		// Token: 0x17000AB0 RID: 2736
		// (get) Token: 0x06001CD5 RID: 7381 RVA: 0x00044EC2 File Offset: 0x000430C2
		// (set) Token: 0x06001CD6 RID: 7382 RVA: 0x00044ECA File Offset: 0x000430CA
		[DefaultValue(false)]
		public bool transitionEvaluation
		{
			get
			{
				return this.transitionEvaluationField;
			}
			set
			{
				this.transitionEvaluationField = value;
			}
		}

		// Token: 0x17000AB1 RID: 2737
		// (get) Token: 0x06001CD7 RID: 7383 RVA: 0x00044ED3 File Offset: 0x000430D3
		// (set) Token: 0x06001CD8 RID: 7384 RVA: 0x00044EDB File Offset: 0x000430DB
		[DefaultValue(false)]
		public bool transitionEntry
		{
			get
			{
				return this.transitionEntryField;
			}
			set
			{
				this.transitionEntryField = value;
			}
		}

		// Token: 0x17000AB2 RID: 2738
		// (get) Token: 0x06001CD9 RID: 7385 RVA: 0x00044EE4 File Offset: 0x000430E4
		// (set) Token: 0x06001CDA RID: 7386 RVA: 0x00044EEC File Offset: 0x000430EC
		[DefaultValue(true)]
		public bool published
		{
			get
			{
				return this.publishedField;
			}
			set
			{
				this.publishedField = value;
			}
		}

		// Token: 0x17000AB3 RID: 2739
		// (get) Token: 0x06001CDB RID: 7387 RVA: 0x00044EF5 File Offset: 0x000430F5
		// (set) Token: 0x06001CDC RID: 7388 RVA: 0x00044EFD File Offset: 0x000430FD
		public string codeName
		{
			get
			{
				return this.codeNameField;
			}
			set
			{
				this.codeNameField = value;
			}
		}

		// Token: 0x17000AB4 RID: 2740
		// (get) Token: 0x06001CDD RID: 7389 RVA: 0x00044F06 File Offset: 0x00043106
		// (set) Token: 0x06001CDE RID: 7390 RVA: 0x00044F0E File Offset: 0x0004310E
		[DefaultValue(false)]
		public bool filterMode
		{
			get
			{
				return this.filterModeField;
			}
			set
			{
				this.filterModeField = value;
			}
		}

		// Token: 0x17000AB5 RID: 2741
		// (get) Token: 0x06001CDF RID: 7391 RVA: 0x00044F17 File Offset: 0x00043117
		// (set) Token: 0x06001CE0 RID: 7392 RVA: 0x00044F1F File Offset: 0x0004311F
		[DefaultValue(true)]
		public bool enableFormatConditionsCalculation
		{
			get
			{
				return this.enableFormatConditionsCalculationField;
			}
			set
			{
				this.enableFormatConditionsCalculationField = value;
			}
		}

		// Token: 0x06001CE1 RID: 7393 RVA: 0x00044F28 File Offset: 0x00043128
		public bool IsSetTabColor()
		{
			return this.tabColor != null;
		}

		// Token: 0x04000EC8 RID: 3784
		private CT_Color tabColorField;

		// Token: 0x04000EC9 RID: 3785
		private CT_OutlinePr outlinePrField;

		// Token: 0x04000ECA RID: 3786
		private CT_PageSetUpPr pageSetUpPrField;

		// Token: 0x04000ECB RID: 3787
		private bool syncHorizontalField;

		// Token: 0x04000ECC RID: 3788
		private bool syncVerticalField;

		// Token: 0x04000ECD RID: 3789
		private string syncRefField;

		// Token: 0x04000ECE RID: 3790
		private bool transitionEvaluationField;

		// Token: 0x04000ECF RID: 3791
		private bool transitionEntryField;

		// Token: 0x04000ED0 RID: 3792
		private bool publishedField;

		// Token: 0x04000ED1 RID: 3793
		private string codeNameField;

		// Token: 0x04000ED2 RID: 3794
		private bool filterModeField;

		// Token: 0x04000ED3 RID: 3795
		private bool enableFormatConditionsCalculationField;
	}
}
