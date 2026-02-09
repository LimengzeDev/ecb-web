using System;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Security.Permissions;

namespace System.Security.Cryptography.Pkcs
{
	// Token: 0x02000085 RID: 133
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class SignedCms
	{
		// Token: 0x060004ED RID: 1261 RVA: 0x00019973 File Offset: 0x00017B73
		public SignedCms() : this(SubjectIdentifierType.IssuerAndSerialNumber, new ContentInfo(Oid.FromOidValue("1.2.840.113549.1.7.1", OidGroup.ExtensionOrAttribute), new byte[0]), false)
		{
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x00019993 File Offset: 0x00017B93
		public SignedCms(SubjectIdentifierType signerIdentifierType) : this(signerIdentifierType, new ContentInfo(Oid.FromOidValue("1.2.840.113549.1.7.1", OidGroup.ExtensionOrAttribute), new byte[0]), false)
		{
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x000199B3 File Offset: 0x00017BB3
		public SignedCms(ContentInfo contentInfo) : this(SubjectIdentifierType.IssuerAndSerialNumber, contentInfo, false)
		{
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x000199BE File Offset: 0x00017BBE
		public SignedCms(SubjectIdentifierType signerIdentifierType, ContentInfo contentInfo) : this(signerIdentifierType, contentInfo, false)
		{
		}

		// Token: 0x060004F1 RID: 1265 RVA: 0x000199C9 File Offset: 0x00017BC9
		public SignedCms(ContentInfo contentInfo, bool detached) : this(SubjectIdentifierType.IssuerAndSerialNumber, contentInfo, detached)
		{
		}

		// Token: 0x060004F2 RID: 1266 RVA: 0x000199D4 File Offset: 0x00017BD4
		[SecuritySafeCritical]
		public SignedCms(SubjectIdentifierType signerIdentifierType, ContentInfo contentInfo, bool detached)
		{
			if (contentInfo == null)
			{
				throw new ArgumentNullException("contentInfo");
			}
			if (contentInfo.Content == null)
			{
				throw new ArgumentNullException("contentInfo.Content");
			}
			if (signerIdentifierType != SubjectIdentifierType.SubjectKeyIdentifier && signerIdentifierType != SubjectIdentifierType.IssuerAndSerialNumber && signerIdentifierType != SubjectIdentifierType.NoSignature)
			{
				signerIdentifierType = SubjectIdentifierType.IssuerAndSerialNumber;
			}
			this.m_safeCryptMsgHandle = SafeCryptMsgHandle.InvalidHandle;
			this.m_signerIdentifierType = signerIdentifierType;
			this.m_version = 0;
			this.m_contentInfo = contentInfo;
			this.m_detached = detached;
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060004F3 RID: 1267 RVA: 0x00019A3E File Offset: 0x00017C3E
		public int Version
		{
			[SecuritySafeCritical]
			get
			{
				if (this.m_safeCryptMsgHandle == null || this.m_safeCryptMsgHandle.IsInvalid)
				{
					return this.m_version;
				}
				return (int)PkcsUtils.GetVersion(this.m_safeCryptMsgHandle);
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060004F4 RID: 1268 RVA: 0x00019A67 File Offset: 0x00017C67
		public ContentInfo ContentInfo
		{
			get
			{
				return this.m_contentInfo;
			}
		}

		// Token: 0x1700010B RID: 267
		// (get) Token: 0x060004F5 RID: 1269 RVA: 0x00019A6F File Offset: 0x00017C6F
		public bool Detached
		{
			get
			{
				return this.m_detached;
			}
		}

		// Token: 0x1700010C RID: 268
		// (get) Token: 0x060004F6 RID: 1270 RVA: 0x00019A77 File Offset: 0x00017C77
		public X509Certificate2Collection Certificates
		{
			[SecuritySafeCritical]
			get
			{
				if (this.m_safeCryptMsgHandle == null || this.m_safeCryptMsgHandle.IsInvalid)
				{
					return new X509Certificate2Collection();
				}
				return PkcsUtils.GetCertificates(this.m_safeCryptMsgHandle);
			}
		}

		// Token: 0x1700010D RID: 269
		// (get) Token: 0x060004F7 RID: 1271 RVA: 0x00019A9F File Offset: 0x00017C9F
		public SignerInfoCollection SignerInfos
		{
			[SecuritySafeCritical]
			get
			{
				if (this.m_safeCryptMsgHandle == null || this.m_safeCryptMsgHandle.IsInvalid)
				{
					return new SignerInfoCollection();
				}
				return new SignerInfoCollection(this);
			}
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x00019AC2 File Offset: 0x00017CC2
		[SecuritySafeCritical]
		public byte[] Encode()
		{
			if (this.m_safeCryptMsgHandle == null || this.m_safeCryptMsgHandle.IsInvalid)
			{
				throw new InvalidOperationException(SecurityResources.GetResourceString("Cryptography_Cms_MessageNotSigned"));
			}
			return PkcsUtils.GetMessage(this.m_safeCryptMsgHandle);
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x00019AF4 File Offset: 0x00017CF4
		[SecuritySafeCritical]
		public void Decode(byte[] encodedMessage)
		{
			if (encodedMessage == null)
			{
				throw new ArgumentNullException("encodedMessage");
			}
			if (this.m_safeCryptMsgHandle != null && !this.m_safeCryptMsgHandle.IsInvalid)
			{
				this.m_safeCryptMsgHandle.Dispose();
			}
			this.m_safeCryptMsgHandle = SignedCms.OpenToDecode(encodedMessage, this.ContentInfo, this.Detached);
			if (!this.Detached)
			{
				Oid contentType = PkcsUtils.GetContentType(this.m_safeCryptMsgHandle);
				byte[] content = PkcsUtils.GetContent(this.m_safeCryptMsgHandle);
				this.m_contentInfo = new ContentInfo(contentType, content);
			}
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x00019B74 File Offset: 0x00017D74
		public void ComputeSignature()
		{
			this.ComputeSignature(new CmsSigner(this.m_signerIdentifierType), true);
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x00019B88 File Offset: 0x00017D88
		public void ComputeSignature(CmsSigner signer)
		{
			this.ComputeSignature(signer, true);
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x00019B92 File Offset: 0x00017D92
		[SecuritySafeCritical]
		private static int SafeGetLastWin32Error()
		{
			return Marshal.GetLastWin32Error();
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x00019B9C File Offset: 0x00017D9C
		[SecuritySafeCritical]
		public void ComputeSignature(CmsSigner signer, bool silent)
		{
			if (signer == null)
			{
				throw new ArgumentNullException("signer");
			}
			if (this.ContentInfo.Content.Length == 0)
			{
				throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Cms_Sign_Empty_Content"));
			}
			if (SubjectIdentifierType.NoSignature == signer.SignerIdentifierType)
			{
				if (this.m_safeCryptMsgHandle != null && !this.m_safeCryptMsgHandle.IsInvalid)
				{
					throw new CryptographicException(SecurityResources.GetResourceString("Cryptography_Cms_Sign_No_Signature_First_Signer"));
				}
				this.Sign(signer, silent);
				return;
			}
			else
			{
				if (signer.Certificate == null)
				{
					if (silent)
					{
						throw new InvalidOperationException(SecurityResources.GetResourceString("Cryptography_Cms_RecipientCertificateNotFound"));
					}
					signer.Certificate = PkcsUtils.SelectSignerCertificate();
				}
				if (!signer.Certificate.HasPrivateKey)
				{
					throw new CryptographicException(-2146893811);
				}
				CspParameters parameters = new CspParameters();
				if (X509Utils.GetPrivateKeyInfo(X509Utils.GetCertContext(signer.Certificate), ref parameters))
				{
					KeyContainerPermission keyContainerPermission = new KeyContainerPermission(KeyContainerPermissionFlags.NoFlags);
					KeyContainerPermissionAccessEntry accessEntry = new KeyContainerPermissionAccessEntry(parameters, KeyContainerPermissionFlags.Open | KeyContainerPermissionFlags.Sign);
					keyContainerPermission.AccessEntries.Add(accessEntry);
					keyContainerPermission.Demand();
				}
				if (this.m_safeCryptMsgHandle == null || this.m_safeCryptMsgHandle.IsInvalid)
				{
					this.Sign(signer, silent);
					return;
				}
				this.CoSign(signer, silent);
				return;
			}
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x00019CB0 File Offset: 0x00017EB0
		[SecuritySafeCritical]
		public unsafe void RemoveSignature(int index)
		{
			if (this.m_safeCryptMsgHandle == null || this.m_safeCryptMsgHandle.IsInvalid)
			{
				throw new InvalidOperationException(SecurityResources.GetResourceString("Cryptography_Cms_MessageNotSigned"));
			}
			uint num = 0U;
			uint num2 = (uint)Marshal.SizeOf(typeof(uint));
			if (!CAPI.CAPISafe.CryptMsgGetParam(this.m_safeCryptMsgHandle, 5U, 0U, new IntPtr((void*)(&num)), new IntPtr((void*)(&num2))))
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
			if (index < 0 || index >= (int)num)
			{
				throw new ArgumentOutOfRangeException("index", SecurityResources.GetResourceString("ArgumentOutOfRange_Index"));
			}
			if (!CAPI.CryptMsgControl(this.m_safeCryptMsgHandle, 0U, 7U, new IntPtr((void*)(&index))))
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x00019D5D File Offset: 0x00017F5D
		[SecuritySafeCritical]
		public void RemoveSignature(SignerInfo signerInfo)
		{
			if (signerInfo == null)
			{
				throw new ArgumentNullException("signerInfo");
			}
			this.RemoveSignature(PkcsUtils.GetSignerIndex(this.m_safeCryptMsgHandle, signerInfo, 0));
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x00019D80 File Offset: 0x00017F80
		public void CheckSignature(bool verifySignatureOnly)
		{
			this.CheckSignature(new X509Certificate2Collection(), verifySignatureOnly);
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x00019D90 File Offset: 0x00017F90
		[SecuritySafeCritical]
		public void CheckSignature(X509Certificate2Collection extraStore, bool verifySignatureOnly)
		{
			if (this.m_safeCryptMsgHandle == null || this.m_safeCryptMsgHandle.IsInvalid)
			{
				throw new InvalidOperationException(SecurityResources.GetResourceString("Cryptography_Cms_MessageNotSigned"));
			}
			if (extraStore == null)
			{
				throw new ArgumentNullException("extraStore");
			}
			SignedCms.CheckSignatures(this.SignerInfos, extraStore, verifySignatureOnly);
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x00019DDD File Offset: 0x00017FDD
		[SecuritySafeCritical]
		public void CheckHash()
		{
			if (this.m_safeCryptMsgHandle == null || this.m_safeCryptMsgHandle.IsInvalid)
			{
				throw new InvalidOperationException(SecurityResources.GetResourceString("Cryptography_Cms_MessageNotSigned"));
			}
			SignedCms.CheckHashes(this.SignerInfos);
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x00019E0F File Offset: 0x0001800F
		[SecurityCritical]
		internal SafeCryptMsgHandle GetCryptMsgHandle()
		{
			return this.m_safeCryptMsgHandle;
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x00019E18 File Offset: 0x00018018
		[SecuritySafeCritical]
		internal void ReopenToDecode()
		{
			byte[] message = PkcsUtils.GetMessage(this.m_safeCryptMsgHandle);
			if (this.m_safeCryptMsgHandle != null && !this.m_safeCryptMsgHandle.IsInvalid)
			{
				this.m_safeCryptMsgHandle.Dispose();
			}
			this.m_safeCryptMsgHandle = SignedCms.OpenToDecode(message, this.ContentInfo, this.Detached);
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x00019E6C File Offset: 0x0001806C
		[SecuritySafeCritical]
		private unsafe void Sign(CmsSigner signer, bool silent)
		{
			CAPI.CMSG_SIGNED_ENCODE_INFO cmsg_SIGNED_ENCODE_INFO = new CAPI.CMSG_SIGNED_ENCODE_INFO(Marshal.SizeOf(typeof(CAPI.CMSG_SIGNED_ENCODE_INFO)));
			SafeCryptProvHandle safeCryptProvHandle;
			CAPI.CMSG_SIGNER_ENCODE_INFO cmsg_SIGNER_ENCODE_INFO = PkcsUtils.CreateSignerEncodeInfo(signer, silent, out safeCryptProvHandle);
			byte[] encodedMessage = null;
			SafeCryptMsgHandle safeCryptMsgHandle;
			try
			{
				SafeLocalAllocHandle safeLocalAllocHandle = CAPI.LocalAlloc(0U, new IntPtr(Marshal.SizeOf(typeof(CAPI.CMSG_SIGNER_ENCODE_INFO))));
				try
				{
					Marshal.StructureToPtr(cmsg_SIGNER_ENCODE_INFO, safeLocalAllocHandle.DangerousGetHandle(), false);
					X509Certificate2Collection x509Certificate2Collection = PkcsUtils.CreateBagOfCertificates(signer);
					SafeLocalAllocHandle safeLocalAllocHandle2 = PkcsUtils.CreateEncodedCertBlob(x509Certificate2Collection);
					cmsg_SIGNED_ENCODE_INFO.cSigners = 1U;
					cmsg_SIGNED_ENCODE_INFO.rgSigners = safeLocalAllocHandle.DangerousGetHandle();
					cmsg_SIGNED_ENCODE_INFO.cCertEncoded = (uint)x509Certificate2Collection.Count;
					if (x509Certificate2Collection.Count > 0)
					{
						cmsg_SIGNED_ENCODE_INFO.rgCertEncoded = safeLocalAllocHandle2.DangerousGetHandle();
					}
					if (string.Compare(this.ContentInfo.ContentType.Value, "1.2.840.113549.1.7.1", StringComparison.OrdinalIgnoreCase) == 0)
					{
						safeCryptMsgHandle = CAPI.CryptMsgOpenToEncode(65537U, this.Detached ? 4U : 0U, 2U, new IntPtr((void*)(&cmsg_SIGNED_ENCODE_INFO)), IntPtr.Zero, IntPtr.Zero);
					}
					else
					{
						safeCryptMsgHandle = CAPI.CryptMsgOpenToEncode(65537U, this.Detached ? 4U : 0U, 2U, new IntPtr((void*)(&cmsg_SIGNED_ENCODE_INFO)), this.ContentInfo.ContentType.Value, IntPtr.Zero);
					}
					if (safeCryptMsgHandle == null || safeCryptMsgHandle.IsInvalid)
					{
						throw new CryptographicException(Marshal.GetLastWin32Error());
					}
					if (this.ContentInfo.Content.Length != 0 && !CAPI.CAPISafe.CryptMsgUpdate(safeCryptMsgHandle, this.ContentInfo.pContent, (uint)this.ContentInfo.Content.Length, true))
					{
						throw new CryptographicException(Marshal.GetLastWin32Error());
					}
					encodedMessage = PkcsUtils.GetContent(safeCryptMsgHandle);
					safeCryptMsgHandle.Dispose();
					safeLocalAllocHandle2.Dispose();
				}
				finally
				{
					Marshal.DestroyStructure(safeLocalAllocHandle.DangerousGetHandle(), typeof(CAPI.CMSG_SIGNER_ENCODE_INFO));
					safeLocalAllocHandle.Dispose();
				}
			}
			finally
			{
				cmsg_SIGNER_ENCODE_INFO.Dispose();
				safeCryptProvHandle.Dispose();
			}
			safeCryptMsgHandle = SignedCms.OpenToDecode(encodedMessage, this.ContentInfo, this.Detached);
			if (this.m_safeCryptMsgHandle != null && !this.m_safeCryptMsgHandle.IsInvalid)
			{
				this.m_safeCryptMsgHandle.Dispose();
			}
			this.m_safeCryptMsgHandle = safeCryptMsgHandle;
			GC.KeepAlive(signer);
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x0001A0A0 File Offset: 0x000182A0
		[SecuritySafeCritical]
		private void CoSign(CmsSigner signer, bool silent)
		{
			SafeCryptProvHandle safeCryptProvHandle;
			CAPI.CMSG_SIGNER_ENCODE_INFO cmsg_SIGNER_ENCODE_INFO = PkcsUtils.CreateSignerEncodeInfo(signer, silent, out safeCryptProvHandle);
			try
			{
				SafeLocalAllocHandle safeLocalAllocHandle = CAPI.LocalAlloc(64U, new IntPtr(Marshal.SizeOf(typeof(CAPI.CMSG_SIGNER_ENCODE_INFO))));
				try
				{
					Marshal.StructureToPtr(cmsg_SIGNER_ENCODE_INFO, safeLocalAllocHandle.DangerousGetHandle(), false);
					if (!CAPI.CryptMsgControl(this.m_safeCryptMsgHandle, 0U, 6U, safeLocalAllocHandle.DangerousGetHandle()))
					{
						throw new CryptographicException(Marshal.GetLastWin32Error());
					}
				}
				finally
				{
					Marshal.DestroyStructure(safeLocalAllocHandle.DangerousGetHandle(), typeof(CAPI.CMSG_SIGNER_ENCODE_INFO));
					safeLocalAllocHandle.Dispose();
				}
			}
			finally
			{
				cmsg_SIGNER_ENCODE_INFO.Dispose();
				safeCryptProvHandle.Dispose();
			}
			PkcsUtils.AddCertsToMessage(this.m_safeCryptMsgHandle, this.Certificates, PkcsUtils.CreateBagOfCertificates(signer));
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x0001A168 File Offset: 0x00018368
		[SecuritySafeCritical]
		private static SafeCryptMsgHandle OpenToDecode(byte[] encodedMessage, ContentInfo contentInfo, bool detached)
		{
			SafeCryptMsgHandle safeCryptMsgHandle = CAPI.CAPISafe.CryptMsgOpenToDecode(65537U, detached ? 4U : 0U, 0U, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
			if (safeCryptMsgHandle == null || safeCryptMsgHandle.IsInvalid)
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
			if (!CAPI.CAPISafe.CryptMsgUpdate(safeCryptMsgHandle, encodedMessage, (uint)encodedMessage.Length, true))
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
			if (2U != PkcsUtils.GetMessageType(safeCryptMsgHandle))
			{
				throw new CryptographicException(-2146889724);
			}
			if (detached)
			{
				byte[] content = contentInfo.Content;
				if (content != null && content.Length != 0 && !CAPI.CAPISafe.CryptMsgUpdate(safeCryptMsgHandle, content, (uint)content.Length, true))
				{
					throw new CryptographicException(Marshal.GetLastWin32Error());
				}
			}
			return safeCryptMsgHandle;
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x0001A204 File Offset: 0x00018404
		private static void CheckSignatures(SignerInfoCollection signers, X509Certificate2Collection extraStore, bool verifySignatureOnly)
		{
			if (signers == null || signers.Count < 1)
			{
				throw new CryptographicException(-2146885618);
			}
			foreach (SignerInfo signerInfo in signers)
			{
				signerInfo.CheckSignature(extraStore, verifySignatureOnly);
				if (signerInfo.CounterSignerInfos.Count > 0)
				{
					SignedCms.CheckSignatures(signerInfo.CounterSignerInfos, extraStore, verifySignatureOnly);
				}
			}
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x0001A264 File Offset: 0x00018464
		private static void CheckHashes(SignerInfoCollection signers)
		{
			if (signers == null || signers.Count < 1)
			{
				throw new CryptographicException(-2146885618);
			}
			foreach (SignerInfo signerInfo in signers)
			{
				if (signerInfo.SignerIdentifier.Type == SubjectIdentifierType.NoSignature)
				{
					signerInfo.CheckHash();
				}
			}
		}

		// Token: 0x04000505 RID: 1285
		[SecurityCritical]
		private SafeCryptMsgHandle m_safeCryptMsgHandle;

		// Token: 0x04000506 RID: 1286
		private int m_version;

		// Token: 0x04000507 RID: 1287
		private SubjectIdentifierType m_signerIdentifierType;

		// Token: 0x04000508 RID: 1288
		private ContentInfo m_contentInfo;

		// Token: 0x04000509 RID: 1289
		private bool m_detached;
	}
}
