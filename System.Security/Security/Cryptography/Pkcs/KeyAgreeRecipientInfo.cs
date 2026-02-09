using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Security.Cryptography.Pkcs
{
	// Token: 0x02000079 RID: 121
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class KeyAgreeRecipientInfo : RecipientInfo
	{
		// Token: 0x06000483 RID: 1155 RVA: 0x00016C13 File Offset: 0x00014E13
		private KeyAgreeRecipientInfo()
		{
		}

		// Token: 0x06000484 RID: 1156 RVA: 0x00016C1C File Offset: 0x00014E1C
		[SecurityCritical]
		internal KeyAgreeRecipientInfo(SafeLocalAllocHandle pRecipientInfo, CAPI.CMSG_KEY_AGREE_CERT_ID_RECIPIENT_INFO certIdRecipient, uint index, uint subIndex) : base(RecipientInfoType.KeyAgreement, RecipientSubType.CertIdKeyAgreement, pRecipientInfo, certIdRecipient, index)
		{
			IntPtr ptr = Marshal.ReadIntPtr(new IntPtr(checked((long)certIdRecipient.rgpRecipientEncryptedKeys + (long)(unchecked((ulong)subIndex) * (ulong)(unchecked((long)Marshal.SizeOf(typeof(IntPtr))))))));
			CAPI.CMSG_RECIPIENT_ENCRYPTED_KEY_INFO encryptedKeyInfo = (CAPI.CMSG_RECIPIENT_ENCRYPTED_KEY_INFO)Marshal.PtrToStructure(ptr, typeof(CAPI.CMSG_RECIPIENT_ENCRYPTED_KEY_INFO));
			this.Reset(1U, certIdRecipient.dwVersion, encryptedKeyInfo, subIndex);
		}

		// Token: 0x06000485 RID: 1157 RVA: 0x00016C8C File Offset: 0x00014E8C
		[SecurityCritical]
		internal KeyAgreeRecipientInfo(SafeLocalAllocHandle pRecipientInfo, CAPI.CMSG_KEY_AGREE_PUBLIC_KEY_RECIPIENT_INFO publicKeyRecipient, uint index, uint subIndex) : base(RecipientInfoType.KeyAgreement, RecipientSubType.PublicKeyAgreement, pRecipientInfo, publicKeyRecipient, index)
		{
			IntPtr ptr = Marshal.ReadIntPtr(new IntPtr(checked((long)publicKeyRecipient.rgpRecipientEncryptedKeys + (long)(unchecked((ulong)subIndex) * (ulong)(unchecked((long)Marshal.SizeOf(typeof(IntPtr))))))));
			CAPI.CMSG_RECIPIENT_ENCRYPTED_KEY_INFO encryptedKeyInfo = (CAPI.CMSG_RECIPIENT_ENCRYPTED_KEY_INFO)Marshal.PtrToStructure(ptr, typeof(CAPI.CMSG_RECIPIENT_ENCRYPTED_KEY_INFO));
			this.Reset(2U, publicKeyRecipient.dwVersion, encryptedKeyInfo, subIndex);
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x06000486 RID: 1158 RVA: 0x00016CFA File Offset: 0x00014EFA
		public override int Version
		{
			get
			{
				return this.m_version;
			}
		}

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x00016D04 File Offset: 0x00014F04
		public SubjectIdentifierOrKey OriginatorIdentifierOrKey
		{
			[SecuritySafeCritical]
			get
			{
				if (this.m_originatorIdentifier == null)
				{
					if (this.m_originatorChoice == 1U)
					{
						CAPI.CMSG_KEY_AGREE_CERT_ID_RECIPIENT_INFO cmsg_KEY_AGREE_CERT_ID_RECIPIENT_INFO = (CAPI.CMSG_KEY_AGREE_CERT_ID_RECIPIENT_INFO)base.CmsgRecipientInfo;
						this.m_originatorIdentifier = new SubjectIdentifierOrKey(cmsg_KEY_AGREE_CERT_ID_RECIPIENT_INFO.OriginatorCertId);
					}
					else
					{
						CAPI.CMSG_KEY_AGREE_PUBLIC_KEY_RECIPIENT_INFO cmsg_KEY_AGREE_PUBLIC_KEY_RECIPIENT_INFO = (CAPI.CMSG_KEY_AGREE_PUBLIC_KEY_RECIPIENT_INFO)base.CmsgRecipientInfo;
						this.m_originatorIdentifier = new SubjectIdentifierOrKey(cmsg_KEY_AGREE_PUBLIC_KEY_RECIPIENT_INFO.OriginatorPublicKeyInfo);
					}
				}
				return this.m_originatorIdentifier;
			}
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000488 RID: 1160 RVA: 0x00016D64 File Offset: 0x00014F64
		public override SubjectIdentifier RecipientIdentifier
		{
			[SecuritySafeCritical]
			get
			{
				if (this.m_recipientIdentifier == null)
				{
					this.m_recipientIdentifier = new SubjectIdentifier(this.m_encryptedKeyInfo.RecipientId);
				}
				return this.m_recipientIdentifier;
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000489 RID: 1161 RVA: 0x00016D8C File Offset: 0x00014F8C
		public DateTime Date
		{
			get
			{
				if (this.m_date == DateTime.MinValue)
				{
					if (this.RecipientIdentifier.Type != SubjectIdentifierType.SubjectKeyIdentifier)
					{
						throw new InvalidOperationException(SecurityResources.GetResourceString("Cryptography_Cms_Key_Agree_Date_Not_Available"));
					}
					long fileTime = (long)((ulong)this.m_encryptedKeyInfo.Date.dwHighDateTime << 32 | (ulong)this.m_encryptedKeyInfo.Date.dwLowDateTime);
					this.m_date = DateTime.FromFileTimeUtc(fileTime);
				}
				return this.m_date;
			}
		}

		// Token: 0x170000F2 RID: 242
		// (get) Token: 0x0600048A RID: 1162 RVA: 0x00016E04 File Offset: 0x00015004
		public CryptographicAttributeObject OtherKeyAttribute
		{
			[SecuritySafeCritical]
			get
			{
				if (this.m_otherKeyAttribute == null)
				{
					if (this.RecipientIdentifier.Type != SubjectIdentifierType.SubjectKeyIdentifier)
					{
						throw new InvalidOperationException(SecurityResources.GetResourceString("Cryptography_Cms_Key_Agree_Other_Key_Attribute_Not_Available"));
					}
					if (this.m_encryptedKeyInfo.pOtherAttr != IntPtr.Zero)
					{
						CAPI.CRYPT_ATTRIBUTE_TYPE_VALUE cryptAttribute = (CAPI.CRYPT_ATTRIBUTE_TYPE_VALUE)Marshal.PtrToStructure(this.m_encryptedKeyInfo.pOtherAttr, typeof(CAPI.CRYPT_ATTRIBUTE_TYPE_VALUE));
						this.m_otherKeyAttribute = new CryptographicAttributeObject(cryptAttribute);
					}
				}
				return this.m_otherKeyAttribute;
			}
		}

		// Token: 0x170000F3 RID: 243
		// (get) Token: 0x0600048B RID: 1163 RVA: 0x00016E80 File Offset: 0x00015080
		public override AlgorithmIdentifier KeyEncryptionAlgorithm
		{
			[SecuritySafeCritical]
			get
			{
				if (this.m_encryptionAlgorithm == null)
				{
					if (this.m_originatorChoice == 1U)
					{
						CAPI.CMSG_KEY_AGREE_CERT_ID_RECIPIENT_INFO cmsg_KEY_AGREE_CERT_ID_RECIPIENT_INFO = (CAPI.CMSG_KEY_AGREE_CERT_ID_RECIPIENT_INFO)base.CmsgRecipientInfo;
						this.m_encryptionAlgorithm = new AlgorithmIdentifier(cmsg_KEY_AGREE_CERT_ID_RECIPIENT_INFO.KeyEncryptionAlgorithm);
					}
					else
					{
						CAPI.CMSG_KEY_AGREE_PUBLIC_KEY_RECIPIENT_INFO cmsg_KEY_AGREE_PUBLIC_KEY_RECIPIENT_INFO = (CAPI.CMSG_KEY_AGREE_PUBLIC_KEY_RECIPIENT_INFO)base.CmsgRecipientInfo;
						this.m_encryptionAlgorithm = new AlgorithmIdentifier(cmsg_KEY_AGREE_PUBLIC_KEY_RECIPIENT_INFO.KeyEncryptionAlgorithm);
					}
				}
				return this.m_encryptionAlgorithm;
			}
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x0600048C RID: 1164 RVA: 0x00016EE0 File Offset: 0x000150E0
		public override byte[] EncryptedKey
		{
			[SecuritySafeCritical]
			get
			{
				if (this.m_encryptedKey.Length == 0 && this.m_encryptedKeyInfo.EncryptedKey.cbData > 0U)
				{
					this.m_encryptedKey = new byte[this.m_encryptedKeyInfo.EncryptedKey.cbData];
					Marshal.Copy(this.m_encryptedKeyInfo.EncryptedKey.pbData, this.m_encryptedKey, 0, this.m_encryptedKey.Length);
				}
				return this.m_encryptedKey;
			}
		}

		// Token: 0x170000F5 RID: 245
		// (get) Token: 0x0600048D RID: 1165 RVA: 0x00016F4E File Offset: 0x0001514E
		internal CAPI.CERT_ID RecipientId
		{
			get
			{
				return this.m_encryptedKeyInfo.RecipientId;
			}
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x0600048E RID: 1166 RVA: 0x00016F5B File Offset: 0x0001515B
		internal uint SubIndex
		{
			get
			{
				return this.m_subIndex;
			}
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x00016F64 File Offset: 0x00015164
		private void Reset(uint originatorChoice, uint version, CAPI.CMSG_RECIPIENT_ENCRYPTED_KEY_INFO encryptedKeyInfo, uint subIndex)
		{
			this.m_encryptedKeyInfo = encryptedKeyInfo;
			this.m_originatorChoice = originatorChoice;
			this.m_version = (int)version;
			this.m_originatorIdentifier = null;
			this.m_userKeyMaterial = new byte[0];
			this.m_encryptionAlgorithm = null;
			this.m_recipientIdentifier = null;
			this.m_encryptedKey = new byte[0];
			this.m_date = DateTime.MinValue;
			this.m_otherKeyAttribute = null;
			this.m_subIndex = subIndex;
		}

		// Token: 0x040004DA RID: 1242
		private CAPI.CMSG_RECIPIENT_ENCRYPTED_KEY_INFO m_encryptedKeyInfo;

		// Token: 0x040004DB RID: 1243
		private uint m_originatorChoice;

		// Token: 0x040004DC RID: 1244
		private int m_version;

		// Token: 0x040004DD RID: 1245
		private SubjectIdentifierOrKey m_originatorIdentifier;

		// Token: 0x040004DE RID: 1246
		private byte[] m_userKeyMaterial;

		// Token: 0x040004DF RID: 1247
		private AlgorithmIdentifier m_encryptionAlgorithm;

		// Token: 0x040004E0 RID: 1248
		private SubjectIdentifier m_recipientIdentifier;

		// Token: 0x040004E1 RID: 1249
		private byte[] m_encryptedKey;

		// Token: 0x040004E2 RID: 1250
		private DateTime m_date;

		// Token: 0x040004E3 RID: 1251
		private CryptographicAttributeObject m_otherKeyAttribute;

		// Token: 0x040004E4 RID: 1252
		private uint m_subIndex;
	}
}
