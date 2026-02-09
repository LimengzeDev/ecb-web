using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Runtime.CompilerServices;

namespace System.Web.Http.Properties
{
	// Token: 0x0200011E RID: 286
	[DebuggerNonUserCode]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	[CompilerGenerated]
	internal class CommonWebApiResources
	{
		// Token: 0x06000719 RID: 1817 RVA: 0x0001A02C File Offset: 0x0001822C
		internal CommonWebApiResources()
		{
		}

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x0600071A RID: 1818 RVA: 0x0001A044 File Offset: 0x00018244
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(CommonWebApiResources.resourceMan, null))
				{
					string text = (from s in Assembly.GetExecutingAssembly().GetManifestResourceNames()
					where s.EndsWith("CommonWebApiResources.resources", StringComparison.OrdinalIgnoreCase)
					select s).Single<string>();
					text = text.Substring(0, text.Length - 10);
					ResourceManager resourceManager = new ResourceManager(text, typeof(CommonWebApiResources).Assembly);
					CommonWebApiResources.resourceMan = resourceManager;
				}
				return CommonWebApiResources.resourceMan;
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x0600071B RID: 1819 RVA: 0x0001A0C2 File Offset: 0x000182C2
		// (set) Token: 0x0600071C RID: 1820 RVA: 0x0001A0C9 File Offset: 0x000182C9
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static CultureInfo Culture
		{
			get
			{
				return CommonWebApiResources.resourceCulture;
			}
			set
			{
				CommonWebApiResources.resourceCulture = value;
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x0600071D RID: 1821 RVA: 0x0001A0D1 File Offset: 0x000182D1
		internal static string ArgumentInvalidAbsoluteUri
		{
			get
			{
				return CommonWebApiResources.ResourceManager.GetString("ArgumentInvalidAbsoluteUri", CommonWebApiResources.resourceCulture);
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x0600071E RID: 1822 RVA: 0x0001A0E7 File Offset: 0x000182E7
		internal static string ArgumentInvalidHttpUriScheme
		{
			get
			{
				return CommonWebApiResources.ResourceManager.GetString("ArgumentInvalidHttpUriScheme", CommonWebApiResources.resourceCulture);
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x0600071F RID: 1823 RVA: 0x0001A0FD File Offset: 0x000182FD
		internal static string ArgumentMustBeGreaterThanOrEqualTo
		{
			get
			{
				return CommonWebApiResources.ResourceManager.GetString("ArgumentMustBeGreaterThanOrEqualTo", CommonWebApiResources.resourceCulture);
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000720 RID: 1824 RVA: 0x0001A113 File Offset: 0x00018313
		internal static string ArgumentMustBeLessThanOrEqualTo
		{
			get
			{
				return CommonWebApiResources.ResourceManager.GetString("ArgumentMustBeLessThanOrEqualTo", CommonWebApiResources.resourceCulture);
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000721 RID: 1825 RVA: 0x0001A129 File Offset: 0x00018329
		internal static string ArgumentNullOrEmpty
		{
			get
			{
				return CommonWebApiResources.ResourceManager.GetString("ArgumentNullOrEmpty", CommonWebApiResources.resourceCulture);
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000722 RID: 1826 RVA: 0x0001A13F File Offset: 0x0001833F
		internal static string ArgumentUriHasQueryOrFragment
		{
			get
			{
				return CommonWebApiResources.ResourceManager.GetString("ArgumentUriHasQueryOrFragment", CommonWebApiResources.resourceCulture);
			}
		}

		// Token: 0x04000226 RID: 550
		private static ResourceManager resourceMan;

		// Token: 0x04000227 RID: 551
		private static CultureInfo resourceCulture;
	}
}
