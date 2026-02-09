using System;
using System.Configuration;
using System.Security.Cryptography;

namespace System.Web.Security.Cryptography
{
	// Token: 0x02000604 RID: 1540
	internal sealed class HomogenizingCryptoServiceWrapper : ICryptoService
	{
		// Token: 0x06004DA7 RID: 19879 RVA: 0x0010D6DF File Offset: 0x0010B8DF
		public HomogenizingCryptoServiceWrapper(ICryptoService wrapped)
		{
			this.WrappedCryptoService = wrapped;
		}

		// Token: 0x170016C3 RID: 5827
		// (get) Token: 0x06004DA8 RID: 19880 RVA: 0x0010D6EE File Offset: 0x0010B8EE
		// (set) Token: 0x06004DA9 RID: 19881 RVA: 0x0010D6F6 File Offset: 0x0010B8F6
		internal ICryptoService WrappedCryptoService { get; private set; }

		// Token: 0x06004DAA RID: 19882 RVA: 0x0010D700 File Offset: 0x0010B900
		private static byte[] HomogenizeErrors(Func<byte[], byte[]> func, byte[] input)
		{
			byte[] array = null;
			bool flag = false;
			byte[] result;
			try
			{
				array = func(input);
				result = array;
			}
			catch (ConfigurationException)
			{
				flag = true;
				throw;
			}
			finally
			{
				if (array == null && !flag)
				{
					throw new CryptographicException();
				}
			}
			return result;
		}

		// Token: 0x06004DAB RID: 19883 RVA: 0x0010D74C File Offset: 0x0010B94C
		public byte[] Protect(byte[] clearData)
		{
			return HomogenizingCryptoServiceWrapper.HomogenizeErrors(new Func<byte[], byte[]>(this.WrappedCryptoService.Protect), clearData);
		}

		// Token: 0x06004DAC RID: 19884 RVA: 0x0010D766 File Offset: 0x0010B966
		public byte[] Unprotect(byte[] protectedData)
		{
			return HomogenizingCryptoServiceWrapper.HomogenizeErrors(new Func<byte[], byte[]>(this.WrappedCryptoService.Unprotect), protectedData);
		}
	}
}
