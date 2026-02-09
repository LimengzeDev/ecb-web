using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200056A RID: 1386
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_QueryTableFields
	{
		// Token: 0x06003725 RID: 14117 RVA: 0x000869D9 File Offset: 0x00084BD9
		public CT_QueryTableFields()
		{
			this.countField = 0U;
			this.queryTableFieldField = new List<CT_QueryTableField>();
		}

		// Token: 0x17001470 RID: 5232
		// (get) Token: 0x06003726 RID: 14118 RVA: 0x000869F3 File Offset: 0x00084BF3
		// (set) Token: 0x06003727 RID: 14119 RVA: 0x000869FB File Offset: 0x00084BFB
		[XmlElement("queryTableField")]
		public List<CT_QueryTableField> queryTableField
		{
			get
			{
				return this.queryTableFieldField;
			}
			set
			{
				this.queryTableFieldField = value;
			}
		}

		// Token: 0x17001471 RID: 5233
		// (get) Token: 0x06003728 RID: 14120 RVA: 0x00086A04 File Offset: 0x00084C04
		// (set) Token: 0x06003729 RID: 14121 RVA: 0x00086A0C File Offset: 0x00084C0C
		[XmlAttribute]
		[DefaultValue(typeof(uint), "0")]
		public uint count
		{
			get
			{
				return this.countField;
			}
			set
			{
				this.countField = value;
			}
		}

		// Token: 0x0400230B RID: 8971
		private List<CT_QueryTableField> queryTableFieldField;

		// Token: 0x0400230C RID: 8972
		private uint countField;
	}
}
