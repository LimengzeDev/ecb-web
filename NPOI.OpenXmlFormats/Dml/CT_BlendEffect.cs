using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200045D RID: 1117
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_BlendEffect
	{
		// Token: 0x06002C5C RID: 11356 RVA: 0x00075346 File Offset: 0x00073546
		public CT_BlendEffect()
		{
			this.contField = new CT_EffectContainer();
		}

		// Token: 0x17001003 RID: 4099
		// (get) Token: 0x06002C5D RID: 11357 RVA: 0x00075359 File Offset: 0x00073559
		// (set) Token: 0x06002C5E RID: 11358 RVA: 0x00075361 File Offset: 0x00073561
		[XmlElement(Order = 0)]
		public CT_EffectContainer cont
		{
			get
			{
				return this.contField;
			}
			set
			{
				this.contField = value;
			}
		}

		// Token: 0x17001004 RID: 4100
		// (get) Token: 0x06002C5F RID: 11359 RVA: 0x0007536A File Offset: 0x0007356A
		// (set) Token: 0x06002C60 RID: 11360 RVA: 0x00075372 File Offset: 0x00073572
		[XmlAttribute]
		public ST_BlendMode blend
		{
			get
			{
				return this.blendField;
			}
			set
			{
				this.blendField = value;
			}
		}

		// Token: 0x04001C6C RID: 7276
		private CT_EffectContainer contField;

		// Token: 0x04001C6D RID: 7277
		private ST_BlendMode blendField;
	}
}
