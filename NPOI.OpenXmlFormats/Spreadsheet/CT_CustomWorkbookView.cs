using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200028C RID: 652
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_CustomWorkbookView
	{
		// Token: 0x06001DA8 RID: 7592 RVA: 0x00046A3C File Offset: 0x00044C3C
		public CT_CustomWorkbookView()
		{
			this.autoUpdateField = false;
			this.changesSavedWinField = false;
			this.onlySyncField = false;
			this.personalViewField = false;
			this.includePrintSettingsField = true;
			this.includeHiddenRowColField = true;
			this.maximizedField = false;
			this.minimizedField = false;
			this.showHorizontalScrollField = true;
			this.showVerticalScrollField = true;
			this.showSheetTabsField = true;
			this.xWindowField = 0;
			this.yWindowField = 0;
			this.tabRatioField = 600U;
			this.showFormulaBarField = true;
			this.showStatusbarField = true;
			this.showCommentsField = ST_Comments.commIndicator;
			this.showObjectsField = ST_Objects.all;
		}

		// Token: 0x06001DA9 RID: 7593 RVA: 0x00046AD4 File Offset: 0x00044CD4
		public static CT_CustomWorkbookView Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CustomWorkbookView ct_CustomWorkbookView = new CT_CustomWorkbookView();
			ct_CustomWorkbookView.name = XmlHelper.ReadString(node.Attributes["name"]);
			ct_CustomWorkbookView.guid = XmlHelper.ReadString(node.Attributes["guid"]);
			ct_CustomWorkbookView.autoUpdate = XmlHelper.ReadBool(node.Attributes["autoUpdate"]);
			ct_CustomWorkbookView.mergeInterval = XmlHelper.ReadUInt(node.Attributes["mergeInterval"]);
			ct_CustomWorkbookView.mergeIntervalSpecified = (node.Attributes["mergeInterval"] != null);
			ct_CustomWorkbookView.changesSavedWin = XmlHelper.ReadBool(node.Attributes["changesSavedWin"]);
			ct_CustomWorkbookView.onlySync = XmlHelper.ReadBool(node.Attributes["onlySync"]);
			ct_CustomWorkbookView.personalView = XmlHelper.ReadBool(node.Attributes["personalView"]);
			ct_CustomWorkbookView.includePrintSettings = XmlHelper.ReadBool(node.Attributes["includePrintSettings"]);
			ct_CustomWorkbookView.includeHiddenRowCol = XmlHelper.ReadBool(node.Attributes["includeHiddenRowCol"]);
			ct_CustomWorkbookView.maximized = XmlHelper.ReadBool(node.Attributes["maximized"]);
			ct_CustomWorkbookView.minimized = XmlHelper.ReadBool(node.Attributes["minimized"]);
			ct_CustomWorkbookView.showHorizontalScroll = XmlHelper.ReadBool(node.Attributes["showHorizontalScroll"]);
			ct_CustomWorkbookView.showVerticalScroll = XmlHelper.ReadBool(node.Attributes["showVerticalScroll"]);
			ct_CustomWorkbookView.showSheetTabs = XmlHelper.ReadBool(node.Attributes["showSheetTabs"]);
			ct_CustomWorkbookView.xWindow = XmlHelper.ReadInt(node.Attributes["xWindow"]);
			ct_CustomWorkbookView.yWindow = XmlHelper.ReadInt(node.Attributes["yWindow"]);
			ct_CustomWorkbookView.windowWidth = XmlHelper.ReadUInt(node.Attributes["windowWidth"]);
			ct_CustomWorkbookView.windowHeight = XmlHelper.ReadUInt(node.Attributes["windowHeight"]);
			ct_CustomWorkbookView.tabRatio = XmlHelper.ReadUInt(node.Attributes["tabRatio"]);
			ct_CustomWorkbookView.activeSheetId = XmlHelper.ReadUInt(node.Attributes["activeSheetId"]);
			ct_CustomWorkbookView.showFormulaBar = XmlHelper.ReadBool(node.Attributes["showFormulaBar"]);
			ct_CustomWorkbookView.showStatusbar = XmlHelper.ReadBool(node.Attributes["showStatusbar"]);
			if (node.Attributes["showComments"] != null)
			{
				ct_CustomWorkbookView.showComments = (ST_Comments)Enum.Parse(typeof(ST_Comments), node.Attributes["showComments"].Value);
			}
			if (node.Attributes["showObjects"] != null)
			{
				ct_CustomWorkbookView.showObjects = (ST_Objects)Enum.Parse(typeof(ST_Objects), node.Attributes["showObjects"].Value);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "extLst")
				{
					ct_CustomWorkbookView.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_CustomWorkbookView;
		}

		// Token: 0x06001DAA RID: 7594 RVA: 0x00046E44 File Offset: 0x00045044
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "name", this.name);
			XmlHelper.WriteAttribute(sw, "guid", this.guid);
			XmlHelper.WriteAttribute(sw, "autoUpdate", this.autoUpdate);
			XmlHelper.WriteAttribute(sw, "mergeInterval", this.mergeInterval);
			XmlHelper.WriteAttribute(sw, "changesSavedWin", this.changesSavedWin);
			XmlHelper.WriteAttribute(sw, "onlySync", this.onlySync);
			XmlHelper.WriteAttribute(sw, "personalView", this.personalView);
			XmlHelper.WriteAttribute(sw, "includePrintSettings", this.includePrintSettings);
			XmlHelper.WriteAttribute(sw, "includeHiddenRowCol", this.includeHiddenRowCol);
			XmlHelper.WriteAttribute(sw, "maximized", this.maximized);
			XmlHelper.WriteAttribute(sw, "minimized", this.minimized);
			XmlHelper.WriteAttribute(sw, "showHorizontalScroll", this.showHorizontalScroll);
			XmlHelper.WriteAttribute(sw, "showVerticalScroll", this.showVerticalScroll);
			XmlHelper.WriteAttribute(sw, "showSheetTabs", this.showSheetTabs);
			XmlHelper.WriteAttribute(sw, "xWindow", this.xWindow);
			XmlHelper.WriteAttribute(sw, "yWindow", this.yWindow);
			XmlHelper.WriteAttribute(sw, "windowWidth", this.windowWidth);
			XmlHelper.WriteAttribute(sw, "windowHeight", this.windowHeight);
			XmlHelper.WriteAttribute(sw, "tabRatio", this.tabRatio);
			XmlHelper.WriteAttribute(sw, "activeSheetId", this.activeSheetId);
			XmlHelper.WriteAttribute(sw, "showFormulaBar", this.showFormulaBar);
			XmlHelper.WriteAttribute(sw, "showStatusbar", this.showStatusbar);
			XmlHelper.WriteAttribute(sw, "showComments", this.showComments.ToString());
			XmlHelper.WriteAttribute(sw, "showObjects", this.showObjects.ToString());
			sw.Write(">");
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x17000AF9 RID: 2809
		// (get) Token: 0x06001DAB RID: 7595 RVA: 0x00047043 File Offset: 0x00045243
		// (set) Token: 0x06001DAC RID: 7596 RVA: 0x0004704B File Offset: 0x0004524B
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

		// Token: 0x17000AFA RID: 2810
		// (get) Token: 0x06001DAD RID: 7597 RVA: 0x00047054 File Offset: 0x00045254
		// (set) Token: 0x06001DAE RID: 7598 RVA: 0x0004705C File Offset: 0x0004525C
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

		// Token: 0x17000AFB RID: 2811
		// (get) Token: 0x06001DAF RID: 7599 RVA: 0x00047065 File Offset: 0x00045265
		// (set) Token: 0x06001DB0 RID: 7600 RVA: 0x0004706D File Offset: 0x0004526D
		[XmlAttribute]
		public string guid
		{
			get
			{
				return this.guidField;
			}
			set
			{
				this.guidField = value;
			}
		}

		// Token: 0x17000AFC RID: 2812
		// (get) Token: 0x06001DB1 RID: 7601 RVA: 0x00047076 File Offset: 0x00045276
		// (set) Token: 0x06001DB2 RID: 7602 RVA: 0x0004707E File Offset: 0x0004527E
		[DefaultValue(false)]
		[XmlAttribute]
		public bool autoUpdate
		{
			get
			{
				return this.autoUpdateField;
			}
			set
			{
				this.autoUpdateField = value;
			}
		}

		// Token: 0x17000AFD RID: 2813
		// (get) Token: 0x06001DB3 RID: 7603 RVA: 0x00047087 File Offset: 0x00045287
		// (set) Token: 0x06001DB4 RID: 7604 RVA: 0x0004708F File Offset: 0x0004528F
		[XmlAttribute]
		public uint mergeInterval
		{
			get
			{
				return this.mergeIntervalField;
			}
			set
			{
				this.mergeIntervalField = value;
			}
		}

		// Token: 0x17000AFE RID: 2814
		// (get) Token: 0x06001DB5 RID: 7605 RVA: 0x00047098 File Offset: 0x00045298
		// (set) Token: 0x06001DB6 RID: 7606 RVA: 0x000470A0 File Offset: 0x000452A0
		[XmlIgnore]
		public bool mergeIntervalSpecified
		{
			get
			{
				return this.mergeIntervalFieldSpecified;
			}
			set
			{
				this.mergeIntervalFieldSpecified = value;
			}
		}

		// Token: 0x17000AFF RID: 2815
		// (get) Token: 0x06001DB7 RID: 7607 RVA: 0x000470A9 File Offset: 0x000452A9
		// (set) Token: 0x06001DB8 RID: 7608 RVA: 0x000470B1 File Offset: 0x000452B1
		[XmlAttribute]
		[DefaultValue(false)]
		public bool changesSavedWin
		{
			get
			{
				return this.changesSavedWinField;
			}
			set
			{
				this.changesSavedWinField = value;
			}
		}

		// Token: 0x17000B00 RID: 2816
		// (get) Token: 0x06001DB9 RID: 7609 RVA: 0x000470BA File Offset: 0x000452BA
		// (set) Token: 0x06001DBA RID: 7610 RVA: 0x000470C2 File Offset: 0x000452C2
		[XmlAttribute]
		[DefaultValue(false)]
		public bool onlySync
		{
			get
			{
				return this.onlySyncField;
			}
			set
			{
				this.onlySyncField = value;
			}
		}

		// Token: 0x17000B01 RID: 2817
		// (get) Token: 0x06001DBB RID: 7611 RVA: 0x000470CB File Offset: 0x000452CB
		// (set) Token: 0x06001DBC RID: 7612 RVA: 0x000470D3 File Offset: 0x000452D3
		[DefaultValue(false)]
		[XmlAttribute]
		public bool personalView
		{
			get
			{
				return this.personalViewField;
			}
			set
			{
				this.personalViewField = value;
			}
		}

		// Token: 0x17000B02 RID: 2818
		// (get) Token: 0x06001DBD RID: 7613 RVA: 0x000470DC File Offset: 0x000452DC
		// (set) Token: 0x06001DBE RID: 7614 RVA: 0x000470E4 File Offset: 0x000452E4
		[DefaultValue(true)]
		[XmlAttribute]
		public bool includePrintSettings
		{
			get
			{
				return this.includePrintSettingsField;
			}
			set
			{
				this.includePrintSettingsField = value;
			}
		}

		// Token: 0x17000B03 RID: 2819
		// (get) Token: 0x06001DBF RID: 7615 RVA: 0x000470ED File Offset: 0x000452ED
		// (set) Token: 0x06001DC0 RID: 7616 RVA: 0x000470F5 File Offset: 0x000452F5
		[DefaultValue(true)]
		[XmlAttribute]
		public bool includeHiddenRowCol
		{
			get
			{
				return this.includeHiddenRowColField;
			}
			set
			{
				this.includeHiddenRowColField = value;
			}
		}

		// Token: 0x17000B04 RID: 2820
		// (get) Token: 0x06001DC1 RID: 7617 RVA: 0x000470FE File Offset: 0x000452FE
		// (set) Token: 0x06001DC2 RID: 7618 RVA: 0x00047106 File Offset: 0x00045306
		[XmlAttribute]
		[DefaultValue(false)]
		public bool maximized
		{
			get
			{
				return this.maximizedField;
			}
			set
			{
				this.maximizedField = value;
			}
		}

		// Token: 0x17000B05 RID: 2821
		// (get) Token: 0x06001DC3 RID: 7619 RVA: 0x0004710F File Offset: 0x0004530F
		// (set) Token: 0x06001DC4 RID: 7620 RVA: 0x00047117 File Offset: 0x00045317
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

		// Token: 0x17000B06 RID: 2822
		// (get) Token: 0x06001DC5 RID: 7621 RVA: 0x00047120 File Offset: 0x00045320
		// (set) Token: 0x06001DC6 RID: 7622 RVA: 0x00047128 File Offset: 0x00045328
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

		// Token: 0x17000B07 RID: 2823
		// (get) Token: 0x06001DC7 RID: 7623 RVA: 0x00047131 File Offset: 0x00045331
		// (set) Token: 0x06001DC8 RID: 7624 RVA: 0x00047139 File Offset: 0x00045339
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

		// Token: 0x17000B08 RID: 2824
		// (get) Token: 0x06001DC9 RID: 7625 RVA: 0x00047142 File Offset: 0x00045342
		// (set) Token: 0x06001DCA RID: 7626 RVA: 0x0004714A File Offset: 0x0004534A
		[DefaultValue(true)]
		[XmlAttribute]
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

		// Token: 0x17000B09 RID: 2825
		// (get) Token: 0x06001DCB RID: 7627 RVA: 0x00047153 File Offset: 0x00045353
		// (set) Token: 0x06001DCC RID: 7628 RVA: 0x0004715B File Offset: 0x0004535B
		[XmlAttribute]
		[DefaultValue(0)]
		public int xWindow
		{
			get
			{
				return this.xWindowField;
			}
			set
			{
				this.xWindowField = value;
			}
		}

		// Token: 0x17000B0A RID: 2826
		// (get) Token: 0x06001DCD RID: 7629 RVA: 0x00047164 File Offset: 0x00045364
		// (set) Token: 0x06001DCE RID: 7630 RVA: 0x0004716C File Offset: 0x0004536C
		[DefaultValue(0)]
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
			}
		}

		// Token: 0x17000B0B RID: 2827
		// (get) Token: 0x06001DCF RID: 7631 RVA: 0x00047175 File Offset: 0x00045375
		// (set) Token: 0x06001DD0 RID: 7632 RVA: 0x0004717D File Offset: 0x0004537D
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
			}
		}

		// Token: 0x17000B0C RID: 2828
		// (get) Token: 0x06001DD1 RID: 7633 RVA: 0x00047186 File Offset: 0x00045386
		// (set) Token: 0x06001DD2 RID: 7634 RVA: 0x0004718E File Offset: 0x0004538E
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
			}
		}

		// Token: 0x17000B0D RID: 2829
		// (get) Token: 0x06001DD3 RID: 7635 RVA: 0x00047197 File Offset: 0x00045397
		// (set) Token: 0x06001DD4 RID: 7636 RVA: 0x0004719F File Offset: 0x0004539F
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

		// Token: 0x17000B0E RID: 2830
		// (get) Token: 0x06001DD5 RID: 7637 RVA: 0x000471A8 File Offset: 0x000453A8
		// (set) Token: 0x06001DD6 RID: 7638 RVA: 0x000471B0 File Offset: 0x000453B0
		[XmlAttribute]
		public uint activeSheetId
		{
			get
			{
				return this.activeSheetIdField;
			}
			set
			{
				this.activeSheetIdField = value;
			}
		}

		// Token: 0x17000B0F RID: 2831
		// (get) Token: 0x06001DD7 RID: 7639 RVA: 0x000471B9 File Offset: 0x000453B9
		// (set) Token: 0x06001DD8 RID: 7640 RVA: 0x000471C1 File Offset: 0x000453C1
		[DefaultValue(true)]
		[XmlAttribute]
		public bool showFormulaBar
		{
			get
			{
				return this.showFormulaBarField;
			}
			set
			{
				this.showFormulaBarField = value;
			}
		}

		// Token: 0x17000B10 RID: 2832
		// (get) Token: 0x06001DD9 RID: 7641 RVA: 0x000471CA File Offset: 0x000453CA
		// (set) Token: 0x06001DDA RID: 7642 RVA: 0x000471D2 File Offset: 0x000453D2
		[DefaultValue(true)]
		[XmlAttribute]
		public bool showStatusbar
		{
			get
			{
				return this.showStatusbarField;
			}
			set
			{
				this.showStatusbarField = value;
			}
		}

		// Token: 0x17000B11 RID: 2833
		// (get) Token: 0x06001DDB RID: 7643 RVA: 0x000471DB File Offset: 0x000453DB
		// (set) Token: 0x06001DDC RID: 7644 RVA: 0x000471E3 File Offset: 0x000453E3
		[XmlAttribute]
		[DefaultValue(ST_Comments.commIndicator)]
		public ST_Comments showComments
		{
			get
			{
				return this.showCommentsField;
			}
			set
			{
				this.showCommentsField = value;
			}
		}

		// Token: 0x17000B12 RID: 2834
		// (get) Token: 0x06001DDD RID: 7645 RVA: 0x000471EC File Offset: 0x000453EC
		// (set) Token: 0x06001DDE RID: 7646 RVA: 0x000471F4 File Offset: 0x000453F4
		[DefaultValue(ST_Objects.all)]
		[XmlAttribute]
		public ST_Objects showObjects
		{
			get
			{
				return this.showObjectsField;
			}
			set
			{
				this.showObjectsField = value;
			}
		}

		// Token: 0x04000F2E RID: 3886
		private CT_ExtensionList extLstField;

		// Token: 0x04000F2F RID: 3887
		private string nameField;

		// Token: 0x04000F30 RID: 3888
		private string guidField;

		// Token: 0x04000F31 RID: 3889
		private bool autoUpdateField;

		// Token: 0x04000F32 RID: 3890
		private uint mergeIntervalField;

		// Token: 0x04000F33 RID: 3891
		private bool mergeIntervalFieldSpecified;

		// Token: 0x04000F34 RID: 3892
		private bool changesSavedWinField;

		// Token: 0x04000F35 RID: 3893
		private bool onlySyncField;

		// Token: 0x04000F36 RID: 3894
		private bool personalViewField;

		// Token: 0x04000F37 RID: 3895
		private bool includePrintSettingsField;

		// Token: 0x04000F38 RID: 3896
		private bool includeHiddenRowColField;

		// Token: 0x04000F39 RID: 3897
		private bool maximizedField;

		// Token: 0x04000F3A RID: 3898
		private bool minimizedField;

		// Token: 0x04000F3B RID: 3899
		private bool showHorizontalScrollField;

		// Token: 0x04000F3C RID: 3900
		private bool showVerticalScrollField;

		// Token: 0x04000F3D RID: 3901
		private bool showSheetTabsField;

		// Token: 0x04000F3E RID: 3902
		private int xWindowField;

		// Token: 0x04000F3F RID: 3903
		private int yWindowField;

		// Token: 0x04000F40 RID: 3904
		private uint windowWidthField;

		// Token: 0x04000F41 RID: 3905
		private uint windowHeightField;

		// Token: 0x04000F42 RID: 3906
		private uint tabRatioField;

		// Token: 0x04000F43 RID: 3907
		private uint activeSheetIdField;

		// Token: 0x04000F44 RID: 3908
		private bool showFormulaBarField;

		// Token: 0x04000F45 RID: 3909
		private bool showStatusbarField;

		// Token: 0x04000F46 RID: 3910
		private ST_Comments showCommentsField;

		// Token: 0x04000F47 RID: 3911
		private ST_Objects showObjectsField;
	}
}
