using System;

namespace HtmlAgilityPack
{
	// Token: 0x02000005 RID: 5
	public class MixedCodeDocumentCodeFragment : MixedCodeDocumentFragment
	{
		// Token: 0x06000039 RID: 57 RVA: 0x000029A4 File Offset: 0x00000BA4
		internal MixedCodeDocumentCodeFragment(MixedCodeDocument doc) : base(doc, MixedCodeDocumentFragmentType.Code)
		{
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600003A RID: 58 RVA: 0x000029B0 File Offset: 0x00000BB0
		// (set) Token: 0x0600003B RID: 59 RVA: 0x00002A64 File Offset: 0x00000C64
		public string Code
		{
			get
			{
				if (this._code == null)
				{
					this._code = base.FragmentText.Substring(this.Doc.TokenCodeStart.Length, base.FragmentText.Length - this.Doc.TokenCodeEnd.Length - this.Doc.TokenCodeStart.Length - 1).Trim();
					if (this._code.StartsWith("="))
					{
						this._code = this.Doc.TokenResponseWrite + this._code.Substring(1, this._code.Length - 1);
					}
				}
				return this._code;
			}
			set
			{
				this._code = value;
			}
		}

		// Token: 0x04000013 RID: 19
		private string _code;
	}
}
