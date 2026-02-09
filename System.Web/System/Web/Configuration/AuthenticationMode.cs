using System;

namespace System.Web.Configuration
{
	// Token: 0x0200069D RID: 1693
	public enum AuthenticationMode
	{
		// Token: 0x04002B04 RID: 11012
		None,
		// Token: 0x04002B05 RID: 11013
		Windows,
		// Token: 0x04002B06 RID: 11014
		[Obsolete("This field is obsolete. The Passport authentication product is no longer supported and has been superseded by Live ID.")]
		Passport,
		// Token: 0x04002B07 RID: 11015
		Forms
	}
}
