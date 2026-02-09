using System;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000366 RID: 870
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_Panose
	{
		// Token: 0x17000CE6 RID: 3302
		// (get) Token: 0x06002367 RID: 9063 RVA: 0x0005ACD5 File Offset: 0x00058ED5
		// (set) Token: 0x06002368 RID: 9064 RVA: 0x0005ACDD File Offset: 0x00058EDD
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "hexBinary")]
		public byte[] val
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

		// Token: 0x0400144B RID: 5195
		private byte[] valField;
	}
}
