using System;

namespace System.Net.Sockets
{
	// Token: 0x0200036D RID: 877
	public class LingerOption
	{
		// Token: 0x06001FC6 RID: 8134 RVA: 0x00094A28 File Offset: 0x00092C28
		public LingerOption(bool enable, int seconds)
		{
			this.Enabled = enable;
			this.LingerTime = seconds;
		}

		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x06001FC7 RID: 8135 RVA: 0x00094A3E File Offset: 0x00092C3E
		// (set) Token: 0x06001FC8 RID: 8136 RVA: 0x00094A46 File Offset: 0x00092C46
		public bool Enabled
		{
			get
			{
				return this.enabled;
			}
			set
			{
				this.enabled = value;
			}
		}

		// Token: 0x17000844 RID: 2116
		// (get) Token: 0x06001FC9 RID: 8137 RVA: 0x00094A4F File Offset: 0x00092C4F
		// (set) Token: 0x06001FCA RID: 8138 RVA: 0x00094A57 File Offset: 0x00092C57
		public int LingerTime
		{
			get
			{
				return this.lingerTime;
			}
			set
			{
				this.lingerTime = value;
			}
		}

		// Token: 0x04001DC4 RID: 7620
		private bool enabled;

		// Token: 0x04001DC5 RID: 7621
		private int lingerTime;
	}
}
