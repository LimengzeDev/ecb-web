using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200046B RID: 1131
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_FillProperties
	{
		// Token: 0x17001015 RID: 4117
		// (get) Token: 0x06002C91 RID: 11409 RVA: 0x00075728 File Offset: 0x00073928
		// (set) Token: 0x06002C92 RID: 11410 RVA: 0x00075730 File Offset: 0x00073930
		[XmlElement(Order = 0)]
		public CT_NoFillProperties noFill
		{
			get
			{
				return this.noFillField;
			}
			set
			{
				this.noFillField = value;
			}
		}

		// Token: 0x17001016 RID: 4118
		// (get) Token: 0x06002C93 RID: 11411 RVA: 0x00075739 File Offset: 0x00073939
		// (set) Token: 0x06002C94 RID: 11412 RVA: 0x00075741 File Offset: 0x00073941
		[XmlElement(Order = 1)]
		public CT_SolidColorFillProperties solidFill
		{
			get
			{
				return this.solidFillField;
			}
			set
			{
				this.solidFillField = value;
			}
		}

		// Token: 0x17001017 RID: 4119
		// (get) Token: 0x06002C95 RID: 11413 RVA: 0x0007574A File Offset: 0x0007394A
		// (set) Token: 0x06002C96 RID: 11414 RVA: 0x00075752 File Offset: 0x00073952
		[XmlElement(Order = 2)]
		public CT_GradientFillProperties gradFill
		{
			get
			{
				return this.gradFillField;
			}
			set
			{
				this.gradFillField = value;
			}
		}

		// Token: 0x17001018 RID: 4120
		// (get) Token: 0x06002C97 RID: 11415 RVA: 0x0007575B File Offset: 0x0007395B
		// (set) Token: 0x06002C98 RID: 11416 RVA: 0x00075763 File Offset: 0x00073963
		[XmlElement(Order = 3)]
		public CT_BlipFillProperties blipFill
		{
			get
			{
				return this.blipFillField;
			}
			set
			{
				this.blipFillField = value;
			}
		}

		// Token: 0x17001019 RID: 4121
		// (get) Token: 0x06002C99 RID: 11417 RVA: 0x0007576C File Offset: 0x0007396C
		// (set) Token: 0x06002C9A RID: 11418 RVA: 0x00075774 File Offset: 0x00073974
		[XmlElement(Order = 4)]
		public CT_PatternFillProperties pattFill
		{
			get
			{
				return this.pattFillField;
			}
			set
			{
				this.pattFillField = value;
			}
		}

		// Token: 0x1700101A RID: 4122
		// (get) Token: 0x06002C9B RID: 11419 RVA: 0x0007577D File Offset: 0x0007397D
		// (set) Token: 0x06002C9C RID: 11420 RVA: 0x00075785 File Offset: 0x00073985
		[XmlElement(Order = 5)]
		public CT_GroupFillProperties grpFill
		{
			get
			{
				return this.grpFillField;
			}
			set
			{
				this.grpFillField = value;
			}
		}

		// Token: 0x04001C87 RID: 7303
		private CT_NoFillProperties noFillField;

		// Token: 0x04001C88 RID: 7304
		private CT_SolidColorFillProperties solidFillField;

		// Token: 0x04001C89 RID: 7305
		private CT_GradientFillProperties gradFillField;

		// Token: 0x04001C8A RID: 7306
		private CT_BlipFillProperties blipFillField;

		// Token: 0x04001C8B RID: 7307
		private CT_PatternFillProperties pattFillField;

		// Token: 0x04001C8C RID: 7308
		private CT_GroupFillProperties grpFillField;
	}
}
