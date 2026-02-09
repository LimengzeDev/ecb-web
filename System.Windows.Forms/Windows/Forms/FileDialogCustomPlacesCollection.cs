using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x02000240 RID: 576
	public class FileDialogCustomPlacesCollection : Collection<FileDialogCustomPlace>
	{
		// Token: 0x06002259 RID: 8793 RVA: 0x000A7650 File Offset: 0x000A5850
		internal void Apply(FileDialogNative.IFileDialog dialog)
		{
			for (int i = base.Items.Count - 1; i >= 0; i--)
			{
				FileDialogCustomPlace fileDialogCustomPlace = base.Items[i];
				FileIOPermission fileIOPermission = new FileIOPermission(FileIOPermissionAccess.PathDiscovery, fileDialogCustomPlace.Path);
				fileIOPermission.Demand();
				try
				{
					FileDialogNative.IShellItem nativePath = fileDialogCustomPlace.GetNativePath();
					if (nativePath != null)
					{
						dialog.AddPlace(nativePath, 0);
					}
				}
				catch (FileNotFoundException)
				{
				}
			}
		}

		// Token: 0x0600225A RID: 8794 RVA: 0x000A76BC File Offset: 0x000A58BC
		public void Add(string path)
		{
			base.Add(new FileDialogCustomPlace(path));
		}

		// Token: 0x0600225B RID: 8795 RVA: 0x000A76CA File Offset: 0x000A58CA
		public void Add(Guid knownFolderGuid)
		{
			base.Add(new FileDialogCustomPlace(knownFolderGuid));
		}
	}
}
