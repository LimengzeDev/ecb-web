using System;

namespace System.Windows.Forms
{
	// Token: 0x02000415 RID: 1045
	public class TypeValidationEventArgs : EventArgs
	{
		// Token: 0x06004767 RID: 18279 RVA: 0x001310F7 File Offset: 0x0012F2F7
		public TypeValidationEventArgs(Type validatingType, bool isValidInput, object returnValue, string message)
		{
			this.validatingType = validatingType;
			this.isValidInput = isValidInput;
			this.returnValue = returnValue;
			this.message = message;
		}

		// Token: 0x170011DB RID: 4571
		// (get) Token: 0x06004768 RID: 18280 RVA: 0x0013111C File Offset: 0x0012F31C
		// (set) Token: 0x06004769 RID: 18281 RVA: 0x00131124 File Offset: 0x0012F324
		public bool Cancel
		{
			get
			{
				return this.cancel;
			}
			set
			{
				this.cancel = value;
			}
		}

		// Token: 0x170011DC RID: 4572
		// (get) Token: 0x0600476A RID: 18282 RVA: 0x0013112D File Offset: 0x0012F32D
		public bool IsValidInput
		{
			get
			{
				return this.isValidInput;
			}
		}

		// Token: 0x170011DD RID: 4573
		// (get) Token: 0x0600476B RID: 18283 RVA: 0x00131135 File Offset: 0x0012F335
		public string Message
		{
			get
			{
				return this.message;
			}
		}

		// Token: 0x170011DE RID: 4574
		// (get) Token: 0x0600476C RID: 18284 RVA: 0x0013113D File Offset: 0x0012F33D
		public object ReturnValue
		{
			get
			{
				return this.returnValue;
			}
		}

		// Token: 0x170011DF RID: 4575
		// (get) Token: 0x0600476D RID: 18285 RVA: 0x00131145 File Offset: 0x0012F345
		public Type ValidatingType
		{
			get
			{
				return this.validatingType;
			}
		}

		// Token: 0x040026BA RID: 9914
		private Type validatingType;

		// Token: 0x040026BB RID: 9915
		private string message;

		// Token: 0x040026BC RID: 9916
		private bool isValidInput;

		// Token: 0x040026BD RID: 9917
		private object returnValue;

		// Token: 0x040026BE RID: 9918
		private bool cancel;
	}
}
