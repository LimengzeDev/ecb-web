using System;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002D7 RID: 727
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_DocPartGallery
	{
		// Token: 0x17000B98 RID: 2968
		// (get) Token: 0x06001FB0 RID: 8112 RVA: 0x0004F9F9 File Offset: 0x0004DBF9
		// (set) Token: 0x06001FB1 RID: 8113 RVA: 0x0004FA01 File Offset: 0x0004DC01
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_DocPartGallery val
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

		// Token: 0x040010F4 RID: 4340
		private ST_DocPartGallery valField;
	}
}
