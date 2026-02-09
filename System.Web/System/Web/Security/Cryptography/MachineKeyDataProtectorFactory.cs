using System;
using System.Security.Cryptography;
using System.Web.Configuration;

namespace System.Web.Security.Cryptography
{
	// Token: 0x02000601 RID: 1537
	internal sealed class MachineKeyDataProtectorFactory : IDataProtectorFactory
	{
		// Token: 0x06004DA0 RID: 19872 RVA: 0x0010D5D0 File Offset: 0x0010B7D0
		public MachineKeyDataProtectorFactory(MachineKeySection machineKeySection)
		{
			this._machineKeySection = machineKeySection;
		}

		// Token: 0x06004DA1 RID: 19873 RVA: 0x0010D5DF File Offset: 0x0010B7DF
		public DataProtector GetDataProtector(Purpose purpose)
		{
			if (this._dataProtectorFactory == null)
			{
				this._dataProtectorFactory = this.GetDataProtectorFactory();
			}
			return this._dataProtectorFactory(purpose);
		}

		// Token: 0x06004DA2 RID: 19874 RVA: 0x0010D604 File Offset: 0x0010B804
		private Func<Purpose, DataProtector> GetDataProtectorFactory()
		{
			string applicationName = this._machineKeySection.ApplicationName;
			string dataProtectorTypeName = this._machineKeySection.DataProtectorType;
			Func<Purpose, DataProtector> func = delegate(Purpose purpose)
			{
				DataProtector result;
				using (new ApplicationImpersonationContext())
				{
					result = DataProtector.Create(dataProtectorTypeName, applicationName, purpose.PrimaryPurpose, purpose.SpecificPurposes);
				}
				return result;
			};
			Exception innerException = null;
			try
			{
				DataProtector dataProtector = func(MachineKeyDataProtectorFactory._creationTestingPurpose);
				if (dataProtector != null)
				{
					IDisposable disposable = dataProtector as IDisposable;
					if (disposable != null)
					{
						disposable.Dispose();
					}
					return func;
				}
			}
			catch (Exception ex)
			{
				innerException = ex;
			}
			throw ConfigUtil.MakeConfigurationErrorsException(SR.GetString("MachineKeyDataProtectorFactory_FactoryCreationFailed"), innerException, this._machineKeySection.ElementInformation.Properties["dataProtectorType"]);
		}

		// Token: 0x04002960 RID: 10592
		private static readonly Purpose _creationTestingPurpose = new Purpose("test-1", new string[]
		{
			"test-2",
			"test-3"
		});

		// Token: 0x04002961 RID: 10593
		private Func<Purpose, DataProtector> _dataProtectorFactory;

		// Token: 0x04002962 RID: 10594
		private readonly MachineKeySection _machineKeySection;
	}
}
