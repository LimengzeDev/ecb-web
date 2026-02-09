using System;

namespace System.Web.UI
{
	// Token: 0x020002C0 RID: 704
	internal sealed class ResourceBasedLiteralControl : LiteralControl
	{
		// Token: 0x06001FE6 RID: 8166 RVA: 0x000656F8 File Offset: 0x000638F8
		internal ResourceBasedLiteralControl(TemplateControl tplControl, int offset, int size, bool fAsciiOnly)
		{
			if (offset < 0 || offset + size > tplControl.MaxResourceOffset)
			{
				throw new ArgumentException();
			}
			this._tplControl = tplControl;
			this._offset = offset;
			this._size = size;
			this._fAsciiOnly = fAsciiOnly;
			base.PreventAutoID();
			this.EnableViewState = false;
		}

		// Token: 0x170008D5 RID: 2261
		// (get) Token: 0x06001FE7 RID: 8167 RVA: 0x0006574A File Offset: 0x0006394A
		// (set) Token: 0x06001FE8 RID: 8168 RVA: 0x00065777 File Offset: 0x00063977
		public override string Text
		{
			get
			{
				if (this._size == 0)
				{
					return base.Text;
				}
				return StringResourceManager.ResourceToString(this._tplControl.StringResourcePointer, this._offset, this._size);
			}
			set
			{
				this._size = 0;
				base.Text = value;
			}
		}

		// Token: 0x06001FE9 RID: 8169 RVA: 0x00065787 File Offset: 0x00063987
		protected internal override void Render(HtmlTextWriter output)
		{
			if (this._size == 0)
			{
				base.Render(output);
				return;
			}
			output.WriteUTF8ResourceString(this._tplControl.StringResourcePointer, this._offset, this._size, this._fAsciiOnly);
		}

		// Token: 0x04001AB7 RID: 6839
		private TemplateControl _tplControl;

		// Token: 0x04001AB8 RID: 6840
		private int _offset;

		// Token: 0x04001AB9 RID: 6841
		private int _size;

		// Token: 0x04001ABA RID: 6842
		private bool _fAsciiOnly;
	}
}
