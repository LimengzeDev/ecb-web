using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace FredCK.FCKeditorV2
{
	// Token: 0x02000008 RID: 8
	[ValidationProperty("Value")]
	[Designer("FredCK.FCKeditorV2.FCKeditorDesigner")]
	[DefaultProperty("Value")]
	[ParseChildren(false)]
	[ToolboxData("<{0}:FCKeditor runat=server></{0}:FCKeditor>")]
	public class FCKeditor : Control, IPostBackDataHandler
	{
		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600001D RID: 29 RVA: 0x00002F8C File Offset: 0x00001F8C
		[Browsable(false)]
		public FCKeditorConfigurations Config
		{
			get
			{
				if (this.ViewState["Config"] == null)
				{
					this.ViewState["Config"] = new FCKeditorConfigurations();
				}
				return (FCKeditorConfigurations)this.ViewState["Config"];
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600001E RID: 30 RVA: 0x00002FCC File Offset: 0x00001FCC
		// (set) Token: 0x0600001F RID: 31 RVA: 0x00002FF9 File Offset: 0x00001FF9
		[DefaultValue("")]
		public string Value
		{
			get
			{
				object obj = this.ViewState["Value"];
				if (obj != null)
				{
					return (string)obj;
				}
				return "";
			}
			set
			{
				this.ViewState["Value"] = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000020 RID: 32 RVA: 0x0000300C File Offset: 0x0000200C
		// (set) Token: 0x06000021 RID: 33 RVA: 0x0000304C File Offset: 0x0000204C
		[DefaultValue("/fckeditor/")]
		public string BasePath
		{
			get
			{
				object obj = this.ViewState["BasePath"];
				if (obj == null)
				{
					obj = ConfigurationSettings.AppSettings["FCKeditor:BasePath"];
				}
				if (obj != null)
				{
					return (string)obj;
				}
				return "/fckeditor/";
			}
			set
			{
				this.ViewState["BasePath"] = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000022 RID: 34 RVA: 0x00003060 File Offset: 0x00002060
		// (set) Token: 0x06000023 RID: 35 RVA: 0x0000308D File Offset: 0x0000208D
		[DefaultValue("Default")]
		public string ToolbarSet
		{
			get
			{
				object obj = this.ViewState["ToolbarSet"];
				if (obj != null)
				{
					return (string)obj;
				}
				return "Default";
			}
			set
			{
				this.ViewState["ToolbarSet"] = value;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000024 RID: 36 RVA: 0x000030A0 File Offset: 0x000020A0
		// (set) Token: 0x06000025 RID: 37 RVA: 0x000030D6 File Offset: 0x000020D6
		[Category("Appearence")]
		[DefaultValue("100%")]
		public Unit Width
		{
			get
			{
				object obj = this.ViewState["Width"];
				if (obj != null)
				{
					return (Unit)obj;
				}
				return Unit.Percentage(100.0);
			}
			set
			{
				this.ViewState["Width"] = value;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000026 RID: 38 RVA: 0x000030F0 File Offset: 0x000020F0
		// (set) Token: 0x06000027 RID: 39 RVA: 0x00003122 File Offset: 0x00002122
		[Category("Appearence")]
		[DefaultValue("200px")]
		public Unit Height
		{
			get
			{
				object obj = this.ViewState["Height"];
				if (obj != null)
				{
					return (Unit)obj;
				}
				return Unit.Pixel(200);
			}
			set
			{
				this.ViewState["Height"] = value;
			}
		}

		// Token: 0x1700000A RID: 10
		// (set) Token: 0x06000028 RID: 40 RVA: 0x0000313A File Offset: 0x0000213A
		[Category("Configurations")]
		public string CustomConfigurationsPath
		{
			set
			{
				this.Config["CustomConfigurationsPath"] = value;
			}
		}

		// Token: 0x1700000B RID: 11
		// (set) Token: 0x06000029 RID: 41 RVA: 0x0000314D File Offset: 0x0000214D
		[Category("Configurations")]
		public string EditorAreaCSS
		{
			set
			{
				this.Config["EditorAreaCSS"] = value;
			}
		}

		// Token: 0x1700000C RID: 12
		// (set) Token: 0x0600002A RID: 42 RVA: 0x00003160 File Offset: 0x00002160
		[Category("Configurations")]
		public string BaseHref
		{
			set
			{
				this.Config["BaseHref"] = value;
			}
		}

		// Token: 0x1700000D RID: 13
		// (set) Token: 0x0600002B RID: 43 RVA: 0x00003173 File Offset: 0x00002173
		[Category("Configurations")]
		public string SkinPath
		{
			set
			{
				this.Config["SkinPath"] = value;
			}
		}

		// Token: 0x1700000E RID: 14
		// (set) Token: 0x0600002C RID: 44 RVA: 0x00003186 File Offset: 0x00002186
		[Category("Configurations")]
		public string PluginsPath
		{
			set
			{
				this.Config["PluginsPath"] = value;
			}
		}

		// Token: 0x1700000F RID: 15
		// (set) Token: 0x0600002D RID: 45 RVA: 0x00003199 File Offset: 0x00002199
		[Category("Configurations")]
		public bool FullPage
		{
			set
			{
				this.Config["FullPage"] = (value ? "true" : "false");
			}
		}

		// Token: 0x17000010 RID: 16
		// (set) Token: 0x0600002E RID: 46 RVA: 0x000031BA File Offset: 0x000021BA
		[Category("Configurations")]
		public bool Debug
		{
			set
			{
				this.Config["Debug"] = (value ? "true" : "false");
			}
		}

		// Token: 0x17000011 RID: 17
		// (set) Token: 0x0600002F RID: 47 RVA: 0x000031DB File Offset: 0x000021DB
		[Category("Configurations")]
		public bool AutoDetectLanguage
		{
			set
			{
				this.Config["AutoDetectLanguage"] = (value ? "true" : "false");
			}
		}

		// Token: 0x17000012 RID: 18
		// (set) Token: 0x06000030 RID: 48 RVA: 0x000031FC File Offset: 0x000021FC
		[Category("Configurations")]
		public string DefaultLanguage
		{
			set
			{
				this.Config["DefaultLanguage"] = value;
			}
		}

		// Token: 0x17000013 RID: 19
		// (set) Token: 0x06000031 RID: 49 RVA: 0x0000320F File Offset: 0x0000220F
		[Category("Configurations")]
		public LanguageDirection ContentLangDirection
		{
			set
			{
				this.Config["ContentLangDirection"] = ((value == LanguageDirection.LeftToRight) ? "ltr" : "rtl");
			}
		}

		// Token: 0x17000014 RID: 20
		// (set) Token: 0x06000032 RID: 50 RVA: 0x00003230 File Offset: 0x00002230
		[Category("Configurations")]
		public bool EnableXHTML
		{
			set
			{
				this.Config["EnableXHTML"] = (value ? "true" : "false");
			}
		}

		// Token: 0x17000015 RID: 21
		// (set) Token: 0x06000033 RID: 51 RVA: 0x00003251 File Offset: 0x00002251
		[Category("Configurations")]
		public bool EnableSourceXHTML
		{
			set
			{
				this.Config["EnableSourceXHTML"] = (value ? "true" : "false");
			}
		}

		// Token: 0x17000016 RID: 22
		// (set) Token: 0x06000034 RID: 52 RVA: 0x00003272 File Offset: 0x00002272
		[Category("Configurations")]
		public bool FillEmptyBlocks
		{
			set
			{
				this.Config["FillEmptyBlocks"] = (value ? "true" : "false");
			}
		}

		// Token: 0x17000017 RID: 23
		// (set) Token: 0x06000035 RID: 53 RVA: 0x00003293 File Offset: 0x00002293
		[Category("Configurations")]
		public bool FormatSource
		{
			set
			{
				this.Config["FormatSource"] = (value ? "true" : "false");
			}
		}

		// Token: 0x17000018 RID: 24
		// (set) Token: 0x06000036 RID: 54 RVA: 0x000032B4 File Offset: 0x000022B4
		[Category("Configurations")]
		public bool FormatOutput
		{
			set
			{
				this.Config["FormatOutput"] = (value ? "true" : "false");
			}
		}

		// Token: 0x17000019 RID: 25
		// (set) Token: 0x06000037 RID: 55 RVA: 0x000032D5 File Offset: 0x000022D5
		[Category("Configurations")]
		public string FormatIndentator
		{
			set
			{
				this.Config["FormatIndentator"] = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (set) Token: 0x06000038 RID: 56 RVA: 0x000032E8 File Offset: 0x000022E8
		[Category("Configurations")]
		public bool GeckoUseSPAN
		{
			set
			{
				this.Config["GeckoUseSPAN"] = (value ? "true" : "false");
			}
		}

		// Token: 0x1700001B RID: 27
		// (set) Token: 0x06000039 RID: 57 RVA: 0x00003309 File Offset: 0x00002309
		[Category("Configurations")]
		public bool StartupFocus
		{
			set
			{
				this.Config["StartupFocus"] = (value ? "true" : "false");
			}
		}

		// Token: 0x1700001C RID: 28
		// (set) Token: 0x0600003A RID: 58 RVA: 0x0000332A File Offset: 0x0000232A
		[Category("Configurations")]
		public bool ForcePasteAsPlainText
		{
			set
			{
				this.Config["ForcePasteAsPlainText"] = (value ? "true" : "false");
			}
		}

		// Token: 0x1700001D RID: 29
		// (set) Token: 0x0600003B RID: 59 RVA: 0x0000334B File Offset: 0x0000234B
		[Category("Configurations")]
		public bool ForceSimpleAmpersand
		{
			set
			{
				this.Config["ForceSimpleAmpersand"] = (value ? "true" : "false");
			}
		}

		// Token: 0x1700001E RID: 30
		// (set) Token: 0x0600003C RID: 60 RVA: 0x0000336C File Offset: 0x0000236C
		[Category("Configurations")]
		public int TabSpaces
		{
			set
			{
				this.Config["TabSpaces"] = value.ToString(CultureInfo.InvariantCulture);
			}
		}

		// Token: 0x1700001F RID: 31
		// (set) Token: 0x0600003D RID: 61 RVA: 0x0000338A File Offset: 0x0000238A
		[Category("Configurations")]
		public bool UseBROnCarriageReturn
		{
			set
			{
				this.Config["UseBROnCarriageReturn"] = (value ? "true" : "false");
			}
		}

		// Token: 0x17000020 RID: 32
		// (set) Token: 0x0600003E RID: 62 RVA: 0x000033AB File Offset: 0x000023AB
		[Category("Configurations")]
		public bool ToolbarStartExpanded
		{
			set
			{
				this.Config["ToolbarStartExpanded"] = (value ? "true" : "false");
			}
		}

		// Token: 0x17000021 RID: 33
		// (set) Token: 0x0600003F RID: 63 RVA: 0x000033CC File Offset: 0x000023CC
		[Category("Configurations")]
		public bool ToolbarCanCollapse
		{
			set
			{
				this.Config["ToolbarCanCollapse"] = (value ? "true" : "false");
			}
		}

		// Token: 0x17000022 RID: 34
		// (set) Token: 0x06000040 RID: 64 RVA: 0x000033ED File Offset: 0x000023ED
		[Category("Configurations")]
		public string FontColors
		{
			set
			{
				this.Config["FontColors"] = value;
			}
		}

		// Token: 0x17000023 RID: 35
		// (set) Token: 0x06000041 RID: 65 RVA: 0x00003400 File Offset: 0x00002400
		[Category("Configurations")]
		public string FontNames
		{
			set
			{
				this.Config["FontNames"] = value;
			}
		}

		// Token: 0x17000024 RID: 36
		// (set) Token: 0x06000042 RID: 66 RVA: 0x00003413 File Offset: 0x00002413
		[Category("Configurations")]
		public string FontSizes
		{
			set
			{
				this.Config["FontSizes"] = value;
			}
		}

		// Token: 0x17000025 RID: 37
		// (set) Token: 0x06000043 RID: 67 RVA: 0x00003426 File Offset: 0x00002426
		[Category("Configurations")]
		public string FontFormats
		{
			set
			{
				this.Config["FontFormats"] = value;
			}
		}

		// Token: 0x17000026 RID: 38
		// (set) Token: 0x06000044 RID: 68 RVA: 0x00003439 File Offset: 0x00002439
		[Category("Configurations")]
		public string StylesXmlPath
		{
			set
			{
				this.Config["StylesXmlPath"] = value;
			}
		}

		// Token: 0x17000027 RID: 39
		// (set) Token: 0x06000045 RID: 69 RVA: 0x0000344C File Offset: 0x0000244C
		[Category("Configurations")]
		public string LinkBrowserURL
		{
			set
			{
				this.Config["LinkBrowserURL"] = value;
			}
		}

		// Token: 0x17000028 RID: 40
		// (set) Token: 0x06000046 RID: 70 RVA: 0x0000345F File Offset: 0x0000245F
		[Category("Configurations")]
		public string ImageBrowserURL
		{
			set
			{
				this.Config["ImageBrowserURL"] = value;
			}
		}

		// Token: 0x17000029 RID: 41
		// (set) Token: 0x06000047 RID: 71 RVA: 0x00003472 File Offset: 0x00002472
		[Category("Configurations")]
		public bool HtmlEncodeOutput
		{
			set
			{
				this.Config["HtmlEncodeOutput"] = (value ? "true" : "false");
			}
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00003494 File Offset: 0x00002494
		public string CreateHtml()
		{
			StringWriter stringWriter = new StringWriter();
			HtmlTextWriter writer = new HtmlTextWriter(stringWriter);
			this.Render(writer);
			return stringWriter.ToString();
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000034BC File Offset: 0x000024BC
		protected override void Render(HtmlTextWriter writer)
		{
			writer.Write("<div>");
			if (this._IsCompatible)
			{
				string text = this.BasePath;
				if (text.StartsWith("~"))
				{
					text = base.ResolveUrl(text);
				}
				string text2 = (HttpContext.Current.Request.QueryString["fcksource"] == "true") ? "fckeditor.original.html" : "fckeditor.html";
				string text3 = text;
				text = string.Concat(new string[]
				{
					text3,
					"editor/",
					text2,
					"?InstanceName=",
					this.ClientID
				});
				if (this.ToolbarSet.Length > 0)
				{
					text = text + "&amp;Toolbar=" + this.ToolbarSet;
				}
				writer.Write("<input type=\"hidden\" id=\"{0}\" name=\"{1}\" value=\"{2}\" />", this.ClientID, this.UniqueID, HttpUtility.HtmlEncode(this.Value));
				writer.Write("<input type=\"hidden\" id=\"{0}___Config\" value=\"{1}\" />", this.ClientID, this.Config.GetHiddenFieldString());
				writer.Write("<iframe id=\"{0}___Frame\" src=\"{1}\" width=\"{2}\" height=\"{3}\" frameborder=\"no\" scrolling=\"no\"></iframe>", new object[]
				{
					this.ClientID,
					text,
					this.Width,
					this.Height
				});
			}
			else
			{
				writer.Write("<textarea name=\"{0}\" rows=\"4\" cols=\"40\" style=\"width: {1}; height: {2}\" wrap=\"virtual\">{3}</textarea>", new object[]
				{
					this.UniqueID,
					this.Width,
					this.Height,
					HttpUtility.HtmlEncode(this.Value)
				});
			}
			writer.Write("</div>");
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00003658 File Offset: 0x00002658
		protected override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			this._IsCompatible = this.CheckBrowserCompatibility();
			if (!this._IsCompatible)
			{
				return;
			}
			object obj = null;
			for (Control parent = this.Parent; parent != null; parent = parent.Parent)
			{
				foreach (object obj2 in parent.Controls)
				{
					if (obj2.GetType().FullName == "System.Web.UI.ScriptManager")
					{
						obj = obj2;
						break;
					}
				}
				if (obj != null)
				{
					break;
				}
			}
			if (obj != null)
			{
				try
				{
					bool flag = (bool)obj.GetType().GetProperty("SupportsPartialRendering").GetValue(obj, null);
					if (flag)
					{
						string text = "(function()\n{\n\tvar editor = FCKeditorAPI.GetInstance('" + this.ClientID + "');\n\tif (editor)\n\t\teditor.UpdateLinkedField();\n})();\n";
						obj.GetType().GetMethod("RegisterOnSubmitStatement", new Type[]
						{
							typeof(Control),
							typeof(Type),
							typeof(string),
							typeof(string)
						}).Invoke(obj, new object[]
						{
							this,
							base.GetType(),
							"FCKeditorAjaxOnSubmit_" + this.ClientID,
							text
						});
						this.Config["PreventSubmitHandler"] = "true";
					}
				}
				catch
				{
				}
			}
		}

		// Token: 0x0600004B RID: 75 RVA: 0x000037F0 File Offset: 0x000027F0
		public bool CheckBrowserCompatibility()
		{
			return FCKeditor.IsCompatibleBrowser();
		}

		// Token: 0x0600004C RID: 76 RVA: 0x000037F7 File Offset: 0x000027F7
		public static bool IsCompatibleBrowser()
		{
			return FCKeditor.IsCompatibleBrowser(HttpContext.Current.Request);
		}

		// Token: 0x0600004D RID: 77 RVA: 0x00003808 File Offset: 0x00002808
		public static bool IsCompatibleBrowser(HttpRequest request)
		{
			HttpBrowserCapabilities browser = request.Browser;
			if (browser.Browser == "IE" && (browser.MajorVersion >= 6 || (browser.MajorVersion == 5 && browser.MinorVersion >= 0.5)) && browser.Win32)
			{
				return true;
			}
			string userAgent = request.UserAgent;
			if (userAgent.IndexOf("Gecko/") >= 0)
			{
				Match match = Regex.Match(request.UserAgent, "(?<=Gecko/)\\d{8}");
				return match.Success && int.Parse(match.Value, CultureInfo.InvariantCulture) >= 20030210;
			}
			if (userAgent.IndexOf("Opera/") >= 0)
			{
				Match match2 = Regex.Match(request.UserAgent, "(?<=Opera/)[\\d\\.]+");
				return match2.Success && (double)float.Parse(match2.Value, CultureInfo.InvariantCulture) >= 9.5;
			}
			if (userAgent.IndexOf("AppleWebKit/") >= 0)
			{
				Match match3 = Regex.Match(request.UserAgent, "(?<=AppleWebKit/)\\d+");
				return match3.Success && int.Parse(match3.Value, CultureInfo.InvariantCulture) >= 522;
			}
			return false;
		}

		// Token: 0x0600004E RID: 78 RVA: 0x00003938 File Offset: 0x00002938
		public bool LoadPostData(string postDataKey, NameValueCollection postCollection)
		{
			string text = postCollection[postDataKey];
			if (this.Config["HtmlEncodeOutput"] != "false")
			{
				text = text.Replace("&lt;", "<");
				text = text.Replace("&gt;", ">");
				text = text.Replace("&amp;", "&");
			}
			if (text != this.Value)
			{
				this.Value = text;
				return true;
			}
			return false;
		}

		// Token: 0x0600004F RID: 79 RVA: 0x000039B4 File Offset: 0x000029B4
		public void RaisePostDataChangedEvent()
		{
		}

		// Token: 0x04000011 RID: 17
		private bool _IsCompatible;
	}
}
