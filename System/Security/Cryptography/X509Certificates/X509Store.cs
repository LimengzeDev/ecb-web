using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x0200047F RID: 1151
	public sealed class X509Store : IDisposable
	{
		// Token: 0x06002A88 RID: 10888 RVA: 0x000C1B23 File Offset: 0x000BFD23
		public X509Store() : this("MY", StoreLocation.CurrentUser)
		{
		}

		// Token: 0x06002A89 RID: 10889 RVA: 0x000C1B31 File Offset: 0x000BFD31
		public X509Store(string storeName) : this(storeName, StoreLocation.CurrentUser)
		{
		}

		// Token: 0x06002A8A RID: 10890 RVA: 0x000C1B3B File Offset: 0x000BFD3B
		public X509Store(StoreName storeName) : this(storeName, StoreLocation.CurrentUser)
		{
		}

		// Token: 0x06002A8B RID: 10891 RVA: 0x000C1B45 File Offset: 0x000BFD45
		public X509Store(StoreLocation storeLocation) : this("MY", storeLocation)
		{
		}

		// Token: 0x06002A8C RID: 10892 RVA: 0x000C1B54 File Offset: 0x000BFD54
		public X509Store(StoreName storeName, StoreLocation storeLocation)
		{
			this.m_safeCertStoreHandle = SafeCertStoreHandle.InvalidHandle;
			base..ctor();
			if (storeLocation != StoreLocation.CurrentUser && storeLocation != StoreLocation.LocalMachine)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SR.GetString("Arg_EnumIllegalVal"), new object[]
				{
					"storeLocation"
				}));
			}
			switch (storeName)
			{
			case StoreName.AddressBook:
				this.m_storeName = "AddressBook";
				break;
			case StoreName.AuthRoot:
				this.m_storeName = "AuthRoot";
				break;
			case StoreName.CertificateAuthority:
				this.m_storeName = "CA";
				break;
			case StoreName.Disallowed:
				this.m_storeName = "Disallowed";
				break;
			case StoreName.My:
				this.m_storeName = "My";
				break;
			case StoreName.Root:
				this.m_storeName = "Root";
				break;
			case StoreName.TrustedPeople:
				this.m_storeName = "TrustedPeople";
				break;
			case StoreName.TrustedPublisher:
				this.m_storeName = "TrustedPublisher";
				break;
			default:
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SR.GetString("Arg_EnumIllegalVal"), new object[]
				{
					"storeName"
				}));
			}
			this.m_location = storeLocation;
		}

		// Token: 0x06002A8D RID: 10893 RVA: 0x000C1C68 File Offset: 0x000BFE68
		public X509Store(string storeName, StoreLocation storeLocation)
		{
			this.m_safeCertStoreHandle = SafeCertStoreHandle.InvalidHandle;
			base..ctor();
			if (storeLocation != StoreLocation.CurrentUser && storeLocation != StoreLocation.LocalMachine)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SR.GetString("Arg_EnumIllegalVal"), new object[]
				{
					"storeLocation"
				}));
			}
			this.m_storeName = storeName;
			this.m_location = storeLocation;
		}

		// Token: 0x06002A8E RID: 10894 RVA: 0x000C1CC4 File Offset: 0x000BFEC4
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		[SecurityPermission(SecurityAction.InheritanceDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		public X509Store(IntPtr storeHandle)
		{
			this.m_safeCertStoreHandle = SafeCertStoreHandle.InvalidHandle;
			base..ctor();
			if (storeHandle == IntPtr.Zero)
			{
				throw new ArgumentNullException("storeHandle");
			}
			this.m_safeCertStoreHandle = CAPISafe.CertDuplicateStore(storeHandle);
			if (this.m_safeCertStoreHandle == null || this.m_safeCertStoreHandle.IsInvalid)
			{
				throw new CryptographicException(SR.GetString("Cryptography_InvalidStoreHandle"), "storeHandle");
			}
		}

		// Token: 0x17000A53 RID: 2643
		// (get) Token: 0x06002A8F RID: 10895 RVA: 0x000C1D30 File Offset: 0x000BFF30
		public IntPtr StoreHandle
		{
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			[SecurityPermission(SecurityAction.InheritanceDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			get
			{
				if (this.m_safeCertStoreHandle == null || this.m_safeCertStoreHandle.IsInvalid || this.m_safeCertStoreHandle.IsClosed)
				{
					throw new CryptographicException(SR.GetString("Cryptography_X509_StoreNotOpen"));
				}
				return this.m_safeCertStoreHandle.DangerousGetHandle();
			}
		}

		// Token: 0x17000A54 RID: 2644
		// (get) Token: 0x06002A90 RID: 10896 RVA: 0x000C1D6F File Offset: 0x000BFF6F
		public StoreLocation Location
		{
			get
			{
				return this.m_location;
			}
		}

		// Token: 0x17000A55 RID: 2645
		// (get) Token: 0x06002A91 RID: 10897 RVA: 0x000C1D77 File Offset: 0x000BFF77
		public string Name
		{
			get
			{
				return this.m_storeName;
			}
		}

		// Token: 0x06002A92 RID: 10898 RVA: 0x000C1D80 File Offset: 0x000BFF80
		public void Open(OpenFlags flags)
		{
			if (this.m_location != StoreLocation.CurrentUser && this.m_location != StoreLocation.LocalMachine)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SR.GetString("Arg_EnumIllegalVal"), new object[]
				{
					"m_location"
				}));
			}
			uint dwFlags = X509Utils.MapX509StoreFlags(this.m_location, flags);
			if (!this.m_safeCertStoreHandle.IsInvalid)
			{
				this.m_safeCertStoreHandle.Dispose();
			}
			this.m_safeCertStoreHandle = CAPI.CertOpenStore(new IntPtr(10L), 65537U, IntPtr.Zero, dwFlags, this.m_storeName);
			if (this.m_safeCertStoreHandle == null || this.m_safeCertStoreHandle.IsInvalid)
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
			CAPISafe.CertControlStore(this.m_safeCertStoreHandle, 0U, 4U, IntPtr.Zero);
		}

		// Token: 0x06002A93 RID: 10899 RVA: 0x000C1E43 File Offset: 0x000C0043
		public void Dispose()
		{
			this.Close();
		}

		// Token: 0x06002A94 RID: 10900 RVA: 0x000C1E4B File Offset: 0x000C004B
		public void Close()
		{
			if (this.m_safeCertStoreHandle != null && !this.m_safeCertStoreHandle.IsClosed)
			{
				this.m_safeCertStoreHandle.Dispose();
			}
		}

		// Token: 0x06002A95 RID: 10901 RVA: 0x000C1E70 File Offset: 0x000C0070
		public void Add(X509Certificate2 certificate)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			if (this.m_safeCertStoreHandle == null || this.m_safeCertStoreHandle.IsInvalid || this.m_safeCertStoreHandle.IsClosed)
			{
				throw new CryptographicException(SR.GetString("Cryptography_X509_StoreNotOpen"));
			}
			if (!CAPI.CertAddCertificateContextToStore(this.m_safeCertStoreHandle, certificate.CertContext, 5U, SafeCertContextHandle.InvalidHandle))
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
		}

		// Token: 0x06002A96 RID: 10902 RVA: 0x000C1EE4 File Offset: 0x000C00E4
		public void AddRange(X509Certificate2Collection certificates)
		{
			if (certificates == null)
			{
				throw new ArgumentNullException("certificates");
			}
			int num = 0;
			try
			{
				foreach (X509Certificate2 certificate in certificates)
				{
					this.Add(certificate);
					num++;
				}
			}
			catch
			{
				for (int i = 0; i < num; i++)
				{
					this.Remove(certificates[i]);
				}
				throw;
			}
		}

		// Token: 0x06002A97 RID: 10903 RVA: 0x000C1F54 File Offset: 0x000C0154
		public void Remove(X509Certificate2 certificate)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			X509Store.RemoveCertificateFromStore(this.m_safeCertStoreHandle, certificate.CertContext);
		}

		// Token: 0x06002A98 RID: 10904 RVA: 0x000C1F78 File Offset: 0x000C0178
		public void RemoveRange(X509Certificate2Collection certificates)
		{
			if (certificates == null)
			{
				throw new ArgumentNullException("certificates");
			}
			int num = 0;
			try
			{
				foreach (X509Certificate2 certificate in certificates)
				{
					this.Remove(certificate);
					num++;
				}
			}
			catch
			{
				for (int i = 0; i < num; i++)
				{
					this.Add(certificates[i]);
				}
				throw;
			}
		}

		// Token: 0x17000A56 RID: 2646
		// (get) Token: 0x06002A99 RID: 10905 RVA: 0x000C1FE8 File Offset: 0x000C01E8
		public X509Certificate2Collection Certificates
		{
			get
			{
				if (this.m_safeCertStoreHandle.IsInvalid || this.m_safeCertStoreHandle.IsClosed)
				{
					return new X509Certificate2Collection();
				}
				return X509Utils.GetCertificates(this.m_safeCertStoreHandle);
			}
		}

		// Token: 0x06002A9A RID: 10906 RVA: 0x000C2018 File Offset: 0x000C0218
		private static void RemoveCertificateFromStore(SafeCertStoreHandle safeCertStoreHandle, SafeCertContextHandle safeCertContext)
		{
			if (safeCertContext == null || safeCertContext.IsInvalid)
			{
				return;
			}
			if (safeCertStoreHandle == null || safeCertStoreHandle.IsInvalid || safeCertStoreHandle.IsClosed)
			{
				throw new CryptographicException(SR.GetString("Cryptography_X509_StoreNotOpen"));
			}
			SafeCertContextHandle safeCertContextHandle = CAPI.CertFindCertificateInStore(safeCertStoreHandle, 65537U, 0U, 851968U, safeCertContext.DangerousGetHandle(), SafeCertContextHandle.InvalidHandle);
			if (safeCertContextHandle == null || safeCertContextHandle.IsInvalid)
			{
				return;
			}
			GC.SuppressFinalize(safeCertContextHandle);
			if (!CAPI.CertDeleteCertificateFromStore(safeCertContextHandle))
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
		}

		// Token: 0x04002638 RID: 9784
		private string m_storeName;

		// Token: 0x04002639 RID: 9785
		private StoreLocation m_location;

		// Token: 0x0400263A RID: 9786
		private SafeCertStoreHandle m_safeCertStoreHandle;
	}
}
