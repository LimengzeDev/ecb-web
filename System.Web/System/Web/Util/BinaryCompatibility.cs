using System;
using System.Runtime.Versioning;

namespace System.Web.Util
{
	// Token: 0x020001C5 RID: 453
	internal sealed class BinaryCompatibility
	{
		// Token: 0x0600173B RID: 5947 RVA: 0x000490C4 File Offset: 0x000472C4
		static BinaryCompatibility()
		{
			TelemetryLogger.LogTargetFramework(BinaryCompatibility.Current.TargetFramework);
		}

		// Token: 0x0600173C RID: 5948 RVA: 0x000490F4 File Offset: 0x000472F4
		public BinaryCompatibility(FrameworkName frameworkName)
		{
			Version version = VersionUtil.FrameworkDefault;
			if (frameworkName != null && frameworkName.Identifier == ".NETFramework")
			{
				version = frameworkName.Version;
			}
			this.TargetFramework = version;
			this.TargetsAtLeastFramework45 = (version >= VersionUtil.Framework45);
			this.TargetsAtLeastFramework451 = (version >= VersionUtil.Framework451);
			this.TargetsAtLeastFramework452 = (version >= VersionUtil.Framework452);
			this.TargetsAtLeastFramework46 = (version >= VersionUtil.Framework46);
			this.TargetsAtLeastFramework461 = (version >= VersionUtil.Framework461);
			this.TargetsAtLeastFramework463 = (version >= VersionUtil.Framework463);
			this.TargetsAtLeastFramework472 = (version >= VersionUtil.Framework472);
			this.TargetsAtLeastFramework48 = (version >= VersionUtil.Framework48);
		}

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x0600173D RID: 5949 RVA: 0x000491BE File Offset: 0x000473BE
		// (set) Token: 0x0600173E RID: 5950 RVA: 0x000491C6 File Offset: 0x000473C6
		public bool TargetsAtLeastFramework45 { get; private set; }

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x0600173F RID: 5951 RVA: 0x000491CF File Offset: 0x000473CF
		// (set) Token: 0x06001740 RID: 5952 RVA: 0x000491D7 File Offset: 0x000473D7
		public bool TargetsAtLeastFramework451 { get; private set; }

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x06001741 RID: 5953 RVA: 0x000491E0 File Offset: 0x000473E0
		// (set) Token: 0x06001742 RID: 5954 RVA: 0x000491E8 File Offset: 0x000473E8
		public bool TargetsAtLeastFramework452 { get; private set; }

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x06001743 RID: 5955 RVA: 0x000491F1 File Offset: 0x000473F1
		// (set) Token: 0x06001744 RID: 5956 RVA: 0x000491F9 File Offset: 0x000473F9
		public bool TargetsAtLeastFramework46 { get; private set; }

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x06001745 RID: 5957 RVA: 0x00049202 File Offset: 0x00047402
		// (set) Token: 0x06001746 RID: 5958 RVA: 0x0004920A File Offset: 0x0004740A
		public bool TargetsAtLeastFramework461 { get; private set; }

		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x06001747 RID: 5959 RVA: 0x00049213 File Offset: 0x00047413
		// (set) Token: 0x06001748 RID: 5960 RVA: 0x0004921B File Offset: 0x0004741B
		public bool TargetsAtLeastFramework463 { get; private set; }

		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x06001749 RID: 5961 RVA: 0x00049224 File Offset: 0x00047424
		// (set) Token: 0x0600174A RID: 5962 RVA: 0x0004922C File Offset: 0x0004742C
		public bool TargetsAtLeastFramework472 { get; private set; }

		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x0600174B RID: 5963 RVA: 0x00049235 File Offset: 0x00047435
		// (set) Token: 0x0600174C RID: 5964 RVA: 0x0004923D File Offset: 0x0004743D
		public bool TargetsAtLeastFramework48 { get; private set; }

		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x0600174D RID: 5965 RVA: 0x00049246 File Offset: 0x00047446
		// (set) Token: 0x0600174E RID: 5966 RVA: 0x0004924E File Offset: 0x0004744E
		public Version TargetFramework { get; private set; }

		// Token: 0x040016F1 RID: 5873
		internal const string TargetFrameworkKey = "ASPNET_TARGETFRAMEWORK";

		// Token: 0x040016F2 RID: 5874
		public static readonly BinaryCompatibility Current = new BinaryCompatibility(AppDomain.CurrentDomain.GetData("ASPNET_TARGETFRAMEWORK") as FrameworkName);
	}
}
