using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003E3 RID: 995
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/compatibility")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/compatibility", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_Compat
	{
		// Token: 0x17000E07 RID: 3591
		// (get) Token: 0x06002707 RID: 9991 RVA: 0x0006A25D File Offset: 0x0006845D
		// (set) Token: 0x06002708 RID: 9992 RVA: 0x0006A265 File Offset: 0x00068465
		[XmlAttribute(DataType = "token")]
		public string spid
		{
			get
			{
				return this.spidField;
			}
			set
			{
				this.spidField = value;
			}
		}

		// Token: 0x040018FA RID: 6394
		private string spidField;
	}
}
