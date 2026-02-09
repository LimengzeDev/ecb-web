using System;
using System.Configuration;
using System.Configuration.Internal;
using System.Security.Permissions;

namespace System.Web.Configuration
{
	// Token: 0x0200074D RID: 1869
	internal class RuntimeConfigLKG : RuntimeConfig
	{
		// Token: 0x06005A37 RID: 23095 RVA: 0x0013A54C File Offset: 0x0013874C
		internal RuntimeConfigLKG(IInternalConfigRecord configRecord) : base(configRecord, true)
		{
		}

		// Token: 0x06005A38 RID: 23096 RVA: 0x0013A558 File Offset: 0x00138758
		[ConfigurationPermission(SecurityAction.Assert, Unrestricted = true)]
		protected override object GetSectionObject(string sectionName)
		{
			if (this._configRecord != null)
			{
				return this._configRecord.GetLkgSection(sectionName);
			}
			object result;
			try
			{
				result = ConfigurationManager.GetSection(sectionName);
			}
			catch
			{
				result = null;
			}
			return result;
		}
	}
}
