using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;

namespace System.Diagnostics
{
	// Token: 0x020004FA RID: 1274
	[Designer("System.Diagnostics.Design.ProcessModuleDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class ProcessModule : Component
	{
		// Token: 0x0600304B RID: 12363 RVA: 0x000DAE1C File Offset: 0x000D901C
		internal ProcessModule(ModuleInfo moduleInfo)
		{
			this.moduleInfo = moduleInfo;
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600304C RID: 12364 RVA: 0x000DAE31 File Offset: 0x000D9031
		internal void EnsureNtProcessInfo()
		{
			if (Environment.OSVersion.Platform != PlatformID.Win32NT)
			{
				throw new PlatformNotSupportedException(SR.GetString("WinNTRequired"));
			}
		}

		// Token: 0x17000BC3 RID: 3011
		// (get) Token: 0x0600304D RID: 12365 RVA: 0x000DAE50 File Offset: 0x000D9050
		[MonitoringDescription("ProcModModuleName")]
		public string ModuleName
		{
			get
			{
				return this.moduleInfo.baseName;
			}
		}

		// Token: 0x17000BC4 RID: 3012
		// (get) Token: 0x0600304E RID: 12366 RVA: 0x000DAE5D File Offset: 0x000D905D
		[MonitoringDescription("ProcModFileName")]
		public string FileName
		{
			get
			{
				return this.moduleInfo.fileName;
			}
		}

		// Token: 0x17000BC5 RID: 3013
		// (get) Token: 0x0600304F RID: 12367 RVA: 0x000DAE6A File Offset: 0x000D906A
		[MonitoringDescription("ProcModBaseAddress")]
		public IntPtr BaseAddress
		{
			get
			{
				return this.moduleInfo.baseOfDll;
			}
		}

		// Token: 0x17000BC6 RID: 3014
		// (get) Token: 0x06003050 RID: 12368 RVA: 0x000DAE77 File Offset: 0x000D9077
		[MonitoringDescription("ProcModModuleMemorySize")]
		public int ModuleMemorySize
		{
			get
			{
				return this.moduleInfo.sizeOfImage;
			}
		}

		// Token: 0x17000BC7 RID: 3015
		// (get) Token: 0x06003051 RID: 12369 RVA: 0x000DAE84 File Offset: 0x000D9084
		[MonitoringDescription("ProcModEntryPointAddress")]
		public IntPtr EntryPointAddress
		{
			get
			{
				this.EnsureNtProcessInfo();
				return this.moduleInfo.entryPoint;
			}
		}

		// Token: 0x17000BC8 RID: 3016
		// (get) Token: 0x06003052 RID: 12370 RVA: 0x000DAE97 File Offset: 0x000D9097
		[Browsable(false)]
		public FileVersionInfo FileVersionInfo
		{
			get
			{
				if (this.fileVersionInfo == null)
				{
					this.fileVersionInfo = FileVersionInfo.GetVersionInfo(this.FileName);
				}
				return this.fileVersionInfo;
			}
		}

		// Token: 0x06003053 RID: 12371 RVA: 0x000DAEB8 File Offset: 0x000D90B8
		public override string ToString()
		{
			return string.Format(CultureInfo.CurrentCulture, "{0} ({1})", new object[]
			{
				base.ToString(),
				this.ModuleName
			});
		}

		// Token: 0x04002872 RID: 10354
		internal ModuleInfo moduleInfo;

		// Token: 0x04002873 RID: 10355
		private FileVersionInfo fileVersionInfo;
	}
}
