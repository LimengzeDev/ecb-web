using System;

namespace System.Windows.Forms
{
	// Token: 0x0200032A RID: 810
	public class QuestionEventArgs : EventArgs
	{
		// Token: 0x06003220 RID: 12832 RVA: 0x000EA24D File Offset: 0x000E844D
		public QuestionEventArgs()
		{
			this.response = false;
		}

		// Token: 0x06003221 RID: 12833 RVA: 0x000EA25C File Offset: 0x000E845C
		public QuestionEventArgs(bool response)
		{
			this.response = response;
		}

		// Token: 0x17000C70 RID: 3184
		// (get) Token: 0x06003222 RID: 12834 RVA: 0x000EA26B File Offset: 0x000E846B
		// (set) Token: 0x06003223 RID: 12835 RVA: 0x000EA273 File Offset: 0x000E8473
		public bool Response
		{
			get
			{
				return this.response;
			}
			set
			{
				this.response = value;
			}
		}

		// Token: 0x04001E39 RID: 7737
		private bool response;
	}
}
