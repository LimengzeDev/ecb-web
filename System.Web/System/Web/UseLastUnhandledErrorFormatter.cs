using System;

namespace System.Web
{
	// Token: 0x02000062 RID: 98
	internal class UseLastUnhandledErrorFormatter : UnhandledErrorFormatter
	{
		// Token: 0x06000670 RID: 1648 RVA: 0x00009833 File Offset: 0x00007A33
		internal UseLastUnhandledErrorFormatter(Exception e) : base(e)
		{
		}

		// Token: 0x06000671 RID: 1649 RVA: 0x0000A739 File Offset: 0x00008939
		internal override void PrepareFormatter()
		{
			base.PrepareFormatter();
			this._initialException = this.Exception;
		}
	}
}
