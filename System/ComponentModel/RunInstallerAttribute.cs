using System;

namespace System.ComponentModel
{
	// Token: 0x020005A5 RID: 1445
	[AttributeUsage(AttributeTargets.Class)]
	public class RunInstallerAttribute : Attribute
	{
		// Token: 0x060035F9 RID: 13817 RVA: 0x000EB94B File Offset: 0x000E9B4B
		public RunInstallerAttribute(bool runInstaller)
		{
			this.runInstaller = runInstaller;
		}

		// Token: 0x17000D25 RID: 3365
		// (get) Token: 0x060035FA RID: 13818 RVA: 0x000EB95A File Offset: 0x000E9B5A
		public bool RunInstaller
		{
			get
			{
				return this.runInstaller;
			}
		}

		// Token: 0x060035FB RID: 13819 RVA: 0x000EB964 File Offset: 0x000E9B64
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			RunInstallerAttribute runInstallerAttribute = obj as RunInstallerAttribute;
			return runInstallerAttribute != null && runInstallerAttribute.RunInstaller == this.runInstaller;
		}

		// Token: 0x060035FC RID: 13820 RVA: 0x000EB991 File Offset: 0x000E9B91
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x060035FD RID: 13821 RVA: 0x000EB999 File Offset: 0x000E9B99
		public override bool IsDefaultAttribute()
		{
			return this.Equals(RunInstallerAttribute.Default);
		}

		// Token: 0x04002A71 RID: 10865
		private bool runInstaller;

		// Token: 0x04002A72 RID: 10866
		public static readonly RunInstallerAttribute Yes = new RunInstallerAttribute(true);

		// Token: 0x04002A73 RID: 10867
		public static readonly RunInstallerAttribute No = new RunInstallerAttribute(false);

		// Token: 0x04002A74 RID: 10868
		public static readonly RunInstallerAttribute Default = RunInstallerAttribute.No;
	}
}
