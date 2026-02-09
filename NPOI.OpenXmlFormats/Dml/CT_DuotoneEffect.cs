using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000459 RID: 1113
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_DuotoneEffect
	{
		// Token: 0x06002C3E RID: 11326 RVA: 0x00075175 File Offset: 0x00073375
		public CT_DuotoneEffect()
		{
			this.itemsField = new List<object>();
		}

		// Token: 0x17000FF7 RID: 4087
		// (get) Token: 0x06002C3F RID: 11327 RVA: 0x00075188 File Offset: 0x00073388
		// (set) Token: 0x06002C40 RID: 11328 RVA: 0x00075190 File Offset: 0x00073390
		[XmlElement("srgbClr", typeof(CT_SRgbColor), Order = 0)]
		[XmlElement("hslClr", typeof(CT_HslColor), Order = 0)]
		[XmlElement("prstClr", typeof(CT_PresetColor), Order = 0)]
		[XmlElement("schemeClr", typeof(CT_SchemeColor), Order = 0)]
		[XmlElement("sysClr", typeof(CT_SystemColor), Order = 0)]
		[XmlElement("scrgbClr", typeof(CT_ScRgbColor), Order = 0)]
		public List<object> Items
		{
			get
			{
				return this.itemsField;
			}
			set
			{
				this.itemsField = value;
			}
		}

		// Token: 0x04001C60 RID: 7264
		private List<object> itemsField;
	}
}
