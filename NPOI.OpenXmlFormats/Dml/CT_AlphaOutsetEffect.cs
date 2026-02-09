using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000464 RID: 1124
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_AlphaOutsetEffect
	{
		// Token: 0x06002C7F RID: 11391 RVA: 0x0007556F File Offset: 0x0007376F
		public CT_AlphaOutsetEffect()
		{
			this.radField = 0L;
		}

		// Token: 0x17001010 RID: 4112
		// (get) Token: 0x06002C80 RID: 11392 RVA: 0x0007557F File Offset: 0x0007377F
		// (set) Token: 0x06002C81 RID: 11393 RVA: 0x00075587 File Offset: 0x00073787
		[XmlAttribute]
		[DefaultValue(typeof(long), "0")]
		public long rad
		{
			get
			{
				return this.radField;
			}
			set
			{
				this.radField = value;
			}
		}

		// Token: 0x04001C79 RID: 7289
		private long radField;
	}
}
