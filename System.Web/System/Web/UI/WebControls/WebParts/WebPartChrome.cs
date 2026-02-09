using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000580 RID: 1408
	public class WebPartChrome
	{
		// Token: 0x06004755 RID: 18261 RVA: 0x000EA7E8 File Offset: 0x000E89E8
		public WebPartChrome(WebPartZoneBase zone, WebPartManager manager)
		{
			if (zone == null)
			{
				throw new ArgumentNullException("zone");
			}
			this._zone = zone;
			this._page = zone.Page;
			this._designMode = zone.DesignMode;
			this._manager = manager;
			if (this._designMode)
			{
				this._personalizationEnabled = true;
			}
			else
			{
				this._personalizationEnabled = (manager != null && manager.Personalization.IsModifiable);
			}
			if (manager != null)
			{
				this._personalizationScope = manager.Personalization.Scope;
				return;
			}
			this._personalizationScope = PersonalizationScope.Shared;
		}

		// Token: 0x17001508 RID: 5384
		// (get) Token: 0x06004756 RID: 18262 RVA: 0x000EA873 File Offset: 0x000E8A73
		private WebPartConnectionCollection Connections
		{
			get
			{
				if (this._connections == null)
				{
					this._connections = this._manager.Connections;
				}
				return this._connections;
			}
		}

		// Token: 0x17001509 RID: 5385
		// (get) Token: 0x06004757 RID: 18263 RVA: 0x000EA894 File Offset: 0x000E8A94
		protected bool DragDropEnabled
		{
			get
			{
				return this.Zone.DragDropEnabled;
			}
		}

		// Token: 0x1700150A RID: 5386
		// (get) Token: 0x06004758 RID: 18264 RVA: 0x000EA8A1 File Offset: 0x000E8AA1
		protected WebPartManager WebPartManager
		{
			get
			{
				return this._manager;
			}
		}

		// Token: 0x1700150B RID: 5387
		// (get) Token: 0x06004759 RID: 18265 RVA: 0x000EA8A9 File Offset: 0x000E8AA9
		protected WebPartZoneBase Zone
		{
			get
			{
				return this._zone;
			}
		}

		// Token: 0x0600475A RID: 18266 RVA: 0x000EA8B4 File Offset: 0x000E8AB4
		private Style CreateChromeStyleNoBorder(Style partChromeStyle)
		{
			Style style = new Style();
			style.CopyFrom(this.Zone.PartChromeStyle);
			if (style.BorderStyle != BorderStyle.NotSet)
			{
				style.BorderStyle = BorderStyle.NotSet;
			}
			if (style.BorderWidth != Unit.Empty)
			{
				style.BorderWidth = Unit.Empty;
			}
			if (style.BorderColor != Color.Empty)
			{
				style.BorderColor = Color.Empty;
			}
			return style;
		}

		// Token: 0x0600475B RID: 18267 RVA: 0x000EA924 File Offset: 0x000E8B24
		private Style CreateChromeStyleWithBorder(Style partChromeStyle)
		{
			Style style = new Style();
			style.CopyFrom(partChromeStyle);
			if (style.BorderStyle == BorderStyle.NotSet)
			{
				style.BorderStyle = BorderStyle.Solid;
			}
			if (style.BorderWidth == Unit.Empty)
			{
				style.BorderWidth = Unit.Pixel(1);
			}
			if (style.BorderColor == Color.Empty)
			{
				style.BorderColor = Color.Black;
			}
			return style;
		}

		// Token: 0x0600475C RID: 18268 RVA: 0x000EA98C File Offset: 0x000E8B8C
		private Style CreateTitleTextStyle(Style partTitleStyle)
		{
			Style style = new Style();
			if (partTitleStyle.ForeColor != Color.Empty)
			{
				style.ForeColor = partTitleStyle.ForeColor;
			}
			style.Font.CopyFrom(partTitleStyle.Font);
			return style;
		}

		// Token: 0x0600475D RID: 18269 RVA: 0x000EA9D0 File Offset: 0x000E8BD0
		private Style CreateTitleStyleWithoutFontOrAlign(Style partTitleStyle)
		{
			Style style = new Style();
			style.CopyFrom(partTitleStyle);
			style.Font.Reset();
			if (style.ForeColor != Color.Empty)
			{
				style.ForeColor = Color.Empty;
			}
			return style;
		}

		// Token: 0x0600475E RID: 18270 RVA: 0x000EAA14 File Offset: 0x000E8C14
		protected virtual Style CreateWebPartChromeStyle(WebPart webPart, PartChromeType chromeType)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			if (chromeType < PartChromeType.Default || chromeType > PartChromeType.BorderOnly)
			{
				throw new ArgumentOutOfRangeException("chromeType");
			}
			Style style;
			if (chromeType == PartChromeType.BorderOnly || chromeType == PartChromeType.TitleAndBorder)
			{
				if (this._chromeStyleWithBorder == null)
				{
					this._chromeStyleWithBorder = this.CreateChromeStyleWithBorder(this.Zone.PartChromeStyle);
				}
				style = this._chromeStyleWithBorder;
			}
			else
			{
				if (this._chromeStyleNoBorder == null)
				{
					this._chromeStyleNoBorder = this.CreateChromeStyleNoBorder(this.Zone.PartChromeStyle);
				}
				style = this._chromeStyleNoBorder;
			}
			if (this.WebPartManager != null && webPart == this.WebPartManager.SelectedWebPart)
			{
				Style style2 = new Style();
				style2.CopyFrom(style);
				style2.CopyFrom(this.Zone.SelectedPartChromeStyle);
				return style2;
			}
			return style;
		}

		// Token: 0x0600475F RID: 18271 RVA: 0x000EAAD0 File Offset: 0x000E8CD0
		private string GenerateDescriptionText(WebPart webPart)
		{
			string text = webPart.DisplayTitle;
			string description = webPart.Description;
			if (!string.IsNullOrEmpty(description))
			{
				text = text + " - " + description;
			}
			return text;
		}

		// Token: 0x06004760 RID: 18272 RVA: 0x000EAB04 File Offset: 0x000E8D04
		private string GenerateTitleText(WebPart webPart)
		{
			string text = webPart.DisplayTitle;
			string subtitle = webPart.Subtitle;
			if (!string.IsNullOrEmpty(subtitle))
			{
				text = text + " - " + subtitle;
			}
			return text;
		}

		// Token: 0x06004761 RID: 18273 RVA: 0x000EAB35 File Offset: 0x000E8D35
		protected string GetWebPartChromeClientID(WebPart webPart)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			return webPart.WholePartID;
		}

		// Token: 0x06004762 RID: 18274 RVA: 0x000EAB4B File Offset: 0x000E8D4B
		protected string GetWebPartTitleClientID(WebPart webPart)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			return webPart.TitleBarID;
		}

		// Token: 0x06004763 RID: 18275 RVA: 0x000EAB61 File Offset: 0x000E8D61
		protected virtual WebPartVerbCollection GetWebPartVerbs(WebPart webPart)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			return this.Zone.VerbsForWebPart(webPart);
		}

		// Token: 0x06004764 RID: 18276 RVA: 0x000EAB80 File Offset: 0x000E8D80
		protected virtual WebPartVerbCollection FilterWebPartVerbs(WebPartVerbCollection verbs, WebPart webPart)
		{
			if (verbs == null)
			{
				throw new ArgumentNullException("verbs");
			}
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			WebPartVerbCollection webPartVerbCollection = new WebPartVerbCollection();
			foreach (object obj in verbs)
			{
				WebPartVerb webPartVerb = (WebPartVerb)obj;
				if (this.ShouldRenderVerb(webPartVerb, webPart))
				{
					webPartVerbCollection.Add(webPartVerb);
				}
			}
			return webPartVerbCollection;
		}

		// Token: 0x06004765 RID: 18277 RVA: 0x000EAC04 File Offset: 0x000E8E04
		private void RegisterStyle(Style style)
		{
			if (!style.IsEmpty)
			{
				string clientID = this.Zone.ClientID;
				string str = "_";
				int cssStyleIndex = this._cssStyleIndex;
				this._cssStyleIndex = cssStyleIndex + 1;
				string text = clientID + str + cssStyleIndex.ToString(NumberFormatInfo.InvariantInfo);
				this._page.Header.StyleSheet.CreateStyleRule(style, this.Zone, "." + text);
				style.SetRegisteredCssClass(text);
			}
		}

		// Token: 0x06004766 RID: 18278 RVA: 0x000EAC7C File Offset: 0x000E8E7C
		public virtual void PerformPreRender()
		{
			if (this._page != null && this._page.SupportsStyleSheets)
			{
				Style partChromeStyle = this.Zone.PartChromeStyle;
				Style partTitleStyle = this.Zone.PartTitleStyle;
				this._chromeStyleWithBorder = this.CreateChromeStyleWithBorder(partChromeStyle);
				this.RegisterStyle(this._chromeStyleWithBorder);
				this._chromeStyleNoBorder = this.CreateChromeStyleNoBorder(partChromeStyle);
				this.RegisterStyle(this._chromeStyleNoBorder);
				this._titleTextStyle = this.CreateTitleTextStyle(partTitleStyle);
				this.RegisterStyle(this._titleTextStyle);
				this._titleStyleWithoutFontOrAlign = this.CreateTitleStyleWithoutFontOrAlign(partTitleStyle);
				this.RegisterStyle(this._titleStyleWithoutFontOrAlign);
				if (this.Zone.RenderClientScript && this.Zone.WebPartVerbRenderMode == WebPartVerbRenderMode.Menu && this.Zone.Menu != null)
				{
					this.Zone.Menu.RegisterStyles();
				}
			}
		}

		// Token: 0x06004767 RID: 18279 RVA: 0x000EAD58 File Offset: 0x000E8F58
		protected virtual void RenderPartContents(HtmlTextWriter writer, WebPart webPart)
		{
			if (!string.IsNullOrEmpty(webPart.ConnectErrorMessage))
			{
				if (!this.Zone.ErrorStyle.IsEmpty)
				{
					this.Zone.ErrorStyle.AddAttributesToRender(writer, this.Zone);
				}
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				writer.WriteEncodedText(webPart.ConnectErrorMessage);
				writer.RenderEndTag();
				return;
			}
			webPart.RenderControl(writer);
		}

		// Token: 0x06004768 RID: 18280 RVA: 0x000EADC0 File Offset: 0x000E8FC0
		private void RenderTitleBar(HtmlTextWriter writer, WebPart webPart)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Border, "0");
			writer.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
			writer.RenderBeginTag(HtmlTextWriterTag.Table);
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			int num = 1;
			bool showTitleIcons = this.Zone.ShowTitleIcons;
			string value = null;
			if (showTitleIcons)
			{
				value = webPart.TitleIconImageUrl;
				if (!string.IsNullOrEmpty(value))
				{
					num++;
					writer.RenderBeginTag(HtmlTextWriterTag.Td);
					this.RenderTitleIcon(writer, webPart);
					writer.RenderEndTag();
				}
			}
			writer.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
			TableItemStyle partTitleStyle = this.Zone.PartTitleStyle;
			if (!partTitleStyle.Wrap)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.WhiteSpace, "nowrap");
			}
			HorizontalAlign horizontalAlign = partTitleStyle.HorizontalAlign;
			if (horizontalAlign != HorizontalAlign.NotSet)
			{
				TypeConverter converter = TypeDescriptor.GetConverter(typeof(HorizontalAlign));
				writer.AddAttribute(HtmlTextWriterAttribute.Align, converter.ConvertToString(horizontalAlign).ToLower(CultureInfo.InvariantCulture));
			}
			VerticalAlign verticalAlign = partTitleStyle.VerticalAlign;
			if (verticalAlign != VerticalAlign.NotSet)
			{
				TypeConverter converter2 = TypeDescriptor.GetConverter(typeof(VerticalAlign));
				writer.AddAttribute(HtmlTextWriterAttribute.Valign, converter2.ConvertToString(verticalAlign).ToLower(CultureInfo.InvariantCulture));
			}
			if (this.Zone.RenderClientScript)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Id, this.GetWebPartTitleClientID(webPart));
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			if (showTitleIcons && !string.IsNullOrEmpty(value))
			{
				writer.Write("&nbsp;");
			}
			this.RenderTitleText(writer, webPart);
			writer.RenderEndTag();
			this.RenderVerbsInTitleBar(writer, webPart, num);
			writer.RenderEndTag();
			writer.RenderEndTag();
		}

		// Token: 0x06004769 RID: 18281 RVA: 0x000EAF4E File Offset: 0x000E914E
		private void RenderTitleIcon(HtmlTextWriter writer, WebPart webPart)
		{
			writer.AddAttribute(HtmlTextWriterAttribute.Src, this.Zone.ResolveClientUrl(webPart.TitleIconImageUrl));
			writer.AddAttribute(HtmlTextWriterAttribute.Alt, this.GenerateDescriptionText(webPart));
			writer.RenderBeginTag(HtmlTextWriterTag.Img);
			writer.RenderEndTag();
		}

		// Token: 0x0600476A RID: 18282 RVA: 0x000EAF88 File Offset: 0x000E9188
		private void RenderTitleText(HtmlTextWriter writer, WebPart webPart)
		{
			if (this._titleTextStyle == null)
			{
				this._titleTextStyle = this.CreateTitleTextStyle(this.Zone.PartTitleStyle);
			}
			if (!this._titleTextStyle.IsEmpty)
			{
				this._titleTextStyle.AddAttributesToRender(writer, this.Zone);
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Title, this.GenerateDescriptionText(webPart), true);
			string titleUrl = webPart.TitleUrl;
			string text = this.GenerateTitleText(webPart);
			if (!string.IsNullOrEmpty(titleUrl) && !this.DragDropEnabled)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Href, this.Zone.ResolveClientUrl(titleUrl));
				writer.RenderBeginTag(HtmlTextWriterTag.A);
			}
			else
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Span);
			}
			writer.WriteEncodedText(text);
			writer.RenderEndTag();
			writer.Write("&nbsp;");
		}

		// Token: 0x0600476B RID: 18283 RVA: 0x000EB040 File Offset: 0x000E9240
		private void RenderVerb(HtmlTextWriter writer, WebPart webPart, WebPartVerb verb)
		{
			bool flag = this.Zone.IsEnabled && verb.Enabled;
			ButtonType titleBarVerbButtonType = this.Zone.TitleBarVerbButtonType;
			WebControl webControl;
			if (verb == this.Zone.HelpVerb)
			{
				string text = this.Zone.ResolveClientUrl(webPart.HelpUrl);
				if (titleBarVerbButtonType == ButtonType.Button)
				{
					ZoneButton zoneButton = new ZoneButton(this.Zone, null);
					if (flag)
					{
						if (this.Zone.RenderClientScript)
						{
							zoneButton.OnClientClick = string.Concat(new string[]
							{
								"__wpm.ShowHelp('",
								Util.QuoteJScriptString(text),
								"', ",
								((int)webPart.HelpMode).ToString(CultureInfo.InvariantCulture),
								");return;"
							});
						}
						else if (webPart.HelpMode != WebPartHelpMode.Navigate)
						{
							zoneButton.OnClientClick = "window.open('" + Util.QuoteJScriptString(text) + "', '_blank', 'scrollbars=yes,resizable=yes,status=no,toolbar=no,menubar=no,location=no');return;";
						}
						else
						{
							zoneButton.OnClientClick = "window.location.href='" + Util.QuoteJScriptString(text) + "';return;";
						}
					}
					zoneButton.Text = verb.Text;
					webControl = zoneButton;
				}
				else
				{
					HyperLink hyperLink = new HyperLink();
					switch (webPart.HelpMode)
					{
					case WebPartHelpMode.Modal:
						if (this.Zone.RenderClientScript)
						{
							hyperLink.NavigateUrl = "javascript:__wpm.ShowHelp('" + Util.QuoteJScriptString(text) + "', 0)";
							goto IL_17E;
						}
						break;
					case WebPartHelpMode.Modeless:
						break;
					case WebPartHelpMode.Navigate:
						hyperLink.NavigateUrl = text;
						goto IL_17E;
					default:
						goto IL_17E;
					}
					hyperLink.NavigateUrl = text;
					hyperLink.Target = "_blank";
					IL_17E:
					hyperLink.Text = verb.Text;
					if (titleBarVerbButtonType == ButtonType.Image)
					{
						hyperLink.ImageUrl = verb.ImageUrl;
					}
					webControl = hyperLink;
				}
			}
			else if (verb == this.Zone.ExportVerb)
			{
				string exportUrl = this._manager.GetExportUrl(webPart);
				if (titleBarVerbButtonType == ButtonType.Button)
				{
					ZoneButton zoneButton2 = new ZoneButton(this.Zone, string.Empty);
					zoneButton2.Text = verb.Text;
					if (flag)
					{
						if (webPart.ExportMode == WebPartExportMode.All && this._personalizationScope == PersonalizationScope.User)
						{
							if (this.Zone.RenderClientScript)
							{
								zoneButton2.OnClientClick = "__wpm.ExportWebPart('" + Util.QuoteJScriptString(exportUrl) + "', true, false);return false;";
							}
							else
							{
								zoneButton2.OnClientClick = "if(__wpmExportWarning.length == 0 || confirm(__wpmExportWarning)){window.location='" + Util.QuoteJScriptString(exportUrl) + "';}return false;";
							}
						}
						else
						{
							zoneButton2.OnClientClick = "window.location='" + Util.QuoteJScriptString(exportUrl) + "';return false;";
						}
					}
					webControl = zoneButton2;
				}
				else
				{
					HyperLink hyperLink2 = new HyperLink();
					hyperLink2.Text = verb.Text;
					if (titleBarVerbButtonType == ButtonType.Image)
					{
						hyperLink2.ImageUrl = verb.ImageUrl;
					}
					hyperLink2.NavigateUrl = exportUrl;
					if (webPart.ExportMode == WebPartExportMode.All)
					{
						if (this.Zone.RenderClientScript)
						{
							hyperLink2.Attributes.Add("onclick", "return __wpm.ExportWebPart('', true, true)");
						}
						else
						{
							string value = "return (__wpmExportWarning.length == 0 || confirm(__wpmExportWarning))";
							hyperLink2.Attributes.Add("onclick", value);
						}
					}
					webControl = hyperLink2;
				}
			}
			else
			{
				string eventArgument = verb.GetEventArgument(webPart.ID);
				string clientClickHandler = verb.ClientClickHandler;
				if (titleBarVerbButtonType == ButtonType.Button)
				{
					ZoneButton zoneButton3 = new ZoneButton(this.Zone, eventArgument);
					zoneButton3.Text = verb.Text;
					if (!string.IsNullOrEmpty(clientClickHandler) && flag)
					{
						zoneButton3.OnClientClick = clientClickHandler;
					}
					webControl = zoneButton3;
				}
				else
				{
					ZoneLinkButton zoneLinkButton = new ZoneLinkButton(this.Zone, eventArgument);
					zoneLinkButton.Text = verb.Text;
					if (titleBarVerbButtonType == ButtonType.Image)
					{
						zoneLinkButton.ImageUrl = verb.ImageUrl;
					}
					if (!string.IsNullOrEmpty(clientClickHandler) && flag)
					{
						zoneLinkButton.OnClientClick = clientClickHandler;
					}
					webControl = zoneLinkButton;
				}
				if (this._manager != null && flag)
				{
					if (verb == this.Zone.CloseVerb)
					{
						ProviderConnectionPointCollection providerConnectionPoints = this._manager.GetProviderConnectionPoints(webPart);
						if (providerConnectionPoints != null && providerConnectionPoints.Count > 0 && this.Connections.ContainsProvider(webPart))
						{
							string value2 = "if (__wpmCloseProviderWarning.length >= 0 && !confirm(__wpmCloseProviderWarning)) { return false; }";
							webControl.Attributes.Add("onclick", value2);
						}
					}
					else if (verb == this.Zone.DeleteVerb)
					{
						string value3 = "if (__wpmDeleteWarning.length >= 0 && !confirm(__wpmDeleteWarning)) { return false; }";
						webControl.Attributes.Add("onclick", value3);
					}
				}
			}
			webControl.ApplyStyle(this.Zone.TitleBarVerbStyle);
			webControl.ToolTip = string.Format(CultureInfo.CurrentCulture, verb.Description, new object[]
			{
				webPart.DisplayTitle
			});
			webControl.Enabled = verb.Enabled;
			webControl.Page = this._page;
			webControl.RenderControl(writer);
		}

		// Token: 0x0600476C RID: 18284 RVA: 0x000EB4AC File Offset: 0x000E96AC
		private void RenderVerbs(HtmlTextWriter writer, WebPart webPart, WebPartVerbCollection verbs)
		{
			if (verbs == null)
			{
				throw new ArgumentNullException("verbs");
			}
			WebPartVerb webPartVerb = null;
			foreach (object obj in verbs)
			{
				WebPartVerb webPartVerb2 = (WebPartVerb)obj;
				if (webPartVerb != null && (this.VerbRenderedAsLinkButton(webPartVerb2) || this.VerbRenderedAsLinkButton(webPartVerb)))
				{
					writer.Write("&nbsp;");
				}
				this.RenderVerb(writer, webPart, webPartVerb2);
				webPartVerb = webPartVerb2;
			}
		}

		// Token: 0x0600476D RID: 18285 RVA: 0x000EB534 File Offset: 0x000E9734
		private void RenderVerbsInTitleBar(HtmlTextWriter writer, WebPart webPart, int colspan)
		{
			WebPartVerbCollection webPartVerbCollection = this.GetWebPartVerbs(webPart);
			webPartVerbCollection = this.FilterWebPartVerbs(webPartVerbCollection, webPart);
			if (webPartVerbCollection != null && webPartVerbCollection.Count > 0)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.WhiteSpace, "nowrap");
				colspan++;
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				if (this.Zone.RenderClientScript && this.Zone.WebPartVerbRenderMode == WebPartVerbRenderMode.Menu && this.Zone.Menu != null)
				{
					if (this._designMode)
					{
						this.Zone.Menu.Render(writer, webPart.WholePartID + "Verbs");
					}
					else
					{
						this.Zone.Menu.Render(writer, webPartVerbCollection, webPart.WholePartID + "Verbs", webPart, this.WebPartManager);
					}
				}
				else
				{
					this.RenderVerbs(writer, webPart, webPartVerbCollection);
				}
				writer.RenderEndTag();
			}
		}

		// Token: 0x0600476E RID: 18286 RVA: 0x000EB60C File Offset: 0x000E980C
		public virtual void RenderWebPart(HtmlTextWriter writer, WebPart webPart)
		{
			if (webPart == null)
			{
				throw new ArgumentNullException("webPart");
			}
			bool flag = this.Zone.LayoutOrientation == Orientation.Vertical;
			PartChromeType effectiveChromeType = this.Zone.GetEffectiveChromeType(webPart);
			Style style = this.CreateWebPartChromeStyle(webPart, effectiveChromeType);
			if (!style.IsEmpty)
			{
				style.AddAttributesToRender(writer, this.Zone);
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "2");
			writer.AddAttribute(HtmlTextWriterAttribute.Border, "0");
			if (flag)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
			}
			else if (webPart.ChromeState != PartChromeState.Minimized)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.Height, "100%");
			}
			if (this.Zone.RenderClientScript)
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Id, this.GetWebPartChromeClientID(webPart));
			}
			if (!this._designMode && webPart.Hidden && this.WebPartManager != null && !this.WebPartManager.DisplayMode.ShowHiddenWebParts)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "none");
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Table);
			if (effectiveChromeType == PartChromeType.TitleOnly || effectiveChromeType == PartChromeType.TitleAndBorder)
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Tr);
				if (this._titleStyleWithoutFontOrAlign == null)
				{
					this._titleStyleWithoutFontOrAlign = this.CreateTitleStyleWithoutFontOrAlign(this.Zone.PartTitleStyle);
				}
				if (!this._titleStyleWithoutFontOrAlign.IsEmpty)
				{
					this._titleStyleWithoutFontOrAlign.AddAttributesToRender(writer, this.Zone);
				}
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				this.RenderTitleBar(writer, webPart);
				writer.RenderEndTag();
				writer.RenderEndTag();
			}
			if (webPart.ChromeState == PartChromeState.Minimized)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.Display, "none");
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Tr);
			if (!flag)
			{
				writer.AddStyleAttribute(HtmlTextWriterStyle.Height, "100%");
				writer.AddAttribute(HtmlTextWriterAttribute.Valign, "top");
			}
			Style partStyle = this.Zone.PartStyle;
			if (!partStyle.IsEmpty)
			{
				partStyle.AddAttributesToRender(writer, this.Zone);
			}
			writer.AddStyleAttribute(HtmlTextWriterStyle.Padding, this.Zone.PartChromePadding.ToString());
			writer.RenderBeginTag(HtmlTextWriterTag.Td);
			this.RenderPartContents(writer, webPart);
			writer.RenderEndTag();
			writer.RenderEndTag();
			writer.RenderEndTag();
		}

		// Token: 0x0600476F RID: 18287 RVA: 0x000EB814 File Offset: 0x000E9A14
		private bool ShouldRenderVerb(WebPartVerb verb, WebPart webPart)
		{
			if (verb == null)
			{
				return false;
			}
			if (!verb.Visible)
			{
				return false;
			}
			if (verb == this.Zone.CloseVerb && (!this._personalizationEnabled || !webPart.AllowClose || !this.Zone.AllowLayoutChange))
			{
				return false;
			}
			if (verb == this.Zone.ConnectVerb && this.WebPartManager != null)
			{
				if (this.WebPartManager.DisplayMode != WebPartManager.ConnectDisplayMode || webPart == this.WebPartManager.SelectedWebPart || !webPart.AllowConnect)
				{
					return false;
				}
				ConsumerConnectionPointCollection enabledConsumerConnectionPoints = this.WebPartManager.GetEnabledConsumerConnectionPoints(webPart);
				ProviderConnectionPointCollection enabledProviderConnectionPoints = this.WebPartManager.GetEnabledProviderConnectionPoints(webPart);
				if ((enabledConsumerConnectionPoints == null || enabledConsumerConnectionPoints.Count == 0) && (enabledProviderConnectionPoints == null || enabledProviderConnectionPoints.Count == 0))
				{
					return false;
				}
			}
			return (verb != this.Zone.DeleteVerb || (this._personalizationEnabled && this.Zone.AllowLayoutChange && !webPart.IsStatic && (!webPart.IsShared || this._personalizationScope != PersonalizationScope.User) && (this.WebPartManager == null || this.WebPartManager.DisplayMode.AllowPageDesign))) && (verb != this.Zone.EditVerb || this.WebPartManager == null || (this.WebPartManager.DisplayMode == WebPartManager.EditDisplayMode && webPart != this.WebPartManager.SelectedWebPart)) && (verb != this.Zone.HelpVerb || !string.IsNullOrEmpty(webPart.HelpUrl)) && (verb != this.Zone.MinimizeVerb || (this._personalizationEnabled && webPart.ChromeState != PartChromeState.Minimized && webPart.AllowMinimize && this.Zone.AllowLayoutChange)) && (verb != this.Zone.RestoreVerb || (this._personalizationEnabled && webPart.ChromeState != PartChromeState.Normal && this.Zone.AllowLayoutChange)) && (verb != this.Zone.ExportVerb || (this._personalizationEnabled && webPart.ExportMode != WebPartExportMode.None));
		}

		// Token: 0x06004770 RID: 18288 RVA: 0x000EB9FF File Offset: 0x000E9BFF
		private bool VerbRenderedAsLinkButton(WebPartVerb verb)
		{
			return this.Zone.TitleBarVerbButtonType == ButtonType.Link || string.IsNullOrEmpty(verb.ImageUrl);
		}

		// Token: 0x040026E8 RID: 9960
		private const string titleSeparator = " - ";

		// Token: 0x040026E9 RID: 9961
		private const string descriptionSeparator = " - ";

		// Token: 0x040026EA RID: 9962
		private WebPartManager _manager;

		// Token: 0x040026EB RID: 9963
		private WebPartConnectionCollection _connections;

		// Token: 0x040026EC RID: 9964
		private WebPartZoneBase _zone;

		// Token: 0x040026ED RID: 9965
		private Page _page;

		// Token: 0x040026EE RID: 9966
		private bool _designMode;

		// Token: 0x040026EF RID: 9967
		private bool _personalizationEnabled;

		// Token: 0x040026F0 RID: 9968
		private PersonalizationScope _personalizationScope;

		// Token: 0x040026F1 RID: 9969
		private Style _chromeStyleWithBorder;

		// Token: 0x040026F2 RID: 9970
		private Style _chromeStyleNoBorder;

		// Token: 0x040026F3 RID: 9971
		private Style _titleTextStyle;

		// Token: 0x040026F4 RID: 9972
		private Style _titleStyleWithoutFontOrAlign;

		// Token: 0x040026F5 RID: 9973
		private int _cssStyleIndex;
	}
}
