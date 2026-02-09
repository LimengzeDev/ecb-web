using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003DA RID: 986
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_ColorMRU
	{
		// Token: 0x060026CA RID: 9930 RVA: 0x00069B61 File Offset: 0x00067D61
		public CT_ColorMRU()
		{
			this.itemsField = new List<object>();
		}

		// Token: 0x17000DF2 RID: 3570
		// (get) Token: 0x060026CB RID: 9931 RVA: 0x00069B74 File Offset: 0x00067D74
		// (set) Token: 0x060026CC RID: 9932 RVA: 0x00069B7C File Offset: 0x00067D7C
		[XmlElement("srgbClr", typeof(CT_SRgbColor), Order = 0)]
		[XmlElement("hslClr", typeof(CT_HslColor), Order = 0)]
		[XmlElement("prstClr", typeof(CT_PresetColor), Order = 0)]
		[XmlElement("schemeClr", typeof(CT_SchemeColor), Order = 0)]
		[XmlElement("scrgbClr", typeof(CT_ScRgbColor), Order = 0)]
		[XmlElement("sysClr", typeof(CT_SystemColor), Order = 0)]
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

		// Token: 0x04001899 RID: 6297
		private List<object> itemsField;
	}
}
