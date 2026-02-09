using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200057A RID: 1402
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_DdeValues
	{
		// Token: 0x060037B5 RID: 14261 RVA: 0x0008737D File Offset: 0x0008557D
		public CT_DdeValues()
		{
			this.rowsField = 1U;
			this.colsField = 1U;
		}

		// Token: 0x170014AA RID: 5290
		// (get) Token: 0x060037B6 RID: 14262 RVA: 0x00087393 File Offset: 0x00085593
		// (set) Token: 0x060037B7 RID: 14263 RVA: 0x0008739B File Offset: 0x0008559B
		[XmlElement("value")]
		public CT_DdeValue[] value
		{
			get
			{
				return this.valueField;
			}
			set
			{
				this.valueField = value;
			}
		}

		// Token: 0x170014AB RID: 5291
		// (get) Token: 0x060037B8 RID: 14264 RVA: 0x000873A4 File Offset: 0x000855A4
		// (set) Token: 0x060037B9 RID: 14265 RVA: 0x000873AC File Offset: 0x000855AC
		[XmlAttribute]
		[DefaultValue(typeof(uint), "1")]
		public uint rows
		{
			get
			{
				return this.rowsField;
			}
			set
			{
				this.rowsField = value;
			}
		}

		// Token: 0x170014AC RID: 5292
		// (get) Token: 0x060037BA RID: 14266 RVA: 0x000873B5 File Offset: 0x000855B5
		// (set) Token: 0x060037BB RID: 14267 RVA: 0x000873BD File Offset: 0x000855BD
		[DefaultValue(typeof(uint), "1")]
		[XmlAttribute]
		public uint cols
		{
			get
			{
				return this.colsField;
			}
			set
			{
				this.colsField = value;
			}
		}

		// Token: 0x0400234D RID: 9037
		private CT_DdeValue[] valueField;

		// Token: 0x0400234E RID: 9038
		private uint rowsField;

		// Token: 0x0400234F RID: 9039
		private uint colsField;
	}
}
