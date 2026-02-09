using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004F7 RID: 1271
	[XmlType("customSheetView", Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_CustomSheetView
	{
		// Token: 0x1700125B RID: 4699
		// (get) Token: 0x06003234 RID: 12852 RVA: 0x0007E446 File Offset: 0x0007C646
		// (set) Token: 0x06003235 RID: 12853 RVA: 0x0007E44E File Offset: 0x0007C64E
		public CT_Pane pane
		{
			get
			{
				return this.paneField;
			}
			set
			{
				this.paneField = value;
			}
		}

		// Token: 0x1700125C RID: 4700
		// (get) Token: 0x06003236 RID: 12854 RVA: 0x0007E457 File Offset: 0x0007C657
		// (set) Token: 0x06003237 RID: 12855 RVA: 0x0007E45F File Offset: 0x0007C65F
		public CT_Selection selection
		{
			get
			{
				return this.selectionField;
			}
			set
			{
				this.selectionField = value;
			}
		}

		// Token: 0x1700125D RID: 4701
		// (get) Token: 0x06003238 RID: 12856 RVA: 0x0007E468 File Offset: 0x0007C668
		// (set) Token: 0x06003239 RID: 12857 RVA: 0x0007E470 File Offset: 0x0007C670
		public CT_PageBreak rowBreaks
		{
			get
			{
				return this.rowBreaksField;
			}
			set
			{
				this.rowBreaksField = value;
			}
		}

		// Token: 0x1700125E RID: 4702
		// (get) Token: 0x0600323A RID: 12858 RVA: 0x0007E479 File Offset: 0x0007C679
		// (set) Token: 0x0600323B RID: 12859 RVA: 0x0007E481 File Offset: 0x0007C681
		public CT_PageBreak colBreaks
		{
			get
			{
				return this.colBreaksField;
			}
			set
			{
				this.colBreaksField = value;
			}
		}

		// Token: 0x1700125F RID: 4703
		// (get) Token: 0x0600323C RID: 12860 RVA: 0x0007E48A File Offset: 0x0007C68A
		// (set) Token: 0x0600323D RID: 12861 RVA: 0x0007E492 File Offset: 0x0007C692
		public CT_PageMargins pageMargins
		{
			get
			{
				return this.pageMarginsField;
			}
			set
			{
				this.pageMarginsField = value;
			}
		}

		// Token: 0x17001260 RID: 4704
		// (get) Token: 0x0600323E RID: 12862 RVA: 0x0007E49B File Offset: 0x0007C69B
		// (set) Token: 0x0600323F RID: 12863 RVA: 0x0007E4A3 File Offset: 0x0007C6A3
		public CT_PrintOptions printOptions
		{
			get
			{
				return this.printOptionsField;
			}
			set
			{
				this.printOptionsField = value;
			}
		}

		// Token: 0x17001261 RID: 4705
		// (get) Token: 0x06003240 RID: 12864 RVA: 0x0007E4AC File Offset: 0x0007C6AC
		// (set) Token: 0x06003241 RID: 12865 RVA: 0x0007E4B4 File Offset: 0x0007C6B4
		public CT_PageSetup pageSetup
		{
			get
			{
				return this.pageSetupField;
			}
			set
			{
				this.pageSetupField = value;
			}
		}

		// Token: 0x17001262 RID: 4706
		// (get) Token: 0x06003242 RID: 12866 RVA: 0x0007E4BD File Offset: 0x0007C6BD
		// (set) Token: 0x06003243 RID: 12867 RVA: 0x0007E4C5 File Offset: 0x0007C6C5
		public CT_HeaderFooter headerFooter
		{
			get
			{
				return this.headerFooterField;
			}
			set
			{
				this.headerFooterField = value;
			}
		}

		// Token: 0x17001263 RID: 4707
		// (get) Token: 0x06003244 RID: 12868 RVA: 0x0007E4CE File Offset: 0x0007C6CE
		// (set) Token: 0x06003245 RID: 12869 RVA: 0x0007E4D6 File Offset: 0x0007C6D6
		public CT_AutoFilter autoFilter
		{
			get
			{
				return this.autoFilterField;
			}
			set
			{
				this.autoFilterField = value;
			}
		}

		// Token: 0x17001264 RID: 4708
		// (get) Token: 0x06003246 RID: 12870 RVA: 0x0007E4DF File Offset: 0x0007C6DF
		// (set) Token: 0x06003247 RID: 12871 RVA: 0x0007E4E7 File Offset: 0x0007C6E7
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

		// Token: 0x17001265 RID: 4709
		// (get) Token: 0x06003248 RID: 12872 RVA: 0x0007E4F0 File Offset: 0x0007C6F0
		// (set) Token: 0x06003249 RID: 12873 RVA: 0x0007E4F8 File Offset: 0x0007C6F8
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

		// Token: 0x17001266 RID: 4710
		// (get) Token: 0x0600324A RID: 12874 RVA: 0x0007E501 File Offset: 0x0007C701
		// (set) Token: 0x0600324B RID: 12875 RVA: 0x0007E509 File Offset: 0x0007C709
		[DefaultValue(typeof(uint), "100")]
		public uint scale
		{
			get
			{
				return this.scaleField;
			}
			set
			{
				this.scaleField = value;
			}
		}

		// Token: 0x17001267 RID: 4711
		// (get) Token: 0x0600324C RID: 12876 RVA: 0x0007E512 File Offset: 0x0007C712
		// (set) Token: 0x0600324D RID: 12877 RVA: 0x0007E51A File Offset: 0x0007C71A
		[DefaultValue(typeof(uint), "64")]
		public uint colorId
		{
			get
			{
				return this.colorIdField;
			}
			set
			{
				this.colorIdField = value;
			}
		}

		// Token: 0x17001268 RID: 4712
		// (get) Token: 0x0600324E RID: 12878 RVA: 0x0007E523 File Offset: 0x0007C723
		// (set) Token: 0x0600324F RID: 12879 RVA: 0x0007E52B File Offset: 0x0007C72B
		[DefaultValue(false)]
		public bool showPageBreaks
		{
			get
			{
				return this.showPageBreaksField;
			}
			set
			{
				this.showPageBreaksField = value;
			}
		}

		// Token: 0x17001269 RID: 4713
		// (get) Token: 0x06003250 RID: 12880 RVA: 0x0007E534 File Offset: 0x0007C734
		// (set) Token: 0x06003251 RID: 12881 RVA: 0x0007E53C File Offset: 0x0007C73C
		[DefaultValue(false)]
		public bool showFormulas
		{
			get
			{
				return this.showFormulasField;
			}
			set
			{
				this.showFormulasField = value;
			}
		}

		// Token: 0x1700126A RID: 4714
		// (get) Token: 0x06003252 RID: 12882 RVA: 0x0007E545 File Offset: 0x0007C745
		// (set) Token: 0x06003253 RID: 12883 RVA: 0x0007E54D File Offset: 0x0007C74D
		[DefaultValue(true)]
		public bool showGridLines
		{
			get
			{
				return this.showGridLinesField;
			}
			set
			{
				this.showGridLinesField = value;
			}
		}

		// Token: 0x1700126B RID: 4715
		// (get) Token: 0x06003254 RID: 12884 RVA: 0x0007E556 File Offset: 0x0007C756
		// (set) Token: 0x06003255 RID: 12885 RVA: 0x0007E55E File Offset: 0x0007C75E
		[DefaultValue(true)]
		public bool showRowCol
		{
			get
			{
				return this.showRowColField;
			}
			set
			{
				this.showRowColField = value;
			}
		}

		// Token: 0x1700126C RID: 4716
		// (get) Token: 0x06003256 RID: 12886 RVA: 0x0007E567 File Offset: 0x0007C767
		// (set) Token: 0x06003257 RID: 12887 RVA: 0x0007E56F File Offset: 0x0007C76F
		[DefaultValue(true)]
		public bool outlineSymbols
		{
			get
			{
				return this.outlineSymbolsField;
			}
			set
			{
				this.outlineSymbolsField = value;
			}
		}

		// Token: 0x1700126D RID: 4717
		// (get) Token: 0x06003258 RID: 12888 RVA: 0x0007E578 File Offset: 0x0007C778
		// (set) Token: 0x06003259 RID: 12889 RVA: 0x0007E580 File Offset: 0x0007C780
		[DefaultValue(true)]
		public bool zeroValues
		{
			get
			{
				return this.zeroValuesField;
			}
			set
			{
				this.zeroValuesField = value;
			}
		}

		// Token: 0x1700126E RID: 4718
		// (get) Token: 0x0600325A RID: 12890 RVA: 0x0007E589 File Offset: 0x0007C789
		// (set) Token: 0x0600325B RID: 12891 RVA: 0x0007E591 File Offset: 0x0007C791
		[DefaultValue(false)]
		public bool fitToPage
		{
			get
			{
				return this.fitToPageField;
			}
			set
			{
				this.fitToPageField = value;
			}
		}

		// Token: 0x1700126F RID: 4719
		// (get) Token: 0x0600325C RID: 12892 RVA: 0x0007E59A File Offset: 0x0007C79A
		// (set) Token: 0x0600325D RID: 12893 RVA: 0x0007E5A2 File Offset: 0x0007C7A2
		[DefaultValue(false)]
		public bool printArea
		{
			get
			{
				return this.printAreaField;
			}
			set
			{
				this.printAreaField = value;
			}
		}

		// Token: 0x17001270 RID: 4720
		// (get) Token: 0x0600325E RID: 12894 RVA: 0x0007E5AB File Offset: 0x0007C7AB
		// (set) Token: 0x0600325F RID: 12895 RVA: 0x0007E5B3 File Offset: 0x0007C7B3
		[DefaultValue(false)]
		public bool filter
		{
			get
			{
				return this.filterField;
			}
			set
			{
				this.filterField = value;
			}
		}

		// Token: 0x17001271 RID: 4721
		// (get) Token: 0x06003260 RID: 12896 RVA: 0x0007E5BC File Offset: 0x0007C7BC
		// (set) Token: 0x06003261 RID: 12897 RVA: 0x0007E5C4 File Offset: 0x0007C7C4
		[DefaultValue(false)]
		public bool showAutoFilter
		{
			get
			{
				return this.showAutoFilterField;
			}
			set
			{
				this.showAutoFilterField = value;
			}
		}

		// Token: 0x17001272 RID: 4722
		// (get) Token: 0x06003262 RID: 12898 RVA: 0x0007E5CD File Offset: 0x0007C7CD
		// (set) Token: 0x06003263 RID: 12899 RVA: 0x0007E5D5 File Offset: 0x0007C7D5
		[DefaultValue(false)]
		public bool hiddenRows
		{
			get
			{
				return this.hiddenRowsField;
			}
			set
			{
				this.hiddenRowsField = value;
			}
		}

		// Token: 0x17001273 RID: 4723
		// (get) Token: 0x06003264 RID: 12900 RVA: 0x0007E5DE File Offset: 0x0007C7DE
		// (set) Token: 0x06003265 RID: 12901 RVA: 0x0007E5E6 File Offset: 0x0007C7E6
		[DefaultValue(false)]
		public bool hiddenColumns
		{
			get
			{
				return this.hiddenColumnsField;
			}
			set
			{
				this.hiddenColumnsField = value;
			}
		}

		// Token: 0x17001274 RID: 4724
		// (get) Token: 0x06003266 RID: 12902 RVA: 0x0007E5EF File Offset: 0x0007C7EF
		// (set) Token: 0x06003267 RID: 12903 RVA: 0x0007E5F7 File Offset: 0x0007C7F7
		[DefaultValue(ST_SheetState.visible)]
		public ST_SheetState state
		{
			get
			{
				return this.stateField;
			}
			set
			{
				this.stateField = value;
			}
		}

		// Token: 0x17001275 RID: 4725
		// (get) Token: 0x06003268 RID: 12904 RVA: 0x0007E600 File Offset: 0x0007C800
		// (set) Token: 0x06003269 RID: 12905 RVA: 0x0007E608 File Offset: 0x0007C808
		[DefaultValue(false)]
		public bool filterUnique
		{
			get
			{
				return this.filterUniqueField;
			}
			set
			{
				this.filterUniqueField = value;
			}
		}

		// Token: 0x17001276 RID: 4726
		// (get) Token: 0x0600326A RID: 12906 RVA: 0x0007E611 File Offset: 0x0007C811
		// (set) Token: 0x0600326B RID: 12907 RVA: 0x0007E619 File Offset: 0x0007C819
		[DefaultValue(ST_SheetViewType.normal)]
		public ST_SheetViewType view
		{
			get
			{
				return this.viewField;
			}
			set
			{
				this.viewField = value;
			}
		}

		// Token: 0x17001277 RID: 4727
		// (get) Token: 0x0600326C RID: 12908 RVA: 0x0007E622 File Offset: 0x0007C822
		// (set) Token: 0x0600326D RID: 12909 RVA: 0x0007E62A File Offset: 0x0007C82A
		[DefaultValue(true)]
		public bool showRuler
		{
			get
			{
				return this.showRulerField;
			}
			set
			{
				this.showRulerField = value;
			}
		}

		// Token: 0x17001278 RID: 4728
		// (get) Token: 0x0600326E RID: 12910 RVA: 0x0007E633 File Offset: 0x0007C833
		// (set) Token: 0x0600326F RID: 12911 RVA: 0x0007E63B File Offset: 0x0007C83B
		public string topLeftCell
		{
			get
			{
				return this.topLeftCellField;
			}
			set
			{
				this.topLeftCellField = value;
			}
		}

		// Token: 0x06003270 RID: 12912 RVA: 0x0007E644 File Offset: 0x0007C844
		public static CT_CustomSheetView Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CustomSheetView ct_CustomSheetView = new CT_CustomSheetView();
			ct_CustomSheetView.guid = XmlHelper.ReadString(node.Attributes["guid"]);
			ct_CustomSheetView.scale = XmlHelper.ReadUInt(node.Attributes["scale"]);
			ct_CustomSheetView.colorId = XmlHelper.ReadUInt(node.Attributes["colorId"]);
			ct_CustomSheetView.showPageBreaks = XmlHelper.ReadBool(node.Attributes["showPageBreaks"]);
			ct_CustomSheetView.showFormulas = XmlHelper.ReadBool(node.Attributes["showFormulas"]);
			if (node.Attributes["showGridLines"] == null)
			{
				ct_CustomSheetView.showGridLines = true;
			}
			else
			{
				ct_CustomSheetView.showGridLines = XmlHelper.ReadBool(node.Attributes["showGridLines"]);
			}
			ct_CustomSheetView.showRowCol = XmlHelper.ReadBool(node.Attributes["showRowCol"]);
			ct_CustomSheetView.outlineSymbols = XmlHelper.ReadBool(node.Attributes["outlineSymbols"]);
			ct_CustomSheetView.zeroValues = XmlHelper.ReadBool(node.Attributes["zeroValues"]);
			ct_CustomSheetView.fitToPage = XmlHelper.ReadBool(node.Attributes["fitToPage"]);
			ct_CustomSheetView.printArea = XmlHelper.ReadBool(node.Attributes["printArea"]);
			ct_CustomSheetView.filter = XmlHelper.ReadBool(node.Attributes["filter"]);
			ct_CustomSheetView.showAutoFilter = XmlHelper.ReadBool(node.Attributes["showAutoFilter"]);
			ct_CustomSheetView.hiddenRows = XmlHelper.ReadBool(node.Attributes["hiddenRows"]);
			ct_CustomSheetView.hiddenColumns = XmlHelper.ReadBool(node.Attributes["hiddenColumns"]);
			if (node.Attributes["state"] != null)
			{
				ct_CustomSheetView.state = (ST_SheetState)Enum.Parse(typeof(ST_SheetState), node.Attributes["state"].Value);
			}
			ct_CustomSheetView.filterUnique = XmlHelper.ReadBool(node.Attributes["filterUnique"]);
			if (node.Attributes["view"] != null)
			{
				ct_CustomSheetView.view = (ST_SheetViewType)Enum.Parse(typeof(ST_SheetViewType), node.Attributes["view"].Value);
			}
			ct_CustomSheetView.showRuler = XmlHelper.ReadBool(node.Attributes["showRuler"]);
			ct_CustomSheetView.topLeftCell = XmlHelper.ReadString(node.Attributes["topLeftCell"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "pane")
				{
					ct_CustomSheetView.pane = CT_Pane.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "selection")
				{
					ct_CustomSheetView.selection = CT_Selection.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "rowBreaks")
				{
					ct_CustomSheetView.rowBreaks = CT_PageBreak.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "colBreaks")
				{
					ct_CustomSheetView.colBreaks = CT_PageBreak.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pageMargins")
				{
					ct_CustomSheetView.pageMargins = CT_PageMargins.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "printOptions")
				{
					ct_CustomSheetView.printOptions = CT_PrintOptions.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pageSetup")
				{
					ct_CustomSheetView.pageSetup = CT_PageSetup.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "headerFooter")
				{
					ct_CustomSheetView.headerFooter = CT_HeaderFooter.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "autoFilter")
				{
					ct_CustomSheetView.autoFilter = CT_AutoFilter.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_CustomSheetView.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_CustomSheetView;
		}

		// Token: 0x06003271 RID: 12913 RVA: 0x0007EA94 File Offset: 0x0007CC94
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "guid", this.guid);
			XmlHelper.WriteAttribute(sw, "scale", this.scale);
			XmlHelper.WriteAttribute(sw, "colorId", this.colorId);
			XmlHelper.WriteAttribute(sw, "showPageBreaks", this.showPageBreaks, false);
			XmlHelper.WriteAttribute(sw, "showFormulas", this.showFormulas, false);
			XmlHelper.WriteAttribute(sw, "showGridLines", this.showGridLines, false);
			XmlHelper.WriteAttribute(sw, "showRowCol", this.showRowCol, false);
			XmlHelper.WriteAttribute(sw, "outlineSymbols", this.outlineSymbols);
			XmlHelper.WriteAttribute(sw, "zeroValues", this.zeroValues);
			XmlHelper.WriteAttribute(sw, "fitToPage", this.fitToPage, false);
			XmlHelper.WriteAttribute(sw, "printArea", this.printArea, false);
			XmlHelper.WriteAttribute(sw, "filter", this.filter, false);
			XmlHelper.WriteAttribute(sw, "showAutoFilter", this.showAutoFilter, false);
			XmlHelper.WriteAttribute(sw, "hiddenRows", this.hiddenRows, false);
			XmlHelper.WriteAttribute(sw, "hiddenColumns", this.hiddenColumns, false);
			XmlHelper.WriteAttribute(sw, "state", this.state.ToString());
			XmlHelper.WriteAttribute(sw, "filterUnique", this.filterUnique, false);
			XmlHelper.WriteAttribute(sw, "view", this.view.ToString());
			XmlHelper.WriteAttribute(sw, "showRuler", this.showRuler, false);
			XmlHelper.WriteAttribute(sw, "topLeftCell", this.topLeftCell);
			sw.Write(">");
			if (this.pane != null)
			{
				this.pane.Write(sw, "pane");
			}
			if (this.selection != null)
			{
				this.selection.Write(sw, "selection");
			}
			if (this.rowBreaks != null)
			{
				this.rowBreaks.Write(sw, "rowBreaks");
			}
			if (this.colBreaks != null)
			{
				this.colBreaks.Write(sw, "colBreaks");
			}
			if (this.pageMargins != null)
			{
				this.pageMargins.Write(sw, "pageMargins");
			}
			if (this.printOptions != null)
			{
				this.printOptions.Write(sw, "printOptions");
			}
			if (this.pageSetup != null)
			{
				this.pageSetup.Write(sw, "pageSetup");
			}
			if (this.headerFooter != null)
			{
				this.headerFooter.Write(sw, "headerFooter");
			}
			if (this.autoFilter != null)
			{
				this.autoFilter.Write(sw, "autoFilter");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x0400200F RID: 8207
		private CT_Pane paneField;

		// Token: 0x04002010 RID: 8208
		private CT_Selection selectionField;

		// Token: 0x04002011 RID: 8209
		private CT_PageBreak rowBreaksField;

		// Token: 0x04002012 RID: 8210
		private CT_PageBreak colBreaksField;

		// Token: 0x04002013 RID: 8211
		private CT_PageMargins pageMarginsField;

		// Token: 0x04002014 RID: 8212
		private CT_PrintOptions printOptionsField;

		// Token: 0x04002015 RID: 8213
		private CT_PageSetup pageSetupField;

		// Token: 0x04002016 RID: 8214
		private CT_HeaderFooter headerFooterField;

		// Token: 0x04002017 RID: 8215
		private CT_AutoFilter autoFilterField;

		// Token: 0x04002018 RID: 8216
		private CT_ExtensionList extLstField;

		// Token: 0x04002019 RID: 8217
		private string guidField = string.Empty;

		// Token: 0x0400201A RID: 8218
		private uint scaleField;

		// Token: 0x0400201B RID: 8219
		private uint colorIdField;

		// Token: 0x0400201C RID: 8220
		private bool showPageBreaksField;

		// Token: 0x0400201D RID: 8221
		private bool showFormulasField;

		// Token: 0x0400201E RID: 8222
		private bool showGridLinesField;

		// Token: 0x0400201F RID: 8223
		private bool showRowColField;

		// Token: 0x04002020 RID: 8224
		private bool outlineSymbolsField;

		// Token: 0x04002021 RID: 8225
		private bool zeroValuesField;

		// Token: 0x04002022 RID: 8226
		private bool fitToPageField;

		// Token: 0x04002023 RID: 8227
		private bool printAreaField;

		// Token: 0x04002024 RID: 8228
		private bool filterField;

		// Token: 0x04002025 RID: 8229
		private bool showAutoFilterField;

		// Token: 0x04002026 RID: 8230
		private bool hiddenRowsField;

		// Token: 0x04002027 RID: 8231
		private bool hiddenColumnsField;

		// Token: 0x04002028 RID: 8232
		private ST_SheetState stateField;

		// Token: 0x04002029 RID: 8233
		private bool filterUniqueField;

		// Token: 0x0400202A RID: 8234
		private ST_SheetViewType viewField;

		// Token: 0x0400202B RID: 8235
		private bool showRulerField;

		// Token: 0x0400202C RID: 8236
		private string topLeftCellField;
	}
}
