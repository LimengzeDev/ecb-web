using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000287 RID: 647
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", ElementName = "workbook", IsNullable = false)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_Workbook
	{
		// Token: 0x06001D39 RID: 7481 RVA: 0x00045A2C File Offset: 0x00043C2C
		public static CT_Workbook Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Workbook ct_Workbook = new CT_Workbook();
			ct_Workbook.fileRecoveryPr = new List<CT_FileRecoveryPr>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "fileVersion")
				{
					ct_Workbook.fileVersion = CT_FileVersion.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "fileSharing")
				{
					ct_Workbook.fileSharing = CT_FileSharing.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "workbookPr")
				{
					ct_Workbook.workbookPr = CT_WorkbookPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "workbookProtection")
				{
					ct_Workbook.workbookProtection = CT_WorkbookProtection.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "bookViews")
				{
					ct_Workbook.bookViews = CT_BookViews.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sheets")
				{
					ct_Workbook.sheets = CT_Sheets.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "functionGroups")
				{
					ct_Workbook.functionGroups = CT_FunctionGroups.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "externalReferences")
				{
					ct_Workbook.externalReferences = CT_ExternalReferences.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "definedNames")
				{
					ct_Workbook.definedNames = CT_DefinedNames.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "calcPr")
				{
					ct_Workbook.calcPr = CT_CalcPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "oleSize")
				{
					ct_Workbook.oleSize = CT_OleSize.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "customWorkbookViews")
				{
					ct_Workbook.customWorkbookViews = CT_CustomWorkbookViews.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pivotCaches")
				{
					ct_Workbook.pivotCaches = CT_PivotCaches.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "smartTagPr")
				{
					ct_Workbook.smartTagPr = CT_SmartTagPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "smartTagTypes")
				{
					ct_Workbook.smartTagTypes = CT_SmartTagTypes.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "webPublishing")
				{
					ct_Workbook.webPublishing = CT_WebPublishing.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "webPublishObjects")
				{
					ct_Workbook.webPublishObjects = CT_WebPublishObjects.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_Workbook.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "fileRecoveryPr")
				{
					ct_Workbook.fileRecoveryPr.Add(CT_FileRecoveryPr.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Workbook;
		}

		// Token: 0x06001D3A RID: 7482 RVA: 0x00045D4C File Offset: 0x00043F4C
		internal void Write(StreamWriter sw)
		{
			sw.Write("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
			sw.Write("<workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\">");
			if (this.fileVersion != null)
			{
				this.fileVersion.Write(sw, "fileVersion");
			}
			if (this.fileSharing != null)
			{
				this.fileSharing.Write(sw, "fileSharing");
			}
			if (this.workbookPr != null)
			{
				this.workbookPr.Write(sw, "workbookPr");
			}
			if (this.workbookProtection != null)
			{
				this.workbookProtection.Write(sw, "workbookProtection");
			}
			if (this.bookViews != null)
			{
				this.bookViews.Write(sw, "bookViews");
			}
			if (this.sheets != null)
			{
				this.sheets.Write(sw, "sheets");
			}
			if (this.functionGroups != null)
			{
				this.functionGroups.Write(sw, "functionGroups");
			}
			if (this.externalReferences != null)
			{
				this.externalReferences.Write(sw, "externalReferences");
			}
			if (this.definedNames != null)
			{
				this.definedNames.Write(sw, "definedNames");
			}
			if (this.calcPr != null)
			{
				this.calcPr.Write(sw, "calcPr");
			}
			if (this.oleSize != null)
			{
				this.oleSize.Write(sw, "oleSize");
			}
			if (this.customWorkbookViews != null)
			{
				this.customWorkbookViews.Write(sw, "customWorkbookViews");
			}
			if (this.pivotCaches != null)
			{
				this.pivotCaches.Write(sw, "pivotCaches");
			}
			if (this.smartTagPr != null)
			{
				this.smartTagPr.Write(sw, "smartTagPr");
			}
			if (this.smartTagTypes != null)
			{
				this.smartTagTypes.Write(sw, "smartTagTypes");
			}
			if (this.webPublishing != null)
			{
				this.webPublishing.Write(sw, "webPublishing");
			}
			if (this.webPublishObjects != null)
			{
				this.webPublishObjects.Write(sw, "webPublishObjects");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			if (this.fileRecoveryPr != null)
			{
				foreach (CT_FileRecoveryPr ct_FileRecoveryPr in this.fileRecoveryPr)
				{
					ct_FileRecoveryPr.Write(sw, "fileRecoveryPr");
				}
			}
			sw.Write("</workbook>");
		}

		// Token: 0x06001D3B RID: 7483 RVA: 0x00045F90 File Offset: 0x00044190
		public CT_WorkbookPr AddNewWorkbookPr()
		{
			this.workbookPrField = new CT_WorkbookPr();
			return this.workbookPrField;
		}

		// Token: 0x06001D3C RID: 7484 RVA: 0x00045FA3 File Offset: 0x000441A3
		public CT_CalcPr AddNewCalcPr()
		{
			this.calcPrField = new CT_CalcPr();
			return this.calcPrField;
		}

		// Token: 0x06001D3D RID: 7485 RVA: 0x00045FB6 File Offset: 0x000441B6
		public CT_Sheets AddNewSheets()
		{
			this.sheetsField = new CT_Sheets();
			return this.sheetsField;
		}

		// Token: 0x06001D3E RID: 7486 RVA: 0x00045FC9 File Offset: 0x000441C9
		public CT_BookViews AddNewBookViews()
		{
			this.bookViewsField = new CT_BookViews();
			return this.bookViewsField;
		}

		// Token: 0x06001D3F RID: 7487 RVA: 0x00045FDC File Offset: 0x000441DC
		public bool IsSetWorkbookPr()
		{
			return this.workbookPrField != null;
		}

		// Token: 0x06001D40 RID: 7488 RVA: 0x00045FEA File Offset: 0x000441EA
		public bool IsSetCalcPr()
		{
			return this.calcPrField != null;
		}

		// Token: 0x06001D41 RID: 7489 RVA: 0x00045FF8 File Offset: 0x000441F8
		public bool IsSetSheets()
		{
			return this.sheetsField != null;
		}

		// Token: 0x06001D42 RID: 7490 RVA: 0x00046006 File Offset: 0x00044206
		public bool IsSetBookViews()
		{
			return this.bookViewsField != null;
		}

		// Token: 0x06001D43 RID: 7491 RVA: 0x00046014 File Offset: 0x00044214
		public bool IsSetExternalReferences()
		{
			return this.externalReferencesField != null;
		}

		// Token: 0x06001D44 RID: 7492 RVA: 0x00046022 File Offset: 0x00044222
		public bool IsSetDefinedNames()
		{
			return this.definedNamesField != null;
		}

		// Token: 0x06001D45 RID: 7493 RVA: 0x00046030 File Offset: 0x00044230
		public CT_DefinedNames AddNewDefinedNames()
		{
			this.definedNamesField = new CT_DefinedNames();
			return this.definedNamesField;
		}

		// Token: 0x06001D46 RID: 7494 RVA: 0x00046043 File Offset: 0x00044243
		public void SetDefinedNames(CT_DefinedNames definedNames)
		{
			this.definedNamesField = definedNames;
		}

		// Token: 0x06001D47 RID: 7495 RVA: 0x0004604C File Offset: 0x0004424C
		public void unsetDefinedNames()
		{
			this.definedNamesField = null;
		}

		// Token: 0x17000AD1 RID: 2769
		// (get) Token: 0x06001D48 RID: 7496 RVA: 0x00046055 File Offset: 0x00044255
		// (set) Token: 0x06001D49 RID: 7497 RVA: 0x0004605D File Offset: 0x0004425D
		[XmlElement]
		public CT_FileVersion fileVersion
		{
			get
			{
				return this.fileVersionField;
			}
			set
			{
				this.fileVersionField = value;
			}
		}

		// Token: 0x17000AD2 RID: 2770
		// (get) Token: 0x06001D4A RID: 7498 RVA: 0x00046066 File Offset: 0x00044266
		// (set) Token: 0x06001D4B RID: 7499 RVA: 0x0004606E File Offset: 0x0004426E
		[XmlElement]
		public CT_FileSharing fileSharing
		{
			get
			{
				return this.fileSharingField;
			}
			set
			{
				this.fileSharingField = value;
			}
		}

		// Token: 0x17000AD3 RID: 2771
		// (get) Token: 0x06001D4C RID: 7500 RVA: 0x00046077 File Offset: 0x00044277
		// (set) Token: 0x06001D4D RID: 7501 RVA: 0x0004607F File Offset: 0x0004427F
		[XmlElement]
		public CT_WorkbookPr workbookPr
		{
			get
			{
				return this.workbookPrField;
			}
			set
			{
				this.workbookPrField = value;
			}
		}

		// Token: 0x17000AD4 RID: 2772
		// (get) Token: 0x06001D4E RID: 7502 RVA: 0x00046088 File Offset: 0x00044288
		// (set) Token: 0x06001D4F RID: 7503 RVA: 0x00046090 File Offset: 0x00044290
		[XmlElement]
		public CT_WorkbookProtection workbookProtection
		{
			get
			{
				return this.workbookProtectionField;
			}
			set
			{
				this.workbookProtectionField = value;
			}
		}

		// Token: 0x17000AD5 RID: 2773
		// (get) Token: 0x06001D50 RID: 7504 RVA: 0x00046099 File Offset: 0x00044299
		// (set) Token: 0x06001D51 RID: 7505 RVA: 0x000460A1 File Offset: 0x000442A1
		[XmlElement("bookViews", IsNullable = false)]
		public CT_BookViews bookViews
		{
			get
			{
				return this.bookViewsField;
			}
			set
			{
				this.bookViewsField = value;
			}
		}

		// Token: 0x17000AD6 RID: 2774
		// (get) Token: 0x06001D52 RID: 7506 RVA: 0x000460AA File Offset: 0x000442AA
		// (set) Token: 0x06001D53 RID: 7507 RVA: 0x000460B2 File Offset: 0x000442B2
		[XmlElement("sheets", IsNullable = false)]
		public CT_Sheets sheets
		{
			get
			{
				return this.sheetsField;
			}
			set
			{
				this.sheetsField = value;
			}
		}

		// Token: 0x17000AD7 RID: 2775
		// (get) Token: 0x06001D54 RID: 7508 RVA: 0x000460BB File Offset: 0x000442BB
		// (set) Token: 0x06001D55 RID: 7509 RVA: 0x000460C3 File Offset: 0x000442C3
		[XmlElement]
		public CT_FunctionGroups functionGroups
		{
			get
			{
				return this.functionGroupsField;
			}
			set
			{
				this.functionGroupsField = value;
			}
		}

		// Token: 0x17000AD8 RID: 2776
		// (get) Token: 0x06001D56 RID: 7510 RVA: 0x000460CC File Offset: 0x000442CC
		// (set) Token: 0x06001D57 RID: 7511 RVA: 0x000460D4 File Offset: 0x000442D4
		[XmlElement]
		public CT_ExternalReferences externalReferences
		{
			get
			{
				return this.externalReferencesField;
			}
			set
			{
				this.externalReferencesField = value;
			}
		}

		// Token: 0x17000AD9 RID: 2777
		// (get) Token: 0x06001D58 RID: 7512 RVA: 0x000460DD File Offset: 0x000442DD
		// (set) Token: 0x06001D59 RID: 7513 RVA: 0x000460E5 File Offset: 0x000442E5
		[XmlElement]
		public CT_DefinedNames definedNames
		{
			get
			{
				return this.definedNamesField;
			}
			set
			{
				this.definedNamesField = value;
			}
		}

		// Token: 0x17000ADA RID: 2778
		// (get) Token: 0x06001D5A RID: 7514 RVA: 0x000460EE File Offset: 0x000442EE
		// (set) Token: 0x06001D5B RID: 7515 RVA: 0x000460F6 File Offset: 0x000442F6
		[XmlElement]
		public CT_CalcPr calcPr
		{
			get
			{
				return this.calcPrField;
			}
			set
			{
				this.calcPrField = value;
			}
		}

		// Token: 0x17000ADB RID: 2779
		// (get) Token: 0x06001D5C RID: 7516 RVA: 0x000460FF File Offset: 0x000442FF
		// (set) Token: 0x06001D5D RID: 7517 RVA: 0x00046107 File Offset: 0x00044307
		[XmlElement]
		public CT_OleSize oleSize
		{
			get
			{
				return this.oleSizeField;
			}
			set
			{
				this.oleSizeField = value;
			}
		}

		// Token: 0x17000ADC RID: 2780
		// (get) Token: 0x06001D5E RID: 7518 RVA: 0x00046110 File Offset: 0x00044310
		// (set) Token: 0x06001D5F RID: 7519 RVA: 0x00046118 File Offset: 0x00044318
		[XmlElement]
		public CT_CustomWorkbookViews customWorkbookViews
		{
			get
			{
				return this.customWorkbookViewsField;
			}
			set
			{
				this.customWorkbookViewsField = value;
			}
		}

		// Token: 0x17000ADD RID: 2781
		// (get) Token: 0x06001D60 RID: 7520 RVA: 0x00046121 File Offset: 0x00044321
		// (set) Token: 0x06001D61 RID: 7521 RVA: 0x00046129 File Offset: 0x00044329
		[XmlElement]
		public CT_PivotCaches pivotCaches
		{
			get
			{
				return this.pivotCachesField;
			}
			set
			{
				this.pivotCachesField = value;
			}
		}

		// Token: 0x17000ADE RID: 2782
		// (get) Token: 0x06001D62 RID: 7522 RVA: 0x00046132 File Offset: 0x00044332
		// (set) Token: 0x06001D63 RID: 7523 RVA: 0x0004613A File Offset: 0x0004433A
		[XmlElement]
		public CT_SmartTagPr smartTagPr
		{
			get
			{
				return this.smartTagPrField;
			}
			set
			{
				this.smartTagPrField = value;
			}
		}

		// Token: 0x17000ADF RID: 2783
		// (get) Token: 0x06001D64 RID: 7524 RVA: 0x00046143 File Offset: 0x00044343
		// (set) Token: 0x06001D65 RID: 7525 RVA: 0x0004614B File Offset: 0x0004434B
		[XmlElement]
		public CT_SmartTagTypes smartTagTypes
		{
			get
			{
				return this.smartTagTypesField;
			}
			set
			{
				this.smartTagTypesField = value;
			}
		}

		// Token: 0x17000AE0 RID: 2784
		// (get) Token: 0x06001D66 RID: 7526 RVA: 0x00046154 File Offset: 0x00044354
		// (set) Token: 0x06001D67 RID: 7527 RVA: 0x0004615C File Offset: 0x0004435C
		[XmlElement]
		public CT_WebPublishing webPublishing
		{
			get
			{
				return this.webPublishingField;
			}
			set
			{
				this.webPublishingField = value;
			}
		}

		// Token: 0x17000AE1 RID: 2785
		// (get) Token: 0x06001D68 RID: 7528 RVA: 0x00046165 File Offset: 0x00044365
		// (set) Token: 0x06001D69 RID: 7529 RVA: 0x0004616D File Offset: 0x0004436D
		[XmlElement]
		public List<CT_FileRecoveryPr> fileRecoveryPr
		{
			get
			{
				return this.fileRecoveryPrField;
			}
			set
			{
				this.fileRecoveryPrField = value;
			}
		}

		// Token: 0x17000AE2 RID: 2786
		// (get) Token: 0x06001D6A RID: 7530 RVA: 0x00046176 File Offset: 0x00044376
		// (set) Token: 0x06001D6B RID: 7531 RVA: 0x0004617E File Offset: 0x0004437E
		[XmlElement]
		public CT_WebPublishObjects webPublishObjects
		{
			get
			{
				return this.webPublishObjectsField;
			}
			set
			{
				this.webPublishObjectsField = value;
			}
		}

		// Token: 0x17000AE3 RID: 2787
		// (get) Token: 0x06001D6C RID: 7532 RVA: 0x00046187 File Offset: 0x00044387
		// (set) Token: 0x06001D6D RID: 7533 RVA: 0x0004618F File Offset: 0x0004438F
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

		// Token: 0x06001D6E RID: 7534 RVA: 0x00046198 File Offset: 0x00044398
		public bool IsSetPivotCaches()
		{
			return this.pivotCachesField != null;
		}

		// Token: 0x06001D6F RID: 7535 RVA: 0x000461A6 File Offset: 0x000443A6
		public CT_PivotCaches AddNewPivotCaches()
		{
			this.pivotCachesField = new CT_PivotCaches();
			return this.pivotCachesField;
		}

		// Token: 0x04000F03 RID: 3843
		private CT_FileVersion fileVersionField;

		// Token: 0x04000F04 RID: 3844
		private CT_FileSharing fileSharingField;

		// Token: 0x04000F05 RID: 3845
		private CT_WorkbookPr workbookPrField;

		// Token: 0x04000F06 RID: 3846
		private CT_WorkbookProtection workbookProtectionField;

		// Token: 0x04000F07 RID: 3847
		private CT_BookViews bookViewsField;

		// Token: 0x04000F08 RID: 3848
		private CT_Sheets sheetsField = new CT_Sheets();

		// Token: 0x04000F09 RID: 3849
		private CT_FunctionGroups functionGroupsField;

		// Token: 0x04000F0A RID: 3850
		private CT_ExternalReferences externalReferencesField;

		// Token: 0x04000F0B RID: 3851
		private CT_DefinedNames definedNamesField;

		// Token: 0x04000F0C RID: 3852
		private CT_CalcPr calcPrField;

		// Token: 0x04000F0D RID: 3853
		private CT_OleSize oleSizeField;

		// Token: 0x04000F0E RID: 3854
		private CT_CustomWorkbookViews customWorkbookViewsField;

		// Token: 0x04000F0F RID: 3855
		private CT_PivotCaches pivotCachesField;

		// Token: 0x04000F10 RID: 3856
		private CT_SmartTagPr smartTagPrField;

		// Token: 0x04000F11 RID: 3857
		private CT_SmartTagTypes smartTagTypesField;

		// Token: 0x04000F12 RID: 3858
		private CT_WebPublishing webPublishingField;

		// Token: 0x04000F13 RID: 3859
		private List<CT_FileRecoveryPr> fileRecoveryPrField;

		// Token: 0x04000F14 RID: 3860
		private CT_WebPublishObjects webPublishObjectsField;

		// Token: 0x04000F15 RID: 3861
		private CT_ExtensionList extLstField;
	}
}
