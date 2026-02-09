using System;

namespace System.CodeDom.Compiler
{
	// Token: 0x0200067A RID: 1658
	[AttributeUsage(AttributeTargets.All, Inherited = false, AllowMultiple = false)]
	[__DynamicallyInvokable]
	public sealed class GeneratedCodeAttribute : Attribute
	{
		// Token: 0x06003D21 RID: 15649 RVA: 0x000FB13D File Offset: 0x000F933D
		[__DynamicallyInvokable]
		public GeneratedCodeAttribute(string tool, string version)
		{
			this.tool = tool;
			this.version = version;
		}

		// Token: 0x17000E8E RID: 3726
		// (get) Token: 0x06003D22 RID: 15650 RVA: 0x000FB153 File Offset: 0x000F9353
		[__DynamicallyInvokable]
		public string Tool
		{
			[__DynamicallyInvokable]
			get
			{
				return this.tool;
			}
		}

		// Token: 0x17000E8F RID: 3727
		// (get) Token: 0x06003D23 RID: 15651 RVA: 0x000FB15B File Offset: 0x000F935B
		[__DynamicallyInvokable]
		public string Version
		{
			[__DynamicallyInvokable]
			get
			{
				return this.version;
			}
		}

		// Token: 0x04002C79 RID: 11385
		private readonly string tool;

		// Token: 0x04002C7A RID: 11386
		private readonly string version;
	}
}
