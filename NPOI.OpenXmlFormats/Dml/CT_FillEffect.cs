using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000458 RID: 1112
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_FillEffect
	{
		// Token: 0x17000FF1 RID: 4081
		// (get) Token: 0x06002C32 RID: 11314 RVA: 0x0007510F File Offset: 0x0007330F
		// (set) Token: 0x06002C33 RID: 11315 RVA: 0x00075117 File Offset: 0x00073317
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

		// Token: 0x17000FF2 RID: 4082
		// (get) Token: 0x06002C34 RID: 11316 RVA: 0x00075120 File Offset: 0x00073320
		// (set) Token: 0x06002C35 RID: 11317 RVA: 0x00075128 File Offset: 0x00073328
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

		// Token: 0x17000FF3 RID: 4083
		// (get) Token: 0x06002C36 RID: 11318 RVA: 0x00075131 File Offset: 0x00073331
		// (set) Token: 0x06002C37 RID: 11319 RVA: 0x00075139 File Offset: 0x00073339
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

		// Token: 0x17000FF4 RID: 4084
		// (get) Token: 0x06002C38 RID: 11320 RVA: 0x00075142 File Offset: 0x00073342
		// (set) Token: 0x06002C39 RID: 11321 RVA: 0x0007514A File Offset: 0x0007334A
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

		// Token: 0x17000FF5 RID: 4085
		// (get) Token: 0x06002C3A RID: 11322 RVA: 0x00075153 File Offset: 0x00073353
		// (set) Token: 0x06002C3B RID: 11323 RVA: 0x0007515B File Offset: 0x0007335B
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

		// Token: 0x17000FF6 RID: 4086
		// (get) Token: 0x06002C3C RID: 11324 RVA: 0x00075164 File Offset: 0x00073364
		// (set) Token: 0x06002C3D RID: 11325 RVA: 0x0007516C File Offset: 0x0007336C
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

		// Token: 0x04001C5A RID: 7258
		private CT_NoFillProperties noFillField;

		// Token: 0x04001C5B RID: 7259
		private CT_SolidColorFillProperties solidFillField;

		// Token: 0x04001C5C RID: 7260
		private CT_GradientFillProperties gradFillField;

		// Token: 0x04001C5D RID: 7261
		private CT_BlipFillProperties blipFillField;

		// Token: 0x04001C5E RID: 7262
		private CT_PatternFillProperties pattFillField;

		// Token: 0x04001C5F RID: 7263
		private CT_GroupFillProperties grpFillField;
	}
}
