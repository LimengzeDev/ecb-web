using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000472 RID: 1138
	[DebuggerStepThrough]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_ColorSchemeList
	{
		// Token: 0x06002CDD RID: 11485 RVA: 0x00076232 File Offset: 0x00074432
		public CT_ColorSchemeList()
		{
			this.extraClrSchemeField = new List<CT_ColorSchemeAndMapping>();
		}

		// Token: 0x17001035 RID: 4149
		// (get) Token: 0x06002CDE RID: 11486 RVA: 0x00076245 File Offset: 0x00074445
		// (set) Token: 0x06002CDF RID: 11487 RVA: 0x0007624D File Offset: 0x0007444D
		[XmlElement("extraClrScheme", Order = 0)]
		public List<CT_ColorSchemeAndMapping> extraClrScheme
		{
			get
			{
				return this.extraClrSchemeField;
			}
			set
			{
				this.extraClrSchemeField = value;
			}
		}

		// Token: 0x04001CA7 RID: 7335
		private List<CT_ColorSchemeAndMapping> extraClrSchemeField;
	}
}
