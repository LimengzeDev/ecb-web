using System;
using System.ComponentModel;
using System.Configuration;
using System.Reflection;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CKFinder
{
	// Token: 0x02000007 RID: 7
	[ToolboxData("<{0}:FileBrowser runat=server></{0}:FileBrowser>")]
	[Designer(typeof(FileBrowserDesigner))]
	public class FileBrowser : Control
	{
		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000016 RID: 22 RVA: 0x00002818 File Offset: 0x00001818
		// (set) Token: 0x06000017 RID: 23 RVA: 0x00002866 File Offset: 0x00001866
		[DefaultValue("/ckfinder/")]
		public string BasePath
		{
			get
			{
				object obj = this.ViewState["BasePath"];
				if (obj == null)
				{
					obj = ConfigurationSettings.AppSettings["CKFinder:BasePath"];
				}
				return (obj == null) ? "/ckfinder/" : ((string)obj);
			}
			set
			{
				this.ViewState["BasePath"] = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000018 RID: 24 RVA: 0x0000287C File Offset: 0x0000187C
		// (set) Token: 0x06000019 RID: 25 RVA: 0x000028B8 File Offset: 0x000018B8
		[DefaultValue("100%")]
		[Category("Appearence")]
		public Unit Width
		{
			get
			{
				object obj = this.ViewState["Width"];
				return (obj == null) ? Unit.Percentage(100.0) : ((Unit)obj);
			}
			set
			{
				this.ViewState["Width"] = value;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600001A RID: 26 RVA: 0x000028D4 File Offset: 0x000018D4
		// (set) Token: 0x0600001B RID: 27 RVA: 0x0000290C File Offset: 0x0000190C
		[Category("Appearence")]
		[DefaultValue("400px")]
		public Unit Height
		{
			get
			{
				object obj = this.ViewState["Height"];
				return (obj == null) ? Unit.Pixel(400) : ((Unit)obj);
			}
			set
			{
				this.ViewState["Height"] = value;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600001C RID: 28 RVA: 0x00002928 File Offset: 0x00001928
		// (set) Token: 0x0600001D RID: 29 RVA: 0x0000294F File Offset: 0x0000194F
		public string SelectFunction
		{
			get
			{
				return this.ViewState["SelectFunction"] as string;
			}
			set
			{
				this.ViewState["SelectFunction"] = value;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00002964 File Offset: 0x00001964
		// (set) Token: 0x0600001F RID: 31 RVA: 0x0000298B File Offset: 0x0000198B
		public string SelectThumbnailFunction
		{
			get
			{
				return this.ViewState["SelectThumbnailFunction"] as string;
			}
			set
			{
				this.ViewState["SelectThumbnailFunction"] = value;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000020 RID: 32 RVA: 0x000029A0 File Offset: 0x000019A0
		// (set) Token: 0x06000021 RID: 33 RVA: 0x000029DC File Offset: 0x000019DC
		public bool DisableThumbnailSelection
		{
			get
			{
				return this.ViewState["DisableThumbnailSelection"] != null && (bool)this.ViewState["DisableThumbnailSelection"];
			}
			set
			{
				this.ViewState["DisableThumbnailSelection"] = value;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000022 RID: 34 RVA: 0x000029F8 File Offset: 0x000019F8
		// (set) Token: 0x06000023 RID: 35 RVA: 0x00002A1F File Offset: 0x00001A1F
		public string ClassName
		{
			get
			{
				return this.ViewState["ClassName"] as string;
			}
			set
			{
				this.ViewState["ClassName"] = value;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000024 RID: 36 RVA: 0x00002A34 File Offset: 0x00001A34
		// (set) Token: 0x06000025 RID: 37 RVA: 0x00002A5B File Offset: 0x00001A5B
		public string StartupPath
		{
			get
			{
				return this.ViewState["StartupPath"] as string;
			}
			set
			{
				this.ViewState["StartupPath"] = value;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000026 RID: 38 RVA: 0x00002A70 File Offset: 0x00001A70
		// (set) Token: 0x06000027 RID: 39 RVA: 0x00002A97 File Offset: 0x00001A97
		public string ResourceType
		{
			get
			{
				return this.ViewState["ResourceType"] as string;
			}
			set
			{
				this.ViewState["ResourceType"] = value;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000028 RID: 40 RVA: 0x00002AAC File Offset: 0x00001AAC
		// (set) Token: 0x06000029 RID: 41 RVA: 0x00002AE8 File Offset: 0x00001AE8
		public bool RememberLastFolder
		{
			get
			{
				return this.ViewState["RememberLastFolder"] == null || (bool)this.ViewState["RememberLastFolder"];
			}
			set
			{
				this.ViewState["RememberLastFolder"] = value;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600002A RID: 42 RVA: 0x00002B04 File Offset: 0x00001B04
		// (set) Token: 0x0600002B RID: 43 RVA: 0x00002B40 File Offset: 0x00001B40
		public bool StartupFolderExpanded
		{
			get
			{
				return this.ViewState["StartupFolderExpanded"] != null && (bool)this.ViewState["StartupFolderExpanded"];
			}
			set
			{
				this.ViewState["StartupFolderExpanded"] = value;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00002B5C File Offset: 0x00001B5C
		// (set) Token: 0x0600002D RID: 45 RVA: 0x00002B83 File Offset: 0x00001B83
		public string CKFinderId
		{
			get
			{
				return this.ViewState["CKFinderId"] as string;
			}
			set
			{
				this.ViewState["CKFinderId"] = value;
			}
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002B98 File Offset: 0x00001B98
		public string CreateHtml()
		{
			string text = this.ClassName;
			string text2 = this.CKFinderId;
			if (text != null && text.Length > 0)
			{
				text = " class=\"" + text + "\"";
			}
			if (text2 != null && text2.Length > 0)
			{
				text2 = " id=\"" + text2 + "\"";
			}
			return string.Concat(new object[]
			{
				"<iframe src=\"",
				this.BuildUrl(),
				"\" width=\"",
				this.Width,
				"\" height=\"",
				this.Height,
				"\"",
				text,
				text2,
				" frameborder=\"0\" scrolling=\"no\"></iframe>"
			});
		}

		// Token: 0x0600002F RID: 47 RVA: 0x00002C78 File Offset: 0x00001C78
		private string BuildCKFinderDirUrl()
		{
			string text = this.BasePath;
			if (text == null || text.Length == 0)
			{
				text = "/ckfinder/";
			}
			if (!text.EndsWith("/"))
			{
				text += "/";
			}
			return text;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x00002CCC File Offset: 0x00001CCC
		private string BuildUrl()
		{
			string str = this.BuildCKFinderDirUrl();
			string text = "";
			str += "ckfinder.html";
			if (this.SelectFunction != null && this.SelectFunction.Length > 0)
			{
				text = text + "?action=js&amp;func=" + this.SelectFunction;
			}
			if (!this.DisableThumbnailSelection)
			{
				if (this.SelectThumbnailFunction != null && this.SelectThumbnailFunction.Length > 0)
				{
					text += ((text.Length > 0) ? "&amp;" : "?");
					text = text + "thumbFunc=" + this.SelectThumbnailFunction;
				}
				else if (this.SelectFunction != null && this.SelectFunction.Length > 0)
				{
					text = text + "&amp;thumbFunc=" + this.SelectFunction;
				}
			}
			else
			{
				text += ((text.Length > 0) ? "&amp;" : "?");
				text += "dts=1";
			}
			if (this.StartupPath != null && this.StartupPath.Length > 0)
			{
				text += ((text.Length > 0) ? "&amp;" : "?");
				text = text + "start=" + HttpContext.Current.Server.UrlPathEncode(this.StartupPath + (this.StartupFolderExpanded ? ":1" : ":0"));
			}
			if (this.ResourceType != null && this.ResourceType.Length > 0)
			{
				text += ((text.Length > 0) ? "&amp;" : "?");
				text = text + "type=" + HttpContext.Current.Server.UrlPathEncode(this.ResourceType);
			}
			if (!this.RememberLastFolder)
			{
				text += ((text.Length > 0) ? "&amp;" : "?");
				text += "rlf=0";
			}
			if (this.CKFinderId != null && this.CKFinderId.Length > 0)
			{
				text += ((text.Length > 0) ? "&amp;" : "?");
				text = text + "id=" + HttpContext.Current.Server.UrlPathEncode(this.CKFinderId);
			}
			return str + text;
		}

		// Token: 0x06000031 RID: 49 RVA: 0x00002F59 File Offset: 0x00001F59
		protected override void Render(HtmlTextWriter writer)
		{
			writer.Write(this.CreateHtml());
		}

		// Token: 0x06000032 RID: 50 RVA: 0x00002F6C File Offset: 0x00001F6C
		public void SetupFCKeditor(object fckeditorInstance)
		{
			string basePath = this.BasePath;
			if (!this.BasePath.StartsWith("/"))
			{
				string absolutePath = HttpContext.Current.Request.Url.AbsolutePath;
				this.BasePath = absolutePath.Substring(0, absolutePath.LastIndexOf("/") + 1) + this.BasePath;
			}
			string text = this.BuildCKFinderDirUrl() + "core/connector/aspx/connector.aspx?command=QuickUpload";
			string text2 = this.BuildUrl();
			string str = (text2.IndexOf("?") == -1) ? "?" : "&amp;";
			try
			{
				PropertyInfo property = fckeditorInstance.GetType().GetProperty("Config");
				object value = property.GetValue(fckeditorInstance, null);
				PropertyInfo property2 = value.GetType().GetProperty(((DefaultMemberAttribute)value.GetType().GetCustomAttributes(typeof(DefaultMemberAttribute), true)[0]).MemberName);
				property2.SetValue(value, text2, new object[]
				{
					"LinkBrowserURL"
				});
				property2.SetValue(value, text2 + str + "type=Images", new object[]
				{
					"ImageBrowserURL"
				});
				property2.SetValue(value, text2 + str + "type=Flash", new object[]
				{
					"FlashBrowserURL"
				});
				property2.SetValue(value, text, new object[]
				{
					"LinkUploadURL"
				});
				property2.SetValue(value, text + "&type=Images", new object[]
				{
					"ImageUploadURL"
				});
				property2.SetValue(value, text + "&type=Flash", new object[]
				{
					"FlashUploadURL"
				});
			}
			catch
			{
				throw new ApplicationException("SetupFCKeditor expects an FCKeditor instance object.");
			}
		}

		// Token: 0x0400002F RID: 47
		private const string CKFINDER_DEFAULT_BASEPATH = "/ckfinder/";
	}
}
