using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000116 RID: 278
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_AudioCD
	{
		// Token: 0x06000A4F RID: 2639 RVA: 0x0001863F File Offset: 0x0001683F
		public CT_AudioCD()
		{
			this.extLstField = new CT_OfficeArtExtensionList();
			this.endField = new CT_AudioCDTime();
			this.stField = new CT_AudioCDTime();
		}

		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x06000A50 RID: 2640 RVA: 0x00018668 File Offset: 0x00016868
		// (set) Token: 0x06000A51 RID: 2641 RVA: 0x00018670 File Offset: 0x00016870
		[XmlElement(Order = 0)]
		public CT_AudioCDTime st
		{
			get
			{
				return this.stField;
			}
			set
			{
				this.stField = value;
			}
		}

		// Token: 0x170003F5 RID: 1013
		// (get) Token: 0x06000A52 RID: 2642 RVA: 0x00018679 File Offset: 0x00016879
		// (set) Token: 0x06000A53 RID: 2643 RVA: 0x00018681 File Offset: 0x00016881
		[XmlElement(Order = 1)]
		public CT_AudioCDTime end
		{
			get
			{
				return this.endField;
			}
			set
			{
				this.endField = value;
			}
		}

		// Token: 0x170003F6 RID: 1014
		// (get) Token: 0x06000A54 RID: 2644 RVA: 0x0001868A File Offset: 0x0001688A
		// (set) Token: 0x06000A55 RID: 2645 RVA: 0x00018692 File Offset: 0x00016892
		[XmlElement(Order = 2)]
		public CT_OfficeArtExtensionList extLst
		{
			get
			{
				return this.extLstField;
			}
			set
			{
				this.extLstField = value;
			}
		}

		// Token: 0x0400056B RID: 1387
		private CT_AudioCDTime stField;

		// Token: 0x0400056C RID: 1388
		private CT_AudioCDTime endField;

		// Token: 0x0400056D RID: 1389
		private CT_OfficeArtExtensionList extLstField;
	}
}
