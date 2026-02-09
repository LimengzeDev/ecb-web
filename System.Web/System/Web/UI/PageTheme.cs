using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.Web.UI.HtmlControls;
using System.Web.Util;
using System.Xml;

namespace System.Web.UI
{
	// Token: 0x020002DF RID: 735
	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public abstract class PageTheme
	{
		// Token: 0x17000996 RID: 2454
		// (get) Token: 0x06002239 RID: 8761
		protected abstract string[] LinkedStyleSheets { get; }

		// Token: 0x17000997 RID: 2455
		// (get) Token: 0x0600223A RID: 8762
		protected abstract IDictionary ControlSkins { get; }

		// Token: 0x17000998 RID: 2456
		// (get) Token: 0x0600223B RID: 8763
		protected abstract string AppRelativeTemplateSourceDirectory { get; }

		// Token: 0x17000999 RID: 2457
		// (get) Token: 0x0600223C RID: 8764 RVA: 0x0006FF1F File Offset: 0x0006E11F
		protected Page Page
		{
			get
			{
				return this._page;
			}
		}

		// Token: 0x0600223D RID: 8765 RVA: 0x0006FF27 File Offset: 0x0006E127
		internal void Initialize(Page page, bool styleSheetTheme)
		{
			this._page = page;
			this._styleSheetTheme = styleSheetTheme;
		}

		// Token: 0x0600223E RID: 8766 RVA: 0x0006FF37 File Offset: 0x0006E137
		protected object Eval(string expression)
		{
			return this.Page.Eval(expression);
		}

		// Token: 0x0600223F RID: 8767 RVA: 0x0006FF45 File Offset: 0x0006E145
		protected string Eval(string expression, string format)
		{
			return this.Page.Eval(expression, format);
		}

		// Token: 0x06002240 RID: 8768 RVA: 0x0006FF54 File Offset: 0x0006E154
		public static object CreateSkinKey(Type controlType, string skinID)
		{
			if (controlType == null)
			{
				throw new ArgumentNullException("controlType");
			}
			return new PageTheme.SkinKey(controlType.ToString(), skinID);
		}

		// Token: 0x06002241 RID: 8769 RVA: 0x0006FF78 File Offset: 0x0006E178
		internal void ApplyControlSkin(Control control)
		{
			if (control == null)
			{
				throw new ArgumentNullException("control");
			}
			string skinID = control.SkinID;
			ControlSkin controlSkin = (ControlSkin)this.ControlSkins[PageTheme.CreateSkinKey(control.GetType(), skinID)];
			if (controlSkin != null)
			{
				controlSkin.ApplySkin(control);
			}
		}

		// Token: 0x06002242 RID: 8770 RVA: 0x0006FFC4 File Offset: 0x0006E1C4
		internal void SetStyleSheet()
		{
			if (this.LinkedStyleSheets != null && this.LinkedStyleSheets.Length != 0)
			{
				if (this.Page.Header == null)
				{
					throw new InvalidOperationException(SR.GetString("Page_theme_requires_page_header"));
				}
				int num = 0;
				foreach (string href in this.LinkedStyleSheets)
				{
					HtmlLink htmlLink = new HtmlLink();
					htmlLink.Href = href;
					htmlLink.Attributes["type"] = "text/css";
					htmlLink.Attributes["rel"] = "stylesheet";
					if (this._styleSheetTheme)
					{
						this.Page.Header.Controls.AddAt(num++, htmlLink);
					}
					else
					{
						this.Page.Header.Controls.Add(htmlLink);
					}
				}
			}
		}

		// Token: 0x06002243 RID: 8771 RVA: 0x0007009E File Offset: 0x0006E29E
		public bool TestDeviceFilter(string deviceFilterName)
		{
			return this.Page.TestDeviceFilter(deviceFilterName);
		}

		// Token: 0x06002244 RID: 8772 RVA: 0x000700AC File Offset: 0x0006E2AC
		protected object XPath(string xPathExpression)
		{
			return this.Page.XPath(xPathExpression);
		}

		// Token: 0x06002245 RID: 8773 RVA: 0x000700BA File Offset: 0x0006E2BA
		protected object XPath(string xPathExpression, IXmlNamespaceResolver resolver)
		{
			return this.Page.XPath(xPathExpression, resolver);
		}

		// Token: 0x06002246 RID: 8774 RVA: 0x000700C9 File Offset: 0x0006E2C9
		protected string XPath(string xPathExpression, string format)
		{
			return this.Page.XPath(xPathExpression, format);
		}

		// Token: 0x06002247 RID: 8775 RVA: 0x000700D8 File Offset: 0x0006E2D8
		protected string XPath(string xPathExpression, string format, IXmlNamespaceResolver resolver)
		{
			return this.Page.XPath(xPathExpression, format, resolver);
		}

		// Token: 0x06002248 RID: 8776 RVA: 0x000700E8 File Offset: 0x0006E2E8
		protected IEnumerable XPathSelect(string xPathExpression)
		{
			return this.Page.XPathSelect(xPathExpression);
		}

		// Token: 0x06002249 RID: 8777 RVA: 0x000700F6 File Offset: 0x0006E2F6
		protected IEnumerable XPathSelect(string xPathExpression, IXmlNamespaceResolver resolver)
		{
			return this.Page.XPathSelect(xPathExpression, resolver);
		}

		// Token: 0x04001C2D RID: 7213
		private Page _page;

		// Token: 0x04001C2E RID: 7214
		private bool _styleSheetTheme;

		// Token: 0x02000982 RID: 2434
		private class SkinKey
		{
			// Token: 0x06006A38 RID: 27192 RVA: 0x0017B3FE File Offset: 0x001795FE
			internal SkinKey(string typeName, string skinID)
			{
				this._typeName = typeName;
				if (string.IsNullOrEmpty(skinID))
				{
					this._skinID = null;
					return;
				}
				this._skinID = skinID.ToLower(CultureInfo.InvariantCulture);
			}

			// Token: 0x06006A39 RID: 27193 RVA: 0x0017B42E File Offset: 0x0017962E
			public override int GetHashCode()
			{
				if (this._skinID == null)
				{
					return this._typeName.GetHashCode();
				}
				return HashCodeCombiner.CombineHashCodes(this._typeName.GetHashCode(), this._skinID.GetHashCode());
			}

			// Token: 0x06006A3A RID: 27194 RVA: 0x0017B460 File Offset: 0x00179660
			public override bool Equals(object o)
			{
				PageTheme.SkinKey skinKey = (PageTheme.SkinKey)o;
				return this._typeName == skinKey._typeName && this._skinID == skinKey._skinID;
			}

			// Token: 0x040038B8 RID: 14520
			private string _skinID;

			// Token: 0x040038B9 RID: 14521
			private string _typeName;
		}
	}
}
