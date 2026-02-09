using System;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002FD RID: 765
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_FrameScrollbar
	{
		// Token: 0x17000BF6 RID: 3062
		// (get) Token: 0x060020A8 RID: 8360 RVA: 0x000518BF File Offset: 0x0004FABF
		// (set) Token: 0x060020A9 RID: 8361 RVA: 0x000518C7 File Offset: 0x0004FAC7
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_FrameScrollbar val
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

		// Token: 0x040011C3 RID: 4547
		private ST_FrameScrollbar valField;
	}
}
