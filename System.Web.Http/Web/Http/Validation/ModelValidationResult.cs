using System;

namespace System.Web.Http.Validation
{
	// Token: 0x020000FC RID: 252
	public class ModelValidationResult
	{
		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000660 RID: 1632 RVA: 0x000170ED File Offset: 0x000152ED
		// (set) Token: 0x06000661 RID: 1633 RVA: 0x000170FE File Offset: 0x000152FE
		public string MemberName
		{
			get
			{
				return this._memberName ?? string.Empty;
			}
			set
			{
				this._memberName = value;
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x06000662 RID: 1634 RVA: 0x00017107 File Offset: 0x00015307
		// (set) Token: 0x06000663 RID: 1635 RVA: 0x00017118 File Offset: 0x00015318
		public string Message
		{
			get
			{
				return this._message ?? string.Empty;
			}
			set
			{
				this._message = value;
			}
		}

		// Token: 0x040001F7 RID: 503
		private string _memberName;

		// Token: 0x040001F8 RID: 504
		private string _message;
	}
}
