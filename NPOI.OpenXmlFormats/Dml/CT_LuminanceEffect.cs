using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000443 RID: 1091
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_LuminanceEffect
	{
		// Token: 0x06002B56 RID: 11094 RVA: 0x00073528 File Offset: 0x00071728
		public CT_LuminanceEffect()
		{
			this.brightField = 0;
			this.contrastField = 0;
		}

		// Token: 0x17000FA0 RID: 4000
		// (get) Token: 0x06002B57 RID: 11095 RVA: 0x0007353E File Offset: 0x0007173E
		// (set) Token: 0x06002B58 RID: 11096 RVA: 0x00073546 File Offset: 0x00071746
		[XmlAttribute]
		[DefaultValue(0)]
		public int bright
		{
			get
			{
				return this.brightField;
			}
			set
			{
				this.brightField = value;
			}
		}

		// Token: 0x17000FA1 RID: 4001
		// (get) Token: 0x06002B59 RID: 11097 RVA: 0x0007354F File Offset: 0x0007174F
		// (set) Token: 0x06002B5A RID: 11098 RVA: 0x00073557 File Offset: 0x00071757
		[XmlAttribute]
		[DefaultValue(0)]
		public int contrast
		{
			get
			{
				return this.contrastField;
			}
			set
			{
				this.contrastField = value;
			}
		}

		// Token: 0x04001BC3 RID: 7107
		private int brightField;

		// Token: 0x04001BC4 RID: 7108
		private int contrastField;
	}
}
