using System;
using System.Collections;

namespace System.Web.UI
{
	// Token: 0x02000302 RID: 770
	internal sealed class StringPropertyBuilder : ControlBuilder
	{
		// Token: 0x060023B3 RID: 9139 RVA: 0x00057204 File Offset: 0x00055404
		internal StringPropertyBuilder()
		{
		}

		// Token: 0x060023B4 RID: 9140 RVA: 0x00074438 File Offset: 0x00072638
		internal StringPropertyBuilder(string text)
		{
			this._text = text;
		}

		// Token: 0x170009FA RID: 2554
		// (get) Token: 0x060023B5 RID: 9141 RVA: 0x00074447 File Offset: 0x00072647
		public string Text
		{
			get
			{
				if (this._text != null)
				{
					return this._text;
				}
				return string.Empty;
			}
		}

		// Token: 0x060023B6 RID: 9142 RVA: 0x0007445D File Offset: 0x0007265D
		public override void AppendLiteralString(string s)
		{
			if (base.ParentBuilder != null && base.ParentBuilder.HtmlDecodeLiterals())
			{
				s = HttpUtility.HtmlDecode(s);
			}
			this._text = s;
		}

		// Token: 0x060023B7 RID: 9143 RVA: 0x00074483 File Offset: 0x00072683
		public override void AppendSubBuilder(ControlBuilder subBuilder)
		{
			throw new HttpException(SR.GetString("StringPropertyBuilder_CannotHaveChildObjects", new object[]
			{
				base.TagName,
				(base.ParentBuilder != null) ? base.ParentBuilder.TagName : string.Empty
			}));
		}

		// Token: 0x060023B8 RID: 9144 RVA: 0x000744C0 File Offset: 0x000726C0
		public override object BuildObject()
		{
			return this.Text;
		}

		// Token: 0x060023B9 RID: 9145 RVA: 0x000744C8 File Offset: 0x000726C8
		public override void Init(TemplateParser parser, ControlBuilder parentBuilder, Type type, string tagName, string ID, IDictionary attribs)
		{
			base.Init(parser, parentBuilder, type, tagName, ID, attribs);
			base.SetControlType(typeof(string));
		}

		// Token: 0x04001CC5 RID: 7365
		private string _text;
	}
}
