using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x0200055F RID: 1375
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_TextFields
	{
		// Token: 0x060036A3 RID: 13987 RVA: 0x000864C9 File Offset: 0x000846C9
		public CT_TextFields()
		{
			this.countField = 1U;
		}

		// Token: 0x17001432 RID: 5170
		// (get) Token: 0x060036A4 RID: 13988 RVA: 0x000864D8 File Offset: 0x000846D8
		// (set) Token: 0x060036A5 RID: 13989 RVA: 0x000864E0 File Offset: 0x000846E0
		[XmlElement("textField")]
		public CT_TextField[] textField
		{
			get
			{
				return this.textFieldField;
			}
			set
			{
				this.textFieldField = value;
			}
		}

		// Token: 0x17001433 RID: 5171
		// (get) Token: 0x060036A6 RID: 13990 RVA: 0x000864E9 File Offset: 0x000846E9
		// (set) Token: 0x060036A7 RID: 13991 RVA: 0x000864F1 File Offset: 0x000846F1
		[DefaultValue(typeof(uint), "1")]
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

		// Token: 0x040022B1 RID: 8881
		private CT_TextField[] textFieldField;

		// Token: 0x040022B2 RID: 8882
		private uint countField;
	}
}
