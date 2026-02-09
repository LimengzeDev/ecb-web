using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000522 RID: 1314
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot("chartsheet", Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = false)]
	[Serializable]
	public class CT_Chartsheet
	{
		// Token: 0x06003419 RID: 13337 RVA: 0x00082F4C File Offset: 0x0008114C
		public static CT_Chartsheet Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Chartsheet ct_Chartsheet = new CT_Chartsheet();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "sheetPr")
				{
					ct_Chartsheet.sheetPr = CT_ChartsheetPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sheetViews")
				{
					ct_Chartsheet.sheetViews = CT_ChartsheetViews.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sheetProtection")
				{
					ct_Chartsheet.sheetProtection = CT_ChartsheetProtection.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "customSheetViews")
				{
					ct_Chartsheet.customSheetViews = CT_CustomChartsheetViews.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pageMargins")
				{
					ct_Chartsheet.pageMargins = CT_PageMargins.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pageSetup")
				{
					ct_Chartsheet.pageSetup = CT_CsPageSetup.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "headerFooter")
				{
					ct_Chartsheet.headerFooter = CT_HeaderFooter.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "drawing")
				{
					ct_Chartsheet.drawing = CT_Drawing.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "legacyDrawing")
				{
					ct_Chartsheet.legacyDrawing = CT_LegacyDrawing.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "legacyDrawingHF")
				{
					ct_Chartsheet.legacyDrawingHF = CT_LegacyDrawing.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "picture")
				{
					ct_Chartsheet.picture = CT_SheetBackgroundPicture.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "webPublishItems")
				{
					ct_Chartsheet.webPublishItems = CT_WebPublishItems.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_Chartsheet.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Chartsheet;
		}

		// Token: 0x0600341A RID: 13338 RVA: 0x00083184 File Offset: 0x00081384
		internal void Write(Stream stream)
		{
			using (StreamWriter streamWriter = new StreamWriter(stream))
			{
				streamWriter.Write("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
				streamWriter.Write("<chartsheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\"");
				streamWriter.Write(" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\"");
				streamWriter.Write(">");
				if (this.sheetPr != null)
				{
					this.sheetPr.Write(streamWriter, "sheetPr");
				}
				if (this.sheetViews != null)
				{
					this.sheetViews.Write(streamWriter, "sheetViews");
				}
				if (this.sheetProtection != null)
				{
					this.sheetProtection.Write(streamWriter, "sheetProtection");
				}
				if (this.customSheetViews != null)
				{
					this.customSheetViews.Write(streamWriter, "customSheetViews");
				}
				if (this.pageMargins != null)
				{
					this.pageMargins.Write(streamWriter, "pageMargins");
				}
				if (this.pageSetup != null)
				{
					this.pageSetup.Write(streamWriter, "pageSetup");
				}
				if (this.headerFooter != null)
				{
					this.headerFooter.Write(streamWriter, "headerFooter");
				}
				if (this.drawing != null)
				{
					this.drawing.Write(streamWriter, "drawing");
				}
				if (this.legacyDrawing != null)
				{
					this.legacyDrawing.Write(streamWriter, "legacyDrawing");
				}
				if (this.legacyDrawingHF != null)
				{
					this.legacyDrawingHF.Write(streamWriter, "legacyDrawingHF");
				}
				if (this.picture != null)
				{
					this.picture.Write(streamWriter, "picture");
				}
				if (this.webPublishItems != null)
				{
					this.webPublishItems.Write(streamWriter, "webPublishItems");
				}
				if (this.extLst != null)
				{
					this.extLst.Write(streamWriter, "extLst");
				}
				streamWriter.Write("</chartsheet>");
			}
		}

		// Token: 0x1700131B RID: 4891
		// (get) Token: 0x0600341B RID: 13339 RVA: 0x0008333C File Offset: 0x0008153C
		// (set) Token: 0x0600341C RID: 13340 RVA: 0x00083344 File Offset: 0x00081544
		[XmlElement]
		public CT_ChartsheetPr sheetPr
		{
			get
			{
				return this.sheetPrField;
			}
			set
			{
				this.sheetPrField = value;
			}
		}

		// Token: 0x1700131C RID: 4892
		// (get) Token: 0x0600341D RID: 13341 RVA: 0x0008334D File Offset: 0x0008154D
		// (set) Token: 0x0600341E RID: 13342 RVA: 0x00083355 File Offset: 0x00081555
		[XmlElement]
		public CT_ChartsheetViews sheetViews
		{
			get
			{
				return this.sheetViewsField;
			}
			set
			{
				this.sheetViewsField = value;
			}
		}

		// Token: 0x1700131D RID: 4893
		// (get) Token: 0x0600341F RID: 13343 RVA: 0x0008335E File Offset: 0x0008155E
		// (set) Token: 0x06003420 RID: 13344 RVA: 0x00083366 File Offset: 0x00081566
		[XmlElement]
		public CT_ChartsheetProtection sheetProtection
		{
			get
			{
				return this.sheetProtectionField;
			}
			set
			{
				this.sheetProtectionField = value;
			}
		}

		// Token: 0x1700131E RID: 4894
		// (get) Token: 0x06003421 RID: 13345 RVA: 0x0008336F File Offset: 0x0008156F
		// (set) Token: 0x06003422 RID: 13346 RVA: 0x00083377 File Offset: 0x00081577
		[XmlElement]
		public CT_CustomChartsheetViews customSheetViews
		{
			get
			{
				return this.customSheetViewsField;
			}
			set
			{
				this.customSheetViewsField = value;
			}
		}

		// Token: 0x1700131F RID: 4895
		// (get) Token: 0x06003423 RID: 13347 RVA: 0x00083380 File Offset: 0x00081580
		// (set) Token: 0x06003424 RID: 13348 RVA: 0x00083388 File Offset: 0x00081588
		[XmlElement]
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

		// Token: 0x17001320 RID: 4896
		// (get) Token: 0x06003425 RID: 13349 RVA: 0x00083391 File Offset: 0x00081591
		// (set) Token: 0x06003426 RID: 13350 RVA: 0x00083399 File Offset: 0x00081599
		[XmlElement]
		public CT_CsPageSetup pageSetup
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

		// Token: 0x17001321 RID: 4897
		// (get) Token: 0x06003427 RID: 13351 RVA: 0x000833A2 File Offset: 0x000815A2
		// (set) Token: 0x06003428 RID: 13352 RVA: 0x000833AA File Offset: 0x000815AA
		[XmlElement]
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

		// Token: 0x17001322 RID: 4898
		// (get) Token: 0x06003429 RID: 13353 RVA: 0x000833B3 File Offset: 0x000815B3
		// (set) Token: 0x0600342A RID: 13354 RVA: 0x000833BB File Offset: 0x000815BB
		[XmlElement]
		public CT_Drawing drawing
		{
			get
			{
				return this.drawingField;
			}
			set
			{
				this.drawingField = value;
			}
		}

		// Token: 0x17001323 RID: 4899
		// (get) Token: 0x0600342B RID: 13355 RVA: 0x000833C4 File Offset: 0x000815C4
		// (set) Token: 0x0600342C RID: 13356 RVA: 0x000833CC File Offset: 0x000815CC
		[XmlElement]
		public CT_LegacyDrawing legacyDrawing
		{
			get
			{
				return this.legacyDrawingField;
			}
			set
			{
				this.legacyDrawingField = value;
			}
		}

		// Token: 0x17001324 RID: 4900
		// (get) Token: 0x0600342D RID: 13357 RVA: 0x000833D5 File Offset: 0x000815D5
		// (set) Token: 0x0600342E RID: 13358 RVA: 0x000833DD File Offset: 0x000815DD
		[XmlElement]
		public CT_LegacyDrawing legacyDrawingHF
		{
			get
			{
				return this.legacyDrawingHFField;
			}
			set
			{
				this.legacyDrawingHFField = value;
			}
		}

		// Token: 0x17001325 RID: 4901
		// (get) Token: 0x0600342F RID: 13359 RVA: 0x000833E6 File Offset: 0x000815E6
		// (set) Token: 0x06003430 RID: 13360 RVA: 0x000833EE File Offset: 0x000815EE
		[XmlElement]
		public CT_SheetBackgroundPicture picture
		{
			get
			{
				return this.pictureField;
			}
			set
			{
				this.pictureField = value;
			}
		}

		// Token: 0x17001326 RID: 4902
		// (get) Token: 0x06003431 RID: 13361 RVA: 0x000833F7 File Offset: 0x000815F7
		// (set) Token: 0x06003432 RID: 13362 RVA: 0x000833FF File Offset: 0x000815FF
		[XmlElement]
		public CT_WebPublishItems webPublishItems
		{
			get
			{
				return this.webPublishItemsField;
			}
			set
			{
				this.webPublishItemsField = value;
			}
		}

		// Token: 0x17001327 RID: 4903
		// (get) Token: 0x06003433 RID: 13363 RVA: 0x00083408 File Offset: 0x00081608
		// (set) Token: 0x06003434 RID: 13364 RVA: 0x00083410 File Offset: 0x00081610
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

		// Token: 0x04002142 RID: 8514
		private CT_ChartsheetPr sheetPrField;

		// Token: 0x04002143 RID: 8515
		private CT_ChartsheetViews sheetViewsField;

		// Token: 0x04002144 RID: 8516
		private CT_ChartsheetProtection sheetProtectionField;

		// Token: 0x04002145 RID: 8517
		private CT_CustomChartsheetViews customSheetViewsField;

		// Token: 0x04002146 RID: 8518
		private CT_PageMargins pageMarginsField;

		// Token: 0x04002147 RID: 8519
		private CT_CsPageSetup pageSetupField;

		// Token: 0x04002148 RID: 8520
		private CT_HeaderFooter headerFooterField;

		// Token: 0x04002149 RID: 8521
		private CT_Drawing drawingField;

		// Token: 0x0400214A RID: 8522
		private CT_LegacyDrawing legacyDrawingField;

		// Token: 0x0400214B RID: 8523
		private CT_LegacyDrawing legacyDrawingHFField;

		// Token: 0x0400214C RID: 8524
		private CT_SheetBackgroundPicture pictureField;

		// Token: 0x0400214D RID: 8525
		private CT_WebPublishItems webPublishItemsField;

		// Token: 0x0400214E RID: 8526
		private CT_ExtensionList extLstField;
	}
}
