using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004DF RID: 1247
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_SheetView
	{
		// Token: 0x06003098 RID: 12440 RVA: 0x0007AA6C File Offset: 0x00078C6C
		public static CT_SheetView Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SheetView ct_SheetView = new CT_SheetView();
			ct_SheetView.windowProtection = XmlHelper.ReadBool(node.Attributes["windowProtection"]);
			ct_SheetView.showFormulas = XmlHelper.ReadBool(node.Attributes["showFormulas"]);
			if (node.Attributes["showGridLines"] == null)
			{
				ct_SheetView.showGridLines = true;
			}
			else
			{
				ct_SheetView.showGridLines = XmlHelper.ReadBool(node.Attributes["showGridLines"]);
			}
			if (node.Attributes["showRowColHeaders"] == null)
			{
				ct_SheetView.showRowColHeaders = true;
			}
			else
			{
				ct_SheetView.showRowColHeaders = XmlHelper.ReadBool(node.Attributes["showRowColHeaders"]);
			}
			if (node.Attributes["showZeros"] == null)
			{
				ct_SheetView.showZeros = true;
			}
			else
			{
				ct_SheetView.showZeros = XmlHelper.ReadBool(node.Attributes["showZeros"]);
			}
			ct_SheetView.rightToLeft = XmlHelper.ReadBool(node.Attributes["rightToLeft"]);
			ct_SheetView.tabSelected = XmlHelper.ReadBool(node.Attributes["tabSelected"]);
			ct_SheetView.showRuler = XmlHelper.ReadBool(node.Attributes["showRuler"]);
			ct_SheetView.showOutlineSymbols = XmlHelper.ReadBool(node.Attributes["showOutlineSymbols"]);
			ct_SheetView.defaultGridColor = XmlHelper.ReadBool(node.Attributes["defaultGridColor"]);
			if (node.Attributes["showWhiteSpace"] == null)
			{
				ct_SheetView.showWhiteSpace = true;
			}
			else
			{
				ct_SheetView.showWhiteSpace = XmlHelper.ReadBool(node.Attributes["showWhiteSpace"]);
			}
			if (node.Attributes["view"] != null)
			{
				ct_SheetView.view = (ST_SheetViewType)Enum.Parse(typeof(ST_SheetViewType), node.Attributes["view"].Value);
			}
			ct_SheetView.topLeftCell = XmlHelper.ReadString(node.Attributes["topLeftCell"]);
			ct_SheetView.colorId = XmlHelper.ReadUInt(node.Attributes["colorId"]);
			ct_SheetView.zoomScale = XmlHelper.ReadUInt(node.Attributes["zoomScale"]);
			ct_SheetView.zoomScaleNormal = XmlHelper.ReadUInt(node.Attributes["zoomScaleNormal"]);
			ct_SheetView.zoomScaleSheetLayoutView = XmlHelper.ReadUInt(node.Attributes["zoomScaleSheetLayoutView"]);
			ct_SheetView.zoomScalePageLayoutView = XmlHelper.ReadUInt(node.Attributes["zoomScalePageLayoutView"]);
			ct_SheetView.workbookViewId = XmlHelper.ReadUInt(node.Attributes["workbookViewId"]);
			ct_SheetView.selection = new List<CT_Selection>();
			ct_SheetView.pivotSelection = new List<CT_PivotSelection>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "pane")
				{
					ct_SheetView.pane = CT_Pane.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_SheetView.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "selection")
				{
					ct_SheetView.selection.Add(CT_Selection.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "pivotSelection")
				{
					ct_SheetView.pivotSelection.Add(CT_PivotSelection.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_SheetView;
		}

		// Token: 0x06003099 RID: 12441 RVA: 0x0007AE08 File Offset: 0x00079008
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "windowProtection", this.windowProtection, false);
			XmlHelper.WriteAttribute(sw, "showFormulas", this.showFormulas, false);
			if (!this.showGridLines)
			{
				XmlHelper.WriteAttribute(sw, "showGridLines", this.showGridLines);
			}
			if (!this.showRowColHeaders)
			{
				XmlHelper.WriteAttribute(sw, "showRowColHeaders", this.showRowColHeaders);
			}
			if (!this.showZeros)
			{
				XmlHelper.WriteAttribute(sw, "showZeros", this.showZeros);
			}
			XmlHelper.WriteAttribute(sw, "rightToLeft", this.rightToLeft, false);
			XmlHelper.WriteAttribute(sw, "tabSelected", this.tabSelected, false);
			XmlHelper.WriteAttribute(sw, "showRuler", this.showRuler, false);
			XmlHelper.WriteAttribute(sw, "showOutlineSymbols", this.showOutlineSymbols, false);
			XmlHelper.WriteAttribute(sw, "defaultGridColor", this.defaultGridColor, false);
			if (!this.showWhiteSpace)
			{
				XmlHelper.WriteAttribute(sw, "showWhiteSpace", this.showWhiteSpace);
			}
			if (this.view != ST_SheetViewType.normal)
			{
				XmlHelper.WriteAttribute(sw, "view", this.view.ToString());
			}
			XmlHelper.WriteAttribute(sw, "topLeftCell", this.topLeftCell);
			XmlHelper.WriteAttribute(sw, "colorId", this.colorId);
			XmlHelper.WriteAttribute(sw, "zoomScale", this.zoomScale);
			XmlHelper.WriteAttribute(sw, "zoomScaleNormal", this.zoomScaleNormal);
			XmlHelper.WriteAttribute(sw, "zoomScaleSheetLayoutView", this.zoomScaleSheetLayoutView);
			XmlHelper.WriteAttribute(sw, "zoomScalePageLayoutView", this.zoomScalePageLayoutView);
			XmlHelper.WriteAttribute(sw, "workbookViewId", this.workbookViewId, true);
			sw.Write(">");
			if (this.pane != null)
			{
				this.pane.Write(sw, "pane");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			if (this.selection != null)
			{
				foreach (CT_Selection ct_Selection in this.selection)
				{
					ct_Selection.Write(sw, "selection");
				}
			}
			if (this.pivotSelection != null)
			{
				foreach (CT_PivotSelection ct_PivotSelection in this.pivotSelection)
				{
					ct_PivotSelection.Write(sw, "pivotSelection");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x0600309A RID: 12442 RVA: 0x0007B098 File Offset: 0x00079298
		public CT_SheetView()
		{
			this.pivotSelectionField = new List<CT_PivotSelection>();
			this.selectionField = new List<CT_Selection>();
			this.windowProtectionField = false;
			this.showFormulasField = false;
			this.showGridLinesField = true;
			this.showRowColHeadersField = true;
			this.showZerosField = true;
			this.rightToLeftField = false;
			this.tabSelectedField = false;
			this.showRulerField = true;
			this.showOutlineSymbolsField = true;
			this.defaultGridColorField = true;
			this.showWhiteSpaceField = true;
			this.viewField = ST_SheetViewType.normal;
			this.colorIdField = 64U;
			this.zoomScaleField = 100U;
			this.zoomScaleNormalField = 0U;
			this.zoomScaleSheetLayoutViewField = 0U;
			this.zoomScalePageLayoutViewField = 0U;
		}

		// Token: 0x0600309B RID: 12443 RVA: 0x0007B13A File Offset: 0x0007933A
		public bool IsSetPane()
		{
			return this.paneField != null;
		}

		// Token: 0x0600309C RID: 12444 RVA: 0x0007B148 File Offset: 0x00079348
		public CT_Pane AddNewPane()
		{
			this.paneField = new CT_Pane();
			return this.paneField;
		}

		// Token: 0x0600309D RID: 12445 RVA: 0x0007B15C File Offset: 0x0007935C
		public CT_Selection AddNewSelection()
		{
			if (this.selectionField == null)
			{
				this.selectionField = new List<CT_Selection>();
			}
			CT_Selection ct_Selection = new CT_Selection();
			this.selectionField.Add(ct_Selection);
			return ct_Selection;
		}

		// Token: 0x0600309E RID: 12446 RVA: 0x0007B18F File Offset: 0x0007938F
		public void UnsetPane()
		{
			this.paneField = null;
		}

		// Token: 0x0600309F RID: 12447 RVA: 0x0007B198 File Offset: 0x00079398
		public CT_Selection GetSelectionArray(int index)
		{
			return this.selectionField[index];
		}

		// Token: 0x060030A0 RID: 12448 RVA: 0x0007B1A8 File Offset: 0x000793A8
		public CT_Selection InsertNewSelection(int index)
		{
			CT_Selection ct_Selection = new CT_Selection();
			this.selectionField.Insert(index, ct_Selection);
			return ct_Selection;
		}

		// Token: 0x060030A1 RID: 12449 RVA: 0x0007B1C9 File Offset: 0x000793C9
		public int SizeOfSelectionArray()
		{
			return this.selectionField.Count;
		}

		// Token: 0x060030A2 RID: 12450 RVA: 0x0007B1D6 File Offset: 0x000793D6
		public void SetSelectionArray(List<CT_Selection> selectionArray)
		{
			this.selectionField = selectionArray;
		}

		// Token: 0x170011B2 RID: 4530
		// (get) Token: 0x060030A3 RID: 12451 RVA: 0x0007B1DF File Offset: 0x000793DF
		// (set) Token: 0x060030A4 RID: 12452 RVA: 0x0007B1E7 File Offset: 0x000793E7
		[XmlElement]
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

		// Token: 0x170011B3 RID: 4531
		// (get) Token: 0x060030A5 RID: 12453 RVA: 0x0007B1F0 File Offset: 0x000793F0
		// (set) Token: 0x060030A6 RID: 12454 RVA: 0x0007B1F8 File Offset: 0x000793F8
		[XmlElement]
		public List<CT_Selection> selection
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

		// Token: 0x170011B4 RID: 4532
		// (get) Token: 0x060030A7 RID: 12455 RVA: 0x0007B201 File Offset: 0x00079401
		// (set) Token: 0x060030A8 RID: 12456 RVA: 0x0007B209 File Offset: 0x00079409
		[XmlElement]
		public List<CT_PivotSelection> pivotSelection
		{
			get
			{
				return this.pivotSelectionField;
			}
			set
			{
				this.pivotSelectionField = value;
			}
		}

		// Token: 0x170011B5 RID: 4533
		// (get) Token: 0x060030A9 RID: 12457 RVA: 0x0007B212 File Offset: 0x00079412
		// (set) Token: 0x060030AA RID: 12458 RVA: 0x0007B21A File Offset: 0x0007941A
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

		// Token: 0x170011B6 RID: 4534
		// (get) Token: 0x060030AB RID: 12459 RVA: 0x0007B223 File Offset: 0x00079423
		// (set) Token: 0x060030AC RID: 12460 RVA: 0x0007B22B File Offset: 0x0007942B
		[DefaultValue(false)]
		[XmlAttribute]
		public bool windowProtection
		{
			get
			{
				return this.windowProtectionField;
			}
			set
			{
				this.windowProtectionField = value;
			}
		}

		// Token: 0x170011B7 RID: 4535
		// (get) Token: 0x060030AD RID: 12461 RVA: 0x0007B234 File Offset: 0x00079434
		// (set) Token: 0x060030AE RID: 12462 RVA: 0x0007B23C File Offset: 0x0007943C
		[XmlAttribute]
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

		// Token: 0x170011B8 RID: 4536
		// (get) Token: 0x060030AF RID: 12463 RVA: 0x0007B245 File Offset: 0x00079445
		// (set) Token: 0x060030B0 RID: 12464 RVA: 0x0007B24D File Offset: 0x0007944D
		[DefaultValue(true)]
		[XmlAttribute]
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

		// Token: 0x170011B9 RID: 4537
		// (get) Token: 0x060030B1 RID: 12465 RVA: 0x0007B256 File Offset: 0x00079456
		// (set) Token: 0x060030B2 RID: 12466 RVA: 0x0007B25E File Offset: 0x0007945E
		[XmlAttribute]
		[DefaultValue(true)]
		public bool showRowColHeaders
		{
			get
			{
				return this.showRowColHeadersField;
			}
			set
			{
				this.showRowColHeadersField = value;
			}
		}

		// Token: 0x170011BA RID: 4538
		// (get) Token: 0x060030B3 RID: 12467 RVA: 0x0007B267 File Offset: 0x00079467
		// (set) Token: 0x060030B4 RID: 12468 RVA: 0x0007B26F File Offset: 0x0007946F
		[XmlAttribute]
		[DefaultValue(true)]
		public bool showZeros
		{
			get
			{
				return this.showZerosField;
			}
			set
			{
				this.showZerosField = value;
			}
		}

		// Token: 0x170011BB RID: 4539
		// (get) Token: 0x060030B5 RID: 12469 RVA: 0x0007B278 File Offset: 0x00079478
		// (set) Token: 0x060030B6 RID: 12470 RVA: 0x0007B280 File Offset: 0x00079480
		[DefaultValue(false)]
		[XmlAttribute]
		public bool rightToLeft
		{
			get
			{
				return this.rightToLeftField;
			}
			set
			{
				this.rightToLeftField = value;
			}
		}

		// Token: 0x170011BC RID: 4540
		// (get) Token: 0x060030B7 RID: 12471 RVA: 0x0007B289 File Offset: 0x00079489
		// (set) Token: 0x060030B8 RID: 12472 RVA: 0x0007B291 File Offset: 0x00079491
		[XmlAttribute]
		[DefaultValue(false)]
		public bool tabSelected
		{
			get
			{
				return this.tabSelectedField;
			}
			set
			{
				this.tabSelectedField = value;
			}
		}

		// Token: 0x170011BD RID: 4541
		// (get) Token: 0x060030B9 RID: 12473 RVA: 0x0007B29A File Offset: 0x0007949A
		// (set) Token: 0x060030BA RID: 12474 RVA: 0x0007B2A2 File Offset: 0x000794A2
		[XmlAttribute]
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

		// Token: 0x170011BE RID: 4542
		// (get) Token: 0x060030BB RID: 12475 RVA: 0x0007B2AB File Offset: 0x000794AB
		// (set) Token: 0x060030BC RID: 12476 RVA: 0x0007B2B3 File Offset: 0x000794B3
		[DefaultValue(true)]
		[XmlAttribute]
		public bool showOutlineSymbols
		{
			get
			{
				return this.showOutlineSymbolsField;
			}
			set
			{
				this.showOutlineSymbolsField = value;
			}
		}

		// Token: 0x170011BF RID: 4543
		// (get) Token: 0x060030BD RID: 12477 RVA: 0x0007B2BC File Offset: 0x000794BC
		// (set) Token: 0x060030BE RID: 12478 RVA: 0x0007B2C4 File Offset: 0x000794C4
		[XmlAttribute]
		[DefaultValue(true)]
		public bool defaultGridColor
		{
			get
			{
				return this.defaultGridColorField;
			}
			set
			{
				this.defaultGridColorField = value;
			}
		}

		// Token: 0x170011C0 RID: 4544
		// (get) Token: 0x060030BF RID: 12479 RVA: 0x0007B2CD File Offset: 0x000794CD
		// (set) Token: 0x060030C0 RID: 12480 RVA: 0x0007B2D5 File Offset: 0x000794D5
		[DefaultValue(true)]
		[XmlAttribute]
		public bool showWhiteSpace
		{
			get
			{
				return this.showWhiteSpaceField;
			}
			set
			{
				this.showWhiteSpaceField = value;
			}
		}

		// Token: 0x170011C1 RID: 4545
		// (get) Token: 0x060030C1 RID: 12481 RVA: 0x0007B2DE File Offset: 0x000794DE
		// (set) Token: 0x060030C2 RID: 12482 RVA: 0x0007B2E6 File Offset: 0x000794E6
		[DefaultValue(ST_SheetViewType.normal)]
		[XmlAttribute]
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

		// Token: 0x170011C2 RID: 4546
		// (get) Token: 0x060030C3 RID: 12483 RVA: 0x0007B2EF File Offset: 0x000794EF
		// (set) Token: 0x060030C4 RID: 12484 RVA: 0x0007B2F7 File Offset: 0x000794F7
		[XmlAttribute]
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

		// Token: 0x170011C3 RID: 4547
		// (get) Token: 0x060030C5 RID: 12485 RVA: 0x0007B300 File Offset: 0x00079500
		// (set) Token: 0x060030C6 RID: 12486 RVA: 0x0007B308 File Offset: 0x00079508
		[XmlAttribute]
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

		// Token: 0x170011C4 RID: 4548
		// (get) Token: 0x060030C7 RID: 12487 RVA: 0x0007B311 File Offset: 0x00079511
		// (set) Token: 0x060030C8 RID: 12488 RVA: 0x0007B319 File Offset: 0x00079519
		[DefaultValue(typeof(uint), "100")]
		[XmlAttribute]
		public uint zoomScale
		{
			get
			{
				return this.zoomScaleField;
			}
			set
			{
				this.zoomScaleField = value;
			}
		}

		// Token: 0x170011C5 RID: 4549
		// (get) Token: 0x060030C9 RID: 12489 RVA: 0x0007B322 File Offset: 0x00079522
		// (set) Token: 0x060030CA RID: 12490 RVA: 0x0007B32A File Offset: 0x0007952A
		[XmlAttribute]
		[DefaultValue(typeof(uint), "0")]
		public uint zoomScaleNormal
		{
			get
			{
				return this.zoomScaleNormalField;
			}
			set
			{
				this.zoomScaleNormalField = value;
			}
		}

		// Token: 0x170011C6 RID: 4550
		// (get) Token: 0x060030CB RID: 12491 RVA: 0x0007B333 File Offset: 0x00079533
		// (set) Token: 0x060030CC RID: 12492 RVA: 0x0007B33B File Offset: 0x0007953B
		[XmlAttribute]
		[DefaultValue(typeof(uint), "0")]
		public uint zoomScaleSheetLayoutView
		{
			get
			{
				return this.zoomScaleSheetLayoutViewField;
			}
			set
			{
				this.zoomScaleSheetLayoutViewField = value;
			}
		}

		// Token: 0x170011C7 RID: 4551
		// (get) Token: 0x060030CD RID: 12493 RVA: 0x0007B344 File Offset: 0x00079544
		// (set) Token: 0x060030CE RID: 12494 RVA: 0x0007B34C File Offset: 0x0007954C
		[XmlAttribute]
		[DefaultValue(typeof(uint), "0")]
		public uint zoomScalePageLayoutView
		{
			get
			{
				return this.zoomScalePageLayoutViewField;
			}
			set
			{
				this.zoomScalePageLayoutViewField = value;
			}
		}

		// Token: 0x170011C8 RID: 4552
		// (get) Token: 0x060030CF RID: 12495 RVA: 0x0007B355 File Offset: 0x00079555
		// (set) Token: 0x060030D0 RID: 12496 RVA: 0x0007B35D File Offset: 0x0007955D
		[XmlAttribute]
		public uint workbookViewId
		{
			get
			{
				return this.workbookViewIdField;
			}
			set
			{
				this.workbookViewIdField = value;
			}
		}

		// Token: 0x04001F4C RID: 8012
		private CT_Pane paneField;

		// Token: 0x04001F4D RID: 8013
		private List<CT_Selection> selectionField;

		// Token: 0x04001F4E RID: 8014
		private List<CT_PivotSelection> pivotSelectionField;

		// Token: 0x04001F4F RID: 8015
		private CT_ExtensionList extLstField;

		// Token: 0x04001F50 RID: 8016
		private bool windowProtectionField;

		// Token: 0x04001F51 RID: 8017
		private bool showFormulasField;

		// Token: 0x04001F52 RID: 8018
		private bool showGridLinesField;

		// Token: 0x04001F53 RID: 8019
		private bool showRowColHeadersField;

		// Token: 0x04001F54 RID: 8020
		private bool showZerosField;

		// Token: 0x04001F55 RID: 8021
		private bool rightToLeftField;

		// Token: 0x04001F56 RID: 8022
		private bool tabSelectedField;

		// Token: 0x04001F57 RID: 8023
		private bool showRulerField;

		// Token: 0x04001F58 RID: 8024
		private bool showOutlineSymbolsField;

		// Token: 0x04001F59 RID: 8025
		private bool defaultGridColorField;

		// Token: 0x04001F5A RID: 8026
		private bool showWhiteSpaceField;

		// Token: 0x04001F5B RID: 8027
		private ST_SheetViewType viewField;

		// Token: 0x04001F5C RID: 8028
		private string topLeftCellField;

		// Token: 0x04001F5D RID: 8029
		private uint colorIdField;

		// Token: 0x04001F5E RID: 8030
		private uint zoomScaleField;

		// Token: 0x04001F5F RID: 8031
		private uint zoomScaleNormalField;

		// Token: 0x04001F60 RID: 8032
		private uint zoomScaleSheetLayoutViewField;

		// Token: 0x04001F61 RID: 8033
		private uint zoomScalePageLayoutViewField;

		// Token: 0x04001F62 RID: 8034
		private uint workbookViewIdField;
	}
}
