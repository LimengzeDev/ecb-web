using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200056B RID: 1387
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_QueryTableField
	{
		// Token: 0x0600372A RID: 14122 RVA: 0x00086A15 File Offset: 0x00084C15
		public CT_QueryTableField()
		{
			this.dataBoundField = true;
			this.rowNumbersField = false;
			this.fillFormulasField = false;
			this.clippedField = false;
			this.tableColumnIdField = 0U;
		}

		// Token: 0x17001472 RID: 5234
		// (get) Token: 0x0600372B RID: 14123 RVA: 0x00086A40 File Offset: 0x00084C40
		// (set) Token: 0x0600372C RID: 14124 RVA: 0x00086A48 File Offset: 0x00084C48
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

		// Token: 0x17001473 RID: 5235
		// (get) Token: 0x0600372D RID: 14125 RVA: 0x00086A51 File Offset: 0x00084C51
		// (set) Token: 0x0600372E RID: 14126 RVA: 0x00086A59 File Offset: 0x00084C59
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

		// Token: 0x17001474 RID: 5236
		// (get) Token: 0x0600372F RID: 14127 RVA: 0x00086A62 File Offset: 0x00084C62
		// (set) Token: 0x06003730 RID: 14128 RVA: 0x00086A6A File Offset: 0x00084C6A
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

		// Token: 0x17001475 RID: 5237
		// (get) Token: 0x06003731 RID: 14129 RVA: 0x00086A73 File Offset: 0x00084C73
		// (set) Token: 0x06003732 RID: 14130 RVA: 0x00086A7B File Offset: 0x00084C7B
		[DefaultValue(true)]
		[XmlAttribute]
		public bool dataBound
		{
			get
			{
				return this.dataBoundField;
			}
			set
			{
				this.dataBoundField = value;
			}
		}

		// Token: 0x17001476 RID: 5238
		// (get) Token: 0x06003733 RID: 14131 RVA: 0x00086A84 File Offset: 0x00084C84
		// (set) Token: 0x06003734 RID: 14132 RVA: 0x00086A8C File Offset: 0x00084C8C
		[XmlAttribute]
		[DefaultValue(false)]
		public bool rowNumbers
		{
			get
			{
				return this.rowNumbersField;
			}
			set
			{
				this.rowNumbersField = value;
			}
		}

		// Token: 0x17001477 RID: 5239
		// (get) Token: 0x06003735 RID: 14133 RVA: 0x00086A95 File Offset: 0x00084C95
		// (set) Token: 0x06003736 RID: 14134 RVA: 0x00086A9D File Offset: 0x00084C9D
		[XmlAttribute]
		[DefaultValue(false)]
		public bool fillFormulas
		{
			get
			{
				return this.fillFormulasField;
			}
			set
			{
				this.fillFormulasField = value;
			}
		}

		// Token: 0x17001478 RID: 5240
		// (get) Token: 0x06003737 RID: 14135 RVA: 0x00086AA6 File Offset: 0x00084CA6
		// (set) Token: 0x06003738 RID: 14136 RVA: 0x00086AAE File Offset: 0x00084CAE
		[DefaultValue(false)]
		[XmlAttribute]
		public bool clipped
		{
			get
			{
				return this.clippedField;
			}
			set
			{
				this.clippedField = value;
			}
		}

		// Token: 0x17001479 RID: 5241
		// (get) Token: 0x06003739 RID: 14137 RVA: 0x00086AB7 File Offset: 0x00084CB7
		// (set) Token: 0x0600373A RID: 14138 RVA: 0x00086ABF File Offset: 0x00084CBF
		[DefaultValue(typeof(uint), "0")]
		[XmlAttribute]
		public uint tableColumnId
		{
			get
			{
				return this.tableColumnIdField;
			}
			set
			{
				this.tableColumnIdField = value;
			}
		}

		// Token: 0x0400230D RID: 8973
		private CT_ExtensionList extLstField;

		// Token: 0x0400230E RID: 8974
		private uint idField;

		// Token: 0x0400230F RID: 8975
		private string nameField;

		// Token: 0x04002310 RID: 8976
		private bool dataBoundField;

		// Token: 0x04002311 RID: 8977
		private bool rowNumbersField;

		// Token: 0x04002312 RID: 8978
		private bool fillFormulasField;

		// Token: 0x04002313 RID: 8979
		private bool clippedField;

		// Token: 0x04002314 RID: 8980
		private uint tableColumnIdField;
	}
}
