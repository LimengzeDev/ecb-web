using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002FC RID: 764
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_Frame
	{
		// Token: 0x06002097 RID: 8343 RVA: 0x000517CC File Offset: 0x0004F9CC
		public CT_Frame()
		{
			this.linkedToFileField = new CT_OnOff();
			this.noResizeAllowedField = new CT_OnOff();
			this.scrollbarField = new CT_FrameScrollbar();
			this.marHField = new CT_PixelsMeasure();
			this.marWField = new CT_PixelsMeasure();
			this.sourceFileNameField = new CT_Rel();
			this.nameField = new CT_String();
			this.szField = new CT_String();
		}

		// Token: 0x17000BEE RID: 3054
		// (get) Token: 0x06002098 RID: 8344 RVA: 0x00051837 File Offset: 0x0004FA37
		// (set) Token: 0x06002099 RID: 8345 RVA: 0x0005183F File Offset: 0x0004FA3F
		[XmlElement(Order = 0)]
		public CT_String sz
		{
			get
			{
				return this.szField;
			}
			set
			{
				this.szField = value;
			}
		}

		// Token: 0x17000BEF RID: 3055
		// (get) Token: 0x0600209A RID: 8346 RVA: 0x00051848 File Offset: 0x0004FA48
		// (set) Token: 0x0600209B RID: 8347 RVA: 0x00051850 File Offset: 0x0004FA50
		[XmlElement(Order = 1)]
		public CT_String name
		{
			get
			{
				return this.nameField;
			}
			set
			{
				this.nameField = value;
			}
		}

		// Token: 0x17000BF0 RID: 3056
		// (get) Token: 0x0600209C RID: 8348 RVA: 0x00051859 File Offset: 0x0004FA59
		// (set) Token: 0x0600209D RID: 8349 RVA: 0x00051861 File Offset: 0x0004FA61
		[XmlElement(Order = 2)]
		public CT_Rel sourceFileName
		{
			get
			{
				return this.sourceFileNameField;
			}
			set
			{
				this.sourceFileNameField = value;
			}
		}

		// Token: 0x17000BF1 RID: 3057
		// (get) Token: 0x0600209E RID: 8350 RVA: 0x0005186A File Offset: 0x0004FA6A
		// (set) Token: 0x0600209F RID: 8351 RVA: 0x00051872 File Offset: 0x0004FA72
		[XmlElement(Order = 3)]
		public CT_PixelsMeasure marW
		{
			get
			{
				return this.marWField;
			}
			set
			{
				this.marWField = value;
			}
		}

		// Token: 0x17000BF2 RID: 3058
		// (get) Token: 0x060020A0 RID: 8352 RVA: 0x0005187B File Offset: 0x0004FA7B
		// (set) Token: 0x060020A1 RID: 8353 RVA: 0x00051883 File Offset: 0x0004FA83
		[XmlElement(Order = 4)]
		public CT_PixelsMeasure marH
		{
			get
			{
				return this.marHField;
			}
			set
			{
				this.marHField = value;
			}
		}

		// Token: 0x17000BF3 RID: 3059
		// (get) Token: 0x060020A2 RID: 8354 RVA: 0x0005188C File Offset: 0x0004FA8C
		// (set) Token: 0x060020A3 RID: 8355 RVA: 0x00051894 File Offset: 0x0004FA94
		[XmlElement(Order = 5)]
		public CT_FrameScrollbar scrollbar
		{
			get
			{
				return this.scrollbarField;
			}
			set
			{
				this.scrollbarField = value;
			}
		}

		// Token: 0x17000BF4 RID: 3060
		// (get) Token: 0x060020A4 RID: 8356 RVA: 0x0005189D File Offset: 0x0004FA9D
		// (set) Token: 0x060020A5 RID: 8357 RVA: 0x000518A5 File Offset: 0x0004FAA5
		[XmlElement(Order = 6)]
		public CT_OnOff noResizeAllowed
		{
			get
			{
				return this.noResizeAllowedField;
			}
			set
			{
				this.noResizeAllowedField = value;
			}
		}

		// Token: 0x17000BF5 RID: 3061
		// (get) Token: 0x060020A6 RID: 8358 RVA: 0x000518AE File Offset: 0x0004FAAE
		// (set) Token: 0x060020A7 RID: 8359 RVA: 0x000518B6 File Offset: 0x0004FAB6
		[XmlElement(Order = 7)]
		public CT_OnOff linkedToFile
		{
			get
			{
				return this.linkedToFileField;
			}
			set
			{
				this.linkedToFileField = value;
			}
		}

		// Token: 0x040011BB RID: 4539
		private CT_String szField;

		// Token: 0x040011BC RID: 4540
		private CT_String nameField;

		// Token: 0x040011BD RID: 4541
		private CT_Rel sourceFileNameField;

		// Token: 0x040011BE RID: 4542
		private CT_PixelsMeasure marWField;

		// Token: 0x040011BF RID: 4543
		private CT_PixelsMeasure marHField;

		// Token: 0x040011C0 RID: 4544
		private CT_FrameScrollbar scrollbarField;

		// Token: 0x040011C1 RID: 4545
		private CT_OnOff noResizeAllowedField;

		// Token: 0x040011C2 RID: 4546
		private CT_OnOff linkedToFileField;
	}
}
