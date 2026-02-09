using System;

namespace HtmlAgilityPack
{
	// Token: 0x02000025 RID: 37
	public class MixedCodeDocumentTextFragment : MixedCodeDocumentFragment
	{
		// Token: 0x060001F2 RID: 498 RVA: 0x00011CE3 File Offset: 0x0000FEE3
		internal MixedCodeDocumentTextFragment(MixedCodeDocument doc) : base(doc, MixedCodeDocumentFragmentType.Text)
		{
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x00011CED File Offset: 0x0000FEED
		// (set) Token: 0x060001F4 RID: 500 RVA: 0x00011CF5 File Offset: 0x0000FEF5
		public string Text
		{
			get
			{
				return base.FragmentText;
			}
			set
			{
				base.FragmentText = value;
			}
		}
	}
}
