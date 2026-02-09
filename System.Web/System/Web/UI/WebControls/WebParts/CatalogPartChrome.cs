using System;
using System.Drawing;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x0200052B RID: 1323
	public class CatalogPartChrome
	{
		// Token: 0x06004314 RID: 17172 RVA: 0x000DC899 File Offset: 0x000DAA99
		public CatalogPartChrome(CatalogZoneBase zone)
		{
			if (zone == null)
			{
				throw new ArgumentNullException("zone");
			}
			this._zone = zone;
			this._page = zone.Page;
		}

		// Token: 0x170013A9 RID: 5033
		// (get) Token: 0x06004315 RID: 17173 RVA: 0x000DC8C2 File Offset: 0x000DAAC2
		protected CatalogZoneBase Zone
		{
			get
			{
				return this._zone;
			}
		}

		// Token: 0x06004316 RID: 17174 RVA: 0x000DC8CC File Offset: 0x000DAACC
		protected virtual Style CreateCatalogPartChromeStyle(CatalogPart catalogPart, PartChromeType chromeType)
		{
			if (catalogPart == null)
			{
				throw new ArgumentNullException("catalogPart");
			}
			if (chromeType < PartChromeType.Default || chromeType > PartChromeType.BorderOnly)
			{
				throw new ArgumentOutOfRangeException("chromeType");
			}
			if (chromeType == PartChromeType.BorderOnly || chromeType == PartChromeType.TitleAndBorder)
			{
				if (this._chromeStyleWithBorder == null)
				{
					Style style = new Style();
					style.CopyFrom(this.Zone.PartChromeStyle);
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
					this._chromeStyleWithBorder = style;
				}
				return this._chromeStyleWithBorder;
			}
			if (this._chromeStyleNoBorder == null)
			{
				Style style2 = new Style();
				style2.CopyFrom(this.Zone.PartChromeStyle);
				if (style2.BorderStyle != BorderStyle.NotSet)
				{
					style2.BorderStyle = BorderStyle.NotSet;
				}
				if (style2.BorderWidth != Unit.Empty)
				{
					style2.BorderWidth = Unit.Empty;
				}
				if (style2.BorderColor != Color.Empty)
				{
					style2.BorderColor = Color.Empty;
				}
				this._chromeStyleNoBorder = style2;
			}
			return this._chromeStyleNoBorder;
		}

		// Token: 0x06004317 RID: 17175 RVA: 0x00003A85 File Offset: 0x00001C85
		public virtual void PerformPreRender()
		{
		}

		// Token: 0x06004318 RID: 17176 RVA: 0x000DC9F0 File Offset: 0x000DABF0
		public virtual void RenderCatalogPart(HtmlTextWriter writer, CatalogPart catalogPart)
		{
			if (catalogPart == null)
			{
				throw new ArgumentNullException("catalogPart");
			}
			PartChromeType effectiveChromeType = this.Zone.GetEffectiveChromeType(catalogPart);
			Style style = this.CreateCatalogPartChromeStyle(catalogPart, effectiveChromeType);
			if (!style.IsEmpty)
			{
				style.AddAttributesToRender(writer, this.Zone);
			}
			writer.AddAttribute(HtmlTextWriterAttribute.Cellspacing, "0");
			writer.AddAttribute(HtmlTextWriterAttribute.Cellpadding, "2");
			writer.AddAttribute(HtmlTextWriterAttribute.Border, "0");
			writer.AddStyleAttribute(HtmlTextWriterStyle.Width, "100%");
			writer.RenderBeginTag(HtmlTextWriterTag.Table);
			if (effectiveChromeType == PartChromeType.TitleOnly || effectiveChromeType == PartChromeType.TitleAndBorder)
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Tr);
				Style partTitleStyle = this.Zone.PartTitleStyle;
				if (!partTitleStyle.IsEmpty)
				{
					partTitleStyle.AddAttributesToRender(writer, this.Zone);
				}
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				this.RenderTitle(writer, catalogPart);
				writer.RenderEndTag();
				writer.RenderEndTag();
			}
			if (catalogPart.ChromeState != PartChromeState.Minimized)
			{
				writer.RenderBeginTag(HtmlTextWriterTag.Tr);
				Style partStyle = this.Zone.PartStyle;
				if (!partStyle.IsEmpty)
				{
					partStyle.AddAttributesToRender(writer, this.Zone);
				}
				writer.RenderBeginTag(HtmlTextWriterTag.Td);
				this.RenderPartContents(writer, catalogPart);
				this.RenderItems(writer, catalogPart);
				writer.RenderEndTag();
				writer.RenderEndTag();
			}
			writer.RenderEndTag();
		}

		// Token: 0x06004319 RID: 17177 RVA: 0x000DCB18 File Offset: 0x000DAD18
		private void RenderItem(HtmlTextWriter writer, WebPartDescription webPartDescription)
		{
			string text = webPartDescription.Description;
			if (string.IsNullOrEmpty(text))
			{
				text = webPartDescription.Title;
			}
			this.RenderItemCheckBox(writer, webPartDescription.ID);
			writer.Write("&nbsp;");
			if (this.Zone.ShowCatalogIcons)
			{
				string catalogIconImageUrl = webPartDescription.CatalogIconImageUrl;
				if (!string.IsNullOrEmpty(catalogIconImageUrl))
				{
					this.RenderItemIcon(writer, catalogIconImageUrl, text);
					writer.Write("&nbsp;");
				}
			}
			this.RenderItemText(writer, webPartDescription.ID, webPartDescription.Title, text);
			writer.WriteBreak();
		}

		// Token: 0x0600431A RID: 17178 RVA: 0x000DCBA0 File Offset: 0x000DADA0
		private void RenderItemCheckBox(HtmlTextWriter writer, string value)
		{
			this.Zone.EditUIStyle.AddAttributesToRender(writer, this.Zone);
			writer.AddAttribute(HtmlTextWriterAttribute.Type, "checkbox");
			writer.AddAttribute(HtmlTextWriterAttribute.Id, this.Zone.GetCheckBoxID(value));
			writer.AddAttribute(HtmlTextWriterAttribute.Name, this.Zone.CheckBoxName);
			writer.AddAttribute(HtmlTextWriterAttribute.Value, value);
			writer.RenderBeginTag(HtmlTextWriterTag.Input);
			writer.RenderEndTag();
			if (this._page != null)
			{
				this._page.ClientScript.RegisterForEventValidation(this.Zone.CheckBoxName);
			}
		}

		// Token: 0x0600431B RID: 17179 RVA: 0x000DCC34 File Offset: 0x000DAE34
		private void RenderItemIcon(HtmlTextWriter writer, string iconUrl, string description)
		{
			new Image
			{
				AlternateText = description,
				ImageUrl = iconUrl,
				BorderStyle = BorderStyle.None,
				Page = this._page
			}.RenderControl(writer);
		}

		// Token: 0x0600431C RID: 17180 RVA: 0x000DCC70 File Offset: 0x000DAE70
		private void RenderItemText(HtmlTextWriter writer, string value, string text, string description)
		{
			this.Zone.LabelStyle.AddAttributesToRender(writer, this.Zone);
			writer.AddAttribute(HtmlTextWriterAttribute.For, this.Zone.GetCheckBoxID(value));
			writer.AddAttribute(HtmlTextWriterAttribute.Title, description, true);
			writer.RenderBeginTag(HtmlTextWriterTag.Label);
			writer.WriteEncodedText(text);
			writer.RenderEndTag();
		}

		// Token: 0x0600431D RID: 17181 RVA: 0x000DCCC8 File Offset: 0x000DAEC8
		private void RenderItems(HtmlTextWriter writer, CatalogPart catalogPart)
		{
			WebPartDescriptionCollection availableWebPartDescriptions = catalogPart.GetAvailableWebPartDescriptions();
			if (availableWebPartDescriptions != null)
			{
				foreach (object obj in availableWebPartDescriptions)
				{
					WebPartDescription webPartDescription = (WebPartDescription)obj;
					this.RenderItem(writer, webPartDescription);
				}
			}
		}

		// Token: 0x0600431E RID: 17182 RVA: 0x000DCD28 File Offset: 0x000DAF28
		protected virtual void RenderPartContents(HtmlTextWriter writer, CatalogPart catalogPart)
		{
			if (catalogPart == null)
			{
				throw new ArgumentNullException("catalogPart");
			}
			catalogPart.RenderControl(writer);
		}

		// Token: 0x0600431F RID: 17183 RVA: 0x000DCD40 File Offset: 0x000DAF40
		private void RenderTitle(HtmlTextWriter writer, CatalogPart catalogPart)
		{
			new Label
			{
				Text = catalogPart.DisplayTitle,
				ToolTip = catalogPart.Description,
				Page = this._page
			}.RenderControl(writer);
		}

		// Token: 0x040025BD RID: 9661
		private CatalogZoneBase _zone;

		// Token: 0x040025BE RID: 9662
		private Page _page;

		// Token: 0x040025BF RID: 9663
		private Style _chromeStyleWithBorder;

		// Token: 0x040025C0 RID: 9664
		private Style _chromeStyleNoBorder;
	}
}
