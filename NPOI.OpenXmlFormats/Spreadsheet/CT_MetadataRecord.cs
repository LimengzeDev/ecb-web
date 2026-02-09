using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000539 RID: 1337
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_MetadataRecord
	{
		// Token: 0x1700139F RID: 5023
		// (get) Token: 0x0600355A RID: 13658 RVA: 0x0008554D File Offset: 0x0008374D
		// (set) Token: 0x0600355B RID: 13659 RVA: 0x00085555 File Offset: 0x00083755
		[XmlAttribute]
		public uint t
		{
			get
			{
				return this.tField;
			}
			set
			{
				this.tField = value;
			}
		}

		// Token: 0x170013A0 RID: 5024
		// (get) Token: 0x0600355C RID: 13660 RVA: 0x0008555E File Offset: 0x0008375E
		// (set) Token: 0x0600355D RID: 13661 RVA: 0x00085566 File Offset: 0x00083766
		[XmlAttribute]
		public uint v
		{
			get
			{
				return this.vField;
			}
			set
			{
				this.vField = value;
			}
		}

		// Token: 0x040021C6 RID: 8646
		private uint tField;

		// Token: 0x040021C7 RID: 8647
		private uint vField;
	}
}
