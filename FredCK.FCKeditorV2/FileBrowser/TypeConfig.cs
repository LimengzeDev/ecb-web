using System;
using System.Collections;
using System.Web;

namespace FredCK.FCKeditorV2.FileBrowser
{
	// Token: 0x0200000A RID: 10
	public class TypeConfig
	{
		// Token: 0x06000059 RID: 89 RVA: 0x00003B60 File Offset: 0x00002B60
		public TypeConfig(FileWorkerBase fileWorker)
		{
			this._FileWorker = fileWorker;
			this.AllowedExtensions = new string[0];
			this.DeniedExtensions = new string[0];
			this.FilesPath = "";
			this.FilesAbsolutePath = "";
			this.QuickUploadPath = "";
			this.QuickUploadAbsolutePath = "";
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x0600005A RID: 90 RVA: 0x00003BBE File Offset: 0x00002BBE
		private FileWorkerBase FileWorker
		{
			get
			{
				return this._FileWorker;
			}
		}

		// Token: 0x0600005B RID: 91 RVA: 0x00003BC6 File Offset: 0x00002BC6
		internal string GetFilesPath()
		{
			if (this._UserFilesPath == null)
			{
				this._UserFilesPath = this.FilesPath.Replace("%UserFilesPath%", this.FileWorker.Config.UserFilesPath);
			}
			return this._UserFilesPath;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00003BFC File Offset: 0x00002BFC
		internal string GetFilesDirectory()
		{
			if (this._UserFilesDirectory == null)
			{
				if (this.FilesAbsolutePath.Length == 0)
				{
					this._UserFilesDirectory = HttpContext.Current.Server.MapPath(this.GetFilesPath());
				}
				else
				{
					this._UserFilesDirectory = this.FilesAbsolutePath.Replace("%UserFilesAbsolutePath%", this.FileWorker.Config.UserFilesDirectory);
				}
			}
			return this._UserFilesDirectory;
		}

		// Token: 0x0600005D RID: 93 RVA: 0x00003C67 File Offset: 0x00002C67
		internal string GetQuickUploadPath()
		{
			if (this._QuickUploadPath == null)
			{
				this._QuickUploadPath = this.QuickUploadPath.Replace("%UserFilesPath%", this.FileWorker.Config.UserFilesPath);
			}
			return this._QuickUploadPath;
		}

		// Token: 0x0600005E RID: 94 RVA: 0x00003CA0 File Offset: 0x00002CA0
		internal string GetQuickUploadDirectory()
		{
			if (this._QuickUploadDirectory == null)
			{
				if (this.QuickUploadAbsolutePath.Length == 0)
				{
					this._QuickUploadDirectory = HttpContext.Current.Server.MapPath(this.GetQuickUploadPath());
				}
				else
				{
					this._QuickUploadDirectory = this.QuickUploadAbsolutePath.Replace("%UserFilesAbsolutePath%", this.FileWorker.Config.UserFilesDirectory);
				}
			}
			return this._QuickUploadDirectory;
		}

		// Token: 0x0600005F RID: 95 RVA: 0x00003D0C File Offset: 0x00002D0C
		internal bool CheckIsAllowedExtension(string extension)
		{
			return (this.AllowedExtensions.Length != 0 || this.DeniedExtensions.Length != 0) && (this.DeniedExtensions.Length <= 0 || Util.ArrayContains(this.DeniedExtensions, extension, CaseInsensitiveComparer.DefaultInvariant)) && (this.AllowedExtensions.Length <= 0 || Util.ArrayContains(this.AllowedExtensions, extension, CaseInsensitiveComparer.DefaultInvariant));
		}

		// Token: 0x04000015 RID: 21
		private FileWorkerBase _FileWorker;

		// Token: 0x04000016 RID: 22
		public string[] AllowedExtensions;

		// Token: 0x04000017 RID: 23
		public string[] DeniedExtensions;

		// Token: 0x04000018 RID: 24
		public string FilesPath;

		// Token: 0x04000019 RID: 25
		public string FilesAbsolutePath;

		// Token: 0x0400001A RID: 26
		public string QuickUploadPath;

		// Token: 0x0400001B RID: 27
		public string QuickUploadAbsolutePath;

		// Token: 0x0400001C RID: 28
		private string _UserFilesPath;

		// Token: 0x0400001D RID: 29
		private string _UserFilesDirectory;

		// Token: 0x0400001E RID: 30
		private string _QuickUploadPath;

		// Token: 0x0400001F RID: 31
		private string _QuickUploadDirectory;
	}
}
