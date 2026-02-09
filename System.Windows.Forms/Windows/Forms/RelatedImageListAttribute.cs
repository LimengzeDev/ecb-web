using System;

namespace System.Windows.Forms
{
	// Token: 0x0200032F RID: 815
	[AttributeUsage(AttributeTargets.Property, AllowMultiple = false, Inherited = true)]
	public sealed class RelatedImageListAttribute : Attribute
	{
		// Token: 0x06003272 RID: 12914 RVA: 0x000EB054 File Offset: 0x000E9254
		public RelatedImageListAttribute(string relatedImageList)
		{
			this.relatedImageList = relatedImageList;
		}

		// Token: 0x17000C7D RID: 3197
		// (get) Token: 0x06003273 RID: 12915 RVA: 0x000EB063 File Offset: 0x000E9263
		public string RelatedImageList
		{
			get
			{
				return this.relatedImageList;
			}
		}

		// Token: 0x04001E4D RID: 7757
		private string relatedImageList;
	}
}
