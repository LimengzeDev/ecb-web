using System;

namespace System.Web.UI
{
	// Token: 0x02000316 RID: 790
	internal class ScriptBlockData : SourceLineInfo
	{
		// Token: 0x060024F6 RID: 9462 RVA: 0x0007A36C File Offset: 0x0007856C
		internal ScriptBlockData(int line, int column, string virtualPath)
		{
			base.Line = line;
			this.Column = column;
			base.VirtualPath = virtualPath;
		}

		// Token: 0x17000A4A RID: 2634
		// (get) Token: 0x060024F7 RID: 9463 RVA: 0x0007A389 File Offset: 0x00078589
		// (set) Token: 0x060024F8 RID: 9464 RVA: 0x0007A391 File Offset: 0x00078591
		internal int Column
		{
			get
			{
				return this._column;
			}
			set
			{
				this._column = value;
			}
		}

		// Token: 0x17000A4B RID: 2635
		// (get) Token: 0x060024F9 RID: 9465 RVA: 0x0007A39A File Offset: 0x0007859A
		// (set) Token: 0x060024FA RID: 9466 RVA: 0x0007A3A2 File Offset: 0x000785A2
		internal string Script
		{
			get
			{
				return this._script;
			}
			set
			{
				this._script = value;
			}
		}

		// Token: 0x04001D5A RID: 7514
		protected string _script;

		// Token: 0x04001D5B RID: 7515
		private int _column;
	}
}
