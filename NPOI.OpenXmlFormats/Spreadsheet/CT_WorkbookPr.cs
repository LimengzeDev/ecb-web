using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200059F RID: 1439
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_WorkbookPr
	{
		// Token: 0x060038B7 RID: 14519 RVA: 0x00089444 File Offset: 0x00087644
		public bool IsSetDate1904()
		{
			return this.date1904FieldSpecifiedField;
		}

		// Token: 0x060038B8 RID: 14520 RVA: 0x0008944C File Offset: 0x0008764C
		public static CT_WorkbookPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_WorkbookPr ct_WorkbookPr = new CT_WorkbookPr();
			ct_WorkbookPr.date1904 = XmlHelper.ReadBool(node.Attributes["date1904"]);
			ct_WorkbookPr.date1904Specified = (node.Attributes["date1904"] != null);
			if (node.Attributes["showObjects"] != null)
			{
				ct_WorkbookPr.showObjects = (ST_Objects)Enum.Parse(typeof(ST_Objects), node.Attributes["showObjects"].Value);
			}
			ct_WorkbookPr.showBorderUnselectedTables = XmlHelper.ReadBool(node.Attributes["showBorderUnselectedTables"], true);
			ct_WorkbookPr.filterPrivacy = XmlHelper.ReadBool(node.Attributes["filterPrivacy"]);
			ct_WorkbookPr.promptedSolutions = XmlHelper.ReadBool(node.Attributes["promptedSolutions"]);
			ct_WorkbookPr.showInkAnnotation = XmlHelper.ReadBool(node.Attributes["showInkAnnotation"], true);
			ct_WorkbookPr.backupFile = XmlHelper.ReadBool(node.Attributes["backupFile"]);
			ct_WorkbookPr.saveExternalLinkValues = XmlHelper.ReadBool(node.Attributes["saveExternalLinkValues"], true);
			if (node.Attributes["updateLinks"] != null)
			{
				ct_WorkbookPr.updateLinks = (ST_UpdateLinks)Enum.Parse(typeof(ST_UpdateLinks), node.Attributes["updateLinks"].Value);
			}
			ct_WorkbookPr.codeName = XmlHelper.ReadString(node.Attributes["codeName"]);
			ct_WorkbookPr.hidePivotFieldList = XmlHelper.ReadBool(node.Attributes["hidePivotFieldList"]);
			ct_WorkbookPr.showPivotChartFilter = XmlHelper.ReadBool(node.Attributes["showPivotChartFilter"]);
			ct_WorkbookPr.allowRefreshQuery = XmlHelper.ReadBool(node.Attributes["allowRefreshQuery"]);
			ct_WorkbookPr.publishItems = XmlHelper.ReadBool(node.Attributes["publishItems"]);
			ct_WorkbookPr.checkCompatibility = XmlHelper.ReadBool(node.Attributes["checkCompatibility"]);
			ct_WorkbookPr.autoCompressPictures = XmlHelper.ReadBool(node.Attributes["autoCompressPictures"], true);
			ct_WorkbookPr.refreshAllConnections = XmlHelper.ReadBool(node.Attributes["refreshAllConnections"]);
			ct_WorkbookPr.defaultThemeVersion = XmlHelper.ReadUInt(node.Attributes["defaultThemeVersion"]);
			return ct_WorkbookPr;
		}

		// Token: 0x060038B9 RID: 14521 RVA: 0x000896B8 File Offset: 0x000878B8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "date1904", this.date1904, false);
			if (this.showObjects != ST_Objects.all)
			{
				XmlHelper.WriteAttribute(sw, "showObjects", this.showObjects.ToString());
			}
			if (!this.showBorderUnselectedTables)
			{
				XmlHelper.WriteAttribute(sw, "showBorderUnselectedTables", this.showBorderUnselectedTables);
			}
			XmlHelper.WriteAttribute(sw, "filterPrivacy", this.filterPrivacy, false);
			XmlHelper.WriteAttribute(sw, "promptedSolutions", this.promptedSolutions, false);
			if (!this.showInkAnnotationField)
			{
				XmlHelper.WriteAttribute(sw, "showInkAnnotation", this.showInkAnnotation, false);
			}
			XmlHelper.WriteAttribute(sw, "backupFile", this.backupFile, false);
			if (!this.saveExternalLinkValues)
			{
				XmlHelper.WriteAttribute(sw, "saveExternalLinkValues", this.saveExternalLinkValues);
			}
			if (this.updateLinks != ST_UpdateLinks.userSet)
			{
				XmlHelper.WriteAttribute(sw, "updateLinks", this.updateLinks.ToString());
			}
			XmlHelper.WriteAttribute(sw, "codeName", this.codeName);
			XmlHelper.WriteAttribute(sw, "hidePivotFieldList", this.hidePivotFieldList, false);
			XmlHelper.WriteAttribute(sw, "showPivotChartFilter", this.showPivotChartFilter, false);
			XmlHelper.WriteAttribute(sw, "allowRefreshQuery", this.allowRefreshQuery, false);
			XmlHelper.WriteAttribute(sw, "publishItems", this.publishItems, false);
			XmlHelper.WriteAttribute(sw, "checkCompatibility", this.checkCompatibility, false);
			XmlHelper.WriteAttribute(sw, "autoCompressPictures", this.autoCompressPictures, false);
			XmlHelper.WriteAttribute(sw, "refreshAllConnections", this.refreshAllConnections, false);
			XmlHelper.WriteAttribute(sw, "defaultThemeVersion", this.defaultThemeVersion);
			sw.Write("/>");
		}

		// Token: 0x060038BA RID: 14522 RVA: 0x0008985C File Offset: 0x00087A5C
		public CT_WorkbookPr()
		{
			this.date1904Field = false;
			this.showObjectsField = ST_Objects.all;
			this.showBorderUnselectedTablesField = true;
			this.filterPrivacyField = false;
			this.promptedSolutionsField = false;
			this.showInkAnnotationField = true;
			this.backupFileField = false;
			this.saveExternalLinkValuesField = true;
			this.updateLinksField = ST_UpdateLinks.userSet;
			this.hidePivotFieldListField = false;
			this.showPivotChartFilterField = false;
			this.allowRefreshQueryField = false;
			this.publishItemsField = false;
			this.checkCompatibilityField = false;
			this.autoCompressPicturesField = true;
			this.refreshAllConnectionsField = false;
		}

		// Token: 0x170014FF RID: 5375
		// (get) Token: 0x060038BB RID: 14523 RVA: 0x000898E6 File Offset: 0x00087AE6
		// (set) Token: 0x060038BC RID: 14524 RVA: 0x000898EE File Offset: 0x00087AEE
		[DefaultValue(false)]
		[XmlAttribute]
		public bool date1904
		{
			get
			{
				return this.date1904Field;
			}
			set
			{
				this.date1904Field = value;
			}
		}

		// Token: 0x17001500 RID: 5376
		// (get) Token: 0x060038BD RID: 14525 RVA: 0x000898F7 File Offset: 0x00087AF7
		// (set) Token: 0x060038BE RID: 14526 RVA: 0x000898FF File Offset: 0x00087AFF
		[XmlIgnore]
		public bool date1904Specified
		{
			get
			{
				return this.date1904FieldSpecifiedField;
			}
			set
			{
				this.date1904FieldSpecifiedField = value;
			}
		}

		// Token: 0x17001501 RID: 5377
		// (get) Token: 0x060038BF RID: 14527 RVA: 0x00089908 File Offset: 0x00087B08
		// (set) Token: 0x060038C0 RID: 14528 RVA: 0x00089910 File Offset: 0x00087B10
		[XmlAttribute]
		[DefaultValue(ST_Objects.all)]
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

		// Token: 0x17001502 RID: 5378
		// (get) Token: 0x060038C1 RID: 14529 RVA: 0x00089919 File Offset: 0x00087B19
		// (set) Token: 0x060038C2 RID: 14530 RVA: 0x00089921 File Offset: 0x00087B21
		[XmlAttribute]
		[DefaultValue(true)]
		public bool showBorderUnselectedTables
		{
			get
			{
				return this.showBorderUnselectedTablesField;
			}
			set
			{
				this.showBorderUnselectedTablesField = value;
			}
		}

		// Token: 0x17001503 RID: 5379
		// (get) Token: 0x060038C3 RID: 14531 RVA: 0x0008992A File Offset: 0x00087B2A
		// (set) Token: 0x060038C4 RID: 14532 RVA: 0x00089932 File Offset: 0x00087B32
		[DefaultValue(false)]
		[XmlAttribute]
		public bool filterPrivacy
		{
			get
			{
				return this.filterPrivacyField;
			}
			set
			{
				this.filterPrivacyField = value;
			}
		}

		// Token: 0x17001504 RID: 5380
		// (get) Token: 0x060038C5 RID: 14533 RVA: 0x0008993B File Offset: 0x00087B3B
		// (set) Token: 0x060038C6 RID: 14534 RVA: 0x00089943 File Offset: 0x00087B43
		[DefaultValue(false)]
		[XmlAttribute]
		public bool promptedSolutions
		{
			get
			{
				return this.promptedSolutionsField;
			}
			set
			{
				this.promptedSolutionsField = value;
			}
		}

		// Token: 0x17001505 RID: 5381
		// (get) Token: 0x060038C7 RID: 14535 RVA: 0x0008994C File Offset: 0x00087B4C
		// (set) Token: 0x060038C8 RID: 14536 RVA: 0x00089954 File Offset: 0x00087B54
		[XmlAttribute]
		[DefaultValue(true)]
		public bool showInkAnnotation
		{
			get
			{
				return this.showInkAnnotationField;
			}
			set
			{
				this.showInkAnnotationField = value;
			}
		}

		// Token: 0x17001506 RID: 5382
		// (get) Token: 0x060038C9 RID: 14537 RVA: 0x0008995D File Offset: 0x00087B5D
		// (set) Token: 0x060038CA RID: 14538 RVA: 0x00089965 File Offset: 0x00087B65
		[XmlAttribute]
		[DefaultValue(false)]
		public bool backupFile
		{
			get
			{
				return this.backupFileField;
			}
			set
			{
				this.backupFileField = value;
			}
		}

		// Token: 0x17001507 RID: 5383
		// (get) Token: 0x060038CB RID: 14539 RVA: 0x0008996E File Offset: 0x00087B6E
		// (set) Token: 0x060038CC RID: 14540 RVA: 0x00089976 File Offset: 0x00087B76
		[DefaultValue(true)]
		[XmlAttribute]
		public bool saveExternalLinkValues
		{
			get
			{
				return this.saveExternalLinkValuesField;
			}
			set
			{
				this.saveExternalLinkValuesField = value;
			}
		}

		// Token: 0x17001508 RID: 5384
		// (get) Token: 0x060038CD RID: 14541 RVA: 0x0008997F File Offset: 0x00087B7F
		// (set) Token: 0x060038CE RID: 14542 RVA: 0x00089987 File Offset: 0x00087B87
		[XmlAttribute]
		[DefaultValue(ST_UpdateLinks.userSet)]
		public ST_UpdateLinks updateLinks
		{
			get
			{
				return this.updateLinksField;
			}
			set
			{
				this.updateLinksField = value;
			}
		}

		// Token: 0x17001509 RID: 5385
		// (get) Token: 0x060038CF RID: 14543 RVA: 0x00089990 File Offset: 0x00087B90
		// (set) Token: 0x060038D0 RID: 14544 RVA: 0x00089998 File Offset: 0x00087B98
		[XmlAttribute]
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

		// Token: 0x1700150A RID: 5386
		// (get) Token: 0x060038D1 RID: 14545 RVA: 0x000899A1 File Offset: 0x00087BA1
		// (set) Token: 0x060038D2 RID: 14546 RVA: 0x000899A9 File Offset: 0x00087BA9
		[DefaultValue(false)]
		[XmlAttribute]
		public bool hidePivotFieldList
		{
			get
			{
				return this.hidePivotFieldListField;
			}
			set
			{
				this.hidePivotFieldListField = value;
			}
		}

		// Token: 0x1700150B RID: 5387
		// (get) Token: 0x060038D3 RID: 14547 RVA: 0x000899B2 File Offset: 0x00087BB2
		// (set) Token: 0x060038D4 RID: 14548 RVA: 0x000899BA File Offset: 0x00087BBA
		[XmlAttribute]
		[DefaultValue(false)]
		public bool showPivotChartFilter
		{
			get
			{
				return this.showPivotChartFilterField;
			}
			set
			{
				this.showPivotChartFilterField = value;
			}
		}

		// Token: 0x1700150C RID: 5388
		// (get) Token: 0x060038D5 RID: 14549 RVA: 0x000899C3 File Offset: 0x00087BC3
		// (set) Token: 0x060038D6 RID: 14550 RVA: 0x000899CB File Offset: 0x00087BCB
		[DefaultValue(false)]
		[XmlAttribute]
		public bool allowRefreshQuery
		{
			get
			{
				return this.allowRefreshQueryField;
			}
			set
			{
				this.allowRefreshQueryField = value;
			}
		}

		// Token: 0x1700150D RID: 5389
		// (get) Token: 0x060038D7 RID: 14551 RVA: 0x000899D4 File Offset: 0x00087BD4
		// (set) Token: 0x060038D8 RID: 14552 RVA: 0x000899DC File Offset: 0x00087BDC
		[DefaultValue(false)]
		[XmlAttribute]
		public bool publishItems
		{
			get
			{
				return this.publishItemsField;
			}
			set
			{
				this.publishItemsField = value;
			}
		}

		// Token: 0x1700150E RID: 5390
		// (get) Token: 0x060038D9 RID: 14553 RVA: 0x000899E5 File Offset: 0x00087BE5
		// (set) Token: 0x060038DA RID: 14554 RVA: 0x000899ED File Offset: 0x00087BED
		[XmlAttribute]
		[DefaultValue(false)]
		public bool checkCompatibility
		{
			get
			{
				return this.checkCompatibilityField;
			}
			set
			{
				this.checkCompatibilityField = value;
			}
		}

		// Token: 0x1700150F RID: 5391
		// (get) Token: 0x060038DB RID: 14555 RVA: 0x000899F6 File Offset: 0x00087BF6
		// (set) Token: 0x060038DC RID: 14556 RVA: 0x000899FE File Offset: 0x00087BFE
		[DefaultValue(true)]
		[XmlAttribute]
		public bool autoCompressPictures
		{
			get
			{
				return this.autoCompressPicturesField;
			}
			set
			{
				this.autoCompressPicturesField = value;
			}
		}

		// Token: 0x17001510 RID: 5392
		// (get) Token: 0x060038DD RID: 14557 RVA: 0x00089A07 File Offset: 0x00087C07
		// (set) Token: 0x060038DE RID: 14558 RVA: 0x00089A0F File Offset: 0x00087C0F
		[DefaultValue(false)]
		[XmlAttribute]
		public bool refreshAllConnections
		{
			get
			{
				return this.refreshAllConnectionsField;
			}
			set
			{
				this.refreshAllConnectionsField = value;
			}
		}

		// Token: 0x17001511 RID: 5393
		// (get) Token: 0x060038DF RID: 14559 RVA: 0x00089A18 File Offset: 0x00087C18
		// (set) Token: 0x060038E0 RID: 14560 RVA: 0x00089A20 File Offset: 0x00087C20
		[XmlAttribute]
		public uint defaultThemeVersion
		{
			get
			{
				return this.defaultThemeVersionField;
			}
			set
			{
				this.defaultThemeVersionField = value;
			}
		}

		// Token: 0x17001512 RID: 5394
		// (get) Token: 0x060038E1 RID: 14561 RVA: 0x00089A29 File Offset: 0x00087C29
		// (set) Token: 0x060038E2 RID: 14562 RVA: 0x00089A31 File Offset: 0x00087C31
		[XmlIgnore]
		public bool defaultThemeVersionSpecified
		{
			get
			{
				return this.defaultThemeVersionFieldSpecified;
			}
			set
			{
				this.defaultThemeVersionFieldSpecified = value;
			}
		}

		// Token: 0x040023C2 RID: 9154
		private bool date1904Field;

		// Token: 0x040023C3 RID: 9155
		private bool date1904FieldSpecifiedField = true;

		// Token: 0x040023C4 RID: 9156
		private ST_Objects showObjectsField;

		// Token: 0x040023C5 RID: 9157
		private bool showBorderUnselectedTablesField;

		// Token: 0x040023C6 RID: 9158
		private bool filterPrivacyField;

		// Token: 0x040023C7 RID: 9159
		private bool promptedSolutionsField;

		// Token: 0x040023C8 RID: 9160
		private bool showInkAnnotationField;

		// Token: 0x040023C9 RID: 9161
		private bool backupFileField;

		// Token: 0x040023CA RID: 9162
		private bool saveExternalLinkValuesField;

		// Token: 0x040023CB RID: 9163
		private ST_UpdateLinks updateLinksField;

		// Token: 0x040023CC RID: 9164
		private string codeNameField;

		// Token: 0x040023CD RID: 9165
		private bool hidePivotFieldListField;

		// Token: 0x040023CE RID: 9166
		private bool showPivotChartFilterField;

		// Token: 0x040023CF RID: 9167
		private bool allowRefreshQueryField;

		// Token: 0x040023D0 RID: 9168
		private bool publishItemsField;

		// Token: 0x040023D1 RID: 9169
		private bool checkCompatibilityField;

		// Token: 0x040023D2 RID: 9170
		private bool autoCompressPicturesField;

		// Token: 0x040023D3 RID: 9171
		private bool refreshAllConnectionsField;

		// Token: 0x040023D4 RID: 9172
		private uint defaultThemeVersionField;

		// Token: 0x040023D5 RID: 9173
		private bool defaultThemeVersionFieldSpecified;
	}
}
