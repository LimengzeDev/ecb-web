using System;
using System.Drawing;
using System.IO;

namespace System.Windows.Forms.Design
{
	// Token: 0x0200036C RID: 876
	internal class VsPropertyGrid : PropertyGrid
	{
		// Token: 0x060023E9 RID: 9193 RVA: 0x000E0254 File Offset: 0x000DE454
		public VsPropertyGrid(IServiceProvider serviceProvider)
		{
		}

		// Token: 0x17000797 RID: 1943
		// (get) Token: 0x060023EA RID: 9194 RVA: 0x000E025C File Offset: 0x000DE45C
		protected override Bitmap SortByPropertyImage
		{
			get
			{
				return this.GetBitmap("PBAlpha", false);
			}
		}

		// Token: 0x17000798 RID: 1944
		// (get) Token: 0x060023EB RID: 9195 RVA: 0x000E026A File Offset: 0x000DE46A
		protected override Bitmap SortByCategoryImage
		{
			get
			{
				return this.GetBitmap("PBCatego", true);
			}
		}

		// Token: 0x17000799 RID: 1945
		// (get) Token: 0x060023EC RID: 9196 RVA: 0x000E0278 File Offset: 0x000DE478
		protected override Bitmap ShowPropertyPageImage
		{
			get
			{
				return this.GetBitmap("PBPPage", false);
			}
		}

		// Token: 0x060023ED RID: 9197 RVA: 0x000E0288 File Offset: 0x000DE488
		private Bitmap GetBitmap(string resourceName, bool setMagentaTransparent = false)
		{
			Stream resourceStream = BitmapSelector.GetResourceStream(typeof(PropertyGrid), resourceName + ".ico");
			Bitmap bitmap;
			if (resourceStream != null)
			{
				if (!VsPropertyGrid.IsScalingInitialized)
				{
					if (DpiHelper.IsScalingRequired)
					{
						VsPropertyGrid.IconSize = DpiHelper.LogicalToDeviceUnits(VsPropertyGrid.ICON_SIZE, 0);
					}
					VsPropertyGrid.IsScalingInitialized = true;
				}
				Icon icon = new Icon(resourceStream, VsPropertyGrid.IconSize);
				bitmap = icon.ToBitmap();
				icon.Dispose();
			}
			else
			{
				bitmap = new Bitmap(BitmapSelector.GetResourceStream(typeof(PropertyGrid), resourceName + ".bmp"));
				if (setMagentaTransparent)
				{
					bitmap.MakeTransparent(Color.Magenta);
				}
			}
			return bitmap;
		}

		// Token: 0x04001A42 RID: 6722
		private static readonly Size ICON_SIZE = new Size(16, 16);

		// Token: 0x04001A43 RID: 6723
		private static Size IconSize = VsPropertyGrid.ICON_SIZE;

		// Token: 0x04001A44 RID: 6724
		private static bool IsScalingInitialized = false;
	}
}
