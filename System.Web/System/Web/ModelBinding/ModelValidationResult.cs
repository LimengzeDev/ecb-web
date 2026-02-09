using System;

namespace System.Web.ModelBinding
{
	// Token: 0x0200065E RID: 1630
	public class ModelValidationResult
	{
		// Token: 0x1700171F RID: 5919
		// (get) Token: 0x06005024 RID: 20516 RVA: 0x00114FAB File Offset: 0x001131AB
		// (set) Token: 0x06005025 RID: 20517 RVA: 0x00114FBC File Offset: 0x001131BC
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

		// Token: 0x17001720 RID: 5920
		// (get) Token: 0x06005026 RID: 20518 RVA: 0x00114FC5 File Offset: 0x001131C5
		// (set) Token: 0x06005027 RID: 20519 RVA: 0x00114FD6 File Offset: 0x001131D6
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

		// Token: 0x04002AB0 RID: 10928
		private string _memberName;

		// Token: 0x04002AB1 RID: 10929
		private string _message;
	}
}
