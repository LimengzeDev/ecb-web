using System;
using System.Configuration;
using System.Globalization;
using System.Web.Util;
using System.Xml;

namespace System.Web.Configuration
{
	// Token: 0x020006CF RID: 1743
	public sealed class CustomErrorsSection : ConfigurationSection
	{
		// Token: 0x060053F9 RID: 21497 RVA: 0x00126A04 File Offset: 0x00124C04
		static CustomErrorsSection()
		{
			CustomErrorsSection._properties = new ConfigurationPropertyCollection();
			CustomErrorsSection._properties.Add(CustomErrorsSection._propAllowNestedErrors);
			CustomErrorsSection._properties.Add(CustomErrorsSection._propDefaultRedirect);
			CustomErrorsSection._properties.Add(CustomErrorsSection._propRedirectMode);
			CustomErrorsSection._properties.Add(CustomErrorsSection._propMode);
			CustomErrorsSection._properties.Add(CustomErrorsSection._propErrors);
		}

		// Token: 0x170017EE RID: 6126
		// (get) Token: 0x060053FB RID: 21499 RVA: 0x00126AFE File Offset: 0x00124CFE
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return CustomErrorsSection._properties;
			}
		}

		// Token: 0x170017EF RID: 6127
		// (get) Token: 0x060053FC RID: 21500 RVA: 0x00126B05 File Offset: 0x00124D05
		// (set) Token: 0x060053FD RID: 21501 RVA: 0x00126B17 File Offset: 0x00124D17
		[ConfigurationProperty("allowNestedErrors", DefaultValue = false)]
		public bool AllowNestedErrors
		{
			get
			{
				return (bool)base[CustomErrorsSection._propAllowNestedErrors];
			}
			set
			{
				base[CustomErrorsSection._propAllowNestedErrors] = value;
			}
		}

		// Token: 0x170017F0 RID: 6128
		// (get) Token: 0x060053FE RID: 21502 RVA: 0x00126B2A File Offset: 0x00124D2A
		// (set) Token: 0x060053FF RID: 21503 RVA: 0x00126B3C File Offset: 0x00124D3C
		[ConfigurationProperty("defaultRedirect")]
		public string DefaultRedirect
		{
			get
			{
				return (string)base[CustomErrorsSection._propDefaultRedirect];
			}
			set
			{
				base[CustomErrorsSection._propDefaultRedirect] = value;
			}
		}

		// Token: 0x170017F1 RID: 6129
		// (get) Token: 0x06005400 RID: 21504 RVA: 0x00126B4A File Offset: 0x00124D4A
		// (set) Token: 0x06005401 RID: 21505 RVA: 0x00126B5C File Offset: 0x00124D5C
		[ConfigurationProperty("redirectMode", DefaultValue = CustomErrorsRedirectMode.ResponseRedirect)]
		public CustomErrorsRedirectMode RedirectMode
		{
			get
			{
				return (CustomErrorsRedirectMode)base[CustomErrorsSection._propRedirectMode];
			}
			set
			{
				base[CustomErrorsSection._propRedirectMode] = value;
			}
		}

		// Token: 0x170017F2 RID: 6130
		// (get) Token: 0x06005402 RID: 21506 RVA: 0x00126B6F File Offset: 0x00124D6F
		// (set) Token: 0x06005403 RID: 21507 RVA: 0x00126B81 File Offset: 0x00124D81
		[ConfigurationProperty("mode", DefaultValue = CustomErrorsMode.RemoteOnly)]
		public CustomErrorsMode Mode
		{
			get
			{
				return (CustomErrorsMode)base[CustomErrorsSection._propMode];
			}
			set
			{
				base[CustomErrorsSection._propMode] = value;
			}
		}

		// Token: 0x170017F3 RID: 6131
		// (get) Token: 0x06005404 RID: 21508 RVA: 0x00126B94 File Offset: 0x00124D94
		[ConfigurationProperty("", IsDefaultCollection = true)]
		public CustomErrorCollection Errors
		{
			get
			{
				return (CustomErrorCollection)base[CustomErrorsSection._propErrors];
			}
		}

		// Token: 0x170017F4 RID: 6132
		// (get) Token: 0x06005405 RID: 21509 RVA: 0x00126BA6 File Offset: 0x00124DA6
		internal string DefaultAbsolutePath
		{
			get
			{
				if (this._DefaultAbsolutePath == null)
				{
					this._DefaultAbsolutePath = CustomErrorsSection.GetAbsoluteRedirect(this.DefaultRedirect, this.basepath);
				}
				return this._DefaultAbsolutePath;
			}
		}

		// Token: 0x06005406 RID: 21510 RVA: 0x00126BD0 File Offset: 0x00124DD0
		internal string GetRedirectString(int code)
		{
			string text = null;
			if (this.Errors != null)
			{
				CustomError customError = this.Errors[code.ToString(CultureInfo.InvariantCulture)];
				if (customError != null)
				{
					text = CustomErrorsSection.GetAbsoluteRedirect(customError.Redirect, this.basepath);
				}
			}
			if (text == null)
			{
				text = this.DefaultAbsolutePath;
			}
			return text;
		}

		// Token: 0x06005407 RID: 21511 RVA: 0x00126C20 File Offset: 0x00124E20
		protected override void Reset(ConfigurationElement parentElement)
		{
			base.Reset(parentElement);
			CustomErrorsSection customErrorsSection = parentElement as CustomErrorsSection;
			if (customErrorsSection != null)
			{
				this.basepath = customErrorsSection.basepath;
			}
		}

		// Token: 0x06005408 RID: 21512 RVA: 0x00126C4C File Offset: 0x00124E4C
		protected override void DeserializeSection(XmlReader reader)
		{
			base.DeserializeSection(reader);
			WebContext webContext = base.EvaluationContext.HostingContext as WebContext;
			if (webContext != null)
			{
				this.basepath = UrlPath.AppendSlashToPathIfNeeded(webContext.Path);
			}
		}

		// Token: 0x06005409 RID: 21513 RVA: 0x00126C85 File Offset: 0x00124E85
		internal static string GetAbsoluteRedirect(string path, string basePath)
		{
			if (path != null && UrlPath.IsRelativeUrl(path))
			{
				if (string.IsNullOrEmpty(basePath))
				{
					basePath = "/";
				}
				path = UrlPath.Combine(basePath, path);
			}
			return path;
		}

		// Token: 0x0600540A RID: 21514 RVA: 0x00126CAB File Offset: 0x00124EAB
		internal static CustomErrorsSection GetSettings(HttpContext context)
		{
			return CustomErrorsSection.GetSettings(context, false);
		}

		// Token: 0x0600540B RID: 21515 RVA: 0x00126CB4 File Offset: 0x00124EB4
		internal static CustomErrorsSection GetSettings(HttpContext context, bool canThrow)
		{
			CustomErrorsSection customErrorsSection = null;
			if (canThrow)
			{
				RuntimeConfig runtimeConfig = RuntimeConfig.GetConfig(context);
				if (runtimeConfig != null)
				{
					customErrorsSection = runtimeConfig.CustomErrors;
				}
			}
			else
			{
				RuntimeConfig runtimeConfig = RuntimeConfig.GetLKGConfig(context);
				if (runtimeConfig != null)
				{
					customErrorsSection = runtimeConfig.CustomErrors;
				}
				if (customErrorsSection == null)
				{
					if (CustomErrorsSection._default == null)
					{
						CustomErrorsSection._default = new CustomErrorsSection();
					}
					customErrorsSection = CustomErrorsSection._default;
				}
			}
			return customErrorsSection;
		}

		// Token: 0x0600540C RID: 21516 RVA: 0x00126D08 File Offset: 0x00124F08
		internal bool CustomErrorsEnabled(HttpRequest request)
		{
			try
			{
				if (DeploymentSection.RetailInternal)
				{
					return true;
				}
			}
			catch
			{
			}
			switch (this.Mode)
			{
			case CustomErrorsMode.RemoteOnly:
				return !request.IsLocal;
			case CustomErrorsMode.On:
				return true;
			case CustomErrorsMode.Off:
				return false;
			default:
				return false;
			}
			bool result;
			return result;
		}

		// Token: 0x04002C29 RID: 11305
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04002C2A RID: 11306
		private static readonly ConfigurationProperty _propAllowNestedErrors = new ConfigurationProperty("allowNestedErrors", typeof(bool), false, ConfigurationPropertyOptions.None);

		// Token: 0x04002C2B RID: 11307
		private static readonly ConfigurationProperty _propDefaultRedirect = new ConfigurationProperty("defaultRedirect", typeof(string), null, ConfigurationPropertyOptions.None);

		// Token: 0x04002C2C RID: 11308
		private static readonly ConfigurationProperty _propRedirectMode = new ConfigurationProperty("redirectMode", typeof(CustomErrorsRedirectMode), CustomErrorsRedirectMode.ResponseRedirect, ConfigurationPropertyOptions.None);

		// Token: 0x04002C2D RID: 11309
		private static readonly ConfigurationProperty _propMode = new ConfigurationProperty("mode", typeof(CustomErrorsMode), CustomErrorsMode.RemoteOnly, ConfigurationPropertyOptions.None);

		// Token: 0x04002C2E RID: 11310
		private static readonly ConfigurationProperty _propErrors = new ConfigurationProperty(null, typeof(CustomErrorCollection), null, ConfigurationPropertyOptions.IsDefaultCollection);

		// Token: 0x04002C2F RID: 11311
		private string basepath;

		// Token: 0x04002C30 RID: 11312
		private string _DefaultAbsolutePath;

		// Token: 0x04002C31 RID: 11313
		private static CustomErrorsSection _default = null;
	}
}
