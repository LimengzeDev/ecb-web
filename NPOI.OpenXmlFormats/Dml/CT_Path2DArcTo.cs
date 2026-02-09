using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000403 RID: 1027
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_Path2DArcTo
	{
		// Token: 0x17000E42 RID: 3650
		// (get) Token: 0x060027B5 RID: 10165 RVA: 0x0006B371 File Offset: 0x00069571
		// (set) Token: 0x060027B6 RID: 10166 RVA: 0x0006B379 File Offset: 0x00069579
		[XmlAttribute]
		public string wR
		{
			get
			{
				return this.wrField;
			}
			set
			{
				this.wrField = value;
			}
		}

		// Token: 0x17000E43 RID: 3651
		// (get) Token: 0x060027B7 RID: 10167 RVA: 0x0006B382 File Offset: 0x00069582
		// (set) Token: 0x060027B8 RID: 10168 RVA: 0x0006B38A File Offset: 0x0006958A
		[XmlAttribute]
		public string hR
		{
			get
			{
				return this.hrField;
			}
			set
			{
				this.hrField = value;
			}
		}

		// Token: 0x17000E44 RID: 3652
		// (get) Token: 0x060027B9 RID: 10169 RVA: 0x0006B393 File Offset: 0x00069593
		// (set) Token: 0x060027BA RID: 10170 RVA: 0x0006B39B File Offset: 0x0006959B
		[XmlAttribute]
		public string stAng
		{
			get
			{
				return this.stAngField;
			}
			set
			{
				this.stAngField = value;
			}
		}

		// Token: 0x17000E45 RID: 3653
		// (get) Token: 0x060027BB RID: 10171 RVA: 0x0006B3A4 File Offset: 0x000695A4
		// (set) Token: 0x060027BC RID: 10172 RVA: 0x0006B3AC File Offset: 0x000695AC
		[XmlAttribute]
		public string swAng
		{
			get
			{
				return this.swAngField;
			}
			set
			{
				this.swAngField = value;
			}
		}

		// Token: 0x04001A31 RID: 6705
		private string wrField;

		// Token: 0x04001A32 RID: 6706
		private string hrField;

		// Token: 0x04001A33 RID: 6707
		private string stAngField;

		// Token: 0x04001A34 RID: 6708
		private string swAngField;
	}
}
