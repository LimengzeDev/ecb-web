using System;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x02000285 RID: 645
	internal class ImageListConverter : ComponentConverter
	{
		// Token: 0x060026A7 RID: 9895 RVA: 0x000B6EB7 File Offset: 0x000B50B7
		public ImageListConverter() : base(typeof(ImageList))
		{
		}

		// Token: 0x060026A8 RID: 9896 RVA: 0x0000E244 File Offset: 0x0000C444
		public override bool GetPropertiesSupported(ITypeDescriptorContext context)
		{
			return true;
		}
	}
}
