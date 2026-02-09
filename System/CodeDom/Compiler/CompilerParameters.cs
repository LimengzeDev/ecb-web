using System;
using System.Collections.Specialized;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security.Permissions;
using System.Security.Policy;
using Microsoft.Win32.SafeHandles;

namespace System.CodeDom.Compiler
{
	// Token: 0x02000676 RID: 1654
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[Serializable]
	public class CompilerParameters
	{
		// Token: 0x06003CE3 RID: 15587 RVA: 0x000FA824 File Offset: 0x000F8A24
		public CompilerParameters() : this(null, null)
		{
		}

		// Token: 0x06003CE4 RID: 15588 RVA: 0x000FA82E File Offset: 0x000F8A2E
		public CompilerParameters(string[] assemblyNames) : this(assemblyNames, null, false)
		{
		}

		// Token: 0x06003CE5 RID: 15589 RVA: 0x000FA839 File Offset: 0x000F8A39
		public CompilerParameters(string[] assemblyNames, string outputName) : this(assemblyNames, outputName, false)
		{
		}

		// Token: 0x06003CE6 RID: 15590 RVA: 0x000FA844 File Offset: 0x000F8A44
		public CompilerParameters(string[] assemblyNames, string outputName, bool includeDebugInformation)
		{
			if (assemblyNames != null)
			{
				this.ReferencedAssemblies.AddRange(assemblyNames);
			}
			this.outputName = outputName;
			this.includeDebugInformation = includeDebugInformation;
		}

		// Token: 0x17000E75 RID: 3701
		// (get) Token: 0x06003CE7 RID: 15591 RVA: 0x000FA8A7 File Offset: 0x000F8AA7
		// (set) Token: 0x06003CE8 RID: 15592 RVA: 0x000FA8AF File Offset: 0x000F8AAF
		public string CoreAssemblyFileName
		{
			get
			{
				return this.coreAssemblyFileName;
			}
			set
			{
				this.coreAssemblyFileName = value;
			}
		}

		// Token: 0x17000E76 RID: 3702
		// (get) Token: 0x06003CE9 RID: 15593 RVA: 0x000FA8B8 File Offset: 0x000F8AB8
		// (set) Token: 0x06003CEA RID: 15594 RVA: 0x000FA8C0 File Offset: 0x000F8AC0
		public bool GenerateExecutable
		{
			get
			{
				return this.generateExecutable;
			}
			set
			{
				this.generateExecutable = value;
			}
		}

		// Token: 0x17000E77 RID: 3703
		// (get) Token: 0x06003CEB RID: 15595 RVA: 0x000FA8C9 File Offset: 0x000F8AC9
		// (set) Token: 0x06003CEC RID: 15596 RVA: 0x000FA8D1 File Offset: 0x000F8AD1
		public bool GenerateInMemory
		{
			get
			{
				return this.generateInMemory;
			}
			set
			{
				this.generateInMemory = value;
			}
		}

		// Token: 0x17000E78 RID: 3704
		// (get) Token: 0x06003CED RID: 15597 RVA: 0x000FA8DA File Offset: 0x000F8ADA
		public StringCollection ReferencedAssemblies
		{
			get
			{
				return this.assemblyNames;
			}
		}

		// Token: 0x17000E79 RID: 3705
		// (get) Token: 0x06003CEE RID: 15598 RVA: 0x000FA8E2 File Offset: 0x000F8AE2
		// (set) Token: 0x06003CEF RID: 15599 RVA: 0x000FA8EA File Offset: 0x000F8AEA
		public string MainClass
		{
			get
			{
				return this.mainClass;
			}
			set
			{
				this.mainClass = value;
			}
		}

		// Token: 0x17000E7A RID: 3706
		// (get) Token: 0x06003CF0 RID: 15600 RVA: 0x000FA8F3 File Offset: 0x000F8AF3
		// (set) Token: 0x06003CF1 RID: 15601 RVA: 0x000FA8FB File Offset: 0x000F8AFB
		public string OutputAssembly
		{
			get
			{
				return this.outputName;
			}
			set
			{
				this.outputName = value;
			}
		}

		// Token: 0x17000E7B RID: 3707
		// (get) Token: 0x06003CF2 RID: 15602 RVA: 0x000FA904 File Offset: 0x000F8B04
		// (set) Token: 0x06003CF3 RID: 15603 RVA: 0x000FA91F File Offset: 0x000F8B1F
		public TempFileCollection TempFiles
		{
			get
			{
				if (this.tempFiles == null)
				{
					this.tempFiles = new TempFileCollection();
				}
				return this.tempFiles;
			}
			set
			{
				this.tempFiles = value;
			}
		}

		// Token: 0x17000E7C RID: 3708
		// (get) Token: 0x06003CF4 RID: 15604 RVA: 0x000FA928 File Offset: 0x000F8B28
		// (set) Token: 0x06003CF5 RID: 15605 RVA: 0x000FA930 File Offset: 0x000F8B30
		public bool IncludeDebugInformation
		{
			get
			{
				return this.includeDebugInformation;
			}
			set
			{
				this.includeDebugInformation = value;
			}
		}

