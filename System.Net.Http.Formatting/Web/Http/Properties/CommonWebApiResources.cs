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
	// Token: 0x0200006C RID: 108
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	[CompilerGenerated]
	[DebuggerNonUserCode]
	internal class CommonWebApiResources
	{
		// Token: 0x0600031F RID: 799 RVA: 0x0000E1BC File Offset: 0x0000C3BC
		internal CommonWebApiResources()
		{
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000320 RID: 800 RVA: 0x0000E1D4 File Offset: 0x0000C3D4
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

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000321 RID: 801 RVA: 0x0000E252 File Offset: 0x0000C452
		// (set) Token: 0x06000322 RID: 802 RVA: 0x0000E259 File Offset: 0x0000C459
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

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x06000323 RID: 803 RVA: 0x0000E261 File Offset: 0x0000C461
		internal static string ArgumentInvalidAbsoluteUri
		{
			get
			{
				return CommonWebApiResources.ResourceManager.GetString("ArgumentInvalidAbsoluteUri", CommonWebApiResources.resourceCulture);
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x06000324 RID: 804 RVA: 0x0000E277 File Offset: 0x0000C477
		internal static string ArgumentInvalidHttpUriScheme
		{
			get
			{
				return CommonWebApiResources.ResourceManager.GetString("ArgumentInvalidHttpUriScheme", CommonWebApiResources.resourceCulture);
			}
		}

		// Token: 0x170000BB RID: 187
		// (get) Token: 0x06000325 RID: 805 RVA: 0x0000E28D File Offset: 0x0000C48D
		internal static string ArgumentMustBeGreaterThanOrEqualTo
		{
			get
			{
				return CommonWebApiResources.ResourceManager.GetString("ArgumentMustBeGreaterThanOrEqualTo", CommonWebApiResources.resourceCulture);
			}
		}

		// Token: 0x170000BC RID: 188
		// (get) Token: 0x06000326 RID: 806 RVA: 0x0000E2A3 File Offset: 0x0000C4A3
		internal static string ArgumentMustBeLessThanOrEqualTo
		{
			get
			{
				return CommonWebApiResources.ResourceManager.GetString("ArgumentMustBeLessThanOrEqualTo", CommonWebApiResources.resourceCulture);
			}
		}

		// Token: 0x170000BD RID: 189
		// (get) Token: 0x06000327 RID: 807 RVA: 0x0000E2B9 File Offset: 0x0000C4B9
		internal static string ArgumentNullOrEmpty
		{
			get
			{
				return CommonWebApiResources.ResourceManager.GetString("ArgumentNullOrEmpty", CommonWebApiResources.resourceCulture);
			}
		}

		// Token: 0x170000BE RID: 190
		// (get) Token: 0x06000328 RID: 808 RVA: 0x0000E2CF File Offset: 0x0000C4CF
		internal static string ArgumentUriHasQueryOrFragment
		{
			get
			{
				return CommonWebApiResources.ResourceManager.GetString("ArgumentUriHasQueryOrFragment", CommonWebApiResources.resourceCulture);
			}
		}

		// Token: 0x04000178 RID: 376
		private static ResourceManager resourceMan;

		// Token: 0x04000179 RID: 377
		private static CultureInfo resourceCulture;
	}
}
