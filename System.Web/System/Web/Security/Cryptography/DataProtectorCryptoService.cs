using System;
using System.Security.Cryptography;

namespace System.Web.Security.Cryptography
{
	// Token: 0x020005FF RID: 1535
	internal sealed class DataProtectorCryptoService : ICryptoService
	{
		// Token: 0x06004D9B RID: 19867 RVA: 0x0010D52B File Offset: 0x0010B72B
		public DataProtectorCryptoService(IDataProtectorFactory dataProtectorFactory, Purpose purpose)
		{
			this._dataProtectorFactory = dataProtectorFactory;
			this._purpose = purpose;
		}

		// Token: 0x06004D9C RID: 19868 RVA: 0x0010D544 File Offset: 0x0010B744
		private byte[] PerformOperation(byte[] data, bool protect)
		{
			byte[] result;
			using (new ApplicationImpersonationContext())
			{
				DataProtector dataProtector = null;
				try
				{
					dataProtector = this._dataProtectorFactory.GetDataProtector(this._purpose);
					result = (protect ? dataProtector.Protect(data) : dataProtector.Unprotect(data));
				}
				finally
				{
					IDisposable disposable = dataProtector as IDisposable;
					if (disposable != null)
					{
						disposable.Dispose();
					}
				}
			}
			return result;
		}

		// Token: 0x06004D9D RID: 19869 RVA: 0x0010D5BC File Offset: 0x0010B7BC
		public byte[] Protect(byte[] clearData)
		{
			return this.PerformOperation(clearData, true);
		}

		// Token: 0x06004D9E RID: 19870 RVA: 0x0010D5C6 File Offset: 0x0010B7C6
		public byte[] Unprotect(byte[] protectedData)
		{
			return this.PerformOperation(protectedData, false);
		}

		// Token: 0x0400295E RID: 10590
		private readonly IDataProtectorFactory _dataProtectorFactory;

		// Token: 0x0400295F RID: 10591
		private readonly Purpose _purpose;
	}
}