		// Token: 0x17000E7D RID: 3709
		// (get) Token: 0x06003CF6 RID: 15606 RVA: 0x000FA939 File Offset: 0x000F8B39
		// (set) Token: 0x06003CF7 RID: 15607 RVA: 0x000FA941 File Offset: 0x000F8B41
		public bool TreatWarningsAsErrors
		{
			get
			{
				return this.treatWarningsAsErrors;
			}
			set
			{
				this.treatWarningsAsErrors = value;
			}
		}

		// Token: 0x17000E7E RID: 3710
		// (get) Token: 0x06003CF8 RID: 15608 RVA: 0x000FA94A File Offset: 0x000F8B4A
		// (set) Token: 0x06003CF9 RID: 15609 RVA: 0x000FA952 File Offset: 0x000F8B52
		public int WarningLevel
		{
			get
			{
				return this.warningLevel;
			}
			set
			{
				this.warningLevel = value;
			}
		}

		// Token: 0x17000E7F RID: 3711
		// (get) Token: 0x06003CFA RID: 15610 RVA: 0x000FA95B File Offset: 0x000F8B5B
		// (set) Token: 0x06003CFB RID: 15611 RVA: 0x000FA963 File Offset: 0x000F8B63
		public string CompilerOptions
		{
			get
			{
				return this.compilerOptions;
			}
			set
			{
				this.compilerOptions = value;
			}
		}

		// Token: 0x17000E80 RID: 3712
		// (get) Token: 0x06003CFC RID: 15612 RVA: 0x000FA96C File Offset: 0x000F8B6C
		// (set) Token: 0x06003CFD RID: 15613 RVA: 0x000FA974 File Offset: 0x000F8B74
		public string Win32Resource
		{
			get
			{
				return this.win32Resource;
			}
			set
			{
				this.win32Resource = value;
			}
		}

		// Token: 0x17000E81 RID: 3713
		// (get) Token: 0x06003CFE RID: 15614 RVA: 0x000FA97D File Offset: 0x000F8B7D
		[ComVisible(false)]
		public StringCollection EmbeddedResources
		{
			get
			{
				return this.embeddedResources;
			}
		}

		// Token: 0x17000E82 RID: 3714
		// (get) Token: 0x06003CFF RID: 15615 RVA: 0x000FA985 File Offset: 0x000F8B85
		[ComVisible(false)]
		public StringCollection LinkedResources
		{
			get
			{
				return this.linkedResources;
			}
		}

		// Token: 0x17000E83 RID: 3715
		// (get) Token: 0x06003D00 RID: 15616 RVA: 0x000FA98D File Offset: 0x000F8B8D
		// (set) Token: 0x06003D01 RID: 15617 RVA: 0x000FA9A8 File Offset: 0x000F8BA8
		public IntPtr UserToken
		{
			get
			{
				if (this.userToken != null)
				{
					return this.userToken.DangerousGetHandle();
				}
				return IntPtr.Zero;
			}
			set
			{
				if (this.userToken != null)
				{
					this.userToken.Close();
				}
				this.userToken = new SafeUserTokenHandle(value, false);
			}
		}

		// Token: 0x17000E84 RID: 3716
		// (get) Token: 0x06003D02 RID: 15618 RVA: 0x000FA9CA File Offset: 0x000F8BCA
		internal SafeUserTokenHandle SafeUserToken
		{
			get
			{
				return this.userToken;
			}
		}

		// Token: 0x17000E85 RID: 3717
		// (get) Token: 0x06003D03 RID: 15619 RVA: 0x000FA9D4 File Offset: 0x000F8BD4
		// (set) Token: 0x06003D04 RID: 15620 RVA: 0x000FA9F8 File Offset: 0x000F8BF8
		[Obsolete("CAS policy is obsolete and will be removed in a future release of the .NET Framework. Please see http://go2.microsoft.com/fwlink/?LinkId=131738 for more information.")]
		public Evidence Evidence
		{
			get
			{
				Evidence result = null;
				if (this.evidence != null)
				{
					result = this.evidence.Clone();
				}
				return result;
			}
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

		// Token: 0x04002C60 RID: 11360
		[OptionalField]
		private string coreAssemblyFileName = string.Empty;

		// Token: 0x04002C61 RID: 11361
		private StringCollection assemblyNames = new StringCollection();

		// Token: 0x04002C62 RID: 11362
		[OptionalField]
		private StringCollection embeddedResources = new StringCollection();

		// Token: 0x04002C63 RID: 11363
		[OptionalField]
		private StringCollection linkedResources = new StringCollection();

		// Token: 0x04002C64 RID: 11364
		private string outputName;

		// Token: 0x04002C65 RID: 11365
		private string mainClass;

		// Token: 0x04002C66 RID: 11366
		private bool generateInMemory;

		// Token: 0x04002C67 RID: 11367
		private bool includeDebugInformation;

		// Token: 0x04002C68 RID: 11368
		private int warningLevel = -1;

		// Token: 0x04002C69 RID: 11369
		private string compilerOptions;

		// Token: 0x04002C6A RID: 11370
		private string win32Resource;

		// Token: 0x04002C6B RID: 11371
		private bool treatWarningsAsErrors;

		// Token: 0x04002C6C RID: 11372
		private bool generateExecutable;

		// Token: 0x04002C6D RID: 11373
		private TempFileCollection tempFiles;

		// Token: 0x04002C6E RID: 11374
		[NonSerialized]
		private SafeUserTokenHandle userToken;

		// Token: 0x04002C6F RID: 11375
		private Evidence evidence;
	}
}
