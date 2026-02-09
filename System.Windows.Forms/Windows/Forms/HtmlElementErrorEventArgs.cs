using System;

namespace System.Windows.Forms
{
	// Token: 0x0200026D RID: 621
	public sealed class HtmlElementErrorEventArgs : EventArgs
	{
		// Token: 0x060025A2 RID: 9634 RVA: 0x000B4863 File Offset: 0x000B2A63
		internal HtmlElementErrorEventArgs(string description, string urlString, int lineNumber)
		{
			this.description = description;
			this.urlString = urlString;
			this.lineNumber = lineNumber;
		}

		// Token: 0x1700091A RID: 2330
		// (get) Token: 0x060025A3 RID: 9635 RVA: 0x000B4880 File Offset: 0x000B2A80
		public string Description
		{
			get
			{
				return this.description;
			}
		}

		// Token: 0x1700091B RID: 2331
		// (get) Token: 0x060025A4 RID: 9636 RVA: 0x000B4888 File Offset: 0x000B2A88
		// (set) Token: 0x060025A5 RID: 9637 RVA: 0x000B4890 File Offset: 0x000B2A90
		public bool Handled
		{
			get
			{
				return this.handled;
			}
			set
			{
				this.handled = value;
			}
		}

		// Token: 0x1700091C RID: 2332
		// (get) Token: 0x060025A6 RID: 9638 RVA: 0x000B4899 File Offset: 0x000B2A99
		public int LineNumber
		{
			get
			{
				return this.lineNumber;
			}
		}

		// Token: 0x1700091D RID: 2333
		// (get) Token: 0x060025A7 RID: 9639 RVA: 0x000B48A1 File Offset: 0x000B2AA1
		public Uri Url
		{
			get
			{
				if (this.url == null)
				{
					this.url = new Uri(this.urlString);
				}
				return this.url;
			}
		}

		// Token: 0x04001017 RID: 4119
		private string description;

		// Token: 0x04001018 RID: 4120
		private string urlString;

		// Token: 0x04001019 RID: 4121
		private Uri url;

		// Token: 0x0400101A RID: 4122
		private int lineNumber;

		// Token: 0x0400101B RID: 4123
		private bool handled;
	}
}
