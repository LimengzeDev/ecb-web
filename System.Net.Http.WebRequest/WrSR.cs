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
	[CompilerGenerated]
	[DebuggerNonUserCode]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	internal class WrSR
	{
		// Token: 0x06000016 RID: 22 RVA: 0x000022F7 File Offset: 0x000004F7
		internal WrSR()
		{
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000017 RID: 23 RVA: 0x00002300 File Offset: 0x00000500
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(WrSR.resourceMan, null))
				{
					ResourceManager resourceManager = new ResourceManager("System.Net.Http.WrSR", typeof(WrSR).Assembly);
					WrSR.resourceMan = resourceManager;
				}
				return WrSR.resourceMan;
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000018 RID: 24 RVA: 0x0000233F File Offset: 0x0000053F
		// (set) Token: 0x06000019 RID: 25 RVA: 0x00002346 File Offset: 0x00000546
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static CultureInfo Culture
		{
			get
			{
				return WrSR.resourceCulture;
			}
			set
			{
				WrSR.resourceCulture = value;
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001A RID: 26 RVA: 0x0000234E File Offset: 0x0000054E
		internal static string net_http_invalid_enable_first
		{
			get
			{
				return WrSR.ResourceManager.GetString("net_http_invalid_enable_first", WrSR.resourceCulture);
			}
		}

		// Token: 0x04000009 RID: 9
		private static ResourceManager resourceMan;

		// Token: 0x0400000A RID: 10
		private static CultureInfo resourceCulture;
	}
}
