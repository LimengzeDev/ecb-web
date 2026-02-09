using System;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002A0 RID: 672
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_UcharHexNumber
	{
		// Token: 0x17000B48 RID: 2888
		// (get) Token: 0x06001E82 RID: 7810 RVA: 0x00048951 File Offset: 0x00046B51
		// (set) Token: 0x06001E83 RID: 7811 RVA: 0x00048959 File Offset: 0x00046B59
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

		// Token: 0x04000F8E RID: 3982
		private byte[] valField;
	}
}
