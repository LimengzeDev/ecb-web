using System;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002A4 RID: 676
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_PixelsMeasure
	{
		// Token: 0x17000B4C RID: 2892
		// (get) Token: 0x06001E94 RID: 7828 RVA: 0x00048AF9 File Offset: 0x00046CF9
		// (set) Token: 0x06001E95 RID: 7829 RVA: 0x00048B01 File Offset: 0x00046D01
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ulong val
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

		// Token: 0x04000F92 RID: 3986
		private ulong valField;
	}
}
