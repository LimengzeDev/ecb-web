using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000255 RID: 597
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_TableColumn
	{
		// Token: 0x060018FC RID: 6396 RVA: 0x0003C15B File Offset: 0x0003A35B
		public CT_TableColumn()
		{
			this.totalsRowFunctionField = ST_TotalsRowFunction.none;
		}

		// Token: 0x060018FD RID: 6397 RVA: 0x0003C16C File Offset: 0x0003A36C
		public static CT_TableColumn Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TableColumn ct_TableColumn = new CT_TableColumn();
			if (node.Attributes["id"] != null)
			{
				ct_TableColumn.id = XmlHelper.ReadUInt(node.Attributes["id"]);
			}
			ct_TableColumn.uniqueName = XmlHelper.ReadString(node.Attributes["uniqueName"]);
			ct_TableColumn.name = XmlHelper.ReadString(node.Attributes["name"]);
			if (node.Attributes["totalsRowFunction"] != null)
			{
				ct_TableColumn.totalsRowFunction = (ST_TotalsRowFunction)Enum.Parse(typeof(ST_TotalsRowFunction), node.Attributes["totalsRowFunction"].Value);
			}
			ct_TableColumn.totalsRowLabel = XmlHelper.ReadString(node.Attributes["totalsRowLabel"]);
			if (node.Attributes["queryTableFieldId"] != null)
			{
				ct_TableColumn.queryTableFieldId = XmlHelper.ReadUInt(node.Attributes["queryTableFieldId"]);
			}
			if (node.Attributes["headerRowDxfId"] != null)
			{
				ct_TableColumn.headerRowDxfId = XmlHelper.ReadUInt(node.Attributes["headerRowDxfId"]);
			}
			if (node.Attributes["dataDxfId"] != null)
			{
				ct_TableColumn.dataDxfId = XmlHelper.ReadUInt(node.Attributes["dataDxfId"]);
			}
			if (node.Attributes["totalsRowDxfId"] != null)
			{
				ct_TableColumn.totalsRowDxfId = XmlHelper.ReadUInt(node.Attributes["totalsRowDxfId"]);
			}
			ct_TableColumn.headerRowCellStyle = XmlHelper.ReadString(node.Attributes["headerRowCellStyle"]);
			ct_TableColumn.dataCellStyle = XmlHelper.ReadString(node.Attributes["dataCellStyle"]);
			ct_TableColumn.totalsRowCellStyle = XmlHelper.ReadString(node.Attributes["totalsRowCellStyle"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "calculatedColumnFormula")
				{
					ct_TableColumn.calculatedColumnFormula = CT_TableFormula.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "totalsRowFormula")
				{
					ct_TableColumn.totalsRowFormula = CT_TableFormula.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "xmlColumnPr")
				{
					ct_TableColumn.xmlColumnPr = CT_XmlColumnPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_TableColumn.extLst = CT_ExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_TableColumn;
		}

		// Token: 0x060018FE RID: 6398 RVA: 0x0003C418 File Offset: 0x0003A618
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "id", this.id);
			XmlHelper.WriteAttribute(sw, "uniqueName", this.uniqueName);
			XmlHelper.WriteAttribute(sw, "name", this.name);
			XmlHelper.WriteAttribute(sw, "totalsRowFunction", this.totalsRowFunction.ToString());
			XmlHelper.WriteAttribute(sw, "totalsRowLabel", this.totalsRowLabel);
			XmlHelper.WriteAttribute(sw, "queryTableFieldId", this.queryTableFieldId);
			XmlHelper.WriteAttribute(sw, "headerRowDxfId", this.headerRowDxfId);
			XmlHelper.WriteAttribute(sw, "dataDxfId", this.dataDxfId);
			XmlHelper.WriteAttribute(sw, "totalsRowDxfId", this.totalsRowDxfId);
			XmlHelper.WriteAttribute(sw, "headerRowCellStyle", this.headerRowCellStyle);
			XmlHelper.WriteAttribute(sw, "dataCellStyle", this.dataCellStyle);
			XmlHelper.WriteAttribute(sw, "totalsRowCellStyle", this.totalsRowCellStyle);
			sw.Write(">");
			if (this.calculatedColumnFormula != null)
			{
				this.calculatedColumnFormula.Write(sw, "calculatedColumnFormula");
			}
			if (this.totalsRowFormula != null)
			{
				this.totalsRowFormula.Write(sw, "totalsRowFormula");
			}
			if (this.xmlColumnPr != null)
			{
				this.xmlColumnPr.Write(sw, "xmlColumnPr");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x1700098D RID: 2445
		// (get) Token: 0x060018FF RID: 6399 RVA: 0x0003C58C File Offset: 0x0003A78C
		// (set) Token: 0x06001900 RID: 6400 RVA: 0x0003C594 File Offset: 0x0003A794
		[XmlElement]
		public CT_TableFormula calculatedColumnFormula
		{
			get
			{
				return this.calculatedColumnFormulaField;
			}
			set
			{
				this.calculatedColumnFormulaField = value;
			}
		}

		// Token: 0x1700098E RID: 2446
		// (get) Token: 0x06001901 RID: 6401 RVA: 0x0003C59D File Offset: 0x0003A79D
		// (set) Token: 0x06001902 RID: 6402 RVA: 0x0003C5A5 File Offset: 0x0003A7A5
		[XmlElement]
		public CT_TableFormula totalsRowFormula
		{
			get
			{
				return this.totalsRowFormulaField;
			}
			set
			{
				this.totalsRowFormulaField = value;
			}
		}

		// Token: 0x1700098F RID: 2447
		// (get) Token: 0x06001903 RID: 6403 RVA: 0x0003C5AE File Offset: 0x0003A7AE
		// (set) Token: 0x06001904 RID: 6404 RVA: 0x0003C5B6 File Offset: 0x0003A7B6
		public CT_XmlColumnPr xmlColumnPr
		{
			get
			{
				return this.xmlColumnPrField;
			}
			set
			{
				this.xmlColumnPrField = value;
			}
		}

		// Token: 0x17000990 RID: 2448
		// (get) Token: 0x06001905 RID: 6405 RVA: 0x0003C5BF File Offset: 0x0003A7BF
		// (set) Token: 0x06001906 RID: 6406 RVA: 0x0003C5C7 File Offset: 0x0003A7C7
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

		// Token: 0x17000991 RID: 2449
		// (get) Token: 0x06001907 RID: 6407 RVA: 0x0003C5D0 File Offset: 0x0003A7D0
		// (set) Token: 0x06001908 RID: 6408 RVA: 0x0003C5D8 File Offset: 0x0003A7D8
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

		// Token: 0x17000992 RID: 2450
		// (get) Token: 0x06001909 RID: 6409 RVA: 0x0003C5E1 File Offset: 0x0003A7E1
		// (set) Token: 0x0600190A RID: 6410 RVA: 0x0003C5E9 File Offset: 0x0003A7E9
		[XmlAttribute]
		public string uniqueName
		{
			get
			{
				return this.uniqueNameField;
			}
			set
			{
				this.uniqueNameField = value;
			}
		}

		// Token: 0x17000993 RID: 2451
		// (get) Token: 0x0600190B RID: 6411 RVA: 0x0003C5F2 File Offset: 0x0003A7F2
		// (set) Token: 0x0600190C RID: 6412 RVA: 0x0003C5FA File Offset: 0x0003A7FA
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

		// Token: 0x17000994 RID: 2452
		// (get) Token: 0x0600190D RID: 6413 RVA: 0x0003C603 File Offset: 0x0003A803
		// (set) Token: 0x0600190E RID: 6414 RVA: 0x0003C60B File Offset: 0x0003A80B
		[XmlAttribute]
		[DefaultValue(ST_TotalsRowFunction.none)]
		public ST_TotalsRowFunction totalsRowFunction
		{
			get
			{
				return this.totalsRowFunctionField;
			}
			set
			{
				this.totalsRowFunctionField = value;
			}
		}

		// Token: 0x17000995 RID: 2453
		// (get) Token: 0x0600190F RID: 6415 RVA: 0x0003C614 File Offset: 0x0003A814
		// (set) Token: 0x06001910 RID: 6416 RVA: 0x0003C61C File Offset: 0x0003A81C
		[XmlAttribute]
		public string totalsRowLabel
		{
			get
			{
				return this.totalsRowLabelField;
			}
			set
			{
				this.totalsRowLabelField = value;
			}
		}

		// Token: 0x17000996 RID: 2454
		// (get) Token: 0x06001911 RID: 6417 RVA: 0x0003C625 File Offset: 0x0003A825
		// (set) Token: 0x06001912 RID: 6418 RVA: 0x0003C62D File Offset: 0x0003A82D
		[XmlAttribute]
		public uint queryTableFieldId
		{
			get
			{
				return this.queryTableFieldIdField;
			}
			set
			{
				this.queryTableFieldIdField = value;
			}
		}

		// Token: 0x17000997 RID: 2455
		// (get) Token: 0x06001913 RID: 6419 RVA: 0x0003C636 File Offset: 0x0003A836
		// (set) Token: 0x06001914 RID: 6420 RVA: 0x0003C63E File Offset: 0x0003A83E
		[XmlIgnore]
		public bool queryTableFieldIdSpecified
		{
			get
			{
				return this.queryTableFieldIdFieldSpecified;
			}
			set
			{
				this.queryTableFieldIdFieldSpecified = value;
			}
		}

		// Token: 0x17000998 RID: 2456
		// (get) Token: 0x06001915 RID: 6421 RVA: 0x0003C647 File Offset: 0x0003A847
		// (set) Token: 0x06001916 RID: 6422 RVA: 0x0003C64F File Offset: 0x0003A84F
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

		// Token: 0x17000999 RID: 2457
		// (get) Token: 0x06001917 RID: 6423 RVA: 0x0003C658 File Offset: 0x0003A858
		// (set) Token: 0x06001918 RID: 6424 RVA: 0x0003C660 File Offset: 0x0003A860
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

		// Token: 0x1700099A RID: 2458
		// (get) Token: 0x06001919 RID: 6425 RVA: 0x0003C669 File Offset: 0x0003A869
		// (set) Token: 0x0600191A RID: 6426 RVA: 0x0003C671 File Offset: 0x0003A871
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

		// Token: 0x1700099B RID: 2459
		// (get) Token: 0x0600191B RID: 6427 RVA: 0x0003C67A File Offset: 0x0003A87A
		// (set) Token: 0x0600191C RID: 6428 RVA: 0x0003C682 File Offset: 0x0003A882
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

		// Token: 0x1700099C RID: 2460
		// (get) Token: 0x0600191D RID: 6429 RVA: 0x0003C68B File Offset: 0x0003A88B
		// (set) Token: 0x0600191E RID: 6430 RVA: 0x0003C693 File Offset: 0x0003A893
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

		// Token: 0x1700099D RID: 2461
		// (get) Token: 0x0600191F RID: 6431 RVA: 0x0003C69C File Offset: 0x0003A89C
		// (set) Token: 0x06001920 RID: 6432 RVA: 0x0003C6A4 File Offset: 0x0003A8A4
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

		// Token: 0x1700099E RID: 2462
		// (get) Token: 0x06001921 RID: 6433 RVA: 0x0003C6AD File Offset: 0x0003A8AD
		// (set) Token: 0x06001922 RID: 6434 RVA: 0x0003C6B5 File Offset: 0x0003A8B5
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

		// Token: 0x1700099F RID: 2463
		// (get) Token: 0x06001923 RID: 6435 RVA: 0x0003C6BE File Offset: 0x0003A8BE
		// (set) Token: 0x06001924 RID: 6436 RVA: 0x0003C6C6 File Offset: 0x0003A8C6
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

		// Token: 0x170009A0 RID: 2464
		// (get) Token: 0x06001925 RID: 6437 RVA: 0x0003C6CF File Offset: 0x0003A8CF
		// (set) Token: 0x06001926 RID: 6438 RVA: 0x0003C6D7 File Offset: 0x0003A8D7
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

		// Token: 0x04000D81 RID: 3457
		private CT_TableFormula calculatedColumnFormulaField;

		// Token: 0x04000D82 RID: 3458
		private CT_TableFormula totalsRowFormulaField;

		// Token: 0x04000D83 RID: 3459
		private CT_XmlColumnPr xmlColumnPrField;

		// Token: 0x04000D84 RID: 3460
		private CT_ExtensionList extLstField;

		// Token: 0x04000D85 RID: 3461
		private uint idField;

		// Token: 0x04000D86 RID: 3462
		private string uniqueNameField;

		// Token: 0x04000D87 RID: 3463
		private string nameField;

		// Token: 0x04000D88 RID: 3464
		private ST_TotalsRowFunction totalsRowFunctionField;

		// Token: 0x04000D89 RID: 3465
		private string totalsRowLabelField;

		// Token: 0x04000D8A RID: 3466
		private uint queryTableFieldIdField;

		// Token: 0x04000D8B RID: 3467
		private bool queryTableFieldIdFieldSpecified;

		// Token: 0x04000D8C RID: 3468
		private uint headerRowDxfIdField;

		// Token: 0x04000D8D RID: 3469
		private bool headerRowDxfIdFieldSpecified;

		// Token: 0x04000D8E RID: 3470
		private uint dataDxfIdField;

		// Token: 0x04000D8F RID: 3471
		private bool dataDxfIdFieldSpecified;

		// Token: 0x04000D90 RID: 3472
		private uint totalsRowDxfIdField;

		// Token: 0x04000D91 RID: 3473
		private bool totalsRowDxfIdFieldSpecified;

		// Token: 0x04000D92 RID: 3474
		private string headerRowCellStyleField;

		// Token: 0x04000D93 RID: 3475
		private string dataCellStyleField;

		// Token: 0x04000D94 RID: 3476
		private string totalsRowCellStyleField;
	}
}
