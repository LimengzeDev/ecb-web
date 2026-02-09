using System;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002FA RID: 762
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_FrameLayout
	{
		// Token: 0x17000BED RID: 3053
		// (get) Token: 0x06002094 RID: 8340 RVA: 0x000517B0 File Offset: 0x0004F9B0
		// (set) Token: 0x06002095 RID: 8341 RVA: 0x000517B8 File Offset: 0x0004F9B8
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_FrameLayout val
		{
			get
			{
				return this.valField;
			}
			set
			{
				this.valField = value;
			}
		}

		// Token: 0x040011B6 RID: 4534
		private ST_FrameLayout valField;
	}
}
