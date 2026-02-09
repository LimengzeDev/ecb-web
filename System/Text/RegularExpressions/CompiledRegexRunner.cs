using System;

namespace System.Text.RegularExpressions
{
	// Token: 0x020006A7 RID: 1703
	internal sealed class CompiledRegexRunner : RegexRunner
	{
		// Token: 0x06003FBC RID: 16316 RVA: 0x0010BD91 File Offset: 0x00109F91
		internal CompiledRegexRunner()
		{
		}

		// Token: 0x06003FBD RID: 16317 RVA: 0x0010BD99 File Offset: 0x00109F99
		internal void SetDelegates(NoParamDelegate go, FindFirstCharDelegate firstChar, NoParamDelegate trackCount)
		{
			this.goMethod = go;
			this.findFirstCharMethod = firstChar;
			this.initTrackCountMethod = trackCount;
		}

		// Token: 0x06003FBE RID: 16318 RVA: 0x0010BDB0 File Offset: 0x00109FB0
		protected override void Go()
		{
			this.goMethod(this);
		}

		// Token: 0x06003FBF RID: 16319 RVA: 0x0010BDBE File Offset: 0x00109FBE
		protected override bool FindFirstChar()
		{
			return this.findFirstCharMethod(this);
		}

		// Token: 0x06003FC0 RID: 16320 RVA: 0x0010BDCC File Offset: 0x00109FCC
		protected override void InitTrackCount()
		{
			this.initTrackCountMethod(this);
		}

		// Token: 0x04002E67 RID: 11879
		private NoParamDelegate goMethod;

		// Token: 0x04002E68 RID: 11880
		private FindFirstCharDelegate findFirstCharMethod;

		// Token: 0x04002E69 RID: 11881
		private NoParamDelegate initTrackCountMethod;
	}
}
