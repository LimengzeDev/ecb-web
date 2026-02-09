using System;
using System.Collections.Specialized;
using System.Reflection;
using System.Security.Permissions;
using System.Security.Policy;

namespace System.CodeDom.Compiler
{
	// Token: 0x02000677 RID: 1655
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[Serializable]
	public class CompilerResults
	{
		// Token: 0x06003D05 RID: 15621 RVA: 0x000FAA11 File Offset: 0x000F8C11
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		public CompilerResults(TempFileCollection tempFiles)
		{
			this.tempFiles = tempFiles;
		}

		// Token: 0x17000E86 RID: 3718
		// (get) Token: 0x06003D06 RID: 15622 RVA: 0x000FAA36 File Offset: 0x000F8C36
		// (set) Token: 0x06003D07 RID: 15623 RVA: 0x000FAA3E File Offset: 0x000F8C3E
		public TempFileCollection TempFiles
		{
			[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
			get
			{
				return this.tempFiles;
			}
			[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
			set
			{
				this.tempFiles = value;
			}
		}

		// Token: 0x17000E87 RID: 3719
		// (get) Token: 0x06003D08 RID: 15624 RVA: 0x000FAA48 File Offset: 0x000F8C48
		// (set) Token: 0x06003D09 RID: 15625 RVA: 0x000FAA6C File Offset: 0x000F8C6C
		[Obsolete("CAS policy is obsolete and will be removed in a future release of the .NET Framework. Please see http://go2.microsoft.com/fwlink/?LinkId=131738 for more information.")]
		public Evidence Evidence
		{
			[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
			get
			{
				Evidence result = null;
				if (this.evidence != null)
				{
					result = this.evidence.Clone();
				}
				return result;
			}
			[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
			[SecurityPermission(SecurityAction.Demand, ControlEvidence = true)]
			set
			{
				if (value != null)
				{
					this.evidence = value.Clone();
					return;
				}
				this.evidence = null;
			}
		}

		// Token: 0x17000E88 RID: 3720
		// (get) Token: 0x06003D0A RID: 15626 RVA: 0x000FAA88 File Offset: 0x000F8C88
		// (set) Token: 0x06003D0B RID: 15627 RVA: 0x000FAAD5 File Offset: 0x000F8CD5
		public Assembly CompiledAssembly
		{
			[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.ControlEvidence)]
			get
			{
				if (this.compiledAssembly == null && this.pathToAssembly != null)
				{
					this.compiledAssembly = Assembly.Load(new AssemblyName
					{
						CodeBase = this.pathToAssembly
					}, this.evidence);
				}
				return this.compiledAssembly;
			}
			[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
			set
			{
				this.compiledAssembly = value;
			}
		}

		// Token: 0x17000E89 RID: 3721
		// (get) Token: 0x06003D0C RID: 15628 RVA: 0x000FAADE File Offset: 0x000F8CDE
		public CompilerErrorCollection Errors
		{
			get
			{
				return this.errors;
			}
		}

		// Token: 0x17000E8A RID: 3722
		// (get) Token: 0x06003D0D RID: 15629 RVA: 0x000FAAE6 File Offset: 0x000F8CE6
		public StringCollection Output
		{
			[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
			get
			{
				return this.output;
			}
		}

		// Token: 0x17000E8B RID: 3723
		// (get) Token: 0x06003D0E RID: 15630 RVA: 0x000FAAEE File Offset: 0x000F8CEE
		// (set) Token: 0x06003D0F RID: 15631 RVA: 0x000FAAF6 File Offset: 0x000F8CF6
		public string PathToAssembly
		{
			[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
			get
			{
				return this.pathToAssembly;
			}
			[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
			set
			{
				this.pathToAssembly = value;
			}
		}

		// Token: 0x17000E8C RID: 3724
		// (get) Token: 0x06003D10 RID: 15632 RVA: 0x000FAAFF File Offset: 0x000F8CFF
		// (set) Token: 0x06003D11 RID: 15633 RVA: 0x000FAB07 File Offset: 0x000F8D07
		public int NativeCompilerReturnValue
		{
			get
			{
				return this.nativeCompilerReturnValue;
			}
			[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
			set
			{
				this.nativeCompilerReturnValue = value;
			}
		}

		// Token: 0x04002C70 RID: 11376
		private CompilerErrorCollection errors = new CompilerErrorCollection();

		// Token: 0x04002C71 RID: 11377
		private StringCollection output = new StringCollection();

		// Token: 0x04002C72 RID: 11378
		private Assembly compiledAssembly;

		// Token: 0x04002C73 RID: 11379
		private string pathToAssembly;

		// Token: 0x04002C74 RID: 11380
		private int nativeCompilerReturnValue;

		// Token: 0x04002C75 RID: 11381
		private TempFileCollection tempFiles;

		// Token: 0x04002C76 RID: 11382
		private Evidence evidence;
	}
}
