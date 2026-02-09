using System;
using System.Collections;
using System.Configuration;
using System.Web.UI;

namespace FredCK.FCKeditorV2.FileBrowser
{
	// Token: 0x02000002 RID: 2
	public class Config : UserControl
	{
		// Token: 0x06000002 RID: 2 RVA: 0x000020D8 File Offset: 0x000010D8
		private void DefaultSettings()
		{
			this.Enabled = false;
			this.UserFilesPath = "/userfiles/";
			this.UserFilesAbsolutePath = "";
			this.ForceSingleExtension = true;
			this.AllowedTypes = new string[]
			{
				"File",
				"Image",
				"Flash",
				"Media"
			};
			this.HtmlExtensions = new string[]
			{
				"html",
				"htm",
				"xml",
				"xsd",
				"txt",
				"js"
			};
			this.TypeConfig = new TypeConfigList((FileWorkerBase)this.Page);
			this.TypeConfig["File"].AllowedExtensions = new string[]
			{
				"7z",
				"aiff",
				"asf",
				"avi",
				"bmp",
				"csv",
				"doc",
				"fla",
				"flv",
				"gif",
				"gz",
				"gzip",
				"jpeg",
				"jpg",
				"mid",
				"mov",
				"mp3",
				"mp4",
				"mpc",
				"mpeg",
				"mpg",
				"ods",
				"odt",
				"pdf",
				"png",
				"ppt",
				"pxd",
				"qt",
				"ram",
				"rar",
				"rm",
				"rmi",
				"rmvb",
				"rtf",
				"sdc",
				"sitd",
				"swf",
				"sxc",
				"sxw",
				"tar",
				"tgz",
				"tif",
				"tiff",
				"txt",
				"vsd",
				"wav",
				"wma",
				"wmv",
				"xls",
				"xml",
				"zip"
			};
			this.TypeConfig["File"].DeniedExtensions = new string[0];
			this.TypeConfig["File"].FilesPath = "%UserFilesPath%file/";
			this.TypeConfig["File"].FilesAbsolutePath = ((this.UserFilesAbsolutePath == "") ? "" : "%UserFilesAbsolutePath%file/");
			this.TypeConfig["File"].QuickUploadPath = "%UserFilesPath%";
			this.TypeConfig["File"].QuickUploadAbsolutePath = "%UserFilesAbsolutePath%";
			this.TypeConfig["Image"].AllowedExtensions = new string[]
			{
				"bmp",
				"gif",
				"jpeg",
				"jpg",
				"png"
			};
			this.TypeConfig["Image"].DeniedExtensions = new string[0];
			this.TypeConfig["Image"].FilesPath = "%UserFilesPath%image/";
			this.TypeConfig["Image"].FilesAbsolutePath = ((this.UserFilesAbsolutePath == "") ? "" : "%UserFilesAbsolutePath%image/");
			this.TypeConfig["Image"].QuickUploadPath = "%UserFilesPath%";
			this.TypeConfig["Image"].QuickUploadAbsolutePath = "%UserFilesAbsolutePath%";
			this.TypeConfig["Flash"].AllowedExtensions = new string[]
			{
				"swf",
				"flv"
			};
			this.TypeConfig["Flash"].DeniedExtensions = new string[0];
			this.TypeConfig["Flash"].FilesPath = "%UserFilesPath%flash/";
			this.TypeConfig["Flash"].FilesAbsolutePath = ((this.UserFilesAbsolutePath == "") ? "" : "%UserFilesAbsolutePath%flash/");
			this.TypeConfig["Flash"].QuickUploadPath = "%UserFilesPath%";
			this.TypeConfig["Flash"].QuickUploadAbsolutePath = "%UserFilesAbsolutePath%";
			this.TypeConfig["Media"].AllowedExtensions = new string[]
			{
				"aiff",
				"asf",
				"avi",
				"bmp",
				"fla",
				"flv",
				"gif",
				"jpeg",
				"jpg",
				"mid",
				"mov",
				"mp3",
				"mp4",
				"mpc",
				"mpeg",
				"mpg",
				"png",
				"qt",
				"ram",
				"rm",
				"rmi",
				"rmvb",
				"swf",
				"tif",
				"tiff",
				"wav",
				"wma",
				"wmv"
			};
			this.TypeConfig["Media"].DeniedExtensions = new string[0];
			this.TypeConfig["Media"].FilesPath = "%UserFilesPath%media/";
			this.TypeConfig["Media"].FilesAbsolutePath = ((this.UserFilesAbsolutePath == "") ? "" : "%UserFilesAbsolutePath%media/");
			this.TypeConfig["Media"].QuickUploadPath = "%UserFilesPath%";
			this.TypeConfig["Media"].QuickUploadAbsolutePath = "%UserFilesAbsolutePath%";
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002780 File Offset: 0x00001780
		internal void LoadConfig()
		{
			this.DefaultSettings();
			this.SetConfig();
			string text = base.Session["FCKeditor:UserFilesPath"] as string;
			if (text == null || text.Length == 0)
			{
				text = (base.Application["FCKeditor:UserFilesPath"] as string);
			}
			if (text == null || text.Length == 0)
			{
				text = ConfigurationSettings.AppSettings["FCKeditor:UserFilesPath"];
			}
			if (text == null || text.Length == 0)
			{
				text = this.UserFilesPath;
			}
			if (text == null || text.Length == 0)
			{
				text = "/userfiles/";
			}
			if (!text.EndsWith("/"))
			{
				text += "/";
			}
			text = base.ResolveUrl(text);
			this.UserFilesPath = text;
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000004 RID: 4 RVA: 0x00002838 File Offset: 0x00001838
		internal string UserFilesDirectory
		{
			get
			{
				if (this.sUserFilesDirectory == null)
				{
					if (this.UserFilesAbsolutePath.Length > 0)
					{
						this.sUserFilesDirectory = this.UserFilesAbsolutePath;
						this.sUserFilesDirectory = this.sUserFilesDirectory.TrimEnd(new char[]
						{
							'\\',
							'/'
						}) + '/';
					}
					else
					{
						this.sUserFilesDirectory = base.Server.MapPath(this.UserFilesPath);
					}
				}
				return this.sUserFilesDirectory;
			}
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000028B5 File Offset: 0x000018B5
		public virtual void SetConfig()
		{
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000028B7 File Offset: 0x000018B7
		internal bool CheckIsTypeAllowed(string typeName)
		{
			return Array.IndexOf<string>(this.AllowedTypes, typeName) >= 0;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000028CB File Offset: 0x000018CB
		internal bool CheckIsNonHtmlExtension(string extension)
		{
			return this.HtmlExtensions.Length == 0 || !Util.ArrayContains(this.HtmlExtensions, extension, CaseInsensitiveComparer.DefaultInvariant);
		}

		// Token: 0x04000001 RID: 1
		private const string DEFAULT_USER_FILES_PATH = "/userfiles/";

		// Token: 0x04000002 RID: 2
		private string sUserFilesDirectory;

		// Token: 0x04000003 RID: 3
		public bool Enabled;

		// Token: 0x04000004 RID: 4
		public string UserFilesPath;

		// Token: 0x04000005 RID: 5
		public string UserFilesAbsolutePath;

		// Token: 0x04000006 RID: 6
		public bool ForceSingleExtension;

		// Token: 0x04000007 RID: 7
		public string[] AllowedTypes;

		// Token: 0x04000008 RID: 8
		public string[] HtmlExtensions;

		// Token: 0x04000009 RID: 9
		public TypeConfigList TypeConfig;
	}
}
