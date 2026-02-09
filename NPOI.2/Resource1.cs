using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace NPOI
{
	// Token: 0x020000F1 RID: 241
	[DebuggerNonUserCode]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "2.0.0.0")]
	[CompilerGenerated]
	internal class Resource1
	{
		// Token: 0x0600083F RID: 2111 RVA: 0x000134AF File Offset: 0x000116AF
		internal Resource1()
		{
		}

		// Token: 0x170002A4 RID: 676
		// (get) Token: 0x06000840 RID: 2112 RVA: 0x000134B8 File Offset: 0x000116B8
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(Resource1.resourceMan, null))
				{
					ResourceManager resourceManager = new ResourceManager("NPOI.Resource1", typeof(Resource1).Assembly);
					Resource1.resourceMan = resourceManager;
				}
				return Resource1.resourceMan;
			}
		}

		// Token: 0x170002A5 RID: 677
		// (get) Token: 0x06000841 RID: 2113 RVA: 0x000134F7 File Offset: 0x000116F7
		// (set) Token: 0x06000842 RID: 2114 RVA: 0x000134FE File Offset: 0x000116FE
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static CultureInfo Culture
		{
			get
			{
				return Resource1.resourceCulture;
			}
			set
			{
				Resource1.resourceCulture = value;
			}
		}

		// Token: 0x170002A6 RID: 678
		// (get) Token: 0x06000843 RID: 2115 RVA: 0x00013508 File Offset: 0x00011708
		internal static byte[] font_metrics
		{
			get
			{
				object @object = Resource1.ResourceManager.GetObject("font_metrics", Resource1.resourceCulture);
				return (byte[])@object;
			}
		}

		// Token: 0x170002A7 RID: 679
		// (get) Token: 0x06000844 RID: 2116 RVA: 0x00013530 File Offset: 0x00011730
		internal static string functionMetadata
		{
			get
			{
				return Resource1.ResourceManager.GetString("functionMetadata", Resource1.resourceCulture);
			}
		}

		// Token: 0x04000377 RID: 887
		private static ResourceManager resourceMan;

		// Token: 0x04000378 RID: 888
		private static CultureInfo resourceCulture;
	}
}
