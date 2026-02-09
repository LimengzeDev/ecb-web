using System;
using System.Drawing;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x02000538 RID: 1336
	public class EditorPartChrome
	{
		// Token: 0x06004443 RID: 17475 RVA: 0x000E2082 File Offset: 0x000E0282
		public EditorPartChrome(EditorZoneBase zone)
		{
			if (zone == null)
			{
				throw new ArgumentNullException("zone");
			}
			this._zone = zone;
		}

		// Token: 0x1700140F RID: 5135
		// (get) Token: 0x06004444 RID: 17476 RVA: 0x000E209F File Offset: 0x000E029F
		protected EditorZoneBase Zone
		{
			get
			{
				return this._zone;
			}
		}

		// Token: 0x06004445 RID: 17477 RVA: 0x000E20A8 File Offset: 0x000E02A8
		protected virtual Style CreateEditorPartChromeStyle(EditorPart editorPart, PartChromeType chromeType)
		{
			if (editorPart == null)
			{
				throw new ArgumentNullException("editorPart");
			}
			if (chromeType < PartChromeType.Default || chromeType > PartChromeType.BorderOnly)
			{
				throw new ArgumentOutOfRangeException("chromeType");
			}
			if (chromeType == PartChromeType.BorderOnly || chromeType == PartChromeType.TitleAndBorder)
			{
				return this.Zone.PartChromeStyle;
			}
			if (this._chromeStyleNoBorder == null)
			{
				Style style = new Style();
				style.CopyFrom(this.Zone.PartChromeStyle);
				if (style.BorderStyle != BorderStyle.None)
				{
					style.BorderStyle = BorderStyle.None;
				}
				if (style.BorderWidth != Unit.Empty)
				{
					style.BorderWidth = Unit.Empty;
				}
				if (style.BorderColor != Color.Empty)
				{
					style.BorderColor = Color.Empty;
				}
				this._chromeStyleNoBorder = style;
			}
			return this._chromeStyleNoBorder;
		}

		// Token: 0x06004446 RID: 17478 RVA: 0x00003A85 File Offset: 0x00001C85
		public virtual void PerformPreRender()
		{
		}

		// Token: 0x06004447 RID: 17479 RVA: 0x000E2160 File Offset: 0x000E0360
		public virtual void RenderEditorPart(HtmlTextWriter writer, EditorPart editorPart)
		{
			if (editorPart == null)
			{
				throw new ArgumentNullException("editorPart");
			}
			PartChromeType effectiveChromeType = this.Zone.GetEffectiveChromeType(editorPart);
			Style style = this.CreateEditorPartChromeStyle(editorPart, effectiveChromeType);
			if (!style.IsEmpty)
			{
				style.AddAttributesToRender(writer, this.Zone);
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Fieldset);
			if (effectiveChromeType == PartChromeType.TitleAndBorder || effectiveChromeType == PartChromeType.TitleOnly)
			{
				this.RenderTitle(writer, editorPart);
			}
			if (editorPart.ChromeState != PartChromeState.Minimized)
			{
				Style partStyle = this.Zone.PartStyle;
				if (!partStyle.IsEmpty)
				{
					partStyle.AddAttributesToRender(writer, this.Zone);
				}
				writer.RenderBeginTag(HtmlTextWriterTag.Div);
				this.RenderPartContents(writer, editorPart);
				writer.RenderEndTag();
			}
			writer.RenderEndTag();
		}

		// Token: 0x06004448 RID: 17480 RVA: 0x000E2204 File Offset: 0x000E0404
		protected virtual void RenderPartContents(HtmlTextWriter writer, EditorPart editorPart)
		{
			string accessKey = editorPart.AccessKey;
			if (!string.IsNullOrEmpty(accessKey))
			{
				editorPart.AccessKey = string.Empty;
			}
			editorPart.RenderControl(writer);
			if (!string.IsNullOrEmpty(accessKey))
			{
				editorPart.AccessKey = accessKey;
			}
		}

		// Token: 0x06004449 RID: 17481 RVA: 0x000E2244 File Offset: 0x000E0444
		private void RenderTitle(HtmlTextWriter writer, EditorPart editorPart)
		{
			string displayTitle = editorPart.DisplayTitle;
			if (string.IsNullOrEmpty(displayTitle))
			{
				return;
			}
			TableItemStyle partTitleStyle = this.Zone.PartTitleStyle;
			if (this._titleTextStyle == null)
			{
				Style style = new Style();
				style.CopyFrom(partTitleStyle);
				this._titleTextStyle = style;
			}
			if (!this._titleTextStyle.IsEmpty)
			{
				this._titleTextStyle.AddAttributesToRender(writer, this.Zone);
			}
			string description = editorPart.Description;
			if (!string.IsNullOrEmpty(description))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Title, description);
			}
			string accessKey = editorPart.AccessKey;
			if (!string.IsNullOrEmpty(accessKey))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Accesskey, accessKey);
			}
			writer.RenderBeginTag(HtmlTextWriterTag.Legend);
			writer.Write(displayTitle);
			writer.RenderEndTag();
		}

		// Token: 0x04002620 RID: 9760
		private EditorZoneBase _zone;

		// Token: 0x04002621 RID: 9761
		private Style _chromeStyleNoBorder;

		// Token: 0x04002622 RID: 9762
		private Style _titleTextStyle;
	}
}
