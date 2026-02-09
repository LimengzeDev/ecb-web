using System;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002E3 RID: 739
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_FontFamily
	{
		// Token: 0x17000BB2 RID: 2994
		// (get) Token: 0x06001FEE RID: 8174 RVA: 0x0004FDA0 File Offset: 0x0004DFA0
		// (set) Token: 0x06001FEF RID: 8175 RVA: 0x0004FDA8 File Offset: 0x0004DFA8
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_FontFamily val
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

		// Token: 0x0400114A RID: 4426
		private ST_FontFamily valField;
	}
}
