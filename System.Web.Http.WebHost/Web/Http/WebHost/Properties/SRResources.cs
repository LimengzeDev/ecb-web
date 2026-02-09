using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace System.Web.Http.WebHost.Properties
{
	// Token: 0x02000021 RID: 33
	[CompilerGenerated]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	[DebuggerNonUserCode]
	internal class SRResources
	{
		// Token: 0x060000CF RID: 207 RVA: 0x00005097 File Offset: 0x00003297
		internal SRResources()
		{
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x060000D0 RID: 208 RVA: 0x000050A0 File Offset: 0x000032A0
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(SRResources.resourceMan, null))
				{
					ResourceManager resourceManager = new ResourceManager("System.Web.Http.WebHost.Properties.SRResources", typeof(SRResources).Assembly);
					SRResources.resourceMan = resourceManager;
				}
				return SRResources.resourceMan;
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x060000D1 RID: 209 RVA: 0x000050DF File Offset: 0x000032DF
		// (set) Token: 0x060000D2 RID: 210 RVA: 0x000050E6 File Offset: 0x000032E6
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static CultureInfo Culture
		{
			get
			{
				return SRResources.resourceCulture;
			}
			set
			{
				SRResources.resourceCulture = value;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x060000D3 RID: 211 RVA: 0x000050EE File Offset: 0x000032EE
		internal static string ProcessRequestNotSupported
		{
			get
			{
				return SRResources.ResourceManager.GetString("ProcessRequestNotSupported", SRResources.resourceCulture);
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x00005104 File Offset: 0x00003304
		internal static string RouteCollectionNotSupported
		{
			get
			{
				return SRResources.ResourceManager.GetString("RouteCollectionNotSupported", SRResources.resourceCulture);
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x060000D5 RID: 213 RVA: 0x0000511A File Offset: 0x0000331A
		internal static string RouteCollectionOutOfRange
		{
			get
			{
				return SRResources.ResourceManager.GetString("RouteCollectionOutOfRange", SRResources.resourceCulture);
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x060000D6 RID: 214 RVA: 0x00005130 File Offset: 0x00003330
		internal static string RouteCollectionUseDirectly
		{
			get
			{
				return SRResources.ResourceManager.GetString("RouteCollectionUseDirectly", SRResources.resourceCulture);
			}
		}

		// Token: 0x1700002E RID: 46
		// (get) Token: 0x060000D7 RID: 215 RVA: 0x00005146 File Offset: 0x00003346
		internal static string Serialize_Response_Failed
		{
			get
			{
				return SRResources.ResourceManager.GetString("Serialize_Response_Failed", SRResources.resourceCulture);
			}
		}

		// Token: 0x1700002F RID: 47
		// (get) Token: 0x060000D8 RID: 216 RVA: 0x0000515C File Offset: 0x0000335C
		internal static string Serialize_Response_Failed_MediaType
		{
			get
			{
				return SRResources.ResourceManager.GetString("Serialize_Response_Failed_MediaType", SRResources.resourceCulture);
			}
		}

		// Token: 0x17000030 RID: 48
		// (get) Token: 0x060000D9 RID: 217 RVA: 0x00005172 File Offset: 0x00003372
		internal static string TypeCache_DoNotModify
		{
			get
			{
				return SRResources.ResourceManager.GetString("TypeCache_DoNotModify", SRResources.resourceCulture);
			}
		}

		// Token: 0x04000026 RID: 38
		private static ResourceManager resourceMan;

		// Token: 0x04000027 RID: 39
		private static CultureInfo resourceCulture;
	}
}
