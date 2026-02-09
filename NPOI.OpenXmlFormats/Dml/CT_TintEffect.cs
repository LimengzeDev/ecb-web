using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200043C RID: 1084
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_TintEffect
	{
		// Token: 0x06002AF2 RID: 10994 RVA: 0x00072791 File Offset: 0x00070991
		public CT_TintEffect()
		{
			this.hueField = 0;
			this.amtField = 0;
		}

		// Token: 0x17000F75 RID: 3957
		// (get) Token: 0x06002AF3 RID: 10995 RVA: 0x000727A7 File Offset: 0x000709A7
		// (set) Token: 0x06002AF4 RID: 10996 RVA: 0x000727AF File Offset: 0x000709AF
		[DefaultValue(0)]
		[XmlAttribute]
		public int hue
		{
			get
			{
				return this.hueField;
			}
			set
			{
				this.hueField = value;
			}
		}

		// Token: 0x17000F76 RID: 3958
		// (get) Token: 0x06002AF5 RID: 10997 RVA: 0x000727B8 File Offset: 0x000709B8
		// (set) Token: 0x06002AF6 RID: 10998 RVA: 0x000727C0 File Offset: 0x000709C0
		[DefaultValue(0)]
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

		// Token: 0x04001B83 RID: 7043
		private int hueField;

		// Token: 0x04001B84 RID: 7044
		private int amtField;
	}
}
