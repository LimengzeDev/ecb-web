using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000463 RID: 1123
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_AlphaModulateFixedEffect
	{
		// Token: 0x06002C7C RID: 11388 RVA: 0x0007554B File Offset: 0x0007374B
		public CT_AlphaModulateFixedEffect()
		{
			this.amtField = 100000;
		}

		// Token: 0x1700100F RID: 4111
		// (get) Token: 0x06002C7D RID: 11389 RVA: 0x0007555E File Offset: 0x0007375E
		// (set) Token: 0x06002C7E RID: 11390 RVA: 0x00075566 File Offset: 0x00073766
		[DefaultValue(100000)]
		[XmlAttribute]
		public int amt
		{
			get
			{
				return this.amtField;
			}
			set
			{
				this.amtField = value;
			}
		}

		// Token: 0x04001C78 RID: 7288
		private int amtField;
	}
}
