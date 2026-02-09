using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x02000267 RID: 615
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[SRDescription("DescriptionHScrollBar")]
	public class HScrollBar : ScrollBar
	{
		// Token: 0x170008DB RID: 2267
		// (get) Token: 0x060024E4 RID: 9444 RVA: 0x000B2C60 File Offset: 0x000B0E60
		protected override CreateParams CreateParams
		{
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.Style |= 0;
				return createParams;
			}
		}

		// Token: 0x170008DC RID: 2268
		// (get) Token: 0x060024E5 RID: 9445 RVA: 0x000B2C83 File Offset: 0x000B0E83
		protected override Size DefaultSize
		{
			get
			{
				return new Size(80, SystemInformation.HorizontalScrollBarHeight);
			}
		}
	}
}
