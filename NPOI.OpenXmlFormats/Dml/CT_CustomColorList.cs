using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000157 RID: 343
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_CustomColorList
	{
		// Token: 0x06000DB3 RID: 3507 RVA: 0x0001DEBA File Offset: 0x0001C0BA
		public CT_CustomColorList()
		{
			this.custClrField = new List<CT_CustomColor>();
		}

		// Token: 0x17000532 RID: 1330
		// (get) Token: 0x06000DB4 RID: 3508 RVA: 0x0001DECD File Offset: 0x0001C0CD
		// (set) Token: 0x06000DB5 RID: 3509 RVA: 0x0001DED5 File Offset: 0x0001C0D5
		[XmlElement("custClr", Order = 0)]
		public List<CT_CustomColor> custClr
		{
			get
			{
				return this.custClrField;
			}
			set
			{
				this.custClrField = value;
			}
		}

		// Token: 0x04000708 RID: 1800
		private List<CT_CustomColor> custClrField;
	}
}
