using System;
using System.ComponentModel;
using System.IO;
using System.Security;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x02000341 RID: 833
	[Designer("System.Windows.Forms.Design.SaveFileDialogDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[SRDescription("DescriptionSaveFileDialog")]
	public sealed class SaveFileDialog : FileDialog
	{
		// Token: 0x17000CB6 RID: 3254
		// (get) Token: 0x06003425 RID: 13349 RVA: 0x000EF3B4 File Offset: 0x000ED5B4
		// (set) Token: 0x06003426 RID: 13350 RVA: 0x000EF3C1 File Offset: 0x000ED5C1
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("SaveFileDialogCreatePrompt")]
		public bool CreatePrompt
		{
			get
			{
				return base.GetOption(8192);
			}
			set
			{
				IntSecurity.FileDialogCustomization.Demand();
				base.SetOption(8192, value);
			}
		}

		// Token: 0x17000CB7 RID: 3255
		// (get) Token: 0x06003427 RID: 13351 RVA: 0x000EF3D9 File Offset: 0x000ED5D9
		// (set) Token: 0x06003428 RID: 13352 RVA: 0x000EF3E2 File Offset: 0x000ED5E2
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[SRDescription("SaveFileDialogOverWritePrompt")]
		public bool OverwritePrompt
		{
			get
			{
				return base.GetOption(2);
			}
			set
			{
				IntSecurity.FileDialogCustomization.Demand();
				base.SetOption(2, value);
			}
		}

		// Token: 0x06003429 RID: 13353 RVA: 0x000EF3F8 File Offset: 0x000ED5F8
		public Stream OpenFile()
		{
			IntSecurity.FileDialogSaveFile.Demand();
			string text = base.FileNamesInternal[0];
			if (string.IsNullOrEmpty(text))
			{
				throw new ArgumentNullException("FileName");
			}
			Stream result = null;
			new FileIOPermission(FileIOPermissionAccess.AllAccess, IntSecurity.UnsafeGetFullPath(text)).Assert();
			try
			{
				result = new FileStream(text, FileMode.Create, FileAccess.ReadWrite);
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			return result;
		}

		// Token: 0x0600342A RID: 13354 RVA: 0x000EF464 File Offset: 0x000ED664
		private bool PromptFileCreate(string fileName)
		{
			return base.MessageBoxWithFocusRestore(SR.GetString("FileDialogCreatePrompt", new object[]
			{
				fileName
			}), base.DialogCaption, MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
		}

		// Token: 0x0600342B RID: 13355 RVA: 0x000EF489 File Offset: 0x000ED689
		private bool PromptFileOverwrite(string fileName)
		{
			return base.MessageBoxWithFocusRestore(SR.GetString("FileDialogOverwritePrompt", new object[]
			{
				fileName
			}), base.DialogCaption, MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation);
		}

		// Token: 0x0600342C RID: 13356 RVA: 0x000EF4B0 File Offset: 0x000ED6B0
		internal override bool PromptUserIfAppropriate(string fileName)
		{
			return base.PromptUserIfAppropriate(fileName) && ((this.options & 2) == 0 || !FileDialog.FileExists(fileName) || base.UseVistaDialogInternal || this.PromptFileOverwrite(fileName)) && ((this.options & 8192) == 0 || FileDialog.FileExists(fileName) || this.PromptFileCreate(fileName));
		}

		// Token: 0x0600342D RID: 13357 RVA: 0x000EF50F File Offset: 0x000ED70F
		public override void Reset()
		{
			base.Reset();
			base.SetOption(2, true);
		}

		// Token: 0x0600342E RID: 13358 RVA: 0x000EF51F File Offset: 0x000ED71F
		internal override void EnsureFileDialogPermission()
		{
			IntSecurity.FileDialogSaveFile.Demand();
		}

		// Token: 0x0600342F RID: 13359 RVA: 0x000EF52C File Offset: 0x000ED72C
		internal override bool RunFileDialog(NativeMethods.OPENFILENAME_I ofn)
		{
			IntSecurity.FileDialogSaveFile.Demand();
			bool saveFileName = UnsafeNativeMethods.GetSaveFileName(ofn);
			if (!saveFileName)
			{
				int num = SafeNativeMethods.CommDlgExtendedError();
				if (num == 12290)
				{
					throw new InvalidOperationException(SR.GetString("FileDialogInvalidFileName", new object[]
					{
						base.FileName
					}));
				}
			}
			return saveFileName;
		}

		// Token: 0x06003430 RID: 13360 RVA: 0x000EF57C File Offset: 0x000ED77C
		internal override string[] ProcessVistaFiles(FileDialogNative.IFileDialog dialog)
		{
			FileDialogNative.IFileSaveDialog fileSaveDialog = (FileDialogNative.IFileSaveDialog)dialog;
			FileDialogNative.IShellItem item;
			dialog.GetResult(out item);
			return new string[]
			{
				FileDialog.GetFilePathFromShellItem(item)
			};
		}

		// Token: 0x06003431 RID: 13361 RVA: 0x000EF5A7 File Offset: 0x000ED7A7
		internal override FileDialogNative.IFileDialog CreateVistaDialog()
		{
			return (FileDialogNative.NativeFileSaveDialog)new FileDialogNative.FileSaveDialogRCW();
		}
	}
}
