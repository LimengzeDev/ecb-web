using System;
using System.Drawing;

namespace NPOI.SS.Format
{
	// Token: 0x02000225 RID: 549
	public class CellFormatResult
	{
		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x06001406 RID: 5126 RVA: 0x0004925B File Offset: 0x0004745B
		// (set) Token: 0x06001407 RID: 5127 RVA: 0x00049263 File Offset: 0x00047463
		public bool Applies
		{
			get
			{
				return this._applies;
			}
			set
			{
				this._applies = value;
			}
		}

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x06001408 RID: 5128 RVA: 0x0004926C File Offset: 0x0004746C
		// (set) Token: 0x06001409 RID: 5129 RVA: 0x00049274 File Offset: 0x00047474
		public string Text
		{
			get
			{
				return this._text;
			}
			set
			{
				this._text = value;
			}
		}

		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x0600140A RID: 5130 RVA: 0x0004927D File Offset: 0x0004747D
		// (set) Token: 0x0600140B RID: 5131 RVA: 0x00049285 File Offset: 0x00047485
		public Color TextColor
		{
			get
			{
				return this._textcolor;
			}
			set
			{
				this._textcolor = value;
			}
		}

		// Token: 0x0600140C RID: 5132 RVA: 0x0004928E File Offset: 0x0004748E
		public CellFormatResult(bool applies, string text, Color textColor)
		{
			this.Applies = applies;
			this.Text = text;
			this.TextColor = (applies ? textColor : Color.Empty);
		}

		// Token: 0x04000B47 RID: 2887
		private bool _applies;

		// Token: 0x04000B48 RID: 2888
		private string _text;

		// Token: 0x04000B49 RID: 2889
		private Color _textcolor;
	}
}
