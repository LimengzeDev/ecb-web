using System;

namespace CKFinder.Settings
{
	// Token: 0x02000003 RID: 3
	public class AccessControl
	{
		// Token: 0x06000002 RID: 2 RVA: 0x000020FC File Offset: 0x000010FC
		internal AccessControl()
		{
			this.Role = "*";
			this.ResourceType = "*";
			this.Folder = "/";
			this.FolderView = 2;
			this.FolderCreate = 2;
			this.FolderRename = 2;
			this.FolderDelete = 2;
			this.FileView = 2;
			this.FileUpload = 2;
			this.FileRename = 2;
			this.FileDelete = 2;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000003 RID: 3 RVA: 0x00002194 File Offset: 0x00001194
		// (set) Token: 0x06000004 RID: 4 RVA: 0x000021AC File Offset: 0x000011AC
		public string Folder
		{
			get
			{
				return this._Folder;
			}
			set
			{
				this._Folder = value;
				if (!this._Folder.StartsWith("/"))
				{
					this._Folder = "/" + this._Folder;
				}
				if (!this._Folder.EndsWith("/"))
				{
					this._Folder += "/";
				}
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x00002218 File Offset: 0x00001218
		public string GetInternalKey()
		{
			return this.Role + "#@#" + this.ResourceType;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x00002240 File Offset: 0x00001240
		public int GetAllowedMask()
		{
			return ((this.FolderView == 1) ? 1 : 0) | ((this.FolderCreate == 1) ? 2 : 0) | ((this.FolderRename == 1) ? 4 : 0) | ((this.FolderDelete == 1) ? 8 : 0) | ((this.FileView == 1) ? 16 : 0) | ((this.FileUpload == 1) ? 32 : 0) | ((this.FileRename == 1) ? 64 : 0) | ((this.FileDelete == 1) ? 128 : 0);
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000022F0 File Offset: 0x000012F0
		public int GetDeniedMask()
		{
			return ((this.FolderView == 0) ? 1 : 0) | ((this.FolderCreate == 0) ? 2 : 0) | ((this.FolderRename == 0) ? 4 : 0) | ((this.FolderDelete == 0) ? 8 : 0) | ((this.FileView == 0) ? 16 : 0) | ((this.FileUpload == 0) ? 32 : 0) | ((this.FileRename == 0) ? 64 : 0) | ((this.FileDelete == 0) ? 128 : 0);
		}

		// Token: 0x04000004 RID: 4
		public string Role;

		// Token: 0x04000005 RID: 5
		public string ResourceType;

		// Token: 0x04000006 RID: 6
		private string _Folder;

		// Token: 0x04000007 RID: 7
		public TriStateBool FolderView;

		// Token: 0x04000008 RID: 8
		public TriStateBool FolderCreate;

		// Token: 0x04000009 RID: 9
		public TriStateBool FolderRename;

		// Token: 0x0400000A RID: 10
		public TriStateBool FolderDelete;

		// Token: 0x0400000B RID: 11
		public TriStateBool FileView;

		// Token: 0x0400000C RID: 12
		public TriStateBool FileUpload;

		// Token: 0x0400000D RID: 13
		public TriStateBool FileRename;

		// Token: 0x0400000E RID: 14
		public TriStateBool FileDelete;
	}
}
