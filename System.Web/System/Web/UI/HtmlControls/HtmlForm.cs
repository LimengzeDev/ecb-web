using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Text;
using System.Web.Configuration;
using System.Web.Security;
using System.Web.UI.WebControls;
using System.Web.Util;

namespace System.Web.UI.HtmlControls
{
	// Token: 0x02000361 RID: 865
	public class HtmlForm : HtmlContainerControl
	{
		// Token: 0x06002813 RID: 10259 RVA: 0x000817C0 File Offset: 0x0007F9C0
		public HtmlForm() : base("form")
		{
		}

		// Token: 0x17000B17 RID: 2839
		// (get) Token: 0x06002814 RID: 10260 RVA: 0x000817D0 File Offset: 0x0007F9D0
		// (set) Token: 0x06002815 RID: 10261 RVA: 0x000817F8 File Offset: 0x0007F9F8
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Action
		{
			get
			{
				string text = base.Attributes["action"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["action"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		// Token: 0x17000B18 RID: 2840
		// (get) Token: 0x06002816 RID: 10262 RVA: 0x00081810 File Offset: 0x0007FA10
		// (set) Token: 0x06002817 RID: 10263 RVA: 0x00081826 File Offset: 0x0007FA26
		[WebCategory("Behavior")]
		[DefaultValue("")]
		public string DefaultButton
		{
			get
			{
				if (this._defaultButton == null)
				{
					return string.Empty;
				}
				return this._defaultButton;
			}
			set
			{
				this._defaultButton = value;
			}
		}

		// Token: 0x17000B19 RID: 2841
		// (get) Token: 0x06002818 RID: 10264 RVA: 0x0008182F File Offset: 0x0007FA2F
		// (set) Token: 0x06002819 RID: 10265 RVA: 0x00081845 File Offset: 0x0007FA45
		[WebCategory("Behavior")]
		[DefaultValue("")]
		public string DefaultFocus
		{
			get
			{
				if (this._defaultFocus == null)
				{
					return string.Empty;
				}
				return this._defaultFocus;
			}
			set
			{
				this._defaultFocus = value;
			}
		}

		// Token: 0x17000B1A RID: 2842
		// (get) Token: 0x0600281A RID: 10266 RVA: 0x00081850 File Offset: 0x0007FA50
		// (set) Token: 0x0600281B RID: 10267 RVA: 0x00081878 File Offset: 0x0007FA78
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Enctype
		{
			get
			{
				string text = base.Attributes["enctype"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["enctype"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		// Token: 0x17000B1B RID: 2843
		// (get) Token: 0x0600281C RID: 10268 RVA: 0x00081890 File Offset: 0x0007FA90
		// (set) Token: 0x0600281D RID: 10269 RVA: 0x000818B8 File Offset: 0x0007FAB8
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Method
		{
			get
			{
				string text = base.Attributes["method"];
				if (text == null)
				{
					return "post";
				}
				return text;
			}
			set
			{
				base.Attributes["method"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		// Token: 0x17000B1C RID: 2844
		// (get) Token: 0x0600281E RID: 10270 RVA: 0x0007F197 File Offset: 0x0007D397
		// (set) Token: 0x0600281F RID: 10271 RVA: 0x00003A85 File Offset: 0x00001C85
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual string Name
		{
			get
			{
				return this.UniqueID;
			}
			set
			{
			}
		}

		// Token: 0x17000B1D RID: 2845
		// (get) Token: 0x06002820 RID: 10272 RVA: 0x000818D0 File Offset: 0x0007FAD0
		// (set) Token: 0x06002821 RID: 10273 RVA: 0x000818D8 File Offset: 0x0007FAD8
		[WebCategory("Behavior")]
		[DefaultValue(false)]
		public virtual bool SubmitDisabledControls
		{
			get
			{
				return this._submitDisabledControls;
			}
			set
			{
				this._submitDisabledControls = value;
			}
		}

		// Token: 0x17000B1E RID: 2846
		// (get) Token: 0x06002822 RID: 10274 RVA: 0x000818E4 File Offset: 0x0007FAE4
		// (set) Token: 0x06002823 RID: 10275 RVA: 0x0007E124 File Offset: 0x0007C324
		[WebCategory("Behavior")]
		[DefaultValue("")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string Target
		{
			get
			{
				string text = base.Attributes["target"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				base.Attributes["target"] = HtmlControl.MapStringAttributeToString(value);
			}
		}

		// Token: 0x17000B1F RID: 2847
		// (get) Token: 0x06002824 RID: 10276 RVA: 0x0008190C File Offset: 0x0007FB0C
		public override string UniqueID
		{
			get
			{
				if (this.NamingContainer == this.Page)
				{
					return base.UniqueID;
				}
				if (this.EffectiveClientIDMode != ClientIDMode.AutoID)
				{
					return this.ID ?? "aspnetForm";
				}
				return "aspnetForm";
			}
		}

		// Token: 0x17000B20 RID: 2848
		// (get) Token: 0x06002825 RID: 10277 RVA: 0x00081941 File Offset: 0x0007FB41
		public override string ClientID
		{
			get
			{
				if (this.EffectiveClientIDMode != ClientIDMode.AutoID)
				{
					return this.ID;
				}
				return base.ClientID;
			}
		}

		// Token: 0x06002826 RID: 10278 RVA: 0x0008195C File Offset: 0x0007FB5C
		protected internal override void Render(HtmlTextWriter output)
		{
			Page page = this.Page;
			if (page == null)
			{
				throw new HttpException(SR.GetString("Form_Needs_Page"));
			}
			if (page.SmartNavigation)
			{
				((IAttributeAccessor)this).SetAttribute("__smartNavEnabled", "true");
				StringBuilder stringBuilder = new StringBuilder("<IFRAME id=\"__hifSmartNav\" name=\"__hifSmartNav\" style=\"display:none\" src=\"");
				stringBuilder.Append(HttpEncoderUtility.UrlEncodeSpaces(HttpUtility.HtmlAttributeEncode(this.Page.ClientScript.GetWebResourceUrl(typeof(HtmlForm), "SmartNav.htm"))));
				stringBuilder.Append("\"></IFRAME>");
				output.WriteLine(stringBuilder.ToString());
			}
			base.Render(output);
		}

		// Token: 0x06002827 RID: 10279 RVA: 0x000819F8 File Offset: 0x0007FBF8
		private string GetActionAttribute()
		{
			string action = this.Action;
			if (!string.IsNullOrEmpty(action))
			{
				return action;
			}
			VirtualPath clientFilePath = this.Context.Request.ClientFilePath;
			string text;
			if (this.Context.ServerExecuteDepth == 0)
			{
				text = clientFilePath.VirtualPathString;
				int num = text.LastIndexOf('/');
				if (num >= 0)
				{
					text = "./" + text.Substring(num + 1);
				}
			}
			else
			{
				VirtualPath virtualPath = this.Context.Request.CurrentExecutionFilePathObject;
				virtualPath = clientFilePath.MakeRelative(virtualPath);
				text = virtualPath.VirtualPathString;
			}
			bool flag = CookielessHelperClass.UseCookieless(this.Context, false, FormsAuthentication.CookieMode);
			if (flag && this.Context.Request != null && this.Context.Response != null)
			{
				text = this.Context.Response.ApplyAppPathModifier(text);
			}
			if (string.IsNullOrEmpty(text) && this.RenderingCompatibility >= VersionUtil.Framework45)
			{
				text = "./";
			}
			string clientQueryString = this.Page.ClientQueryString;
			if (!string.IsNullOrEmpty(clientQueryString))
			{
				text = text + "?" + clientQueryString;
			}
			return text;
		}

		// Token: 0x06002828 RID: 10280 RVA: 0x00081B0B File Offset: 0x0007FD0B
		protected internal override void OnInit(EventArgs e)
		{
			base.OnInit(e);
			this.Page.SetForm(this);
			this.Page.RegisterViewStateHandler();
		}

		// Token: 0x06002829 RID: 10281 RVA: 0x00081B2B File Offset: 0x0007FD2B
		protected internal override void OnPreRender(EventArgs e)
		{
			base.OnPreRender(e);
			if (this.Page.SmartNavigation)
			{
				this.Page.ClientScript.RegisterClientScriptResource(typeof(HtmlForm), "SmartNav.js");
			}
		}

		// Token: 0x0600282A RID: 10282 RVA: 0x00081B60 File Offset: 0x0007FD60
		protected override void RenderAttributes(HtmlTextWriter writer)
		{
			ArrayList arrayList = new ArrayList();
			foreach (object obj in base.Attributes.Keys)
			{
				string text = (string)obj;
				if (!writer.IsValidFormAttribute(text))
				{
					arrayList.Add(text);
				}
			}
			foreach (object obj2 in arrayList)
			{
				string key = (string)obj2;
				base.Attributes.Remove(key);
			}
			bool enableLegacyRendering = base.EnableLegacyRendering;
			Page page = this.Page;
			if (writer.IsValidFormAttribute("name"))
			{
				if (page != null && page.RequestInternal != null && this.RenderingCompatibility < VersionUtil.Framework40 && (page.RequestInternal.Browser.W3CDomVersion.Major == 0 || page.XhtmlConformanceMode != XhtmlConformanceMode.Strict))
				{
					writer.WriteAttribute("name", this.Name);
				}
				base.Attributes.Remove("name");
			}
			writer.WriteAttribute("method", this.Method);
			base.Attributes.Remove("method");
			writer.WriteAttribute("action", this.GetActionAttribute(), true);
			base.Attributes.Remove("action");
			if (page != null)
			{
				string clientOnSubmitEvent = page.ClientOnSubmitEvent;
				if (!string.IsNullOrEmpty(clientOnSubmitEvent))
				{
					if (base.Attributes["onsubmit"] != null)
					{
						string text2 = base.Attributes["onsubmit"];
						if (text2.Length > 0)
						{
							if (!StringUtil.StringEndsWith(text2, ';'))
							{
								text2 += ";";
							}
							if (page.ClientSupportsJavaScript || !text2.ToLower(CultureInfo.CurrentCulture).Contains("javascript"))
							{
								page.ClientScript.RegisterOnSubmitStatement(typeof(HtmlForm), "OnSubmitScript", text2);
							}
							base.Attributes.Remove("onsubmit");
						}
					}
					if (page.ClientSupportsJavaScript || !clientOnSubmitEvent.ToLower(CultureInfo.CurrentCulture).Contains("javascript"))
					{
						if (enableLegacyRendering)
						{
							writer.WriteAttribute("language", "javascript", false);
						}
						writer.WriteAttribute("onsubmit", clientOnSubmitEvent);
					}
				}
				if (page.RequestInternal != null && page.RequestInternal.Browser.EcmaScriptVersion.Major > 0 && page.RequestInternal.Browser.W3CDomVersion.Major > 0 && this.DefaultButton.Length > 0)
				{
					Control control = base.FindControlFromPageIfNecessary(this.DefaultButton);
					if (!(control is IButtonControl))
					{
						throw new InvalidOperationException(SR.GetString("HtmlForm_OnlyIButtonControlCanBeDefaultButton", new object[]
						{
							this.ID
						}));
					}
					page.ClientScript.RegisterDefaultButtonScript(control, writer, false);
				}
			}
			base.EnsureID();
			base.RenderAttributes(writer);
		}

		// Token: 0x0600282B RID: 10283 RVA: 0x00081E70 File Offset: 0x00080070
		protected internal override void RenderChildren(HtmlTextWriter writer)
		{
			Page page = this.Page;
			if (page != null)
			{
				page.OnFormRender();
				page.BeginFormRender(writer, this.UniqueID);
			}
			HttpWriter httpWriter = writer.InnerWriter as HttpWriter;
			if (page != null && httpWriter != null && RuntimeConfig.GetConfig(this.Context).Pages.RenderAllHiddenFieldsAtTopOfForm)
			{
				httpWriter.HasBeenClearedRecently = false;
				int responseBufferCountAfterFlush = httpWriter.GetResponseBufferCountAfterFlush();
				base.RenderChildren(writer);
				int responseBufferCountAfterFlush2 = httpWriter.GetResponseBufferCountAfterFlush();
				page.EndFormRenderHiddenFields(writer, this.UniqueID);
				if (!httpWriter.HasBeenClearedRecently)
				{
					int responseBufferCountAfterFlush3 = httpWriter.GetResponseBufferCountAfterFlush();
					httpWriter.MoveResponseBufferRangeForward(responseBufferCountAfterFlush2, responseBufferCountAfterFlush3 - responseBufferCountAfterFlush2, responseBufferCountAfterFlush);
				}
				page.EndFormRenderArrayAndExpandoAttribute(writer, this.UniqueID);
				page.EndFormRenderPostBackAndWebFormsScript(writer, this.UniqueID);
				page.OnFormPostRender(writer);
				return;
			}
			base.RenderChildren(writer);
			if (page != null)
			{
				page.EndFormRender(writer, this.UniqueID);
				page.OnFormPostRender(writer);
			}
		}

		// Token: 0x0600282C RID: 10284 RVA: 0x00081F4B File Offset: 0x0008014B
		public override void RenderControl(HtmlTextWriter writer)
		{
			if (base.DesignMode)
			{
				base.RenderChildren(writer);
				return;
			}
			base.RenderControl(writer);
		}

		// Token: 0x0600282D RID: 10285 RVA: 0x00081F64 File Offset: 0x00080164
		protected override ControlCollection CreateControlCollection()
		{
			return new ControlCollection(this, 100, 2);
		}

		// Token: 0x04001DDF RID: 7647
		private string _defaultFocus;

		// Token: 0x04001DE0 RID: 7648
		private string _defaultButton;

		// Token: 0x04001DE1 RID: 7649
		private bool _submitDisabledControls;

		// Token: 0x04001DE2 RID: 7650
		private const string _aspnetFormID = "aspnetForm";
	}
}
