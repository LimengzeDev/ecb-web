using System;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002E5 RID: 741
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_Pitch
	{
		// Token: 0x17000BB3 RID: 2995
		// (get) Token: 0x06001FF1 RID: 8177 RVA: 0x0004FDB9 File Offset: 0x0004DFB9
		// (set) Token: 0x06001FF2 RID: 8178 RVA: 0x0004FDC1 File Offset: 0x0004DFC1
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_Pitch val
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

		// Token: 0x04001152 RID: 4434
		private ST_Pitch valField;
	}
}
