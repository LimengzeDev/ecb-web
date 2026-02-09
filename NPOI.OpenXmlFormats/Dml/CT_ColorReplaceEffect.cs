using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200045A RID: 1114
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_ColorReplaceEffect
	{
		// Token: 0x17000FF8 RID: 4088
		// (get) Token: 0x06002C42 RID: 11330 RVA: 0x000751A1 File Offset: 0x000733A1
		// (set) Token: 0x06002C43 RID: 11331 RVA: 0x000751A9 File Offset: 0x000733A9
		[XmlElement(Order = 0)]
		public CT_ScRgbColor scrgbClr
		{
			get
			{
				return this.scrgbClrField;
			}
			set
			{
				this.scrgbClrField = value;
			}
		}

		// Token: 0x17000FF9 RID: 4089
		// (get) Token: 0x06002C44 RID: 11332 RVA: 0x000751B2 File Offset: 0x000733B2
		// (set) Token: 0x06002C45 RID: 11333 RVA: 0x000751BA File Offset: 0x000733BA
		[XmlElement(Order = 1)]
		public CT_SRgbColor srgbClr
		{
			get
			{
				return this.srgbClrField;
			}
			set
			{
				this.srgbClrField = value;
			}
		}

		// Token: 0x17000FFA RID: 4090
		// (get) Token: 0x06002C46 RID: 11334 RVA: 0x000751C3 File Offset: 0x000733C3
		// (set) Token: 0x06002C47 RID: 11335 RVA: 0x000751CB File Offset: 0x000733CB
		[XmlElement(Order = 2)]
		public CT_HslColor hslClr
		{
			get
			{
				return this.hslClrField;
			}
			set
			{
				this.hslClrField = value;
			}
		}

		// Token: 0x17000FFB RID: 4091
		// (get) Token: 0x06002C48 RID: 11336 RVA: 0x000751D4 File Offset: 0x000733D4
		// (set) Token: 0x06002C49 RID: 11337 RVA: 0x000751DC File Offset: 0x000733DC
		[XmlElement(Order = 3)]
		public CT_SystemColor sysClr
		{
			get
			{
				return this.sysClrField;
			}
			set
			{
				this.sysClrField = value;
			}
		}

		// Token: 0x17000FFC RID: 4092
		// (get) Token: 0x06002C4A RID: 11338 RVA: 0x000751E5 File Offset: 0x000733E5
		// (set) Token: 0x06002C4B RID: 11339 RVA: 0x000751ED File Offset: 0x000733ED
		[XmlElement(Order = 4)]
		public CT_SchemeColor schemeClr
		{
			get
			{
				return this.schemeClrField;
			}
			set
			{
				this.schemeClrField = value;
			}
		}

		// Token: 0x17000FFD RID: 4093
		// (get) Token: 0x06002C4C RID: 11340 RVA: 0x000751F6 File Offset: 0x000733F6
		// (set) Token: 0x06002C4D RID: 11341 RVA: 0x000751FE File Offset: 0x000733FE
		[XmlElement(Order = 5)]
		public CT_PresetColor prstClr
		{
			get
			{
				return this.prstClrField;
			}
			set
			{
				this.prstClrField = value;
			}
		}

		// Token: 0x04001C61 RID: 7265
		private CT_ScRgbColor scrgbClrField;

		// Token: 0x04001C62 RID: 7266
		private CT_SRgbColor srgbClrField;

		// Token: 0x04001C63 RID: 7267
		private CT_HslColor hslClrField;

		// Token: 0x04001C64 RID: 7268
		private CT_SystemColor sysClrField;

		// Token: 0x04001C65 RID: 7269
		private CT_SchemeColor schemeClrField;

		// Token: 0x04001C66 RID: 7270
		private CT_PresetColor prstClrField;
	}
}
