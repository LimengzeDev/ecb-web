using System;
using System.ComponentModel;
using System.Drawing.Design;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;

namespace System.Windows.Forms
{
	// Token: 0x0200024A RID: 586
	[DefaultEvent("HelpRequest")]
	[DefaultProperty("SelectedPath")]
	[Designer("System.Windows.Forms.Design.FolderBrowserDialogDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[SRDescription("DescriptionFolderBrowserDialog")]
	public sealed class FolderBrowserDialog : CommonDialog
	{
		// Token: 0x0600227D RID: 8829 RVA: 0x000A7A4F File Offset: 0x000A5C4F
		public FolderBrowserDialog()
		{
			this.Reset();
		}

		// Token: 0x14000180 RID: 384
		// (add) Token: 0x0600227E RID: 8830 RVA: 0x000A7A5D File Offset: 0x000A5C5D
		// (remove) Token: 0x0600227F RID: 8831 RVA: 0x000A7A66 File Offset: 0x000A5C66
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler HelpRequest
		{
			add
			{
				base.HelpRequest += value;
			}
			remove
			{
				base.HelpRequest -= value;
			}
		}

		// Token: 0x17000846 RID: 2118
		// (get) Token: 0x06002280 RID: 8832 RVA: 0x000A7A6F File Offset: 0x000A5C6F
		// (set) Token: 0x06002281 RID: 8833 RVA: 0x000A7A77 File Offset: 0x000A5C77
		[Browsable(true)]
		[DefaultValue(true)]
		[Localizable(false)]
		[SRCategory("CatFolderBrowsing")]
		[SRDescription("FolderBrowserDialogShowNewFolderButton")]
		public bool ShowNewFolderButton
		{
			get
			{
				return this.showNewFolderButton;
			}
			set
			{
				this.showNewFolderButton = value;
			}
		}

		// Token: 0x17000847 RID: 2119
		// (get) Token: 0x06002282 RID: 8834 RVA: 0x000A7A80 File Offset: 0x000A5C80
		// (set) Token: 0x06002283 RID: 8835 RVA: 0x000A7ABD File Offset: 0x000A5CBD
		[Browsable(true)]
		[DefaultValue("")]
		[Editor("System.Windows.Forms.Design.SelectedPathEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
		[Localizable(true)]
		[SRCategory("CatFolderBrowsing")]
		[SRDescription("FolderBrowserDialogSelectedPath")]
		public string SelectedPath
		{
			get
			{
				if (this.selectedPath == null || this.selectedPath.Length == 0)
				{
					return this.selectedPath;
				}
				if (this.selectedPathNeedsCheck)
				{
					new FileIOPermission(FileIOPermissionAccess.PathDiscovery, this.selectedPath).Demand();
				}
				return this.selectedPath;
			}
			set
			{
				this.selectedPath = ((value == null) ? string.Empty : value);
				this.selectedPathNeedsCheck = false;
			}
		}

		// Token: 0x17000848 RID: 2120
		// (get) Token: 0x06002284 RID: 8836 RVA: 0x000A7AD7 File Offset: 0x000A5CD7
		// (set) Token: 0x06002285 RID: 8837 RVA: 0x000A7ADF File Offset: 0x000A5CDF
		[Browsable(true)]
		[DefaultValue(Environment.SpecialFolder.Desktop)]
		[Localizable(false)]
		[SRCategory("CatFolderBrowsing")]
		[SRDescription("FolderBrowserDialogRootFolder")]
		[TypeConverter(typeof(SpecialFolderEnumConverter))]
		public Environment.SpecialFolder RootFolder
		{
			get
			{
				return this.rootFolder;
			}
			set
			{
				if (!Enum.IsDefined(typeof(Environment.SpecialFolder), value))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(Environment.SpecialFolder));
				}
				this.rootFolder = value;
			}
		}

		// Token: 0x17000849 RID: 2121
		// (get) Token: 0x06002286 RID: 8838 RVA: 0x000A7B15 File Offset: 0x000A5D15
		// (set) Token: 0x06002287 RID: 8839 RVA: 0x000A7B1D File Offset: 0x000A5D1D
		[Browsable(true)]
		[DefaultValue("")]
		[Localizable(true)]
		[SRCategory("CatFolderBrowsing")]
		[SRDescription("FolderBrowserDialogDescription")]
		public string Description
		{
			get
			{
				return this.descriptionText;
			}
			set
			{
				this.descriptionText = ((value == null) ? string.Empty : value);
			}
		}

		// Token: 0x06002288 RID: 8840 RVA: 0x000A7B30 File Offset: 0x000A5D30
		private static UnsafeNativeMethods.IMalloc GetSHMalloc()
		{
			UnsafeNativeMethods.IMalloc[] array = new UnsafeNativeMethods.IMalloc[1];
			UnsafeNativeMethods.Shell32.SHGetMalloc(array);
			return array[0];
		}

		// Token: 0x06002289 RID: 8841 RVA: 0x000A7B4E File Offset: 0x000A5D4E
		public override void Reset()
		{
			this.rootFolder = Environment.SpecialFolder.Desktop;
			this.descriptionText = string.Empty;
			this.selectedPath = string.Empty;
			this.selectedPathNeedsCheck = false;
			this.showNewFolderButton = true;
		}

		// Token: 0x0600228A RID: 8842 RVA: 0x000A7B7C File Offset: 0x000A5D7C
		protected override bool RunDialog(IntPtr hWndOwner)
		{
			IntPtr zero = IntPtr.Zero;
			bool result = false;
			UnsafeNativeMethods.Shell32.SHGetSpecialFolderLocation(hWndOwner, (int)this.rootFolder, ref zero);
			if (zero == IntPtr.Zero)
			{
				UnsafeNativeMethods.Shell32.SHGetSpecialFolderLocation(hWndOwner, 0, ref zero);
				if (zero == IntPtr.Zero)
				{
					throw new InvalidOperationException(SR.GetString("FolderBrowserDialogNoRootFolder"));
				}
			}
			int num = 64;
			if (!this.showNewFolderButton)
			{
				num += 512;
			}
			if (Control.CheckForIllegalCrossThreadCalls && Application.OleRequired() != ApartmentState.STA)
			{
				throw new ThreadStateException(SR.GetString("DebuggingExceptionOnly", new object[]
				{
					SR.GetString("ThreadMustBeSTA")
				}));
			}
			IntPtr intPtr = IntPtr.Zero;
			IntPtr intPtr2 = IntPtr.Zero;
			IntPtr intPtr3 = IntPtr.Zero;
			try
			{
				UnsafeNativeMethods.BROWSEINFO browseinfo = new UnsafeNativeMethods.BROWSEINFO();
				intPtr2 = Marshal.AllocHGlobal(260 * Marshal.SystemDefaultCharSize);
				intPtr3 = Marshal.AllocHGlobal(261 * Marshal.SystemDefaultCharSize);
				this.callback = new UnsafeNativeMethods.BrowseCallbackProc(this.FolderBrowserDialog_BrowseCallbackProc);
				browseinfo.pidlRoot = zero;
				browseinfo.hwndOwner = hWndOwner;
				browseinfo.pszDisplayName = intPtr2;
				browseinfo.lpszTitle = this.descriptionText;
				browseinfo.ulFlags = num;
				browseinfo.lpfn = this.callback;
				browseinfo.lParam = IntPtr.Zero;
				browseinfo.iImage = 0;
				intPtr = UnsafeNativeMethods.Shell32.SHBrowseForFolder(browseinfo);
				if (intPtr != IntPtr.Zero)
				{
					UnsafeNativeMethods.Shell32.SHGetPathFromIDListLongPath(intPtr, ref intPtr3);
					this.selectedPathNeedsCheck = true;
					this.selectedPath = Marshal.PtrToStringAuto(intPtr3);
					result = true;
				}
			}
			finally
			{
				UnsafeNativeMethods.CoTaskMemFree(zero);
				if (intPtr != IntPtr.Zero)
				{
					UnsafeNativeMethods.CoTaskMemFree(intPtr);
				}
				if (intPtr3 != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(intPtr3);
				}
				if (intPtr2 != IntPtr.Zero)
				{
					Marshal.FreeHGlobal(intPtr2);
				}
				this.callback = null;
			}
			return result;
		}

		// Token: 0x0600228B RID: 8843 RVA: 0x000A7D4C File Offset: 0x000A5F4C
		private int FolderBrowserDialog_BrowseCallbackProc(IntPtr hwnd, int msg, IntPtr lParam, IntPtr lpData)
		{
			if (msg != 1)
			{
				if (msg == 2)
				{
					if (lParam != IntPtr.Zero)
					{
						IntPtr hglobal = Marshal.AllocHGlobal(261 * Marshal.SystemDefaultCharSize);
						bool flag = UnsafeNativeMethods.Shell32.SHGetPathFromIDListLongPath(lParam, ref hglobal);
						Marshal.FreeHGlobal(hglobal);
						UnsafeNativeMethods.SendMessage(new HandleRef(null, hwnd), 1125, 0, flag ? 1 : 0);
					}
				}
			}
			else if (this.selectedPath.Length != 0)
			{
				UnsafeNativeMethods.SendMessage(new HandleRef(null, hwnd), NativeMethods.BFFM_SETSELECTION, 1, this.selectedPath);
			}
			return 0;
		}

		// Token: 0x04000F00 RID: 3840
		private Environment.SpecialFolder rootFolder;

		// Token: 0x04000F01 RID: 3841
		private string descriptionText;

		// Token: 0x04000F02 RID: 3842
		private string selectedPath;

		// Token: 0x04000F03 RID: 3843
		private bool showNewFolderButton;

		// Token: 0x04000F04 RID: 3844
		private bool selectedPathNeedsCheck;

		// Token: 0x04000F05 RID: 3845
		private UnsafeNativeMethods.BrowseCallbackProc callback;
	}
}
