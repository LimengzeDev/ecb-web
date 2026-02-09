using System;
using System.Configuration;
using System.Configuration.Internal;

namespace System.Web.Configuration
{
	// Token: 0x020006D3 RID: 1747
	internal class ErrorRuntimeConfig : RuntimeConfig
	{
		// Token: 0x06005418 RID: 21528 RVA: 0x00126E76 File Offset: 0x00125076
		internal ErrorRuntimeConfig() : base(new ErrorRuntimeConfig.ErrorConfigRecord(), false)
		{
		}

		// Token: 0x06005419 RID: 21529 RVA: 0x00126E84 File Offset: 0x00125084
		protected override object GetSectionObject(string sectionName)
		{
			throw new ConfigurationErrorsException();
		}

		// Token: 0x02000A42 RID: 2626
		private class ErrorConfigRecord : IInternalConfigRecord
		{
			// Token: 0x06006E86 RID: 28294 RVA: 0x000031C1 File Offset: 0x000013C1
			internal ErrorConfigRecord()
			{
			}

			// Token: 0x17001E38 RID: 7736
			// (get) Token: 0x06006E87 RID: 28295 RVA: 0x00126E84 File Offset: 0x00125084
			string IInternalConfigRecord.ConfigPath
			{
				get
				{
					throw new ConfigurationErrorsException();
				}
			}

			// Token: 0x17001E39 RID: 7737
			// (get) Token: 0x06006E88 RID: 28296 RVA: 0x00126E84 File Offset: 0x00125084
			string IInternalConfigRecord.StreamName
			{
				get
				{
					throw new ConfigurationErrorsException();
				}
			}

			// Token: 0x17001E3A RID: 7738
			// (get) Token: 0x06006E89 RID: 28297 RVA: 0x000098C3 File Offset: 0x00007AC3
			bool IInternalConfigRecord.HasInitErrors
			{
				get
				{
					return true;
				}
			}

			// Token: 0x06006E8A RID: 28298 RVA: 0x00126E84 File Offset: 0x00125084
			void IInternalConfigRecord.ThrowIfInitErrors()
			{
				throw new ConfigurationErrorsException();
			}

			// Token: 0x06006E8B RID: 28299 RVA: 0x00126E84 File Offset: 0x00125084
			object IInternalConfigRecord.GetSection(string configKey)
			{
				throw new ConfigurationErrorsException();
			}

			// Token: 0x06006E8C RID: 28300 RVA: 0x00126E84 File Offset: 0x00125084
			object IInternalConfigRecord.GetLkgSection(string configKey)
			{
				throw new ConfigurationErrorsException();
			}

			// Token: 0x06006E8D RID: 28301 RVA: 0x00126E84 File Offset: 0x00125084
			void IInternalConfigRecord.RefreshSection(string configKey)
			{
				throw new ConfigurationErrorsException();
			}

			// Token: 0x06006E8E RID: 28302 RVA: 0x00126E84 File Offset: 0x00125084
			void IInternalConfigRecord.Remove()
			{
				throw new ConfigurationErrorsException();
			}
		}
	}
}
