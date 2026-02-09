using System;
using System.ComponentModel;
using System.Globalization;

namespace System.Web.UI.WebControls
{
	// Token: 0x0200045A RID: 1114
	[DataBindingHandler("System.Web.UI.Design.TextDataBindingHandler, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[DefaultProperty("Text")]
	[Designer("System.Web.UI.Design.WebControls.LiteralDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[ControlBuilder(typeof(LiteralControlBuilder))]
	public class Literal : Control, ITextControl
	{
		// Token: 0x17000FA8 RID: 4008
		// (get) Token: 0x060035F7 RID: 13815 RVA: 0x000AE8A4 File Offset: 0x000ACAA4
		// (set) Token: 0x060035F8 RID: 13816 RVA: 0x000AE8CD File Offset: 0x000ACACD
		[DefaultValue(LiteralMode.Transform)]
		[WebCategory("Behavior")]
		[WebSysDescription("Literal_Mode")]
		public LiteralMode Mode
		{
			get
			{
				object obj = this.ViewState["Mode"];
				if (obj != null)
				{
					return (LiteralMode)obj;
				}
				return LiteralMode.Transform;
			}
			set
			{
				if (value < LiteralMode.Transform || value > LiteralMode.Encode)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.ViewState["Mode"] = value;
			}
		}

		// Token: 0x17000FA9 RID: 4009
		// (get) Token: 0x060035F9 RID: 13817 RVA: 0x000AE8F8 File Offset: 0x000ACAF8
		// (set) Token: 0x060035FA RID: 13818 RVA: 0x00087C85 File Offset: 0x00085E85
		[Localizable(true)]
		[Bindable(true)]
		[WebCategory("Appearance")]
		[DefaultValue("")]
		[WebSysDescription("Literal_Text")]
		public string Text
		{
			get
			{
				string text = (string)this.ViewState["Text"];
				if (text == null)
				{
					return string.Empty;
				}
				return text;
			}
			set
			{
				this.ViewState["Text"] = value;
			}
		}

		// Token: 0x060035FB RID: 13819 RVA: 0x000AE928 File Offset: 0x000ACB28
		protected override void AddParsedSubObject(object obj)
		{
			if (obj is LiteralControl)
			{
				this.Text = ((LiteralControl)obj).Text;
				return;
			}
			throw new HttpException(SR.GetString("Cannot_Have_Children_Of_Type", new object[]
			{
				"Literal",
				obj.GetType().Name.ToString(CultureInfo.InvariantCulture)
			}));
		}

		// Token: 0x060035FC RID: 13820 RVA: 0x0006099F File Offset: 0x0005EB9F
		protected override ControlCollection CreateControlCollection()
		{
			return new EmptyControlCollection(this);
		}

		// Token: 0x060035FD RID: 13821 RVA: 0x00060FD9 File Offset: 0x0005F1D9
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override void Focus()
		{
			throw new NotSupportedException(SR.GetString("NoFocusSupport", new object[]
			{
				base.GetType().Name
			}));
		}

		// Token: 0x060035FE RID: 13822 RVA: 0x000AE984 File Offset: 0x000ACB84
		protected internal override void Render(HtmlTextWriter writer)
		{
			string text = this.Text;
			if (text.Length != 0)
			{
				if (this.Mode != LiteralMode.Encode)
				{
					writer.Write(text);
					return;
				}
				HttpUtility.HtmlEncode(text, writer);
			}
		}
	}
}
