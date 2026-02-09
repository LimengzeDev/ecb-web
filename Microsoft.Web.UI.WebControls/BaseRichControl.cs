using System;
using System.Collections.Specialized;
using System.Reflection;
using System.Resources;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x0200000C RID: 12
	public abstract class BaseRichControl : WebControl
	{
		// Token: 0x06000071 RID: 113 RVA: 0x000036FC File Offset: 0x000026FC
		public BaseRichControl()
		{
			this._BrowserLevelChecker = this.CreateLevelChecker();
		}

		// Token: 0x06000072 RID: 114 RVA: 0x0000371C File Offset: 0x0000271C
		protected virtual BrowserLevelChecker CreateLevelChecker()
		{
			return new BrowserLevelChecker("ie", 5, 0.5, true);
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000073 RID: 115 RVA: 0x00003740 File Offset: 0x00002740
		protected virtual RenderPathID RenderPath
		{
			get
			{
				if (this.IsDesignMode)
				{
					return RenderPathID.DesignerPath;
				}
				if (this._BrowserLevelChecker.IsUpLevelBrowser(this.Context))
				{
					return RenderPathID.UpLevelPath;
				}
				return RenderPathID.DownLevelPath;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000074 RID: 116 RVA: 0x00003770 File Offset: 0x00002770
		protected bool IsDesignMode
		{
			get
			{
				return base.Site != null && base.Site.DesignMode;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000075 RID: 117 RVA: 0x00003794 File Offset: 0x00002794
		protected virtual bool IsUpLevelBrowser
		{
			get
			{
				return this.RenderPath == RenderPathID.UpLevelPath;
			}
		}

		// Token: 0x06000076 RID: 118 RVA: 0x000037AC File Offset: 0x000027AC
		protected override void Render(HtmlTextWriter writer)
		{
			switch (this.RenderPath)
			{
			case RenderPathID.DownLevelPath:
				this.RenderDownLevelPath(writer);
				return;
			case RenderPathID.UpLevelPath:
				this.RenderUpLevelPath(writer);
				return;
			case RenderPathID.DesignerPath:
				this.RenderDesignerPath(writer);
				return;
			default:
				base.Render(writer);
				return;
			}
		}

		// Token: 0x06000077 RID: 119 RVA: 0x000037F4 File Offset: 0x000027F4
		protected virtual void RenderUpLevelPath(HtmlTextWriter writer)
		{
			this.RenderContents(writer);
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00003808 File Offset: 0x00002808
		protected virtual void RenderDownLevelPath(HtmlTextWriter writer)
		{
			this.RenderContents(writer);
		}

		// Token: 0x06000079 RID: 121 RVA: 0x0000381C File Offset: 0x0000281C
		protected virtual void RenderDesignerPath(HtmlTextWriter writer)
		{
			this.RenderContents(writer);
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00003830 File Offset: 0x00002830
		protected string AddPathToFilename(string filename)
		{
			return BaseRichControl.AddPathToFilename(this.Context, filename);
		}

		// Token: 0x0600007B RID: 123 RVA: 0x0000384C File Offset: 0x0000284C
		internal static string AddPathToFilename(HttpContext context, string filename)
		{
			return BaseRichControl.FindCommonPath(context) + filename;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00003868 File Offset: 0x00002868
		private static string FindCommonPath(HttpContext context)
		{
			if (context != null)
			{
				NameValueCollection nameValueCollection = (NameValueCollection)context.GetConfig("MicrosoftWebControls");
				if (nameValueCollection != null)
				{
					string text = nameValueCollection["CommonFiles"];
					if (text != null)
					{
						return BaseRichControl.CleanupPath(text);
					}
				}
			}
			Assembly assembly = typeof(BaseRichControl).Assembly;
			Version version = assembly.GetName().Version;
			return string.Concat(new string[]
			{
				"/webctrl_client/",
				version.Major.ToString(),
				"_",
				version.Minor.ToString(),
				"/"
			});
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00003910 File Offset: 0x00002910
		private static string CleanupPath(string path)
		{
			if (path.Length > 0 && path[path.Length - 1] != '/')
			{
				path += "/";
			}
			return path;
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600007E RID: 126 RVA: 0x00003948 File Offset: 0x00002948
		protected static ResourceManager ResourceManager
		{
			get
			{
				if (BaseRichControl._ResourceManager == null)
				{
					Type typeFromHandle = typeof(BaseRichControl);
					BaseRichControl._ResourceManager = new ResourceManager(typeFromHandle.Namespace, typeFromHandle.Module.Assembly);
				}
				return BaseRichControl._ResourceManager;
			}
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00003988 File Offset: 0x00002988
		protected static string GetStringResource(string name)
		{
			return (string)BaseRichControl.ResourceManager.GetObject(name);
		}

		// Token: 0x04000018 RID: 24
		private const string ConfigName = "MicrosoftWebControls";

		// Token: 0x04000019 RID: 25
		private const string DefaultCommonFilesRoot = "/webctrl_client/";

		// Token: 0x0400001A RID: 26
		private const string CommonFilesKey = "CommonFiles";

		// Token: 0x0400001B RID: 27
		private BrowserLevelChecker _BrowserLevelChecker;

		// Token: 0x0400001C RID: 28
		private static ResourceManager _ResourceManager = null;
	}
}
