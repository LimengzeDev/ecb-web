using System;
using System.Collections.Specialized;

namespace System.Web
{
	// Token: 0x0200005A RID: 90
	internal class PageNotFoundErrorFormatter : ErrorFormatter
	{
		// Token: 0x06000622 RID: 1570 RVA: 0x00009859 File Offset: 0x00007A59
		internal PageNotFoundErrorFormatter(string url)
		{
			this._htmlEncodedUrl = HttpUtility.HtmlEncode(url);
			this._adaptiveMiscContent.Add(this._htmlEncodedUrl);
		}

		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x06000623 RID: 1571 RVA: 0x0000988A File Offset: 0x00007A8A
		protected override string ErrorTitle
		{
			get
			{
				return SR.GetString("NotFound_Resource_Not_Found");
			}
		}

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x06000624 RID: 1572 RVA: 0x00009896 File Offset: 0x00007A96
		protected override string Description
		{
			get
			{
				return HttpUtility.FormatPlainTextAsHtml(SR.GetString("NotFound_Http_404"));
			}
		}

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x06000625 RID: 1573 RVA: 0x000098A7 File Offset: 0x00007AA7
		protected override string MiscSectionTitle
		{
			get
			{
				return SR.GetString("NotFound_Requested_Url");
			}
		}

		// Token: 0x170002B6 RID: 694
		// (get) Token: 0x06000626 RID: 1574 RVA: 0x000098B3 File Offset: 0x00007AB3
		protected override string MiscSectionContent
		{
			get
			{
				return this._htmlEncodedUrl;
			}
		}

		// Token: 0x170002B7 RID: 695
		// (get) Token: 0x06000627 RID: 1575 RVA: 0x000098BB File Offset: 0x00007ABB
		protected override StringCollection AdaptiveMiscContent
		{
			get
			{
				return this._adaptiveMiscContent;
			}
		}

		// Token: 0x170002B8 RID: 696
		// (get) Token: 0x06000628 RID: 1576 RVA: 0x0000782E File Offset: 0x00005A2E
		protected override bool ShowSourceFileInfo
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170002B9 RID: 697
		// (get) Token: 0x06000629 RID: 1577 RVA: 0x000098C3 File Offset: 0x00007AC3
		internal override bool CanBeShownToAllUsers
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04000178 RID: 376
		protected string _htmlEncodedUrl;

		// Token: 0x04000179 RID: 377
		private StringCollection _adaptiveMiscContent = new StringCollection();
	}
}
