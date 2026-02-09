using System;
using System.ComponentModel;
using System.IO;
using System.Security;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x02000301 RID: 769
	[SRDescription("DescriptionOpenFileDialog")]
	public sealed class OpenFileDialog : FileDialog
	{
		// Token: 0x17000B41 RID: 2881
		// (get) Token: 0x06002EAC RID: 11948 RVA: 0x000D8FAB File Offset: 0x000D71AB
		// (set) Token: 0x06002EAD RID: 11949 RVA: 0x000D8FB3 File Offset: 0x000D71B3
		[DefaultValue(true)]
		[SRDescription("OFDcheckFileExistsDescr")]
		public override bool CheckFileExists
		{
			get
			{
				return base.CheckFileExists;
			}
			set
			{
				base.CheckFileExists = value;
			}
		}

		// Token: 0x17000B42 RID: 2882
		// (get) Token: 0x06002EAE RID: 11950 RVA: 0x000D8FBC File Offset: 0x000D71BC
		// (set) Token: 0x06002EAF RID: 11951 RVA: 0x000D8FC9 File Offset: 0x000D71C9
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("OFDmultiSelectDescr")]
		public bool Multiselect
		{
			get
			{
				return base.GetOption(512);
			}
			set
			{
				base.SetOption(512, value);
			}
		}

		// Token: 0x17000B43 RID: 2883
		// (get) Token: 0x06002EB0 RID: 11952 RVA: 0x000D8FD7 File Offset: 0x000D71D7
		// (set) Token: 0x06002EB1 RID: 11953 RVA: 0x000D8FE0 File Offset: 0x000D71E0
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("OFDreadOnlyCheckedDescr")]
		public bool ReadOnlyChecked
		{
			get
			{
				return base.GetOption(1);
			}
			set
			{
				base.SetOption(1, value);
			}
		}

		// Token: 0x17000B44 RID: 2884
		// (get) Token: 0x06002EB2 RID: 11954 RVA: 0x000D8FEA File Offset: 0x000D71EA
		// (set) Token: 0x06002EB3 RID: 11955 RVA: 0x000D8FF6 File Offset: 0x000D71F6
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("OFDshowReadOnlyDescr")]
		public bool ShowReadOnly
		{
			get
			{
				return !base.GetOption(4);
			}
			set
			{
				base.SetOption(4, !value);
			}
		}

		// Token: 0x06002EB4 RID: 11956 RVA: 0x000D9004 File Offset: 0x000D7204
		public Stream OpenFile()
		{
			IntSecurity.FileDialogOpenFile.Demand();
			string text = base.FileNamesInternal[0];
			if (text == null || text.Length == 0)
			{
				throw new ArgumentNullException("FileName");
			}
			Stream result = null;
			new FileIOPermission(FileIOPermissionAccess.Read, IntSecurity.UnsafeGetFullPath(text)).Assert();
			try
			{
				result = new FileStream(text, FileMode.Open, FileAccess.Read, FileShare.Read);
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			return result;
		}

		// Token: 0x06002EB5 RID: 11957 RVA: 0x000D9070 File Offset: 0x000D7270
		public override void Reset()
		{
			base.Reset();
			base.SetOption(4096, true);
		}

		// Token: 0x06002EB6 RID: 11958 RVA: 0x000D9084 File Offset: 0x000D7284
		internal override void EnsureFileDialogPermission()
		{
			IntSecurity.FileDialogOpenFile.Demand();
		}

		// Token: 0x06002EB7 RID: 11959 RVA: 0x000D9090 File Offset: 0x000D7290
		internal override bool RunFileDialog(NativeMethods.OPENFILENAME_I ofn)
		{
			IntSecurity.FileDialogOpenFile.Demand();
			bool openFileName = UnsafeNativeMethods.GetOpenFileName(ofn);
			if (!openFileName)
			{
				switch (SafeNativeMethods.CommDlgExtendedError())
				{
				case 12289:
					throw new InvalidOperationException(SR.GetString("FileDialogSubLassFailure"));
				case 12290:
					throw new InvalidOperationException(SR.GetString("FileDialogInvalidFileName", new object[]
					{
						base.FileName
					}));
				case 12291:
					throw new InvalidOperationException(SR.GetString("FileDialogBufferTooSmall"));
				}
			}
			return openFileName;
		}

		// Token: 0x06002EB8 RID: 11960 RVA: 0x000D9114 File Offset: 0x000D7314
		internal override string[] ProcessVistaFiles(FileDialogNative.IFileDialog dialog)
		{
			FileDialogNative.IFileOpenDialog fileOpenDialog = (FileDialogNative.IFileOpenDialog)dialog;
			if (this.Multiselect)
			{
				FileDialogNative.IShellItemArray shellItemArray;
				fileOpenDialog.GetResults(out shellItemArray);
				uint num;
				shellItemArray.GetCount(out num);
				string[] array = new string[num];
				for (uint num2 = 0U; num2 < num; num2 += 1U)
				{
					FileDialogNative.IShellItem item;
					shellItemArray.GetItemAt(num2, out item);
					array[(int)num2] = FileDialog.GetFilePathFromShellItem(item);
				}
				return array;
			}
			FileDialogNative.IShellItem item2;
			fileOpenDialog.GetResult(out item2);
			return new string[]
			{
				FileDialog.GetFilePathFromShellItem(item2)
			};
		}

		// Token: 0x06002EB9 RID: 11961 RVA: 0x000D9186 File Offset: 0x000D7386
		internal override FileDialogNative.IFileDialog CreateVistaDialog()
		{
			return (FileDialogNative.NativeFileOpenDialog)new FileDialogNative.FileOpenDialogRCW();
		}

		// Token: 0x17000B45 RID: 2885
		// (get) Token: 0x06002EBA RID: 11962 RVA: 0x000D9194 File Offset: 0x000D7394
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string SafeFileName
		{
			get
			{
				new FileIOPermission(PermissionState.Unrestricted).Assert();
				string fileName = base.FileName;
				CodeAccessPermission.RevertAssert();
				if (string.IsNullOrEmpty(fileName))
				{
					return "";
				}
				return OpenFileDialog.RemoveSensitivePathInformation(fileName);
			}
		}

		// Token: 0x06002EBB RID: 11963 RVA: 0x000D91CE File Offset: 0x000D73CE
		private static string RemoveSensitivePathInformation(string fullPath)
		{
			return Path.GetFileName(fullPath);
		}

		// Token: 0x17000B46 RID: 2886
		// (get) Token: 0x06002EBC RID: 11964 RVA: 0x000D91D8 File Offset: 0x000D73D8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string[] SafeFileNames
		{
			get
			{
				new FileIOPermission(PermissionState.Unrestricted).Assert();
				string[] fileNames = base.FileNames;
				CodeAccessPermission.RevertAssert();
				if (fileNames == null || fileNames.Length == 0)
				{
					return new string[0];
				}
				string[] array = new string[fileNames.Length];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = OpenFileDialog.RemoveSensitivePathInformation(fileNames[i]);
				}
				return array;
			}
		}

		// Token: 0x17000B47 RID: 2887
		// (get) Token: 0x06002EBD RID: 11965 RVA: 0x000D922D File Offset: 0x000D742D
		internal override bool SettingsSupportVistaDialog
		{
			get
			{
				return base.SettingsSupportVistaDialog && !this.ShowReadOnly;
			}
		}
	}
}
