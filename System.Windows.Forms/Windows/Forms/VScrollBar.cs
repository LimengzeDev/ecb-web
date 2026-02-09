using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x02000421 RID: 1057
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[SRDescription("DescriptionVScrollBar")]
	public class VScrollBar : ScrollBar
	{
		// Token: 0x17001209 RID: 4617
		// (get) Token: 0x06004966 RID: 18790 RVA: 0x0013282C File Offset: 0x00130A2C
		protected override CreateParams CreateParams
		{
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.Style |= 1;
				return createParams;
			}
		}

		// Token: 0x1700120A RID: 4618
		// (get) Token: 0x06004967 RID: 18791 RVA: 0x0013284F File Offset: 0x00130A4F
		protected override Size DefaultSize
		{
			get
			{
				if (DpiHelper.EnableDpiChangedHighDpiImprovements)
				{
					return new Size(SystemInformation.GetVerticalScrollBarWidthForDpi(this.deviceDpi), base.LogicalToDeviceUnits(80));
				}
				return new Size(SystemInformation.VerticalScrollBarWidth, 80);
			}
		}

		// Token: 0x1700120B RID: 4619
		// (get) Token: 0x06004968 RID: 18792 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		// (set) Token: 0x06004969 RID: 18793 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override RightToLeft RightToLeft
		{
			get
			{
				return RightToLeft.No;
			}
			set
			{
			}
		}

		// Token: 0x140003B7 RID: 951
		// (add) Token: 0x0600496A RID: 18794 RVA: 0x000DAE07 File Offset: 0x000D9007
		// (remove) Token: 0x0600496B RID: 18795 RVA: 0x000DAE10 File Offset: 0x000D9010
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler RightToLeftChanged
		{
			add
			{
				base.RightToLeftChanged += value;
			}
			remove
			{
				base.RightToLeftChanged -= value;
			}
		}

		// Token: 0x040026F0 RID: 9968
		private const int VERTICAL_SCROLLBAR_HEIGHT = 80;
	}
}
