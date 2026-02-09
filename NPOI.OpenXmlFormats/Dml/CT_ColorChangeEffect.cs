using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200045B RID: 1115
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_ColorChangeEffect
	{
		// Token: 0x06002C4E RID: 11342 RVA: 0x00075207 File Offset: 0x00073407
		public CT_ColorChangeEffect()
		{
			this.clrToField = new CT_Color();
			this.clrFromField = new CT_Color();
			this.useAField = true;
		}

		// Token: 0x17000FFE RID: 4094
		// (get) Token: 0x06002C4F RID: 11343 RVA: 0x0007522C File Offset: 0x0007342C
		// (set) Token: 0x06002C50 RID: 11344 RVA: 0x00075234 File Offset: 0x00073434
		[XmlElement(Order = 0)]
		public CT_Color clrFrom
		{
			get
			{
				return this.clrFromField;
			}
			set
			{
				this.clrFromField = value;
			}
		}

		// Token: 0x17000FFF RID: 4095
		// (get) Token: 0x06002C51 RID: 11345 RVA: 0x0007523D File Offset: 0x0007343D
		// (set) Token: 0x06002C52 RID: 11346 RVA: 0x00075245 File Offset: 0x00073445
		[XmlElement(Order = 1)]
		public CT_Color clrTo
		{
			get
			{
				return this.clrToField;
			}
			set
			{
				this.clrToField = value;
			}
		}

		// Token: 0x17001000 RID: 4096
		// (get) Token: 0x06002C53 RID: 11347 RVA: 0x0007524E File Offset: 0x0007344E
		// (set) Token: 0x06002C54 RID: 11348 RVA: 0x00075256 File Offset: 0x00073456
		[DefaultValue(true)]
		[XmlAttribute]
		public bool useA
		{
			get
			{
				return this.useAField;
			}
			set
			{
				this.useAField = value;
			}
		}

		// Token: 0x04001C67 RID: 7271
		private CT_Color clrFromField;

		// Token: 0x04001C68 RID: 7272
		private CT_Color clrToField;

		// Token: 0x04001C69 RID: 7273
		private bool useAField;
	}
}
