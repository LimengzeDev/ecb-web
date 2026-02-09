using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200028A RID: 650
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_BookView
	{
		// Token: 0x06001D79 RID: 7545 RVA: 0x00046398 File Offset: 0x00044598
		public CT_BookView()
		{
			this.visibilityField = ST_Visibility.visible;
			this.minimizedField = false;
			this.showHorizontalScrollField = true;
			this.showVerticalScrollField = true;
			this.showSheetTabsField = true;
			this.tabRatioField = 600U;
			this.firstSheetField = 0U;
			this.activeTabField = 0U;
			this.autoFilterDateGroupingField = true;
		}

		// Token: 0x06001D7A RID: 7546 RVA: 0x000463F0 File Offset: 0x000445F0
		public static CT_BookView Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_BookView ct_BookView = new CT_BookView();
			if (node.Attributes["visibility"] != null)
			{
				ct_BookView.visibility = (ST_Visibility)Enum.Parse(typeof(ST_Visibility), node.Attributes["visibility"].Value);
			}
			ct_BookView.minimized = XmlHelper.ReadBool(node.Attributes["minimized"]);
			ct_BookView.showHorizontalScroll = XmlHelper.ReadBool(node.Attributes["showHorizontalScroll"], true);
			ct_BookView.showVerticalScroll = XmlHelper.ReadBool(node.Attributes["showVerticalScroll"], true);
			ct_BookView.showSheetTabs = XmlHelper.ReadBool(node.Attributes["showSheetTabs"], true);
			ct_BookView.xWindow = XmlHelper.ReadInt(node.Attributes["xWindow"]);
			ct_BookView.yWindow = XmlHelper.ReadInt(node.Attributes["yWindow"]);
			ct_BookView.windowWidth = XmlHelper.ReadUInt(node.Attributes["windowWidth"]);
			ct_BookView.windowHeight = XmlHelper.ReadUInt(node.Attributes["windowHeight"]);
			ct_BookView.tabRatio = XmlHelper.ReadUInt(node.Attributes["tabRatio"]);
			ct_BookView.firstSheet = XmlHelper.ReadUInt(node.Attributes["firstSheet"]);
			ct_BookView.activeTab = XmlHelper.ReadUInt(node.Attributes["activeTab"]);
			ct_BookView.autoFilterDateGrouping = XmlHelper.ReadBool(node.Attributes["autoFilterDateGrouping"], true);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "extLst")
				{
					ct_BookView.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_BookView;
		}

		// Token: 0x06001D7B RID: 7547 RVA: 0x000465F8 File Offset: 0x000447F8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			if (this.visibility != ST_Visibility.visible)
			{
				XmlHelper.WriteAttribute(sw, "visibility", this.visibility.ToString());
			}
			XmlHelper.WriteAttribute(sw, "minimized", this.minimized, false);
			if (!this.showHorizontalScroll)
			{
				XmlHelper.WriteAttribute(sw, "showHorizontalScroll", this.showHorizontalScroll);
			}
			if (!this.showVerticalScroll)
			{
				XmlHelper.WriteAttribute(sw, "showVerticalScroll", this.showVerticalScroll);
			}
			if (!this.showSheetTabs)
			{
				XmlHelper.WriteAttribute(sw, "showSheetTabs", this.showSheetTabs);
			}
			XmlHelper.WriteAttribute(sw, "xWindow", this.xWindow);
			XmlHelper.WriteAttribute(sw, "yWindow", this.yWindow);
			XmlHelper.WriteAttribute(sw, "windowWidth", this.windowWidth);
			XmlHelper.WriteAttribute(sw, "windowHeight", this.windowHeight);
			XmlHelper.WriteAttribute(sw, "tabRatio", this.tabRatio);
			XmlHelper.WriteAttribute(sw, "firstSheet", this.firstSheet);
			XmlHelper.WriteAttribute(sw, "activeTab", this.activeTab);
			if (!this.autoFilterDateGrouping)
			{
				XmlHelper.WriteAttribute(sw, "autoFilterDateGrouping", this.autoFilterDateGrouping);
			}
			sw.Write(">");
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x17000AE5 RID: 2789
		// (get) Token: 0x06001D7C RID: 7548 RVA: 0x0004675B File Offset: 0x0004495B
		// (set) Token: 0x06001D7D RID: 7549 RVA: 0x00046763 File Offset: 0x00044963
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

		// Token: 0x17000AE6 RID: 2790
		// (get) Token: 0x06001D7E RID: 7550 RVA: 0x0004676C File Offset: 0x0004496C
		[XmlIgnore]
		public bool extLstSpecified
		{
			get
			{
				return null != this.extLstField;
			}
		}

		// Token: 0x17000AE7 RID: 2791
		// (get) Token: 0x06001D7F RID: 7551 RVA: 0x0004677A File Offset: 0x0004497A
		// (set) Token: 0x06001D80 RID: 7552 RVA: 0x00046782 File Offset: 0x00044982
		[XmlAttribute]
		[DefaultValue(ST_Visibility.visible)]
		public ST_Visibility visibility
		{
			get
			{
				return this.visibilityField;
			}
			set
			{
				this.visibilityField = value;
			}
		}

		// Token: 0x17000AE8 RID: 2792
		// (get) Token: 0x06001D81 RID: 7553 RVA: 0x0004678B File Offset: 0x0004498B
		// (set) Token: 0x06001D82 RID: 7554 RVA: 0x00046793 File Offset: 0x00044993
		[XmlAttribute]
		[DefaultValue(false)]
		public bool minimized
		{
			get
			{
				return this.minimizedField;
			}
			set
			{
				this.minimizedField = value;
			}
		}

		// Token: 0x17000AE9 RID: 2793
		// (get) Token: 0x06001D83 RID: 7555 RVA: 0x0004679C File Offset: 0x0004499C
		// (set) Token: 0x06001D84 RID: 7556 RVA: 0x000467A4 File Offset: 0x000449A4
		[DefaultValue(true)]
		[XmlAttribute]
		public bool showHorizontalScroll
		{
			get
			{
				return this.showHorizontalScrollField;
			}
			set
			{
				this.showHorizontalScrollField = value;
			}
		}

		// Token: 0x17000AEA RID: 2794
		// (get) Token: 0x06001D85 RID: 7557 RVA: 0x000467AD File Offset: 0x000449AD
		// (set) Token: 0x06001D86 RID: 7558 RVA: 0x000467B5 File Offset: 0x000449B5
		[XmlAttribute]
		[DefaultValue(true)]
		public bool showVerticalScroll
		{
			get
			{
				return this.showVerticalScrollField;
			}
			set
			{
				this.showVerticalScrollField = value;
			}
		}

		// Token: 0x17000AEB RID: 2795
		// (get) Token: 0x06001D87 RID: 7559 RVA: 0x000467BE File Offset: 0x000449BE
		// (set) Token: 0x06001D88 RID: 7560 RVA: 0x000467C6 File Offset: 0x000449C6
		[XmlAttribute]
		[DefaultValue(true)]
		public bool showSheetTabs
		{
			get
			{
				return this.showSheetTabsField;
			}
			set
			{
				this.showSheetTabsField = value;
			}
		}

		// Token: 0x17000AEC RID: 2796
		// (get) Token: 0x06001D89 RID: 7561 RVA: 0x000467CF File Offset: 0x000449CF
		// (set) Token: 0x06001D8A RID: 7562 RVA: 0x000467D7 File Offset: 0x000449D7
		[XmlAttribute]
		public int xWindow
		{
			get
			{
				return this.xWindowField;
			}
			set
			{
				this.xWindowField = value;
				this.xWindowFieldSpecified = true;
			}
		}

		// Token: 0x17000AED RID: 2797
		// (get) Token: 0x06001D8B RID: 7563 RVA: 0x000467E7 File Offset: 0x000449E7
		// (set) Token: 0x06001D8C RID: 7564 RVA: 0x000467EF File Offset: 0x000449EF
		[XmlIgnore]
		public bool xWindowSpecified
		{
			get
			{
				return this.xWindowFieldSpecified;
			}
			set
			{
				this.xWindowFieldSpecified = value;
			}
		}

		// Token: 0x17000AEE RID: 2798
		// (get) Token: 0x06001D8D RID: 7565 RVA: 0x000467F8 File Offset: 0x000449F8
		// (set) Token: 0x06001D8E RID: 7566 RVA: 0x00046800 File Offset: 0x00044A00
		[XmlAttribute]
		public int yWindow
		{
			get
			{
				return this.yWindowField;
			}
			set
			{
				this.yWindowField = value;
				this.yWindowFieldSpecified = true;
			}
		}

		// Token: 0x17000AEF RID: 2799
		// (get) Token: 0x06001D8F RID: 7567 RVA: 0x00046810 File Offset: 0x00044A10
		// (set) Token: 0x06001D90 RID: 7568 RVA: 0x00046818 File Offset: 0x00044A18
		[XmlIgnore]
		public bool yWindowSpecified
		{
			get
			{
				return this.yWindowFieldSpecified;
			}
			set
			{
				this.yWindowFieldSpecified = value;
			}
		}

		// Token: 0x17000AF0 RID: 2800
		// (get) Token: 0x06001D91 RID: 7569 RVA: 0x00046821 File Offset: 0x00044A21
		// (set) Token: 0x06001D92 RID: 7570 RVA: 0x00046829 File Offset: 0x00044A29
		[XmlAttribute]
		public uint windowWidth
		{
			get
			{
				return this.windowWidthField;
			}
			set
			{
				this.windowWidthField = value;
				this.windowWidthFieldSpecified = true;
			}
		}

		// Token: 0x17000AF1 RID: 2801
		// (get) Token: 0x06001D93 RID: 7571 RVA: 0x00046839 File Offset: 0x00044A39
		// (set) Token: 0x06001D94 RID: 7572 RVA: 0x00046841 File Offset: 0x00044A41
		[XmlIgnore]
		public bool windowWidthSpecified
		{
			get
			{
				return this.windowWidthFieldSpecified;
			}
			set
			{
				this.windowWidthFieldSpecified = value;
			}
		}

		// Token: 0x17000AF2 RID: 2802
		// (get) Token: 0x06001D95 RID: 7573 RVA: 0x0004684A File Offset: 0x00044A4A
		// (set) Token: 0x06001D96 RID: 7574 RVA: 0x00046852 File Offset: 0x00044A52
		[XmlAttribute]
		public uint windowHeight
		{
			get
			{
				return this.windowHeightField;
			}
			set
			{
				this.windowHeightField = value;
				this.windowHeightFieldSpecified = true;
			}
		}

		// Token: 0x17000AF3 RID: 2803
		// (get) Token: 0x06001D97 RID: 7575 RVA: 0x00046862 File Offset: 0x00044A62
		// (set) Token: 0x06001D98 RID: 7576 RVA: 0x0004686A File Offset: 0x00044A6A
		[XmlIgnore]
		public bool windowHeightSpecified
		{
			get
			{
				return this.windowHeightFieldSpecified;
			}
			set
			{
				this.windowHeightFieldSpecified = value;
			}
		}

		// Token: 0x17000AF4 RID: 2804
		// (get) Token: 0x06001D99 RID: 7577 RVA: 0x00046873 File Offset: 0x00044A73
		// (set) Token: 0x06001D9A RID: 7578 RVA: 0x0004687B File Offset: 0x00044A7B
		[XmlAttribute]
		[DefaultValue(typeof(uint), "600")]
		public uint tabRatio
		{
			get
			{
				return this.tabRatioField;
			}
			set
			{
				this.tabRatioField = value;
			}
		}

		// Token: 0x17000AF5 RID: 2805
		// (get) Token: 0x06001D9B RID: 7579 RVA: 0x00046884 File Offset: 0x00044A84
		// (set) Token: 0x06001D9C RID: 7580 RVA: 0x0004688C File Offset: 0x00044A8C
		[XmlAttribute]
		[DefaultValue(typeof(uint), "0")]
		public uint firstSheet
		{
			get
			{
				return this.firstSheetField;
			}
			set
			{
				this.firstSheetField = value;
			}
		}

		// Token: 0x17000AF6 RID: 2806
		// (get) Token: 0x06001D9D RID: 7581 RVA: 0x00046895 File Offset: 0x00044A95
		// (set) Token: 0x06001D9E RID: 7582 RVA: 0x0004689D File Offset: 0x00044A9D
		[XmlAttribute]
		[DefaultValue(typeof(uint), "0")]
		public uint activeTab
		{
			get
			{
				return this.activeTabField;
			}
			set
			{
				this.activeTabField = value;
			}
		}

		// Token: 0x17000AF7 RID: 2807
		// (get) Token: 0x06001D9F RID: 7583 RVA: 0x000468A6 File Offset: 0x00044AA6
		// (set) Token: 0x06001DA0 RID: 7584 RVA: 0x000468AE File Offset: 0x00044AAE
		[DefaultValue(true)]
		[XmlAttribute]
		public bool autoFilterDateGrouping
		{
			get
			{
				return this.autoFilterDateGroupingField;
			}
			set
			{
				this.autoFilterDateGroupingField = value;
			}
		}

		// Token: 0x04000F1B RID: 3867
		private CT_ExtensionList extLstField;

		// Token: 0x04000F1C RID: 3868
		private ST_Visibility visibilityField;

		// Token: 0x04000F1D RID: 3869
		private bool minimizedField;

		// Token: 0x04000F1E RID: 3870
		private bool showHorizontalScrollField;

		// Token: 0x04000F1F RID: 3871
		private bool showVerticalScrollField;

		// Token: 0x04000F20 RID: 3872
		private bool showSheetTabsField;

		// Token: 0x04000F21 RID: 3873
		private int xWindowField;

		// Token: 0x04000F22 RID: 3874
		private bool xWindowFieldSpecified;

		// Token: 0x04000F23 RID: 3875
		private int yWindowField;

		// Token: 0x04000F24 RID: 3876
		private bool yWindowFieldSpecified;

		// Token: 0x04000F25 RID: 3877
		private uint windowWidthField;

		// Token: 0x04000F26 RID: 3878
		private bool windowWidthFieldSpecified;

		// Token: 0x04000F27 RID: 3879
		private uint windowHeightField;

		// Token: 0x04000F28 RID: 3880
		private bool windowHeightFieldSpecified;

		// Token: 0x04000F29 RID: 3881
		private uint tabRatioField;

		// Token: 0x04000F2A RID: 3882
		private uint firstSheetField;

		// Token: 0x04000F2B RID: 3883
		private uint activeTabField;

		// Token: 0x04000F2C RID: 3884
		private bool autoFilterDateGroupingField;
	}
}
