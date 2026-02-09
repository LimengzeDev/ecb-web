using System;
using System.Configuration;
using System.Web.Util;

namespace System.Web.Configuration
{
	// Token: 0x02000772 RID: 1906
	public sealed class WebConfigurationFileMap : ConfigurationFileMap
	{
		// Token: 0x06005BC4 RID: 23492 RVA: 0x0013DAAE File Offset: 0x0013BCAE
		public WebConfigurationFileMap()
		{
			this._site = string.Empty;
			this._virtualDirectoryMapping = new VirtualDirectoryMappingCollection();
		}

		// Token: 0x06005BC5 RID: 23493 RVA: 0x0013DACC File Offset: 0x0013BCCC
		private WebConfigurationFileMap(string machineConfigFileName, string site, VirtualDirectoryMappingCollection VirtualDirectoryMapping) : base(machineConfigFileName)
		{
			this._site = site;
			this._virtualDirectoryMapping = VirtualDirectoryMapping;
		}

		// Token: 0x06005BC6 RID: 23494 RVA: 0x0013DAE3 File Offset: 0x0013BCE3
		public WebConfigurationFileMap(string machineConfigFileName) : base(machineConfigFileName)
		{
			this._site = string.Empty;
			this._virtualDirectoryMapping = new VirtualDirectoryMappingCollection();
		}

		// Token: 0x06005BC7 RID: 23495 RVA: 0x0013DB04 File Offset: 0x0013BD04
		public override object Clone()
		{
			VirtualDirectoryMappingCollection virtualDirectoryMapping = this._virtualDirectoryMapping.Clone();
			return new WebConfigurationFileMap(base.MachineConfigFilename, this._site, virtualDirectoryMapping);
		}

		// Token: 0x17001AE1 RID: 6881
		// (get) Token: 0x06005BC8 RID: 23496 RVA: 0x0013DB2F File Offset: 0x0013BD2F
		// (set) Token: 0x06005BC9 RID: 23497 RVA: 0x0013DB37 File Offset: 0x0013BD37
		internal string Site
		{
			get
			{
				return this._site;
			}
			set
			{
				if (!WebConfigurationHost.IsValidSiteArgument(value))
				{
					throw ExceptionUtil.PropertyInvalid("Site");
				}
				this._site = value;
			}
		}

		// Token: 0x17001AE2 RID: 6882
		// (get) Token: 0x06005BCA RID: 23498 RVA: 0x0013DB53 File Offset: 0x0013BD53
		public VirtualDirectoryMappingCollection VirtualDirectories
		{
			get
			{
				return this._virtualDirectoryMapping;
			}
		}

		// Token: 0x0400304C RID: 12364
		private string _site;

		// Token: 0x0400304D RID: 12365
		private VirtualDirectoryMappingCollection _virtualDirectoryMapping;
	}
}
