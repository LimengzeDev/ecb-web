using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace System.Net.Http
{
	// Token: 0x02000003 RID: 3
	[DebuggerNonUserCode]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	[CompilerGenerated]
	internal class SysSR
	{
		// Token: 0x06000039 RID: 57 RVA: 0x0000259E File Offset: 0x0000079E
		internal SysSR()
		{
		}

		// Token: 0x17000037 RID: 55
		// (get) Token: 0x0600003A RID: 58 RVA: 0x000025A8 File Offset: 0x000007A8
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(SysSR.resourceMan, null))
				{
					ResourceManager resourceManager = new ResourceManager("System.Net.Http.SysSR", typeof(SysSR).Assembly);
					SysSR.resourceMan = resourceManager;
				}
				return SysSR.resourceMan;
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x0600003B RID: 59 RVA: 0x000025E7 File Offset: 0x000007E7
		// (set) Token: 0x0600003C RID: 60 RVA: 0x000025EE File Offset: 0x000007EE
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static CultureInfo Culture
		{
			get
			{
				return SysSR.resourceCulture;
			}
			set
			{
				SysSR.resourceCulture = value;
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x0600003D RID: 61 RVA: 0x000025F6 File Offset: 0x000007F6
		internal static string net_log_exception
		{
			get
			{
				return SysSR.ResourceManager.GetString("net_log_exception", SysSR.resourceCulture);
			}
		}

		// Token: 0x04000003 RID: 3
		private static ResourceManager resourceMan;

		// Token: 0x04000004 RID: 4
		private static CultureInfo resourceCulture;
	}
}
