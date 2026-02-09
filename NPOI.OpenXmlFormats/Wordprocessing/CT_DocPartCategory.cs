using System;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002D6 RID: 726
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_DocPartCategory
	{
		// Token: 0x06001FAB RID: 8107 RVA: 0x0004F9B9 File Offset: 0x0004DBB9
		public CT_DocPartCategory()
		{
			this.galleryField = new CT_DocPartGallery();
			this.nameField = new CT_String();
		}

		// Token: 0x17000B96 RID: 2966
		// (get) Token: 0x06001FAC RID: 8108 RVA: 0x0004F9D7 File Offset: 0x0004DBD7
		// (set) Token: 0x06001FAD RID: 8109 RVA: 0x0004F9DF File Offset: 0x0004DBDF
		[XmlElement(Order = 0)]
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

		// Token: 0x17000B97 RID: 2967
		// (get) Token: 0x06001FAE RID: 8110 RVA: 0x0004F9E8 File Offset: 0x0004DBE8
		// (set) Token: 0x06001FAF RID: 8111 RVA: 0x0004F9F0 File Offset: 0x0004DBF0
		[XmlElement(Order = 1)]
		public CT_DocPartGallery gallery
		{
			get
			{
				return this.galleryField;
			}
			set
			{
				this.galleryField = value;
			}
		}

		// Token: 0x040010F2 RID: 4338
		private CT_String nameField;

		// Token: 0x040010F3 RID: 4339
		private CT_DocPartGallery galleryField;
	}
}
