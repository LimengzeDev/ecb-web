using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020004EF RID: 1263
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_SheetProtection
	{
		// Token: 0x060031B4 RID: 12724 RVA: 0x0007D290 File Offset: 0x0007B490
		public CT_SheetProtection()
		{
			this.formatCellsField = true;
			this.formatColumnsField = true;
			this.formatRowsField = true;
			this.insertColumnsField = true;
			this.insertRowsField = true;
			this.insertHyperlinksField = true;
			this.deleteColumnsField = true;
			this.deleteRowsField = true;
			this.selectLockedCellsField = false;
			this.sortField = true;
			this.autoFilterField = true;
			this.pivotTablesField = true;
			this.selectUnlockedCellsField = false;
		}

		// Token: 0x17001227 RID: 4647
		// (get) Token: 0x060031B5 RID: 12725 RVA: 0x0007D2FE File Offset: 0x0007B4FE
		// (set) Token: 0x060031B6 RID: 12726 RVA: 0x0007D306 File Offset: 0x0007B506
		[XmlAttribute]
		public string password
		{
			get
			{
				return this.passwordField;
			}
			set
			{
				this.passwordField = value;
			}
		}

		// Token: 0x17001228 RID: 4648
		// (get) Token: 0x060031B7 RID: 12727 RVA: 0x0007D30F File Offset: 0x0007B50F
		// (set) Token: 0x060031B8 RID: 12728 RVA: 0x0007D317 File Offset: 0x0007B517
		[DefaultValue(false)]
		[XmlAttribute]
		public bool sheet
		{
			get
			{
				return this.sheetField;
			}
			set
			{
				this.sheetField = value;
			}
		}

		// Token: 0x17001229 RID: 4649
		// (get) Token: 0x060031B9 RID: 12729 RVA: 0x0007D320 File Offset: 0x0007B520
		// (set) Token: 0x060031BA RID: 12730 RVA: 0x0007D328 File Offset: 0x0007B528
		[XmlAttribute]
		[DefaultValue(false)]
		public bool objects
		{
			get
			{
				return this.objectsField;
			}
			set
			{
				this.objectsField = value;
			}
		}

		// Token: 0x1700122A RID: 4650
		// (get) Token: 0x060031BB RID: 12731 RVA: 0x0007D331 File Offset: 0x0007B531
		// (set) Token: 0x060031BC RID: 12732 RVA: 0x0007D339 File Offset: 0x0007B539
		[DefaultValue(false)]
		[XmlAttribute]
		public bool scenarios
		{
			get
			{
				return this.scenariosField;
			}
			set
			{
				this.scenariosField = value;
			}
		}

		// Token: 0x1700122B RID: 4651
		// (get) Token: 0x060031BD RID: 12733 RVA: 0x0007D342 File Offset: 0x0007B542
		// (set) Token: 0x060031BE RID: 12734 RVA: 0x0007D34A File Offset: 0x0007B54A
		[DefaultValue(true)]
		[XmlAttribute]
		public bool formatCells
		{
			get
			{
				return this.formatCellsField;
			}
			set
			{
				this.formatCellsField = value;
			}
		}

		// Token: 0x1700122C RID: 4652
		// (get) Token: 0x060031BF RID: 12735 RVA: 0x0007D353 File Offset: 0x0007B553
		// (set) Token: 0x060031C0 RID: 12736 RVA: 0x0007D35B File Offset: 0x0007B55B
		[XmlAttribute]
		[DefaultValue(true)]
		public bool formatColumns
		{
			get
			{
				return this.formatColumnsField;
			}
			set
			{
				this.formatColumnsField = value;
			}
		}

		// Token: 0x1700122D RID: 4653
		// (get) Token: 0x060031C1 RID: 12737 RVA: 0x0007D364 File Offset: 0x0007B564
		// (set) Token: 0x060031C2 RID: 12738 RVA: 0x0007D36C File Offset: 0x0007B56C
		[DefaultValue(true)]
		[XmlAttribute]
		public bool formatRows
		{
			get
			{
				return this.formatRowsField;
			}
			set
			{
				this.formatRowsField = value;
			}
		}

		// Token: 0x1700122E RID: 4654
		// (get) Token: 0x060031C3 RID: 12739 RVA: 0x0007D375 File Offset: 0x0007B575
		// (set) Token: 0x060031C4 RID: 12740 RVA: 0x0007D37D File Offset: 0x0007B57D
		[DefaultValue(true)]
		[XmlAttribute]
		public bool insertColumns
		{
			get
			{
				return this.insertColumnsField;
			}
			set
			{
				this.insertColumnsField = value;
			}
		}

		// Token: 0x1700122F RID: 4655
		// (get) Token: 0x060031C5 RID: 12741 RVA: 0x0007D386 File Offset: 0x0007B586
		// (set) Token: 0x060031C6 RID: 12742 RVA: 0x0007D38E File Offset: 0x0007B58E
		[DefaultValue(true)]
		[XmlAttribute]
		public bool insertRows
		{
			get
			{
				return this.insertRowsField;
			}
			set
			{
				this.insertRowsField = value;
			}
		}

		// Token: 0x17001230 RID: 4656
		// (get) Token: 0x060031C7 RID: 12743 RVA: 0x0007D397 File Offset: 0x0007B597
		// (set) Token: 0x060031C8 RID: 12744 RVA: 0x0007D39F File Offset: 0x0007B59F
		[XmlAttribute]
		[DefaultValue(true)]
		public bool insertHyperlinks
		{
			get
			{
				return this.insertHyperlinksField;
			}
			set
			{
				this.insertHyperlinksField = value;
			}
		}

		// Token: 0x17001231 RID: 4657
		// (get) Token: 0x060031C9 RID: 12745 RVA: 0x0007D3A8 File Offset: 0x0007B5A8
		// (set) Token: 0x060031CA RID: 12746 RVA: 0x0007D3B0 File Offset: 0x0007B5B0
		[DefaultValue(true)]
		[XmlAttribute]
		public bool deleteColumns
		{
			get
			{
				return this.deleteColumnsField;
			}
			set
			{
				this.deleteColumnsField = value;
			}
		}

		// Token: 0x17001232 RID: 4658
		// (get) Token: 0x060031CB RID: 12747 RVA: 0x0007D3B9 File Offset: 0x0007B5B9
		// (set) Token: 0x060031CC RID: 12748 RVA: 0x0007D3C1 File Offset: 0x0007B5C1
		[XmlAttribute]
		[DefaultValue(true)]
		public bool deleteRows
		{
			get
			{
				return this.deleteRowsField;
			}
			set
			{
				this.deleteRowsField = value;
			}
		}

		// Token: 0x17001233 RID: 4659
		// (get) Token: 0x060031CD RID: 12749 RVA: 0x0007D3CA File Offset: 0x0007B5CA
		// (set) Token: 0x060031CE RID: 12750 RVA: 0x0007D3D2 File Offset: 0x0007B5D2
		[DefaultValue(false)]
		[XmlAttribute]
		public bool selectLockedCells
		{
			get
			{
				return this.selectLockedCellsField;
			}
			set
			{
				this.selectLockedCellsField = value;
			}
		}

		// Token: 0x17001234 RID: 4660
		// (get) Token: 0x060031CF RID: 12751 RVA: 0x0007D3DB File Offset: 0x0007B5DB
		// (set) Token: 0x060031D0 RID: 12752 RVA: 0x0007D3E3 File Offset: 0x0007B5E3
		[XmlAttribute]
		[DefaultValue(true)]
		public bool sort
		{
			get
			{
				return this.sortField;
			}
			set
			{
				this.sortField = value;
			}
		}

		// Token: 0x17001235 RID: 4661
		// (get) Token: 0x060031D1 RID: 12753 RVA: 0x0007D3EC File Offset: 0x0007B5EC
		// (set) Token: 0x060031D2 RID: 12754 RVA: 0x0007D3F4 File Offset: 0x0007B5F4
		[XmlAttribute]
		[DefaultValue(true)]
		public bool autoFilter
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

		// Token: 0x17001236 RID: 4662
		// (get) Token: 0x060031D3 RID: 12755 RVA: 0x0007D3FD File Offset: 0x0007B5FD
		// (set) Token: 0x060031D4 RID: 12756 RVA: 0x0007D405 File Offset: 0x0007B605
		[DefaultValue(true)]
		[XmlAttribute]
		public bool pivotTables
		{
			get
			{
				return this.pivotTablesField;
			}
			set
			{
				this.pivotTablesField = value;
			}
		}

		// Token: 0x17001237 RID: 4663
		// (get) Token: 0x060031D5 RID: 12757 RVA: 0x0007D40E File Offset: 0x0007B60E
		// (set) Token: 0x060031D6 RID: 12758 RVA: 0x0007D416 File Offset: 0x0007B616
		[XmlAttribute]
		[DefaultValue(false)]
		public bool selectUnlockedCells
		{
			get
			{
				return this.selectUnlockedCellsField;
			}
			set
			{
				this.selectUnlockedCellsField = value;
			}
		}

		// Token: 0x060031D7 RID: 12759 RVA: 0x0007D420 File Offset: 0x0007B620
		public static CT_SheetProtection Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_SheetProtection
			{
				password = XmlHelper.ReadString(node.Attributes["password"]),
				sheet = XmlHelper.ReadBool(node.Attributes["sheet"]),
				objects = XmlHelper.ReadBool(node.Attributes["objects"]),
				scenarios = XmlHelper.ReadBool(node.Attributes["scenarios"]),
				formatCells = XmlHelper.ReadBool(node.Attributes["formatCells"]),
				formatColumns = XmlHelper.ReadBool(node.Attributes["formatColumns"]),
				formatRows = XmlHelper.ReadBool(node.Attributes["formatRows"]),
				insertColumns = XmlHelper.ReadBool(node.Attributes["insertColumns"]),
				insertRows = XmlHelper.ReadBool(node.Attributes["insertRows"]),
				insertHyperlinks = XmlHelper.ReadBool(node.Attributes["insertHyperlinks"]),
				deleteColumns = XmlHelper.ReadBool(node.Attributes["deleteColumns"]),
				deleteRows = XmlHelper.ReadBool(node.Attributes["deleteRows"]),
				selectLockedCells = XmlHelper.ReadBool(node.Attributes["selectLockedCells"]),
				sort = XmlHelper.ReadBool(node.Attributes["sort"]),
				autoFilter = XmlHelper.ReadBool(node.Attributes["autoFilter"]),
				pivotTables = XmlHelper.ReadBool(node.Attributes["pivotTables"]),
				selectUnlockedCells = XmlHelper.ReadBool(node.Attributes["selectUnlockedCells"])
			};
		}

		// Token: 0x060031D8 RID: 12760 RVA: 0x0007D604 File Offset: 0x0007B804
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "password", this.password);
			XmlHelper.WriteAttribute(sw, "sheet", this.sheet);
			XmlHelper.WriteAttribute(sw, "objects", this.objects);
			XmlHelper.WriteAttribute(sw, "scenarios", this.scenarios);
			XmlHelper.WriteAttribute(sw, "formatCells", this.formatCells);
			XmlHelper.WriteAttribute(sw, "formatColumns", this.formatColumns);
			XmlHelper.WriteAttribute(sw, "formatRows", this.formatRows);
			XmlHelper.WriteAttribute(sw, "insertColumns", this.insertColumns);
			XmlHelper.WriteAttribute(sw, "insertRows", this.insertRows);
			XmlHelper.WriteAttribute(sw, "insertHyperlinks", this.insertHyperlinks);
			XmlHelper.WriteAttribute(sw, "deleteColumns", this.deleteColumns);
			XmlHelper.WriteAttribute(sw, "deleteRows", this.deleteRows);
			XmlHelper.WriteAttribute(sw, "selectLockedCells", this.selectLockedCells);
			XmlHelper.WriteAttribute(sw, "sort", this.sort);
			XmlHelper.WriteAttribute(sw, "autoFilter", this.autoFilter);
			XmlHelper.WriteAttribute(sw, "pivotTables", this.pivotTables);
			XmlHelper.WriteAttribute(sw, "selectUnlockedCells", this.selectUnlockedCells);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x04001FDA RID: 8154
		private string passwordField;

		// Token: 0x04001FDB RID: 8155
		private bool sheetField;

		// Token: 0x04001FDC RID: 8156
		private bool objectsField;

		// Token: 0x04001FDD RID: 8157
		private bool scenariosField;

		// Token: 0x04001FDE RID: 8158
		private bool formatCellsField;

		// Token: 0x04001FDF RID: 8159
		private bool formatColumnsField;

		// Token: 0x04001FE0 RID: 8160
		private bool formatRowsField;

		// Token: 0x04001FE1 RID: 8161
		private bool insertColumnsField;

		// Token: 0x04001FE2 RID: 8162
		private bool insertRowsField;

		// Token: 0x04001FE3 RID: 8163
		private bool insertHyperlinksField;

		// Token: 0x04001FE4 RID: 8164
		private bool deleteColumnsField;

		// Token: 0x04001FE5 RID: 8165
		private bool deleteRowsField;

		// Token: 0x04001FE6 RID: 8166
		private bool selectLockedCellsField;

		// Token: 0x04001FE7 RID: 8167
		private bool sortField;

		// Token: 0x04001FE8 RID: 8168
		private bool autoFilterField;

		// Token: 0x04001FE9 RID: 8169
		private bool pivotTablesField;

		// Token: 0x04001FEA RID: 8170
		private bool selectUnlockedCellsField;
	}
}
