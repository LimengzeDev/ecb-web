using System;

namespace System.Web.Compilation
{
	// Token: 0x02000811 RID: 2065
	internal class BuildResultCompileError : BuildResult
	{
		// Token: 0x17001C0A RID: 7178
		// (get) Token: 0x0600630F RID: 25359 RVA: 0x0015B6DF File Offset: 0x001598DF
		internal HttpCompileException CompileException
		{
			get
			{
				return this._compileException;
			}
		}

		// Token: 0x06006310 RID: 25360 RVA: 0x0015B6E7 File Offset: 0x001598E7
		internal BuildResultCompileError(VirtualPath virtualPath, HttpCompileException compileException)
		{
			base.VirtualPath = virtualPath;
			this._compileException = compileException;
		}

		// Token: 0x17001C0B RID: 7179
		// (get) Token: 0x06006311 RID: 25361 RVA: 0x0000782E File Offset: 0x00005A2E
		internal override bool CacheToDisk
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001C0C RID: 7180
		// (get) Token: 0x06006312 RID: 25362 RVA: 0x0015B700 File Offset: 0x00159900
		internal override DateTime MemoryCacheExpiration
		{
			get
			{
				return DateTime.UtcNow.AddSeconds(10.0);
			}
		}

		// Token: 0x0400336C RID: 13164
		private HttpCompileException _compileException;
	}
}
