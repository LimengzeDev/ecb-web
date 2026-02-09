using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000461 RID: 1121
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_AlphaInverseEffect
	{
		// Token: 0x17001008 RID: 4104
		// (get) Token: 0x06002C6D RID: 11373 RVA: 0x000754C1 File Offset: 0x000736C1
		// (set) Token: 0x06002C6E RID: 11374 RVA: 0x000754C9 File Offset: 0x000736C9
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

		// Token: 0x17001009 RID: 4105
		// (get) Token: 0x06002C6F RID: 11375 RVA: 0x000754D2 File Offset: 0x000736D2
		// (set) Token: 0x06002C70 RID: 11376 RVA: 0x000754DA File Offset: 0x000736DA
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

		// Token: 0x1700100A RID: 4106
		// (get) Token: 0x06002C71 RID: 11377 RVA: 0x000754E3 File Offset: 0x000736E3
		// (set) Token: 0x06002C72 RID: 11378 RVA: 0x000754EB File Offset: 0x000736EB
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

		// Token: 0x1700100B RID: 4107
		// (get) Token: 0x06002C73 RID: 11379 RVA: 0x000754F4 File Offset: 0x000736F4
		// (set) Token: 0x06002C74 RID: 11380 RVA: 0x000754FC File Offset: 0x000736FC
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

		// Token: 0x1700100C RID: 4108
		// (get) Token: 0x06002C75 RID: 11381 RVA: 0x00075505 File Offset: 0x00073705
		// (set) Token: 0x06002C76 RID: 11382 RVA: 0x0007550D File Offset: 0x0007370D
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

		// Token: 0x1700100D RID: 4109
		// (get) Token: 0x06002C77 RID: 11383 RVA: 0x00075516 File Offset: 0x00073716
		// (set) Token: 0x06002C78 RID: 11384 RVA: 0x0007551E File Offset: 0x0007371E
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

		// Token: 0x04001C71 RID: 7281
		private CT_ScRgbColor scrgbClrField;

		// Token: 0x04001C72 RID: 7282
		private CT_SRgbColor srgbClrField;

		// Token: 0x04001C73 RID: 7283
		private CT_HslColor hslClrField;

		// Token: 0x04001C74 RID: 7284
		private CT_SystemColor sysClrField;

		// Token: 0x04001C75 RID: 7285
		private CT_SchemeColor schemeClrField;

		// Token: 0x04001C76 RID: 7286
		private CT_PresetColor prstClrField;
	}
}
