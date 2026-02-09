using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000253 RID: 595
	[XmlRoot("table", Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_Table
	{
		// Token: 0x060018AC RID: 6316 RVA: 0x0003B692 File Offset: 0x00039892
		public CT_Table()
		{
			this.tableTypeField = ST_TableType.worksheet;
			this.headerRowCountField = 1U;
			this.insertRowField = false;
			this.insertRowShiftField = false;
			this.totalsRowCountField = 0U;
			this.totalsRowShownField = true;
			this.publishedField = false;
		}

		// Token: 0x060018AD RID: 6317 RVA: 0x0003B6CC File Offset: 0x000398CC
		public static CT_Table Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Table ct_Table = new CT_Table();
			if (node.Attributes["id"] != null)
			{
				ct_Table.id = XmlHelper.ReadUInt(node.Attributes["id"]);
			}
			ct_Table.name = XmlHelper.ReadString(node.Attributes["name"]);
			ct_Table.displayName = XmlHelper.ReadString(node.Attributes["displayName"]);
			ct_Table.comment = XmlHelper.ReadString(node.Attributes["comment"]);
			ct_Table.@ref = XmlHelper.ReadString(node.Attributes["ref"]);
			if (node.Attributes["tableType"] != null)
			{
				ct_Table.tableType = (ST_TableType)Enum.Parse(typeof(ST_TableType), node.Attributes["tableType"].Value);
			}
			if (node.Attributes["headerRowCount"] != null)
			{
				ct_Table.headerRowCount = XmlHelper.ReadUInt(node.Attributes["headerRowCount"]);
			}
			if (node.Attributes["insertRow"] != null)
			{
				ct_Table.insertRow = XmlHelper.ReadBool(node.Attributes["insertRow"]);
			}
			if (node.Attributes["insertRowShift"] != null)
			{
				ct_Table.insertRowShift = XmlHelper.ReadBool(node.Attributes["insertRowShift"]);
			}
			if (node.Attributes["totalsRowCount"] != null)
			{
				ct_Table.totalsRowCount = XmlHelper.ReadUInt(node.Attributes["totalsRowCount"]);
			}
			if (node.Attributes["totalsRowShown"] != null)
			{
				ct_Table.totalsRowShown = XmlHelper.ReadBool(node.Attributes["totalsRowShown"]);
			}
			if (node.Attributes["published"] != null)
			{
				ct_Table.published = XmlHelper.ReadBool(node.Attributes["published"]);
			}
			if (node.Attributes["headerRowDxfId"] != null)
			{
				ct_Table.headerRowDxfId = XmlHelper.ReadUInt(node.Attributes["headerRowDxfId"]);
			}
			if (node.Attributes["dataDxfId"] != null)
			{
				ct_Table.dataDxfId = XmlHelper.ReadUInt(node.Attributes["dataDxfId"]);
			}
			if (node.Attributes["totalsRowDxfId"] != null)
			{
				ct_Table.totalsRowDxfId = XmlHelper.ReadUInt(node.Attributes["totalsRowDxfId"]);
			}
			if (node.Attributes["headerRowBorderDxfId"] != null)
			{
				ct_Table.headerRowBorderDxfId = XmlHelper.ReadUInt(node.Attributes["headerRowBorderDxfId"]);
			}
			if (node.Attributes["tableBorderDxfId"] != null)
			{
				ct_Table.tableBorderDxfId = XmlHelper.ReadUInt(node.Attributes["tableBorderDxfId"]);
			}
			if (node.Attributes["totalsRowBorderDxfId"] != null)
			{
				ct_Table.totalsRowBorderDxfId = XmlHelper.ReadUInt(node.Attributes["totalsRowBorderDxfId"]);
			}
			ct_Table.headerRowCellStyle = XmlHelper.ReadString(node.Attributes["headerRowCellStyle"]);
			ct_Table.dataCellStyle = XmlHelper.ReadString(node.Attributes["dataCellStyle"]);
			ct_Table.totalsRowCellStyle = XmlHelper.ReadString(node.Attributes["totalsRowCellStyle"]);
			if (node.Attributes["connectionId"] != null)
			{
				ct_Table.connectionId = XmlHelper.ReadUInt(node.Attributes["connectionId"]);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "autoFilter")
				{
					ct_Table.autoFilter = CT_AutoFilter.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sortState")
				{
					ct_Table.sortState = CT_SortState.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tableColumns")
				{
					ct_Table.tableColumns = CT_TableColumns.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tableStyleInfo")
				{
					ct_Table.tableStyleInfo = CT_TableStyleInfo.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_Table.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Table;
		}

		// Token: 0x060018AE RID: 6318 RVA: 0x0003BB4C File Offset: 0x00039D4C
		internal void Write(StreamWriter sw)
		{
			sw.Write("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?>");
			sw.Write("<table xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\"");
			XmlHelper.WriteAttribute(sw, "id", this.id);
			XmlHelper.WriteAttribute(sw, "name", this.name);
			XmlHelper.WriteAttribute(sw, "displayName", this.displayName);
			XmlHelper.WriteAttribute(sw, "comment", this.comment);
			XmlHelper.WriteAttribute(sw, "ref", this.@ref);
			XmlHelper.WriteAttribute(sw, "tableType", this.tableType.ToString());
			XmlHelper.WriteAttribute(sw, "headerRowCount", this.headerRowCount);
			XmlHelper.WriteAttribute(sw, "insertRow", this.insertRow);
			XmlHelper.WriteAttribute(sw, "insertRowShift", this.insertRowShift);
			XmlHelper.WriteAttribute(sw, "totalsRowCount", this.totalsRowCount);
			XmlHelper.WriteAttribute(sw, "totalsRowShown", this.totalsRowShown);
			XmlHelper.WriteAttribute(sw, "published", this.published);
			XmlHelper.WriteAttribute(sw, "headerRowDxfId", this.headerRowDxfId);
			XmlHelper.WriteAttribute(sw, "dataDxfId", this.dataDxfId);
			XmlHelper.WriteAttribute(sw, "totalsRowDxfId", this.totalsRowDxfId);
			XmlHelper.WriteAttribute(sw, "headerRowBorderDxfId", this.headerRowBorderDxfId);
			XmlHelper.WriteAttribute(sw, "tableBorderDxfId", this.tableBorderDxfId);
			XmlHelper.WriteAttribute(sw, "totalsRowBorderDxfId", this.totalsRowBorderDxfId);
			XmlHelper.WriteAttribute(sw, "headerRowCellStyle", this.headerRowCellStyle);
			XmlHelper.WriteAttribute(sw, "dataCellStyle", this.dataCellStyle);
			XmlHelper.WriteAttribute(sw, "totalsRowCellStyle", this.totalsRowCellStyle);
			XmlHelper.WriteAttribute(sw, "connectionId", this.connectionId);
			sw.Write(">");
			if (this.autoFilter != null)
			{
				this.autoFilter.Write(sw, "autoFilter");
			}
			if (this.sortState != null)
			{
				this.sortState.Write(sw, "sortState");
			}
			if (this.tableColumns != null)
			{
				this.tableColumns.Write(sw, "tableColumns");
			}
			if (this.tableStyleInfo != null)
			{
				this.tableStyleInfo.Write(sw, "tableStyleInfo");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write("</table>");
		}

		// Token: 0x17000968 RID: 2408
		// (get) Token: 0x060018AF RID: 6319 RVA: 0x0003BD82 File Offset: 0x00039F82
		// (set) Token: 0x060018B0 RID: 6320 RVA: 0x0003BD8A File Offset: 0x00039F8A
		[XmlElement]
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

		// Token: 0x17000969 RID: 2409
		// (get) Token: 0x060018B1 RID: 6321 RVA: 0x0003BD93 File Offset: 0x00039F93
		// (set) Token: 0x060018B2 RID: 6322 RVA: 0x0003BD9B File Offset: 0x00039F9B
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

		// Token: 0x1700096A RID: 2410
		// (get) Token: 0x060018B3 RID: 6323 RVA: 0x0003BDA4 File Offset: 0x00039FA4
		// (set) Token: 0x060018B4 RID: 6324 RVA: 0x0003BDAC File Offset: 0x00039FAC
		[XmlElement]
		public CT_TableColumns tableColumns
		{
			get
			{
				return this.tableColumnsField;
			}
			set
			{
				this.tableColumnsField = value;
			}
		}

		// Token: 0x1700096B RID: 2411
		// (get) Token: 0x060018B5 RID: 6325 RVA: 0x0003BDB5 File Offset: 0x00039FB5
		// (set) Token: 0x060018B6 RID: 6326 RVA: 0x0003BDBD File Offset: 0x00039FBD
		[XmlElement]
		public CT_TableStyleInfo tableStyleInfo
		{
			get
			{
				return this.tableStyleInfoField;
			}
			set
			{
				this.tableStyleInfoField = value;
			}
		}

		// Token: 0x1700096C RID: 2412
		// (get) Token: 0x060018B7 RID: 6327 RVA: 0x0003BDC6 File Offset: 0x00039FC6
		// (set) Token: 0x060018B8 RID: 6328 RVA: 0x0003BDCE File Offset: 0x00039FCE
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

		// Token: 0x1700096D RID: 2413
		// (get) Token: 0x060018B9 RID: 6329 RVA: 0x0003BDD7 File Offset: 0x00039FD7
		// (set) Token: 0x060018BA RID: 6330 RVA: 0x0003BDDF File Offset: 0x00039FDF
		[XmlAttribute]
		public uint id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x1700096E RID: 2414
		// (get) Token: 0x060018BB RID: 6331 RVA: 0x0003BDE8 File Offset: 0x00039FE8
		// (set) Token: 0x060018BC RID: 6332 RVA: 0x0003BDF0 File Offset: 0x00039FF0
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

		// Token: 0x1700096F RID: 2415
		// (get) Token: 0x060018BD RID: 6333 RVA: 0x0003BDF9 File Offset: 0x00039FF9
		// (set) Token: 0x060018BE RID: 6334 RVA: 0x0003BE01 File Offset: 0x0003A001
		[XmlAttribute]
		public string displayName
		{
			get
			{
				return this.displayNameField;
			}
			set
			{
				this.displayNameField = value;
			}
		}

		// Token: 0x17000970 RID: 2416
		// (get) Token: 0x060018BF RID: 6335 RVA: 0x0003BE0A File Offset: 0x0003A00A
		// (set) Token: 0x060018C0 RID: 6336 RVA: 0x0003BE12 File Offset: 0x0003A012
		[XmlAttribute]
		public string comment
		{
			get
			{
				return this.commentField;
			}
			set
			{
				this.commentField = value;
			}
		}

		// Token: 0x17000971 RID: 2417
		// (get) Token: 0x060018C1 RID: 6337 RVA: 0x0003BE1B File Offset: 0x0003A01B
		// (set) Token: 0x060018C2 RID: 6338 RVA: 0x0003BE23 File Offset: 0x0003A023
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

		// Token: 0x17000972 RID: 2418
		// (get) Token: 0x060018C3 RID: 6339 RVA: 0x0003BE2C File Offset: 0x0003A02C
		// (set) Token: 0x060018C4 RID: 6340 RVA: 0x0003BE34 File Offset: 0x0003A034
		[XmlAttribute]
		[DefaultValue(ST_TableType.worksheet)]
		public ST_TableType tableType
		{
			get
			{
				return this.tableTypeField;
			}
			set
			{
				this.tableTypeField = value;
			}
		}

		// Token: 0x17000973 RID: 2419
		// (get) Token: 0x060018C5 RID: 6341 RVA: 0x0003BE3D File Offset: 0x0003A03D
		// (set) Token: 0x060018C6 RID: 6342 RVA: 0x0003BE45 File Offset: 0x0003A045
		[DefaultValue(typeof(uint), "1")]
		[XmlAttribute]
		public uint headerRowCount
		{
			get
			{
				return this.headerRowCountField;
			}
			set
			{
				this.headerRowCountField = value;
			}
		}

		// Token: 0x17000974 RID: 2420
		// (get) Token: 0x060018C7 RID: 6343 RVA: 0x0003BE4E File Offset: 0x0003A04E
		// (set) Token: 0x060018C8 RID: 6344 RVA: 0x0003BE56 File Offset: 0x0003A056
		[XmlAttribute]
		[DefaultValue(false)]
		public bool insertRow
		{
			get
			{
				return this.insertRowField;
			}
			set
			{
				this.insertRowField = value;
			}
		}

		// Token: 0x17000975 RID: 2421
		// (get) Token: 0x060018C9 RID: 6345 RVA: 0x0003BE5F File Offset: 0x0003A05F
		// (set) Token: 0x060018CA RID: 6346 RVA: 0x0003BE67 File Offset: 0x0003A067
		[XmlAttribute]
		[DefaultValue(false)]
		public bool insertRowShift
		{
			get
			{
				return this.insertRowShiftField;
			}
			set
			{
				this.insertRowShiftField = value;
			}
		}

		// Token: 0x17000976 RID: 2422
		// (get) Token: 0x060018CB RID: 6347 RVA: 0x0003BE70 File Offset: 0x0003A070
		// (set) Token: 0x060018CC RID: 6348 RVA: 0x0003BE78 File Offset: 0x0003A078
		[DefaultValue(typeof(uint), "0")]
		[XmlAttribute]
		public uint totalsRowCount
		{
			get
			{
				return this.totalsRowCountField;
			}
			set
			{
				this.totalsRowCountField = value;
			}
		}

		// Token: 0x17000977 RID: 2423
		// (get) Token: 0x060018CD RID: 6349 RVA: 0x0003BE81 File Offset: 0x0003A081
		// (set) Token: 0x060018CE RID: 6350 RVA: 0x0003BE89 File Offset: 0x0003A089
		[XmlAttribute]
		[DefaultValue(true)]
		public bool totalsRowShown
		{
			get
			{
				return this.totalsRowShownField;
			}
			set
			{
				this.totalsRowShownField = value;
			}
		}

		// Token: 0x17000978 RID: 2424
		// (get) Token: 0x060018CF RID: 6351 RVA: 0x0003BE92 File Offset: 0x0003A092
		// (set) Token: 0x060018D0 RID: 6352 RVA: 0x0003BE9A File Offset: 0x0003A09A
		[XmlAttribute]
		[DefaultValue(false)]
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

		// Token: 0x17000979 RID: 2425
		// (get) Token: 0x060018D1 RID: 6353 RVA: 0x0003BEA3 File Offset: 0x0003A0A3
		// (set) Token: 0x060018D2 RID: 6354 RVA: 0x0003BEAB File Offset: 0x0003A0AB
		[XmlAttribute]
		public uint headerRowDxfId
		{
			get
			{
				return this.headerRowDxfIdField;
			}
			set
			{
				this.headerRowDxfIdField = value;
			}
		}

		// Token: 0x1700097A RID: 2426
		// (get) Token: 0x060018D3 RID: 6355 RVA: 0x0003BEB4 File Offset: 0x0003A0B4
		// (set) Token: 0x060018D4 RID: 6356 RVA: 0x0003BEBC File Offset: 0x0003A0BC
		[XmlIgnore]
		public bool headerRowDxfIdSpecified
		{
			get
			{
				return this.headerRowDxfIdFieldSpecified;
			}
			set
			{
				this.headerRowDxfIdFieldSpecified = value;
			}
		}

		// Token: 0x1700097B RID: 2427
		// (get) Token: 0x060018D5 RID: 6357 RVA: 0x0003BEC5 File Offset: 0x0003A0C5
		// (set) Token: 0x060018D6 RID: 6358 RVA: 0x0003BECD File Offset: 0x0003A0CD
		[XmlAttribute]
		public uint dataDxfId
		{
			get
			{
				return this.dataDxfIdField;
			}
			set
			{
				this.dataDxfIdField = value;
			}
		}

		// Token: 0x1700097C RID: 2428
		// (get) Token: 0x060018D7 RID: 6359 RVA: 0x0003BED6 File Offset: 0x0003A0D6
		// (set) Token: 0x060018D8 RID: 6360 RVA: 0x0003BEDE File Offset: 0x0003A0DE
		[XmlIgnore]
		public bool dataDxfIdSpecified
		{
			get
			{
				return this.dataDxfIdFieldSpecified;
			}
			set
			{
				this.dataDxfIdFieldSpecified = value;
			}
		}

		// Token: 0x1700097D RID: 2429
		// (get) Token: 0x060018D9 RID: 6361 RVA: 0x0003BEE7 File Offset: 0x0003A0E7
		// (set) Token: 0x060018DA RID: 6362 RVA: 0x0003BEEF File Offset: 0x0003A0EF
		[XmlAttribute]
		public uint totalsRowDxfId
		{
			get
			{
				return this.totalsRowDxfIdField;
			}
			set
			{
				this.totalsRowDxfIdField = value;
			}
		}

		// Token: 0x1700097E RID: 2430
		// (get) Token: 0x060018DB RID: 6363 RVA: 0x0003BEF8 File Offset: 0x0003A0F8
		// (set) Token: 0x060018DC RID: 6364 RVA: 0x0003BF00 File Offset: 0x0003A100
		[XmlIgnore]
		public bool totalsRowDxfIdSpecified
		{
			get
			{
				return this.totalsRowDxfIdFieldSpecified;
			}
			set
			{
				this.totalsRowDxfIdFieldSpecified = value;
			}
		}

		// Token: 0x1700097F RID: 2431
		// (get) Token: 0x060018DD RID: 6365 RVA: 0x0003BF09 File Offset: 0x0003A109
		// (set) Token: 0x060018DE RID: 6366 RVA: 0x0003BF11 File Offset: 0x0003A111
		[XmlAttribute]
		public uint headerRowBorderDxfId
		{
			get
			{
				return this.headerRowBorderDxfIdField;
			}
			set
			{
				this.headerRowBorderDxfIdField = value;
			}
		}

		// Token: 0x17000980 RID: 2432
		// (get) Token: 0x060018DF RID: 6367 RVA: 0x0003BF1A File Offset: 0x0003A11A
		// (set) Token: 0x060018E0 RID: 6368 RVA: 0x0003BF22 File Offset: 0x0003A122
		[XmlIgnore]
		public bool headerRowBorderDxfIdSpecified
		{
			get
			{
				return this.headerRowBorderDxfIdFieldSpecified;
			}
			set
			{
				this.headerRowBorderDxfIdFieldSpecified = value;
			}
		}

		// Token: 0x17000981 RID: 2433
		// (get) Token: 0x060018E1 RID: 6369 RVA: 0x0003BF2B File Offset: 0x0003A12B
		// (set) Token: 0x060018E2 RID: 6370 RVA: 0x0003BF33 File Offset: 0x0003A133
		[XmlAttribute]
		public uint tableBorderDxfId
		{
			get
			{
				return this.tableBorderDxfIdField;
			}
			set
			{
				this.tableBorderDxfIdField = value;
			}
		}

		// Token: 0x17000982 RID: 2434
		// (get) Token: 0x060018E3 RID: 6371 RVA: 0x0003BF3C File Offset: 0x0003A13C
		// (set) Token: 0x060018E4 RID: 6372 RVA: 0x0003BF44 File Offset: 0x0003A144
		[XmlIgnore]
		public bool tableBorderDxfIdSpecified
		{
			get
			{
				return this.tableBorderDxfIdFieldSpecified;
			}
			set
			{
				this.tableBorderDxfIdFieldSpecified = value;
			}
		}

		// Token: 0x17000983 RID: 2435
		// (get) Token: 0x060018E5 RID: 6373 RVA: 0x0003BF4D File Offset: 0x0003A14D
		// (set) Token: 0x060018E6 RID: 6374 RVA: 0x0003BF55 File Offset: 0x0003A155
		[XmlAttribute]
		public uint totalsRowBorderDxfId
		{
			get
			{
				return this.totalsRowBorderDxfIdField;
			}
			set
			{
				this.totalsRowBorderDxfIdField = value;
			}
		}

		// Token: 0x17000984 RID: 2436
		// (get) Token: 0x060018E7 RID: 6375 RVA: 0x0003BF5E File Offset: 0x0003A15E
		// (set) Token: 0x060018E8 RID: 6376 RVA: 0x0003BF66 File Offset: 0x0003A166
		[XmlIgnore]
		public bool totalsRowBorderDxfIdSpecified
		{
			get
			{
				return this.totalsRowBorderDxfIdFieldSpecified;
			}
			set
			{
				this.totalsRowBorderDxfIdFieldSpecified = value;
			}
		}

		// Token: 0x17000985 RID: 2437
		// (get) Token: 0x060018E9 RID: 6377 RVA: 0x0003BF6F File Offset: 0x0003A16F
		// (set) Token: 0x060018EA RID: 6378 RVA: 0x0003BF77 File Offset: 0x0003A177
		[XmlAttribute]
		public string headerRowCellStyle
		{
			get
			{
				return this.headerRowCellStyleField;
			}
			set
			{
				this.headerRowCellStyleField = value;
			}
		}

		// Token: 0x17000986 RID: 2438
		// (get) Token: 0x060018EB RID: 6379 RVA: 0x0003BF80 File Offset: 0x0003A180
		// (set) Token: 0x060018EC RID: 6380 RVA: 0x0003BF88 File Offset: 0x0003A188
		[XmlAttribute]
		public string dataCellStyle
		{
			get
			{
				return this.dataCellStyleField;
			}
			set
			{
				this.dataCellStyleField = value;
			}
		}

		// Token: 0x17000987 RID: 2439
		// (get) Token: 0x060018ED RID: 6381 RVA: 0x0003BF91 File Offset: 0x0003A191
		// (set) Token: 0x060018EE RID: 6382 RVA: 0x0003BF99 File Offset: 0x0003A199
		[XmlAttribute]
		public string totalsRowCellStyle
		{
			get
			{
				return this.totalsRowCellStyleField;
			}
			set
			{
				this.totalsRowCellStyleField = value;
			}
		}

		// Token: 0x17000988 RID: 2440
		// (get) Token: 0x060018EF RID: 6383 RVA: 0x0003BFA2 File Offset: 0x0003A1A2
		// (set) Token: 0x060018F0 RID: 6384 RVA: 0x0003BFAA File Offset: 0x0003A1AA
		[XmlAttribute]
		public uint connectionId
		{
			get
			{
				return this.connectionIdField;
			}
			set
			{
				this.connectionIdField = value;
			}
		}

		// Token: 0x17000989 RID: 2441
		// (get) Token: 0x060018F1 RID: 6385 RVA: 0x0003BFB3 File Offset: 0x0003A1B3
		// (set) Token: 0x060018F2 RID: 6386 RVA: 0x0003BFBB File Offset: 0x0003A1BB
		[XmlIgnore]
		public bool connectionIdSpecified
		{
			get
			{
				return this.connectionIdFieldSpecified;
			}
			set
			{
				this.connectionIdFieldSpecified = value;
			}
		}

		// Token: 0x04000D5C RID: 3420
		private CT_AutoFilter autoFilterField;

		// Token: 0x04000D5D RID: 3421
		private CT_SortState sortStateField;

		// Token: 0x04000D5E RID: 3422
		private CT_TableColumns tableColumnsField;

		// Token: 0x04000D5F RID: 3423
		private CT_TableStyleInfo tableStyleInfoField;

		// Token: 0x04000D60 RID: 3424
		private CT_ExtensionList extLstField;

		// Token: 0x04000D61 RID: 3425
		private uint idField;

		// Token: 0x04000D62 RID: 3426
		private string nameField;

		// Token: 0x04000D63 RID: 3427
		private string displayNameField;

		// Token: 0x04000D64 RID: 3428
		private string commentField;

		// Token: 0x04000D65 RID: 3429
		private string refField;

		// Token: 0x04000D66 RID: 3430
		private ST_TableType tableTypeField;

		// Token: 0x04000D67 RID: 3431
		private uint headerRowCountField;

		// Token: 0x04000D68 RID: 3432
		private bool insertRowField;

		// Token: 0x04000D69 RID: 3433
		private bool insertRowShiftField;

		// Token: 0x04000D6A RID: 3434
		private uint totalsRowCountField;

		// Token: 0x04000D6B RID: 3435
		private bool totalsRowShownField;

		// Token: 0x04000D6C RID: 3436
		private bool publishedField;

		// Token: 0x04000D6D RID: 3437
		private uint headerRowDxfIdField;

		// Token: 0x04000D6E RID: 3438
		private bool headerRowDxfIdFieldSpecified;

		// Token: 0x04000D6F RID: 3439
		private uint dataDxfIdField;

		// Token: 0x04000D70 RID: 3440
		private bool dataDxfIdFieldSpecified;

		// Token: 0x04000D71 RID: 3441
		private uint totalsRowDxfIdField;

		// Token: 0x04000D72 RID: 3442
		private bool totalsRowDxfIdFieldSpecified;

		// Token: 0x04000D73 RID: 3443
		private uint headerRowBorderDxfIdField;

		// Token: 0x04000D74 RID: 3444
		private bool headerRowBorderDxfIdFieldSpecified;

		// Token: 0x04000D75 RID: 3445
		private uint tableBorderDxfIdField;

		// Token: 0x04000D76 RID: 3446
		private bool tableBorderDxfIdFieldSpecified;

		// Token: 0x04000D77 RID: 3447
		private uint totalsRowBorderDxfIdField;

		// Token: 0x04000D78 RID: 3448
		private bool totalsRowBorderDxfIdFieldSpecified;

		// Token: 0x04000D79 RID: 3449
		private string headerRowCellStyleField;

		// Token: 0x04000D7A RID: 3450
		private string dataCellStyleField;

		// Token: 0x04000D7B RID: 3451
		private string totalsRowCellStyleField;

		// Token: 0x04000D7C RID: 3452
		private uint connectionIdField;

		// Token: 0x04000D7D RID: 3453
		private bool connectionIdFieldSpecified;
	}
}
