using System;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002DB RID: 731
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_DocPartType
	{
		// Token: 0x17000B9F RID: 2975
		// (get) Token: 0x06001FC1 RID: 8129 RVA: 0x0004FA93 File Offset: 0x0004DC93
		// (set) Token: 0x06001FC2 RID: 8130 RVA: 0x0004FA9B File Offset: 0x0004DC9B
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_DocPartType val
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

		// Token: 0x04001122 RID: 4386
		private ST_DocPartType valField;
	}
}
