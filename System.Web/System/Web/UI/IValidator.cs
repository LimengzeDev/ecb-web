using System;

namespace System.Web.UI
{
	// Token: 0x020002BD RID: 701
	public interface IValidator
	{
		// Token: 0x170008D2 RID: 2258
		// (get) Token: 0x06001FD5 RID: 8149
		// (set) Token: 0x06001FD6 RID: 8150
		bool IsValid { get; set; }

		// Token: 0x170008D3 RID: 2259
		// (get) Token: 0x06001FD7 RID: 8151
		// (set) Token: 0x06001FD8 RID: 8152
		string ErrorMessage { get; set; }

		// Token: 0x06001FD9 RID: 8153
		void Validate();
	}
}
