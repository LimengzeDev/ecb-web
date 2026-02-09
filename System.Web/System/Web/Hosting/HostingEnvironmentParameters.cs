using System;
using System.Collections.Generic;
using System.Web.Compilation;
using System.Web.Configuration;
using System.Web.Util;

namespace System.Web.Hosting
{
	// Token: 0x020007AB RID: 1963
	[Serializable]
	internal class HostingEnvironmentParameters
	{
		// Token: 0x17001B20 RID: 6944
		// (get) Token: 0x06005D21 RID: 23841 RVA: 0x00142D87 File Offset: 0x00140F87
		// (set) Token: 0x06005D22 RID: 23842 RVA: 0x00142D8F File Offset: 0x00140F8F
		public HostingEnvironmentFlags HostingFlags
		{
			get
			{
				return this._hostingFlags;
			}
			set
			{
				this._hostingFlags = value;
			}
		}

		// Token: 0x17001B21 RID: 6945
		// (get) Token: 0x06005D23 RID: 23843 RVA: 0x00142D98 File Offset: 0x00140F98
		// (set) Token: 0x06005D24 RID: 23844 RVA: 0x00142DA0 File Offset: 0x00140FA0
		public string PrecompilationTargetPhysicalDirectory
		{
			get
			{
				return this._precompTargetPhysicalDir;
			}
			set
			{
				this._precompTargetPhysicalDir = FileUtil.FixUpPhysicalDirectory(value);
			}
		}

		// Token: 0x17001B22 RID: 6946
		// (get) Token: 0x06005D25 RID: 23845 RVA: 0x00142DAE File Offset: 0x00140FAE
		// (set) Token: 0x06005D26 RID: 23846 RVA: 0x00142DB6 File Offset: 0x00140FB6
		public ClientBuildManagerParameter ClientBuildManagerParameter
		{
			get
			{
				return this._clientBuildManagerParameter;
			}
			set
			{
				this._clientBuildManagerParameter = value;
			}
		}

		// Token: 0x17001B23 RID: 6947
		// (get) Token: 0x06005D27 RID: 23847 RVA: 0x00142DBF File Offset: 0x00140FBF
		// (set) Token: 0x06005D28 RID: 23848 RVA: 0x00142DC7 File Offset: 0x00140FC7
		public string IISExpressVersion
		{
			get
			{
				return this._iisExpressVersion;
			}
			set
			{
				this._iisExpressVersion = value;
			}
		}

		// Token: 0x17001B24 RID: 6948
		// (get) Token: 0x06005D29 RID: 23849 RVA: 0x00142DD0 File Offset: 0x00140FD0
		// (set) Token: 0x06005D2A RID: 23850 RVA: 0x00142DD8 File Offset: 0x00140FD8
		public FcnMode FcnMode { get; set; }

		// Token: 0x17001B25 RID: 6949
		// (get) Token: 0x06005D2B RID: 23851 RVA: 0x00142DE1 File Offset: 0x00140FE1
		// (set) Token: 0x06005D2C RID: 23852 RVA: 0x00142DE9 File Offset: 0x00140FE9
		public bool FcnSkipReadAndCacheDacls { get; set; }

		// Token: 0x17001B26 RID: 6950
		// (get) Token: 0x06005D2D RID: 23853 RVA: 0x00142DF2 File Offset: 0x00140FF2
		// (set) Token: 0x06005D2E RID: 23854 RVA: 0x00142DFA File Offset: 0x00140FFA
		public KeyValuePair<string, bool>[] ClrQuirksSwitches { get; set; }

		// Token: 0x040030FC RID: 12540
		private HostingEnvironmentFlags _hostingFlags;

		// Token: 0x040030FD RID: 12541
		private ClientBuildManagerParameter _clientBuildManagerParameter;

		// Token: 0x040030FE RID: 12542
		private string _precompTargetPhysicalDir;

		// Token: 0x040030FF RID: 12543
		private string _iisExpressVersion;
	}
}
