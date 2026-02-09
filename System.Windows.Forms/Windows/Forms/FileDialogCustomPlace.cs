using System;
using System.Globalization;
using System.Text;

namespace System.Windows.Forms
{
	// Token: 0x0200023F RID: 575
	public class FileDialogCustomPlace
	{
		// Token: 0x06002250 RID: 8784 RVA: 0x000A74F8 File Offset: 0x000A56F8
		public FileDialogCustomPlace(string path)
		{
			this.Path = path;
		}

		// Token: 0x06002251 RID: 8785 RVA: 0x000A751D File Offset: 0x000A571D
		public FileDialogCustomPlace(Guid knownFolderGuid)
		{
			this.KnownFolderGuid = knownFolderGuid;
		}

		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x06002252 RID: 8786 RVA: 0x000A7542 File Offset: 0x000A5742
		// (set) Token: 0x06002253 RID: 8787 RVA: 0x000A755D File Offset: 0x000A575D
		public string Path
		{
			get
			{
				if (string.IsNullOrEmpty(this._path))
				{
					return string.Empty;
				}
				return this._path;
			}
			set
			{
				this._path = (value ?? "");
				this._knownFolderGuid = Guid.Empty;
			}
		}

		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x06002254 RID: 8788 RVA: 0x000A757A File Offset: 0x000A577A
		// (set) Token: 0x06002255 RID: 8789 RVA: 0x000A7582 File Offset: 0x000A5782
		public Guid KnownFolderGuid
		{
			get
			{
				return this._knownFolderGuid;
			}
			set
			{
				this._path = string.Empty;
				this._knownFolderGuid = value;
			}
		}

		// Token: 0x06002256 RID: 8790 RVA: 0x000A7596 File Offset: 0x000A5796
		public override string ToString()
		{
			return string.Format(CultureInfo.CurrentCulture, "{0} Path: {1} KnownFolderGuid: {2}", new object[]
			{
				base.ToString(),
				this.Path,
				this.KnownFolderGuid
			});
		}

		// Token: 0x06002257 RID: 8791 RVA: 0x000A75D0 File Offset: 0x000A57D0
		internal FileDialogNative.IShellItem GetNativePath()
		{
			string text;
			if (!string.IsNullOrEmpty(this._path))
			{
				text = this._path;
			}
			else
			{
				text = FileDialogCustomPlace.GetFolderLocation(this._knownFolderGuid);
			}
			if (string.IsNullOrEmpty(text))
			{
				return null;
			}
			return FileDialog.GetShellItemForPath(text);
		}

		// Token: 0x06002258 RID: 8792 RVA: 0x000A7618 File Offset: 0x000A5818
		private static string GetFolderLocation(Guid folderGuid)
		{
			if (!UnsafeNativeMethods.IsVista)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (UnsafeNativeMethods.Shell32.SHGetFolderPathEx(ref folderGuid, 0U, IntPtr.Zero, stringBuilder) == 0)
			{
				return stringBuilder.ToString();
			}
			return null;
		}

		// Token: 0x04000EE9 RID: 3817
		private string _path = "";

		// Token: 0x04000EEA RID: 3818
		private Guid _knownFolderGuid = Guid.Empty;
	}
}
