using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace System.Web.UI.WebControls
{
	// Token: 0x02000474 RID: 1140
	internal class StyleBlock : Control
	{
		// Token: 0x0600385E RID: 14430 RVA: 0x000B79E0 File Offset: 0x000B5BE0
		public StyleBlockStyles AddStyleDefinition(string selector)
		{
			StyleBlockStyles styleBlockStyles = new StyleBlockStyles(selector, this);
			this._styles.Add(styleBlockStyles);
			return styleBlockStyles;
		}

		// Token: 0x0600385F RID: 14431 RVA: 0x000B7A02 File Offset: 0x000B5C02
		public StyleBlockStyles AddStyleDefinition(string selectorFormat, params object[] args)
		{
			return this.AddStyleDefinition(string.Format(CultureInfo.InvariantCulture, selectorFormat, args));
		}

		// Token: 0x06003860 RID: 14432 RVA: 0x000B7A18 File Offset: 0x000B5C18
		protected internal override void Render(HtmlTextWriter writer)
		{
			if (this._styles.Any((StyleBlockStyles s) => !s.Empty))
			{
				writer.AddAttribute(HtmlTextWriterAttribute.Type, "text/css");
				writer.RenderBeginTag(HtmlTextWriterTag.Style);
				writer.WriteLine("/* <![CDATA[ */");
				foreach (StyleBlockStyles styleBlockStyles in from s in this._styles
				where !s.Empty
				select s)
				{
					styleBlockStyles.Render(writer);
				}
				writer.Write("/* ]]> */");
				writer.RenderEndTag();
			}
		}

		// Token: 0x0400227C RID: 8828
		private List<StyleBlockStyles> _styles = new List<StyleBlockStyles>();
	}
}
