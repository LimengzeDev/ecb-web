using System;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002AA RID: 682
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_Guid
	{
		// Token: 0x17000B52 RID: 2898
		// (get) Token: 0x06001EB0 RID: 7856 RVA: 0x00048DA9 File Offset: 0x00046FA9
		// (set) Token: 0x06001EB1 RID: 7857 RVA: 0x00048DB1 File Offset: 0x00046FB1
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "token")]
		public string val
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

		// Token: 0x04000F98 RID: 3992
		private string valField;
	}
}
