using System;
using System.Text;

namespace System.Web.Management
{
	// Token: 0x0200018B RID: 395
	public class WebEventFormatter
	{
		// Token: 0x06001557 RID: 5463 RVA: 0x00041E88 File Offset: 0x00040088
		private void AddTab()
		{
			for (int i = this._level; i > 0; i--)
			{
				this._sb.Append(' ', this._tabSize);
			}
		}

		// Token: 0x06001558 RID: 5464 RVA: 0x00041EBA File Offset: 0x000400BA
		internal WebEventFormatter()
		{
			this._level = 0;
			this._sb = new StringBuilder();
			this._tabSize = 4;
		}

		// Token: 0x06001559 RID: 5465 RVA: 0x00041EDB File Offset: 0x000400DB
		public void AppendLine(string s)
		{
			this.AddTab();
			this._sb.Append(s);
			this._sb.Append('\n');
		}

		// Token: 0x0600155A RID: 5466 RVA: 0x00041EFE File Offset: 0x000400FE
		public new string ToString()
		{
			return this._sb.ToString();
		}

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x0600155B RID: 5467 RVA: 0x00041F0B File Offset: 0x0004010B
		// (set) Token: 0x0600155C RID: 5468 RVA: 0x00041F13 File Offset: 0x00040113
		public int IndentationLevel
		{
			get
			{
				return this._level;
			}
			set
			{
				this._level = Math.Max(value, 0);
			}
		}

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x0600155D RID: 5469 RVA: 0x00041F22 File Offset: 0x00040122
		// (set) Token: 0x0600155E RID: 5470 RVA: 0x00041F2A File Offset: 0x0004012A
		public int TabSize
		{
			get
			{
				return this._tabSize;
			}
			set
			{
				this._tabSize = Math.Max(value, 0);
			}
		}

		// Token: 0x0400163A RID: 5690
		private int _level;

		// Token: 0x0400163B RID: 5691
		private StringBuilder _sb;

		// Token: 0x0400163C RID: 5692
		private int _tabSize;
	}
}
