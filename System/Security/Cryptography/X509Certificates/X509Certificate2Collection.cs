using System;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.ComTypes;
using System.Security.Permissions;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x02000467 RID: 1127
	public class X509Certificate2Collection : X509CertificateCollection
	{
		// Token: 0x060029E0 RID: 10720 RVA: 0x000BE7AC File Offset: 0x000BC9AC
		public X509Certificate2Collection()
		{
		}

		// Token: 0x060029E1 RID: 10721 RVA: 0x000BE7B4 File Offset: 0x000BC9B4
		public X509Certificate2Collection(X509Certificate2 certificate)
		{
			this.Add(certificate);
		}

		// Token: 0x060029E2 RID: 10722 RVA: 0x000BE7C4 File Offset: 0x000BC9C4
		public X509Certificate2Collection(X509Certificate2Collection certificates)
		{
			this.AddRange(certificates);
		}

		// Token: 0x060029E3 RID: 10723 RVA: 0x000BE7D3 File Offset: 0x000BC9D3
		public X509Certificate2Collection(X509Certificate2[] certificates)
		{
			this.AddRange(certificates);
		}

		// Token: 0x17000A2A RID: 2602
		public X509Certificate2 this[int index]
		{
			get
			{
				return (X509Certificate2)base.List[index];
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				base.List[index] = value;
			}
		}

		// Token: 0x060029E6 RID: 10726 RVA: 0x000BE812 File Offset: 0x000BCA12
		public int Add(X509Certificate2 certificate)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			return base.List.Add(certificate);
		}

		// Token: 0x060029E7 RID: 10727 RVA: 0x000BE830 File Offset: 0x000BCA30
		public void AddRange(X509Certificate2[] certificates)
		{
			if (certificates == null)
			{
				throw new ArgumentNullException("certificates");
			}
			int i = 0;
			try
			{
				while (i < certificates.Length)
				{
					this.Add(certificates[i]);
					i++;
				}
			}
			catch
			{
				for (int j = 0; j < i; j++)
				{
					this.Remove(certificates[j]);
				}
				throw;
			}
		}

		// Token: 0x060029E8 RID: 10728 RVA: 0x000BE890 File Offset: 0x000BCA90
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

		// Token: 0x060029E9 RID: 10729 RVA: 0x000BE900 File Offset: 0x000BCB00
		public bool Contains(X509Certificate2 certificate)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			return base.List.Contains(certificate);
		}

		// Token: 0x060029EA RID: 10730 RVA: 0x000BE91C File Offset: 0x000BCB1C
		public void Insert(int index, X509Certificate2 certificate)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			base.List.Insert(index, certificate);
		}

		// Token: 0x060029EB RID: 10731 RVA: 0x000BE939 File Offset: 0x000BCB39
		public new X509Certificate2Enumerator GetEnumerator()
		{
			return new X509Certificate2Enumerator(this);
		}

		// Token: 0x060029EC RID: 10732 RVA: 0x000BE941 File Offset: 0x000BCB41
		public void Remove(X509Certificate2 certificate)
		{
			if (certificate == null)
			{
				throw new ArgumentNullException("certificate");
			}
			base.List.Remove(certificate);
		}

		// Token: 0x060029ED RID: 10733 RVA: 0x000BE960 File Offset: 0x000BCB60
		public void RemoveRange(X509Certificate2[] certificates)
		{
			if (certificates == null)
			{
				throw new ArgumentNullException("certificates");
			}
			int i = 0;
			try
			{
				while (i < certificates.Length)
				{
					this.Remove(certificates[i]);
					i++;
				}
			}
			catch
			{
				for (int j = 0; j < i; j++)
				{
					this.Add(certificates[j]);
				}
				throw;
			}
		}

		// Token: 0x060029EE RID: 10734 RVA: 0x000BE9C0 File Offset: 0x000BCBC0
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

		// Token: 0x060029EF RID: 10735 RVA: 0x000BEA30 File Offset: 0x000BCC30
		public X509Certificate2Collection Find(X509FindType findType, object findValue, bool validOnly)
		{
			StorePermission storePermission = new StorePermission(StorePermissionFlags.AllFlags);
			storePermission.Assert();
			SafeCertStoreHandle safeCertStoreHandle = X509Utils.ExportToMemoryStore(this);
			SafeCertStoreHandle safeCertStoreHandle2 = X509Certificate2Collection.FindCertInStore(safeCertStoreHandle, findType, findValue, validOnly);
			X509Certificate2Collection certificates = X509Utils.GetCertificates(safeCertStoreHandle2);
			safeCertStoreHandle2.Dispose();
			safeCertStoreHandle.Dispose();
			return certificates;
		}

		// Token: 0x060029F0 RID: 10736 RVA: 0x000BEA73 File Offset: 0x000BCC73
		public void Import(byte[] rawData)
		{
			this.Import(rawData, null, X509KeyStorageFlags.DefaultKeySet);
		}

		// Token: 0x060029F1 RID: 10737 RVA: 0x000BEA80 File Offset: 0x000BCC80
		public void Import(byte[] rawData, string password, X509KeyStorageFlags keyStorageFlags)
		{
			uint dwFlags = X509Utils.MapKeyStorageFlags(keyStorageFlags);
			SafeCertStoreHandle safeCertStoreHandle = SafeCertStoreHandle.InvalidHandle;
			StorePermission storePermission = new StorePermission(StorePermissionFlags.AllFlags);
			storePermission.Assert();
			safeCertStoreHandle = X509Certificate2Collection.LoadStoreFromBlob(rawData, password, dwFlags, (keyStorageFlags & X509KeyStorageFlags.PersistKeySet) > X509KeyStorageFlags.DefaultKeySet);
			X509Certificate2Collection certificates = X509Utils.GetCertificates(safeCertStoreHandle);
			safeCertStoreHandle.Dispose();
			X509Certificate2[] array = new X509Certificate2[certificates.Count];
			certificates.CopyTo(array, 0);
			this.AddRange(array);
		}

		// Token: 0x060029F2 RID: 10738 RVA: 0x000BEAE6 File Offset: 0x000BCCE6
		public void Import(string fileName)
		{
			this.Import(fileName, null, X509KeyStorageFlags.DefaultKeySet);
		}

		// Token: 0x060029F3 RID: 10739 RVA: 0x000BEAF4 File Offset: 0x000BCCF4
		public void Import(string fileName, string password, X509KeyStorageFlags keyStorageFlags)
		{
			uint dwFlags = X509Utils.MapKeyStorageFlags(keyStorageFlags);
			SafeCertStoreHandle safeCertStoreHandle = SafeCertStoreHandle.InvalidHandle;
			StorePermission storePermission = new StorePermission(StorePermissionFlags.AllFlags);
			storePermission.Assert();
			safeCertStoreHandle = X509Certificate2Collection.LoadStoreFromFile(fileName, password, dwFlags, (keyStorageFlags & X509KeyStorageFlags.PersistKeySet) > X509KeyStorageFlags.DefaultKeySet);
			X509Certificate2Collection certificates = X509Utils.GetCertificates(safeCertStoreHandle);
			safeCertStoreHandle.Dispose();
			X509Certificate2[] array = new X509Certificate2[certificates.Count];
			certificates.CopyTo(array, 0);
			this.AddRange(array);
		}

		// Token: 0x060029F4 RID: 10740 RVA: 0x000BEB5A File Offset: 0x000BCD5A
		public byte[] Export(X509ContentType contentType)
		{
			return this.Export(contentType, null);
		}

		// Token: 0x060029F5 RID: 10741 RVA: 0x000BEB64 File Offset: 0x000BCD64
		public byte[] Export(X509ContentType contentType, string password)
		{
			StorePermission storePermission = new StorePermission(StorePermissionFlags.AllFlags);
			storePermission.Assert();
			SafeCertStoreHandle safeCertStoreHandle = X509Utils.ExportToMemoryStore(this);
			byte[] result = X509Certificate2Collection.ExportCertificatesToBlob(safeCertStoreHandle, contentType, password);
			safeCertStoreHandle.Dispose();
			return result;
		}

		// Token: 0x060029F6 RID: 10742 RVA: 0x000BEB9C File Offset: 0x000BCD9C
		private unsafe static byte[] ExportCertificatesToBlob(SafeCertStoreHandle safeCertStoreHandle, X509ContentType contentType, string password)
		{
			SafeCertContextHandle safeCertContextHandle = SafeCertContextHandle.InvalidHandle;
			uint dwSaveAs = 2U;
			byte[] array = null;
			CAPIBase.CRYPTOAPI_BLOB cryptoapi_BLOB = default(CAPIBase.CRYPTOAPI_BLOB);
			SafeLocalAllocHandle safeLocalAllocHandle = SafeLocalAllocHandle.InvalidHandle;
			switch (contentType)
			{
			case X509ContentType.Cert:
				safeCertContextHandle = CAPI.CertEnumCertificatesInStore(safeCertStoreHandle, safeCertContextHandle);
				if (safeCertContextHandle != null && !safeCertContextHandle.IsInvalid)
				{
					CAPIBase.CERT_CONTEXT cert_CONTEXT = *(CAPIBase.CERT_CONTEXT*)((void*)safeCertContextHandle.DangerousGetHandle());
					array = new byte[cert_CONTEXT.cbCertEncoded];
					Marshal.Copy(cert_CONTEXT.pbCertEncoded, array, 0, array.Length);
				}
				break;
			case X509ContentType.SerializedCert:
			{
				safeCertContextHandle = CAPI.CertEnumCertificatesInStore(safeCertStoreHandle, safeCertContextHandle);
				uint num = 0U;
				if (safeCertContextHandle != null && !safeCertContextHandle.IsInvalid)
				{
					if (!CAPISafe.CertSerializeCertificateStoreElement(safeCertContextHandle, 0U, safeLocalAllocHandle, new IntPtr((void*)(&num))))
					{
						throw new CryptographicException(Marshal.GetLastWin32Error());
					}
					safeLocalAllocHandle = CAPI.LocalAlloc(0U, new IntPtr((long)((ulong)num)));
					if (!CAPISafe.CertSerializeCertificateStoreElement(safeCertContextHandle, 0U, safeLocalAllocHandle, new IntPtr((void*)(&num))))
					{
						throw new CryptographicException(Marshal.GetLastWin32Error());
					}
					array = new byte[num];
					Marshal.Copy(safeLocalAllocHandle.DangerousGetHandle(), array, 0, array.Length);
				}
				break;
			}
			case X509ContentType.Pfx:
				if (!CAPI.PFXExportCertStore(safeCertStoreHandle, new IntPtr((void*)(&cryptoapi_BLOB)), password, 6U))
				{
					throw new CryptographicException(Marshal.GetLastWin32Error());
				}
				safeLocalAllocHandle = CAPI.LocalAlloc(0U, new IntPtr((long)((ulong)cryptoapi_BLOB.cbData)));
				cryptoapi_BLOB.pbData = safeLocalAllocHandle.DangerousGetHandle();
				if (!CAPI.PFXExportCertStore(safeCertStoreHandle, new IntPtr((void*)(&cryptoapi_BLOB)), password, 6U))
				{
					throw new CryptographicException(Marshal.GetLastWin32Error());
				}
				array = new byte[cryptoapi_BLOB.cbData];
				Marshal.Copy(cryptoapi_BLOB.pbData, array, 0, array.Length);
				break;
			case X509ContentType.SerializedStore:
			case X509ContentType.Pkcs7:
				if (contentType == X509ContentType.SerializedStore)
				{
					dwSaveAs = 1U;
				}
				if (!CAPI.CertSaveStore(safeCertStoreHandle, 65537U, dwSaveAs, 2U, new IntPtr((void*)(&cryptoapi_BLOB)), 0U))
				{
					throw new CryptographicException(Marshal.GetLastWin32Error());
				}
				safeLocalAllocHandle = CAPI.LocalAlloc(0U, new IntPtr((long)((ulong)cryptoapi_BLOB.cbData)));
				cryptoapi_BLOB.pbData = safeLocalAllocHandle.DangerousGetHandle();
				if (!CAPI.CertSaveStore(safeCertStoreHandle, 65537U, dwSaveAs, 2U, new IntPtr((void*)(&cryptoapi_BLOB)), 0U))
				{
					throw new CryptographicException(Marshal.GetLastWin32Error());
				}
				array = new byte[cryptoapi_BLOB.cbData];
				Marshal.Copy(cryptoapi_BLOB.pbData, array, 0, array.Length);
				break;
			default:
				throw new CryptographicException(SR.GetString("Cryptography_X509_InvalidContentType"));
			}
			safeLocalAllocHandle.Dispose();
			safeCertContextHandle.Dispose();
			return array;
		}

		// Token: 0x060029F7 RID: 10743 RVA: 0x000BEDE0 File Offset: 0x000BCFE0
		private unsafe static SafeCertStoreHandle FindCertInStore(SafeCertStoreHandle safeSourceStoreHandle, X509FindType findType, object findValue, bool validOnly)
		{
			if (findValue == null)
			{
				throw new ArgumentNullException("findValue");
			}
			IntPtr pvFindPara = IntPtr.Zero;
			object obj = null;
			object pvCallbackData = null;
			X509Certificate2Collection.FindProcDelegate pfnCertCallback = null;
			X509Certificate2Collection.FindProcDelegate pfnCertCallback2 = null;
			uint dwFindType = 0U;
			CAPIBase.CRYPTOAPI_BLOB cryptoapi_BLOB = default(CAPIBase.CRYPTOAPI_BLOB);
			SafeLocalAllocHandle safeLocalAllocHandle = SafeLocalAllocHandle.InvalidHandle;
			System.Runtime.InteropServices.ComTypes.FILETIME filetime = default(System.Runtime.InteropServices.ComTypes.FILETIME);
			switch (findType)
			{
			case X509FindType.FindByThumbprint:
			{
				if (findValue.GetType() != typeof(string))
				{
					throw new CryptographicException(SR.GetString("Cryptography_X509_InvalidFindValue"));
				}
				byte[] array = X509Utils.DecodeHexString((string)findValue);
				safeLocalAllocHandle = X509Utils.ByteToPtr(array);
				cryptoapi_BLOB.pbData = safeLocalAllocHandle.DangerousGetHandle();
				cryptoapi_BLOB.cbData = (uint)array.Length;
				dwFindType = 65536U;
				pvFindPara = new IntPtr((void*)(&cryptoapi_BLOB));
				break;
			}
			case X509FindType.FindBySubjectName:
			{
				if (findValue.GetType() != typeof(string))
				{
					throw new CryptographicException(SR.GetString("Cryptography_X509_InvalidFindValue"));
				}
				string text = (string)findValue;
				dwFindType = 524295U;
				safeLocalAllocHandle = X509Utils.StringToUniPtr(text);
				pvFindPara = safeLocalAllocHandle.DangerousGetHandle();
				break;
			}
			case X509FindType.FindBySubjectDistinguishedName:
			{
				if (findValue.GetType() != typeof(string))
				{
					throw new CryptographicException(SR.GetString("Cryptography_X509_InvalidFindValue"));
				}
				string text = (string)findValue;
				pfnCertCallback = new X509Certificate2Collection.FindProcDelegate(X509Certificate2Collection.FindSubjectDistinguishedNameCallback);
				obj = text;
				break;
			}
			case X509FindType.FindByIssuerName:
			{
				if (findValue.GetType() != typeof(string))
				{
					throw new CryptographicException(SR.GetString("Cryptography_X509_InvalidFindValue"));
				}
				string text2 = (string)findValue;
				dwFindType = 524292U;
				safeLocalAllocHandle = X509Utils.StringToUniPtr(text2);
				pvFindPara = safeLocalAllocHandle.DangerousGetHandle();
				break;
			}
			case X509FindType.FindByIssuerDistinguishedName:
			{
				if (findValue.GetType() != typeof(string))
				{
					throw new CryptographicException(SR.GetString("Cryptography_X509_InvalidFindValue"));
				}
				string text2 = (string)findValue;
				pfnCertCallback = new X509Certificate2Collection.FindProcDelegate(X509Certificate2Collection.FindIssuerDistinguishedNameCallback);
				obj = text2;
				break;
			}
			case X509FindType.FindBySerialNumber:
			{
				if (findValue.GetType() != typeof(string))
				{
					throw new CryptographicException(SR.GetString("Cryptography_X509_InvalidFindValue"));
				}
				pfnCertCallback = new X509Certificate2Collection.FindProcDelegate(X509Certificate2Collection.FindSerialNumberCallback);
				pfnCertCallback2 = new X509Certificate2Collection.FindProcDelegate(X509Certificate2Collection.FindSerialNumberCallback);
				BigInt bigInt = new BigInt();
				bigInt.FromHexadecimal((string)findValue);
				obj = bigInt.ToByteArray();
				bigInt.FromDecimal((string)findValue);
				pvCallbackData = bigInt.ToByteArray();
				break;
			}
			case X509FindType.FindByTimeValid:
				if (findValue.GetType() != typeof(DateTime))
				{
					throw new CryptographicException(SR.GetString("Cryptography_X509_InvalidFindValue"));
				}
				*(long*)(&filetime) = ((DateTime)findValue).ToFileTime();
				pfnCertCallback = new X509Certificate2Collection.FindProcDelegate(X509Certificate2Collection.FindTimeValidCallback);
				obj = filetime;
				break;
			case X509FindType.FindByTimeNotYetValid:
				if (findValue.GetType() != typeof(DateTime))
				{
					throw new CryptographicException(SR.GetString("Cryptography_X509_InvalidFindValue"));
				}
				*(long*)(&filetime) = ((DateTime)findValue).ToFileTime();
				pfnCertCallback = new X509Certificate2Collection.FindProcDelegate(X509Certificate2Collection.FindTimeNotBeforeCallback);
				obj = filetime;
				break;
			case X509FindType.FindByTimeExpired:
				if (findValue.GetType() != typeof(DateTime))
				{
					throw new CryptographicException(SR.GetString("Cryptography_X509_InvalidFindValue"));
				}
				*(long*)(&filetime) = ((DateTime)findValue).ToFileTime();
				pfnCertCallback = new X509Certificate2Collection.FindProcDelegate(X509Certificate2Collection.FindTimeNotAfterCallback);
				obj = filetime;
				break;
			case X509FindType.FindByTemplateName:
				if (findValue.GetType() != typeof(string))
				{
					throw new CryptographicException(SR.GetString("Cryptography_X509_InvalidFindValue"));
				}
				obj = (string)findValue;
				pfnCertCallback = new X509Certificate2Collection.FindProcDelegate(X509Certificate2Collection.FindTemplateNameCallback);
				break;
			case X509FindType.FindByApplicationPolicy:
			{
				if (findValue.GetType() != typeof(string))
				{
					throw new CryptographicException(SR.GetString("Cryptography_X509_InvalidFindValue"));
				}
				string text3 = X509Utils.FindOidInfoWithFallback(2U, (string)findValue, OidGroup.Policy);
				if (text3 == null)
				{
					text3 = (string)findValue;
					X509Utils.ValidateOidValue(text3);
				}
				obj = text3;
				pfnCertCallback = new X509Certificate2Collection.FindProcDelegate(X509Certificate2Collection.FindApplicationPolicyCallback);
				break;
			}
			case X509FindType.FindByCertificatePolicy:
			{
				if (findValue.GetType() != typeof(string))
				{
					throw new CryptographicException(SR.GetString("Cryptography_X509_InvalidFindValue"));
				}
				string text3 = X509Utils.FindOidInfoWithFallback(2U, (string)findValue, OidGroup.Policy);
				if (text3 == null)
				{
					text3 = (string)findValue;
					X509Utils.ValidateOidValue(text3);
				}
				obj = text3;
				pfnCertCallback = new X509Certificate2Collection.FindProcDelegate(X509Certificate2Collection.FindCertificatePolicyCallback);
				break;
			}
			case X509FindType.FindByExtension:
			{
				if (findValue.GetType() != typeof(string))
				{
					throw new CryptographicException(SR.GetString("Cryptography_X509_InvalidFindValue"));
				}
				string text3 = X509Utils.FindOidInfoWithFallback(2U, (string)findValue, OidGroup.ExtensionOrAttribute);
				if (text3 == null)
				{
					text3 = (string)findValue;
					X509Utils.ValidateOidValue(text3);
				}
				obj = text3;
				pfnCertCallback = new X509Certificate2Collection.FindProcDelegate(X509Certificate2Collection.FindExtensionCallback);
				break;
			}
			case X509FindType.FindByKeyUsage:
				if (findValue.GetType() == typeof(string))
				{
					CAPIBase.KEY_USAGE_STRUCT[] array2 = new CAPIBase.KEY_USAGE_STRUCT[]
					{
						new CAPIBase.KEY_USAGE_STRUCT("DigitalSignature", 128U),
						new CAPIBase.KEY_USAGE_STRUCT("NonRepudiation", 64U),
						new CAPIBase.KEY_USAGE_STRUCT("KeyEncipherment", 32U),
						new CAPIBase.KEY_USAGE_STRUCT("DataEncipherment", 16U),
						new CAPIBase.KEY_USAGE_STRUCT("KeyAgreement", 8U),
						new CAPIBase.KEY_USAGE_STRUCT("KeyCertSign", 4U),
						new CAPIBase.KEY_USAGE_STRUCT("CrlSign", 2U),
						new CAPIBase.KEY_USAGE_STRUCT("EncipherOnly", 1U),
						new CAPIBase.KEY_USAGE_STRUCT("DecipherOnly", 32768U)
					};
					uint num = 0U;
					while ((ulong)num < (ulong)((long)array2.Length))
					{
						if (string.Compare(array2[(int)num].pwszKeyUsage, (string)findValue, StringComparison.OrdinalIgnoreCase) == 0)
						{
							obj = array2[(int)num].dwKeyUsageBit;
							break;
						}
						num += 1U;
					}
					if (obj == null)
					{
						throw new CryptographicException(SR.GetString("Cryptography_X509_InvalidFindType"));
					}
				}
				else if (findValue.GetType() == typeof(X509KeyUsageFlags))
				{
					obj = findValue;
				}
				else
				{
					if (!(findValue.GetType() == typeof(uint)) && !(findValue.GetType() == typeof(int)))
					{
						throw new CryptographicException(SR.GetString("Cryptography_X509_InvalidFindType"));
					}
					obj = findValue;
				}
				pfnCertCallback = new X509Certificate2Collection.FindProcDelegate(X509Certificate2Collection.FindKeyUsageCallback);
				break;
			case X509FindType.FindBySubjectKeyIdentifier:
				if (findValue.GetType() != typeof(string))
				{
					throw new CryptographicException(SR.GetString("Cryptography_X509_InvalidFindValue"));
				}
				obj = X509Utils.DecodeHexString((string)findValue);
				pfnCertCallback = new X509Certificate2Collection.FindProcDelegate(X509Certificate2Collection.FindSubjectKeyIdentifierCallback);
				break;
			default:
				throw new CryptographicException(SR.GetString("Cryptography_X509_InvalidFindType"));
			}
			SafeCertStoreHandle safeCertStoreHandle = CAPI.CertOpenStore(new IntPtr(2L), 65537U, IntPtr.Zero, 8704U, null);
			if (safeCertStoreHandle == null || safeCertStoreHandle.IsInvalid)
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
			X509Certificate2Collection.FindByCert(safeSourceStoreHandle, dwFindType, pvFindPara, validOnly, pfnCertCallback, pfnCertCallback2, obj, pvCallbackData, safeCertStoreHandle);
			safeLocalAllocHandle.Dispose();
			return safeCertStoreHandle;
		}

		// Token: 0x060029F8 RID: 10744 RVA: 0x000BF500 File Offset: 0x000BD700
		private static void FindByCert(SafeCertStoreHandle safeSourceStoreHandle, uint dwFindType, IntPtr pvFindPara, bool validOnly, X509Certificate2Collection.FindProcDelegate pfnCertCallback1, X509Certificate2Collection.FindProcDelegate pfnCertCallback2, object pvCallbackData1, object pvCallbackData2, SafeCertStoreHandle safeTargetStoreHandle)
		{
			int num = 0;
			SafeCertContextHandle safeCertContextHandle = SafeCertContextHandle.InvalidHandle;
			safeCertContextHandle = CAPI.CertFindCertificateInStore(safeSourceStoreHandle, 65537U, 0U, dwFindType, pvFindPara, safeCertContextHandle);
			while (safeCertContextHandle != null && !safeCertContextHandle.IsInvalid)
			{
				if (pfnCertCallback1 == null)
				{
					goto IL_46;
				}
				num = pfnCertCallback1(safeCertContextHandle, pvCallbackData1);
				if (num == 1)
				{
					if (pfnCertCallback2 != null)
					{
						num = pfnCertCallback2(safeCertContextHandle, pvCallbackData2);
					}
					if (num == 1)
					{
						goto IL_8D;
					}
				}
				if (num == 0)
				{
					goto IL_46;
				}
				break;
				IL_8D:
				GC.SuppressFinalize(safeCertContextHandle);
				safeCertContextHandle = CAPI.CertFindCertificateInStore(safeSourceStoreHandle, 65537U, 0U, dwFindType, pvFindPara, safeCertContextHandle);
				continue;
				IL_46:
				if (validOnly)
				{
					num = X509Utils.VerifyCertificate(safeCertContextHandle, null, null, X509RevocationMode.NoCheck, X509RevocationFlag.ExcludeRoot, DateTime.Now, new TimeSpan(0, 0, 0), null, new IntPtr(1L), IntPtr.Zero);
					if (num == 1)
					{
						goto IL_8D;
					}
					if (num != 0)
					{
						break;
					}
				}
				if (!CAPI.CertAddCertificateLinkToStore(safeTargetStoreHandle, safeCertContextHandle, 4U, SafeCertContextHandle.InvalidHandle))
				{
					num = Marshal.GetHRForLastWin32Error();
					break;
				}
				goto IL_8D;
			}
			if (safeCertContextHandle != null && !safeCertContextHandle.IsInvalid)
			{
				safeCertContextHandle.Dispose();
			}
			if (num != 1 && num != 0)
			{
				throw new CryptographicException(num);
			}
		}

		// Token: 0x060029F9 RID: 10745 RVA: 0x000BF5E0 File Offset: 0x000BD7E0
		private static int FindSubjectDistinguishedNameCallback(SafeCertContextHandle safeCertContextHandle, object pvCallbackData)
		{
			string certNameInfo = CAPI.GetCertNameInfo(safeCertContextHandle, 0U, 2U);
			if (string.Compare(certNameInfo, (string)pvCallbackData, StringComparison.OrdinalIgnoreCase) != 0)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x060029FA RID: 10746 RVA: 0x000BF608 File Offset: 0x000BD808
		private static int FindIssuerDistinguishedNameCallback(SafeCertContextHandle safeCertContextHandle, object pvCallbackData)
		{
			string certNameInfo = CAPI.GetCertNameInfo(safeCertContextHandle, 1U, 2U);
			if (string.Compare(certNameInfo, (string)pvCallbackData, StringComparison.OrdinalIgnoreCase) != 0)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x060029FB RID: 10747 RVA: 0x000BF630 File Offset: 0x000BD830
		private unsafe static int FindSerialNumberCallback(SafeCertContextHandle safeCertContextHandle, object pvCallbackData)
		{
			CAPIBase.CERT_CONTEXT cert_CONTEXT = *(CAPIBase.CERT_CONTEXT*)((void*)safeCertContextHandle.DangerousGetHandle());
			CAPIBase.CERT_INFO cert_INFO = (CAPIBase.CERT_INFO)Marshal.PtrToStructure(cert_CONTEXT.pCertInfo, typeof(CAPIBase.CERT_INFO));
			byte[] array = new byte[cert_INFO.SerialNumber.cbData];
			Marshal.Copy(cert_INFO.SerialNumber.pbData, array, 0, array.Length);
			int hexArraySize = X509Utils.GetHexArraySize(array);
			byte[] array2 = (byte[])pvCallbackData;
			if (array2.Length != hexArraySize)
			{
				return 1;
			}
			for (int i = 0; i < array2.Length; i++)
			{
				if (array2[i] != array[i])
				{
					return 1;
				}
			}
			return 0;
		}

		// Token: 0x060029FC RID: 10748 RVA: 0x000BF6C8 File Offset: 0x000BD8C8
		private unsafe static int FindTimeValidCallback(SafeCertContextHandle safeCertContextHandle, object pvCallbackData)
		{
			System.Runtime.InteropServices.ComTypes.FILETIME filetime = (System.Runtime.InteropServices.ComTypes.FILETIME)pvCallbackData;
			CAPIBase.CERT_CONTEXT cert_CONTEXT = *(CAPIBase.CERT_CONTEXT*)((void*)safeCertContextHandle.DangerousGetHandle());
			if (CAPISafe.CertVerifyTimeValidity(ref filetime, cert_CONTEXT.pCertInfo) == 0)
			{
				return 0;
			}
			return 1;
		}

		// Token: 0x060029FD RID: 10749 RVA: 0x000BF700 File Offset: 0x000BD900
		private unsafe static int FindTimeNotAfterCallback(SafeCertContextHandle safeCertContextHandle, object pvCallbackData)
		{
			System.Runtime.InteropServices.ComTypes.FILETIME filetime = (System.Runtime.InteropServices.ComTypes.FILETIME)pvCallbackData;
			CAPIBase.CERT_CONTEXT cert_CONTEXT = *(CAPIBase.CERT_CONTEXT*)((void*)safeCertContextHandle.DangerousGetHandle());
			if (CAPISafe.CertVerifyTimeValidity(ref filetime, cert_CONTEXT.pCertInfo) == 1)
			{
				return 0;
			}
			return 1;
		}

		// Token: 0x060029FE RID: 10750 RVA: 0x000BF738 File Offset: 0x000BD938
		private unsafe static int FindTimeNotBeforeCallback(SafeCertContextHandle safeCertContextHandle, object pvCallbackData)
		{
			System.Runtime.InteropServices.ComTypes.FILETIME filetime = (System.Runtime.InteropServices.ComTypes.FILETIME)pvCallbackData;
			CAPIBase.CERT_CONTEXT cert_CONTEXT = *(CAPIBase.CERT_CONTEXT*)((void*)safeCertContextHandle.DangerousGetHandle());
			if (CAPISafe.CertVerifyTimeValidity(ref filetime, cert_CONTEXT.pCertInfo) == -1)
			{
				return 0;
			}
			return 1;
		}

		// Token: 0x060029FF RID: 10751 RVA: 0x000BF770 File Offset: 0x000BD970
		private unsafe static int FindTemplateNameCallback(SafeCertContextHandle safeCertContextHandle, object pvCallbackData)
		{
			IntPtr intPtr = IntPtr.Zero;
			IntPtr intPtr2 = IntPtr.Zero;
			CAPIBase.CERT_CONTEXT cert_CONTEXT = *(CAPIBase.CERT_CONTEXT*)((void*)safeCertContextHandle.DangerousGetHandle());
			CAPIBase.CERT_INFO cert_INFO = (CAPIBase.CERT_INFO)Marshal.PtrToStructure(cert_CONTEXT.pCertInfo, typeof(CAPIBase.CERT_INFO));
			intPtr = CAPISafe.CertFindExtension("1.3.6.1.4.1.311.20.2", cert_INFO.cExtension, cert_INFO.rgExtension);
			intPtr2 = CAPISafe.CertFindExtension("1.3.6.1.4.1.311.21.7", cert_INFO.cExtension, cert_INFO.rgExtension);
			if (intPtr == IntPtr.Zero && intPtr2 == IntPtr.Zero)
			{
				return 1;
			}
			if (intPtr != IntPtr.Zero)
			{
				CAPIBase.CERT_EXTENSION cert_EXTENSION = (CAPIBase.CERT_EXTENSION)Marshal.PtrToStructure(intPtr, typeof(CAPIBase.CERT_EXTENSION));
				byte[] array = new byte[cert_EXTENSION.Value.cbData];
				Marshal.Copy(cert_EXTENSION.Value.pbData, array, 0, array.Length);
				uint num = 0U;
				SafeLocalAllocHandle safeLocalAllocHandle = null;
				bool flag = CAPI.DecodeObject(new IntPtr(24L), array, out safeLocalAllocHandle, out num);
				if (flag)
				{
					CAPIBase.CERT_NAME_VALUE cert_NAME_VALUE = (CAPIBase.CERT_NAME_VALUE)Marshal.PtrToStructure(safeLocalAllocHandle.DangerousGetHandle(), typeof(CAPIBase.CERT_NAME_VALUE));
					string strA = Marshal.PtrToStringUni(cert_NAME_VALUE.Value.pbData);
					if (string.Compare(strA, (string)pvCallbackData, StringComparison.OrdinalIgnoreCase) == 0)
					{
						return 0;
					}
				}
			}
			if (intPtr2 != IntPtr.Zero)
			{
				CAPIBase.CERT_EXTENSION cert_EXTENSION2 = (CAPIBase.CERT_EXTENSION)Marshal.PtrToStructure(intPtr2, typeof(CAPIBase.CERT_EXTENSION));
				byte[] array2 = new byte[cert_EXTENSION2.Value.cbData];
				Marshal.Copy(cert_EXTENSION2.Value.pbData, array2, 0, array2.Length);
				uint num2 = 0U;
				SafeLocalAllocHandle safeLocalAllocHandle2 = null;
				bool flag2 = CAPI.DecodeObject(new IntPtr(64L), array2, out safeLocalAllocHandle2, out num2);
				if (flag2)
				{
					CAPIBase.CERT_TEMPLATE_EXT cert_TEMPLATE_EXT = (CAPIBase.CERT_TEMPLATE_EXT)Marshal.PtrToStructure(safeLocalAllocHandle2.DangerousGetHandle(), typeof(CAPIBase.CERT_TEMPLATE_EXT));
					string text = X509Utils.FindOidInfoWithFallback(2U, (string)pvCallbackData, OidGroup.Template);
					if (text == null)
					{
						text = (string)pvCallbackData;
					}
					if (string.Compare(cert_TEMPLATE_EXT.pszObjId, text, StringComparison.OrdinalIgnoreCase) == 0)
					{
						return 0;
					}
				}
			}
			return 1;
		}

		// Token: 0x06002A00 RID: 10752 RVA: 0x000BF970 File Offset: 0x000BDB70
		private unsafe static int FindApplicationPolicyCallback(SafeCertContextHandle safeCertContextHandle, object pvCallbackData)
		{
			string text = (string)pvCallbackData;
			if (text.Length == 0)
			{
				return 1;
			}
			IntPtr intPtr = safeCertContextHandle.DangerousGetHandle();
			int num = 0;
			uint num2 = 0U;
			SafeLocalAllocHandle safeLocalAllocHandle = SafeLocalAllocHandle.InvalidHandle;
			if (!CAPISafe.CertGetValidUsages(1U, new IntPtr((void*)(&intPtr)), new IntPtr((void*)(&num)), safeLocalAllocHandle, new IntPtr((void*)(&num2))))
			{
				return 1;
			}
			safeLocalAllocHandle = CAPI.LocalAlloc(0U, new IntPtr((long)((ulong)num2)));
			if (!CAPISafe.CertGetValidUsages(1U, new IntPtr((void*)(&intPtr)), new IntPtr((void*)(&num)), safeLocalAllocHandle, new IntPtr((void*)(&num2))))
			{
				return 1;
			}
			if (num == -1)
			{
				return 0;
			}
			for (int i = 0; i < num; i++)
			{
				IntPtr ptr = Marshal.ReadIntPtr(new IntPtr((long)safeLocalAllocHandle.DangerousGetHandle() + (long)(i * Marshal.SizeOf(typeof(IntPtr)))));
				string strB = Marshal.PtrToStringAnsi(ptr);
				if (string.Compare(text, strB, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return 0;
				}
			}
			return 1;
		}

		// Token: 0x06002A01 RID: 10753 RVA: 0x000BFA50 File Offset: 0x000BDC50
		private unsafe static int FindCertificatePolicyCallback(SafeCertContextHandle safeCertContextHandle, object pvCallbackData)
		{
			string text = (string)pvCallbackData;
			if (text.Length == 0)
			{
				return 1;
			}
			CAPIBase.CERT_CONTEXT cert_CONTEXT = *(CAPIBase.CERT_CONTEXT*)((void*)safeCertContextHandle.DangerousGetHandle());
			CAPIBase.CERT_INFO cert_INFO = (CAPIBase.CERT_INFO)Marshal.PtrToStructure(cert_CONTEXT.pCertInfo, typeof(CAPIBase.CERT_INFO));
			IntPtr intPtr = CAPISafe.CertFindExtension("2.5.29.32", cert_INFO.cExtension, cert_INFO.rgExtension);
			if (intPtr == IntPtr.Zero)
			{
				return 1;
			}
			CAPIBase.CERT_EXTENSION cert_EXTENSION = (CAPIBase.CERT_EXTENSION)Marshal.PtrToStructure(intPtr, typeof(CAPIBase.CERT_EXTENSION));
			byte[] array = new byte[cert_EXTENSION.Value.cbData];
			Marshal.Copy(cert_EXTENSION.Value.pbData, array, 0, array.Length);
			uint num = 0U;
			SafeLocalAllocHandle safeLocalAllocHandle = null;
			bool flag = CAPI.DecodeObject(new IntPtr(16L), array, out safeLocalAllocHandle, out num);
			if (flag)
			{
				CAPIBase.CERT_POLICIES_INFO cert_POLICIES_INFO = (CAPIBase.CERT_POLICIES_INFO)Marshal.PtrToStructure(safeLocalAllocHandle.DangerousGetHandle(), typeof(CAPIBase.CERT_POLICIES_INFO));
				int num2 = 0;
				while ((long)num2 < (long)((ulong)cert_POLICIES_INFO.cPolicyInfo))
				{
					IntPtr ptr = new IntPtr((long)cert_POLICIES_INFO.rgPolicyInfo + (long)(num2 * Marshal.SizeOf(typeof(CAPIBase.CERT_POLICY_INFO))));
					CAPIBase.CERT_POLICY_INFO cert_POLICY_INFO = (CAPIBase.CERT_POLICY_INFO)Marshal.PtrToStructure(ptr, typeof(CAPIBase.CERT_POLICY_INFO));
					if (string.Compare(text, cert_POLICY_INFO.pszPolicyIdentifier, StringComparison.OrdinalIgnoreCase) == 0)
					{
						return 0;
					}
					num2++;
				}
			}
			return 1;
		}

		// Token: 0x06002A02 RID: 10754 RVA: 0x000BFBAC File Offset: 0x000BDDAC
		private unsafe static int FindExtensionCallback(SafeCertContextHandle safeCertContextHandle, object pvCallbackData)
		{
			CAPIBase.CERT_CONTEXT cert_CONTEXT = *(CAPIBase.CERT_CONTEXT*)((void*)safeCertContextHandle.DangerousGetHandle());
			CAPIBase.CERT_INFO cert_INFO = (CAPIBase.CERT_INFO)Marshal.PtrToStructure(cert_CONTEXT.pCertInfo, typeof(CAPIBase.CERT_INFO));
			IntPtr value = CAPISafe.CertFindExtension((string)pvCallbackData, cert_INFO.cExtension, cert_INFO.rgExtension);
			if (value == IntPtr.Zero)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x06002A03 RID: 10755 RVA: 0x000BFC10 File Offset: 0x000BDE10
		private unsafe static int FindKeyUsageCallback(SafeCertContextHandle safeCertContextHandle, object pvCallbackData)
		{
			CAPIBase.CERT_CONTEXT cert_CONTEXT = *(CAPIBase.CERT_CONTEXT*)((void*)safeCertContextHandle.DangerousGetHandle());
			uint num = 0U;
			if (!CAPISafe.CertGetIntendedKeyUsage(65537U, cert_CONTEXT.pCertInfo, new IntPtr((void*)(&num)), 4U))
			{
				return 0;
			}
			uint num2 = Convert.ToUInt32(pvCallbackData, null);
			if ((num & num2) == num2)
			{
				return 0;
			}
			return 1;
		}

		// Token: 0x06002A04 RID: 10756 RVA: 0x000BFC60 File Offset: 0x000BDE60
		private static int FindSubjectKeyIdentifierCallback(SafeCertContextHandle safeCertContextHandle, object pvCallbackData)
		{
			SafeLocalAllocHandle safeLocalAllocHandle = SafeLocalAllocHandle.InvalidHandle;
			uint num = 0U;
			if (!CAPISafe.CertGetCertificateContextProperty(safeCertContextHandle, 20U, safeLocalAllocHandle, ref num))
			{
				return 1;
			}
			safeLocalAllocHandle = CAPI.LocalAlloc(0U, new IntPtr((long)((ulong)num)));
			if (!CAPISafe.CertGetCertificateContextProperty(safeCertContextHandle, 20U, safeLocalAllocHandle, ref num))
			{
				return 1;
			}
			byte[] array = (byte[])pvCallbackData;
			if ((long)array.Length != (long)((ulong)num))
			{
				return 1;
			}
			byte[] array2 = new byte[num];
			Marshal.Copy(safeLocalAllocHandle.DangerousGetHandle(), array2, 0, array2.Length);
			safeLocalAllocHandle.Dispose();
			for (uint num2 = 0U; num2 < num; num2 += 1U)
			{
				if (array[(int)num2] != array2[(int)num2])
				{
					return 1;
				}
			}
			return 0;
		}

		// Token: 0x06002A05 RID: 10757 RVA: 0x000BFCEC File Offset: 0x000BDEEC
		private unsafe static SafeCertStoreHandle LoadStoreFromBlob(byte[] rawData, string password, uint dwFlags, bool persistKeyContainers)
		{
			uint num = 0U;
			SafeCertStoreHandle safeCertStoreHandle = SafeCertStoreHandle.InvalidHandle;
			if (!CAPI.CryptQueryObject(2U, rawData, 5938U, 14U, 0U, IntPtr.Zero, new IntPtr((void*)(&num)), IntPtr.Zero, ref safeCertStoreHandle, IntPtr.Zero, IntPtr.Zero))
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
			if (num == 12U)
			{
				safeCertStoreHandle.Dispose();
				safeCertStoreHandle = CAPI.PFXImportCertStore(2U, rawData, password, dwFlags, persistKeyContainers);
			}
			if (safeCertStoreHandle == null || safeCertStoreHandle.IsInvalid)
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
			return safeCertStoreHandle;
		}

		// Token: 0x06002A06 RID: 10758 RVA: 0x000BFD68 File Offset: 0x000BDF68
		private unsafe static SafeCertStoreHandle LoadStoreFromFile(string fileName, string password, uint dwFlags, bool persistKeyContainers)
		{
			uint num = 0U;
			SafeCertStoreHandle safeCertStoreHandle = SafeCertStoreHandle.InvalidHandle;
			if (!CAPI.CryptQueryObject(1U, fileName, 5938U, 14U, 0U, IntPtr.Zero, new IntPtr((void*)(&num)), IntPtr.Zero, ref safeCertStoreHandle, IntPtr.Zero, IntPtr.Zero))
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
			if (num == 12U)
			{
				safeCertStoreHandle.Dispose();
				safeCertStoreHandle = CAPI.PFXImportCertStore(1U, fileName, password, dwFlags, persistKeyContainers);
			}
			if (safeCertStoreHandle == null || safeCertStoreHandle.IsInvalid)
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
			return safeCertStoreHandle;
		}

		// Token: 0x040025BD RID: 9661
		private const uint X509_STORE_CONTENT_FLAGS = 5938U;

		// Token: 0x02000875 RID: 2165
		// (Invoke) Token: 0x06004543 RID: 17731
		internal delegate int FindProcDelegate(SafeCertContextHandle safeCertContextHandle, object pvCallbackData);
	}
}
