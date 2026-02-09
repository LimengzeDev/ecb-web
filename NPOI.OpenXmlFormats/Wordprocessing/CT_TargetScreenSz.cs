using System;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000364 RID: 868
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_TargetScreenSz
	{
		// Token: 0x17000CE5 RID: 3301
		// (get) Token: 0x06002364 RID: 9060 RVA: 0x0005ACBC File Offset: 0x00058EBC
		// (set) Token: 0x06002365 RID: 9061 RVA: 0x0005ACC4 File Offset: 0x00058EC4
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_TargetScreenSz val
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

		// Token: 0x0400143E RID: 5182
		private ST_TargetScreenSz valField;
	}
}
