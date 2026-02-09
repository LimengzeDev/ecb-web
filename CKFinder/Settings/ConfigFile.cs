using System;
using System.Collections;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using CKFinder.Connector;

namespace CKFinder.Settings
{
	// Token: 0x02000009 RID: 9
	public class ConfigFile : UserControl
	{
		// Token: 0x0600003A RID: 58 RVA: 0x000033B0 File Offset: 0x000023B0
		public ConfigFile()
		{
			this._Thumbnails = new Thumbnails();
			this._Images = new Images();
			this._AccessControl = new AccessControlManager();
			this._ResourceType = new ResourceTypeManager();
			this.HideFolders = new string[0];
			this.HideFiles = new string[0];
			this.LicenseName = "";
			this.LicenseKey = "";
			this.BaseUrl = "/ckfinder/userfiles/";
			this.BaseDir = "";
			this.ForceSingleExtension = true;
			this.CheckSizeAfterScaling = true;
			this.DefaultResourceTypes = "";
			this.HtmlExtensions = new string[0];
			this.Plugins = new string[0];
			this.PluginSettings = new Hashtable();
			this.RoleSessionVar = "";
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x0600003B RID: 59 RVA: 0x00003480 File Offset: 0x00002480
		internal static ConfigFile Current
		{
			get
			{
				if (ConfigFile._Current == null)
				{
					Connector connector = HttpContext.Current.Handler as Connector;
					if (connector == null)
					{
						ConfigFile._Current = new ConfigFile();
					}
					else
					{
						ConfigFile._Current = connector.ConfigFile;
					}
				}
				return ConfigFile._Current;
			}
		}

		// Token: 0x0600003C RID: 60 RVA: 0x000034DA File Offset: 0x000024DA
		internal void SetCurrent()
		{
			ConfigFile._Current = this;
		}

		// Token: 0x0600003D RID: 61 RVA: 0x000034E3 File Offset: 0x000024E3
		public virtual void SetConfig()
		{
		}

		// Token: 0x0600003E RID: 62 RVA: 0x000034E8 File Offset: 0x000024E8
		public virtual bool CheckAuthentication()
		{
			return false;
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x0600003F RID: 63 RVA: 0x000034FC File Offset: 0x000024FC
		public Thumbnails Thumbnails
		{
			get
			{
				return this._Thumbnails;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000040 RID: 64 RVA: 0x00003514 File Offset: 0x00002514
		public Images Images
		{
			get
			{
				return this._Images;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000041 RID: 65 RVA: 0x0000352C File Offset: 0x0000252C
		public AccessControlManager AccessControl
		{
			get
			{
				return this._AccessControl;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00003544 File Offset: 0x00002544
		public ResourceTypeManager ResourceType
		{
			get
			{
				return this._ResourceType;
			}
		}

		// Token: 0x06000043 RID: 67 RVA: 0x0000355C File Offset: 0x0000255C
		private static Regex BuildHideRegex(string[] entries)
		{
			string text = string.Join("<PIP>", entries);
			text = text.Replace("*", "<AST>").Replace("?", "<QMK>");
			text = Regex.Escape(text);
			text = text.Replace("<AST>", ".*").Replace("<QMK>", ".").Replace("<PIP>", "|");
			text = "^(?:" + text + ")$";
			return new Regex(text, RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.Singleline);
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000044 RID: 68 RVA: 0x000035EC File Offset: 0x000025EC
		// (set) Token: 0x06000045 RID: 69 RVA: 0x00003604 File Offset: 0x00002604
		public string[] HideFolders
		{
			get
			{
				return this._HideFolders;
			}
			set
			{
				this._HideFolders = value;
				this.HideFoldersRegex = ConfigFile.BuildHideRegex(value);
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000046 RID: 70 RVA: 0x0000361C File Offset: 0x0000261C
		// (set) Token: 0x06000047 RID: 71 RVA: 0x00003634 File Offset: 0x00002634
		public string[] HideFiles
		{
			get
			{
				return this._HideFiles;
			}
			set
			{
				this._HideFiles = value;
				this.HideFilesRegex = ConfigFile.BuildHideRegex(value);
			}
		}

		// Token: 0x04000030 RID: 48
		public string LicenseName;

		// Token: 0x04000031 RID: 49
		public string LicenseKey;

		// Token: 0x04000032 RID: 50
		public string BaseUrl;

		// Token: 0x04000033 RID: 51
		public string BaseDir;

		// Token: 0x04000034 RID: 52
		public bool SecureImageUploads;

		// Token: 0x04000035 RID: 53
		public bool ForceSingleExtension;

		// Token: 0x04000036 RID: 54
		public bool CheckSizeAfterScaling;

		// Token: 0x04000037 RID: 55
		public string[] HtmlExtensions;

		// Token: 0x04000038 RID: 56
		public string[] Plugins;

		// Token: 0x04000039 RID: 57
		public Hashtable PluginSettings;

		// Token: 0x0400003A RID: 58
		public string DefaultResourceTypes;

		// Token: 0x0400003B RID: 59
		private Thumbnails _Thumbnails;

		// Token: 0x0400003C RID: 60
		private Images _Images;

		// Token: 0x0400003D RID: 61
		private AccessControlManager _AccessControl;

		// Token: 0x0400003E RID: 62
		private ResourceTypeManager _ResourceType;

		// Token: 0x0400003F RID: 63
		private string[] _HideFolders;

		// Token: 0x04000040 RID: 64
		private string[] _HideFiles;

		// Token: 0x04000041 RID: 65
		internal Regex HideFoldersRegex;

		// Token: 0x04000042 RID: 66
		internal Regex HideFilesRegex;

		// Token: 0x04000043 RID: 67
		public string RoleSessionVar;

		// Token: 0x04000044 RID: 68
		private static ConfigFile _Current;
	}
}
