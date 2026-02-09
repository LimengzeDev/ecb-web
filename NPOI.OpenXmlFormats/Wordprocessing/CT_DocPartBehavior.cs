using System;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002D4 RID: 724
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_DocPartBehavior
	{
		// Token: 0x17000B95 RID: 2965
		// (get) Token: 0x06001FA8 RID: 8104 RVA: 0x0004F9A0 File Offset: 0x0004DBA0
		// (set) Token: 0x06001FA9 RID: 8105 RVA: 0x0004F9A8 File Offset: 0x0004DBA8
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_DocPartBehavior val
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

		// Token: 0x040010ED RID: 4333
		private ST_DocPartBehavior valField;
	}
}
