using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200056C RID: 1388
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_QueryTableDeletedFields
	{
		// Token: 0x1700147A RID: 5242
		// (get) Token: 0x0600373B RID: 14139 RVA: 0x00086AC8 File Offset: 0x00084CC8
		// (set) Token: 0x0600373C RID: 14140 RVA: 0x00086AD0 File Offset: 0x00084CD0
		[XmlElement("deletedField")]
		public CT_DeletedField[] deletedField
		{
			get
			{
				return this.deletedFieldField;
			}
			set
			{
				this.deletedFieldField = value;
			}
		}

		// Token: 0x1700147B RID: 5243
		// (get) Token: 0x0600373D RID: 14141 RVA: 0x00086AD9 File Offset: 0x00084CD9
		// (set) Token: 0x0600373E RID: 14142 RVA: 0x00086AE1 File Offset: 0x00084CE1
		[XmlAttribute]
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

		// Token: 0x1700147C RID: 5244
		// (get) Token: 0x0600373F RID: 14143 RVA: 0x00086AEA File Offset: 0x00084CEA
		// (set) Token: 0x06003740 RID: 14144 RVA: 0x00086AF2 File Offset: 0x00084CF2
		[XmlIgnore]
		public bool countSpecified
		{
			get
			{
				return this.countFieldSpecified;
			}
			set
			{
				this.countFieldSpecified = value;
			}
		}

		// Token: 0x04002315 RID: 8981
		private CT_DeletedField[] deletedFieldField;

		// Token: 0x04002316 RID: 8982
		private uint countField;

		// Token: 0x04002317 RID: 8983
		private bool countFieldSpecified;
	}
}
