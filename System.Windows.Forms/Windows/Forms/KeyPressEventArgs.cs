using System;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x020002A4 RID: 676
	[ComVisible(true)]
	public class KeyPressEventArgs : EventArgs
	{
		// Token: 0x0600273B RID: 10043 RVA: 0x000B8099 File Offset: 0x000B6299
		public KeyPressEventArgs(char keyChar)
		{
			this.keyChar = keyChar;
		}

		// Token: 0x17000980 RID: 2432
		// (get) Token: 0x0600273C RID: 10044 RVA: 0x000B80A8 File Offset: 0x000B62A8
		// (set) Token: 0x0600273D RID: 10045 RVA: 0x000B80B0 File Offset: 0x000B62B0
		public char KeyChar
		{
			get
			{
				return this.keyChar;
			}
			set
			{
				this.keyChar = value;
			}
		}

		// Token: 0x17000981 RID: 2433
		// (get) Token: 0x0600273E RID: 10046 RVA: 0x000B80B9 File Offset: 0x000B62B9
		// (set) Token: 0x0600273F RID: 10047 RVA: 0x000B80C1 File Offset: 0x000B62C1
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

		// Token: 0x04001085 RID: 4229
		private char keyChar;

		// Token: 0x04001086 RID: 4230
		private bool handled;
	}
}
