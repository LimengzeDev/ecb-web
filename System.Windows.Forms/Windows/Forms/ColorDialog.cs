using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x02000142 RID: 322
	[DefaultProperty("Color")]
	[SRDescription("DescriptionColorDialog")]
	public class ColorDialog : CommonDialog
	{
		// Token: 0x06000A33 RID: 2611 RVA: 0x0001EFA7 File Offset: 0x0001D1A7
		public ColorDialog()
		{
			this.customColors = new int[16];
			this.Reset();
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x06000A34 RID: 2612 RVA: 0x0001EFC2 File Offset: 0x0001D1C2
		// (set) Token: 0x06000A35 RID: 2613 RVA: 0x0001EFCE File Offset: 0x0001D1CE
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[SRDescription("CDallowFullOpenDescr")]
		public virtual bool AllowFullOpen
		{
			get
			{
				return !this.GetOption(4);
			}
			set
			{
				this.SetOption(4, !value);
			}
		}

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06000A36 RID: 2614 RVA: 0x0001EFDB File Offset: 0x0001D1DB
		// (set) Token: 0x06000A37 RID: 2615 RVA: 0x0001EFE8 File Offset: 0x0001D1E8
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("CDanyColorDescr")]
		public virtual bool AnyColor
		{
			get
			{
				return this.GetOption(256);
			}
			set
			{
				this.SetOption(256, value);
			}
		}

		// Token: 0x170002D9 RID: 729
		// (get) Token: 0x06000A38 RID: 2616 RVA: 0x0001EFF6 File Offset: 0x0001D1F6
		// (set) Token: 0x06000A39 RID: 2617 RVA: 0x0001EFFE File Offset: 0x0001D1FE
		[SRCategory("CatData")]
		[SRDescription("CDcolorDescr")]
		public Color Color
		{
			get
			{
				return this.color;
			}
			set
			{
				if (!value.IsEmpty)
				{
					this.color = value;
					return;
				}
				this.color = Color.Black;
			}
		}

		// Token: 0x170002DA RID: 730
		// (get) Token: 0x06000A3A RID: 2618 RVA: 0x0001F01C File Offset: 0x0001D21C
		// (set) Token: 0x06000A3B RID: 2619 RVA: 0x0001F030 File Offset: 0x0001D230
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("CDcustomColorsDescr")]
		public int[] CustomColors
		{
			get
			{
				return (int[])this.customColors.Clone();
			}
			set
			{
				int num = (value == null) ? 0 : Math.Min(value.Length, 16);
				if (num > 0)
				{
					Array.Copy(value, 0, this.customColors, 0, num);
				}
				for (int i = num; i < 16; i++)
				{
					this.customColors[i] = 16777215;
				}
			}
		}

		// Token: 0x170002DB RID: 731
		// (get) Token: 0x06000A3C RID: 2620 RVA: 0x0001F07B File Offset: 0x0001D27B
		// (set) Token: 0x06000A3D RID: 2621 RVA: 0x0001F084 File Offset: 0x0001D284
		[SRCategory("CatAppearance")]
		[DefaultValue(false)]
		[SRDescription("CDfullOpenDescr")]
		public virtual bool FullOpen
		{
			get
			{
				return this.GetOption(2);
			}
			set
			{
				this.SetOption(2, value);
			}
		}

		// Token: 0x170002DC RID: 732
		// (get) Token: 0x06000A3E RID: 2622 RVA: 0x0001F08E File Offset: 0x0001D28E
		protected virtual IntPtr Instance
		{
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			[SecurityPermission(SecurityAction.InheritanceDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			get
			{
				return UnsafeNativeMethods.GetModuleHandle(null);
			}
		}

		// Token: 0x170002DD RID: 733
		// (get) Token: 0x06000A3F RID: 2623 RVA: 0x0001F096 File Offset: 0x0001D296
		protected virtual int Options
		{
			get
			{
				return this.options;
			}
		}

		// Token: 0x170002DE RID: 734
		// (get) Token: 0x06000A40 RID: 2624 RVA: 0x0001F09E File Offset: 0x0001D29E
		// (set) Token: 0x06000A41 RID: 2625 RVA: 0x0001F0A7 File Offset: 0x0001D2A7
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("CDshowHelpDescr")]
		public virtual bool ShowHelp
		{
			get
			{
				return this.GetOption(8);
			}
			set
			{
				this.SetOption(8, value);
			}
		}

		// Token: 0x170002DF RID: 735
		// (get) Token: 0x06000A42 RID: 2626 RVA: 0x0001F0B1 File Offset: 0x0001D2B1
		// (set) Token: 0x06000A43 RID: 2627 RVA: 0x0001F0BE File Offset: 0x0001D2BE
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("CDsolidColorOnlyDescr")]
		public virtual bool SolidColorOnly
		{
			get
			{
				return this.GetOption(128);
			}
			set
			{
				this.SetOption(128, value);
			}
		}

		// Token: 0x06000A44 RID: 2628 RVA: 0x0001F0CC File Offset: 0x0001D2CC
		private bool GetOption(int option)
		{
			return (this.options & option) != 0;
		}

		// Token: 0x06000A45 RID: 2629 RVA: 0x0001F0D9 File Offset: 0x0001D2D9
		public override void Reset()
		{
			this.options = 0;
			this.color = Color.Black;
			this.CustomColors = null;
		}

		// Token: 0x06000A46 RID: 2630 RVA: 0x0001F0F4 File Offset: 0x0001D2F4
		private void ResetColor()
		{
			this.Color = Color.Black;
		}

		// Token: 0x06000A47 RID: 2631 RVA: 0x0001F104 File Offset: 0x0001D304
		protected override bool RunDialog(IntPtr hwndOwner)
		{
			NativeMethods.WndProc lpfnHook = new NativeMethods.WndProc(this.HookProc);
			NativeMethods.CHOOSECOLOR choosecolor = new NativeMethods.CHOOSECOLOR();
			IntPtr intPtr = Marshal.AllocCoTaskMem(64);
			bool result;
			try
			{
				Marshal.Copy(this.customColors, 0, intPtr, 16);
				choosecolor.hwndOwner = hwndOwner;
				choosecolor.hInstance = this.Instance;
				choosecolor.rgbResult = ColorTranslator.ToWin32(this.color);
				choosecolor.lpCustColors = intPtr;
				int num = this.Options | 17;
				if (!this.AllowFullOpen)
				{
					num &= -3;
				}
				choosecolor.Flags = num;
				choosecolor.lpfnHook = lpfnHook;
				if (!SafeNativeMethods.ChooseColor(choosecolor))
				{
					result = false;
				}
				else
				{
					if (choosecolor.rgbResult != ColorTranslator.ToWin32(this.color))
					{
						this.color = ColorTranslator.FromOle(choosecolor.rgbResult);
					}
					Marshal.Copy(intPtr, this.customColors, 0, 16);
					result = true;
				}
			}
			finally
			{
				Marshal.FreeCoTaskMem(intPtr);
			}
			return result;
		}

		// Token: 0x06000A48 RID: 2632 RVA: 0x0001F1EC File Offset: 0x0001D3EC
		private void SetOption(int option, bool value)
		{
			if (value)
			{
				this.options |= option;
				return;
			}
			this.options &= ~option;
		}

		// Token: 0x06000A49 RID: 2633 RVA: 0x0001F210 File Offset: 0x0001D410
		private bool ShouldSerializeColor()
		{
			return !this.Color.Equals(Color.Black);
		}

		// Token: 0x06000A4A RID: 2634 RVA: 0x0001F240 File Offset: 0x0001D440
		public override string ToString()
		{
			string str = base.ToString();
			return str + ",  Color: " + this.Color.ToString();
		}

		// Token: 0x040006DC RID: 1756
		private int options;

		// Token: 0x040006DD RID: 1757
		private int[] customColors;

		// Token: 0x040006DE RID: 1758
		private Color color;
	}
}
