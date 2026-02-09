using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Security.Cryptography.Pkcs
{
	// Token: 0x02000078 RID: 120
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class KeyTransRecipientInfo : RecipientInfo
	{
		// Token: 0x0600047C RID: 1148 RVA: 0x00016A3C File Offset: 0x00014C3C
		[SecurityCritical]
		internal unsafe KeyTransRecipientInfo(SafeLocalAllocHandle pRecipientInfo, CAPI.CERT_INFO certInfo, uint index) : base(RecipientInfoType.KeyTransport, RecipientSubType.Pkcs7KeyTransport, pRecipientInfo, certInfo, index)
		{
			int version = 2;
			byte* ptr = (byte*)((void*)certInfo.SerialNumber.pbData);
			int num = 0;
			while ((long)num < (long)((ulong)certInfo.SerialNumber.cbData))
			{
				if (*(ptr++) != 0)
				{
					version = 0;
					break;
				}
				num++;
			}
			this.Reset(version);
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x00016A97 File Offset: 0x00014C97
		[SecurityCritical]
		internal KeyTransRecipientInfo(SafeLocalAllocHandle pRecipientInfo, CAPI.CMSG_KEY_TRANS_RECIPIENT_INFO keyTrans, uint index) : base(RecipientInfoType.KeyTransport, RecipientSubType.CmsKeyTransport, pRecipientInfo, keyTrans, index)
		{
			this.Reset((int)keyTrans.dwVersion);
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x0600047E RID: 1150 RVA: 0x00016AB5 File Offset: 0x00014CB5
		public override int Version
		{
			get
			{
				return this.m_version;
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x0600047F RID: 1151 RVA: 0x00016AC0 File Offset: 0x00014CC0
		public override SubjectIdentifier RecipientIdentifier
		{
			[SecuritySafeCritical]
			get
			{
				if (this.m_recipientIdentifier == null)
				{
					if (base.SubType == RecipientSubType.CmsKeyTransport)
					{
						CAPI.CMSG_KEY_TRANS_RECIPIENT_INFO cmsg_KEY_TRANS_RECIPIENT_INFO = (CAPI.CMSG_KEY_TRANS_RECIPIENT_INFO)base.CmsgRecipientInfo;
						this.m_recipientIdentifier = new SubjectIdentifier(cmsg_KEY_TRANS_RECIPIENT_INFO.RecipientId);
					}
					else
					{
						CAPI.CERT_INFO certInfo = (CAPI.CERT_INFO)base.CmsgRecipientInfo;
						this.m_recipientIdentifier = new SubjectIdentifier(certInfo);
					}
				}
				return this.m_recipientIdentifier;
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000480 RID: 1152 RVA: 0x00016B1C File Offset: 0x00014D1C
		public override AlgorithmIdentifier KeyEncryptionAlgorithm
		{
			[SecuritySafeCritical]
			get
			{
				if (this.m_encryptionAlgorithm == null)
				{
					if (base.SubType == RecipientSubType.CmsKeyTransport)
					{
						CAPI.CMSG_KEY_TRANS_RECIPIENT_INFO cmsg_KEY_TRANS_RECIPIENT_INFO = (CAPI.CMSG_KEY_TRANS_RECIPIENT_INFO)base.CmsgRecipientInfo;
						this.m_encryptionAlgorithm = new AlgorithmIdentifier(cmsg_KEY_TRANS_RECIPIENT_INFO.KeyEncryptionAlgorithm);
					}
					else
					{
						CAPI.CERT_INFO cert_INFO = (CAPI.CERT_INFO)base.CmsgRecipientInfo;
						this.m_encryptionAlgorithm = new AlgorithmIdentifier(cert_INFO.SignatureAlgorithm);
					}
				}
				return this.m_encryptionAlgorithm;
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000481 RID: 1153 RVA: 0x00016B7C File Offset: 0x00014D7C
		public override byte[] EncryptedKey
		{
			[SecuritySafeCritical]
			get
			{
				if (this.m_encryptedKey.Length == 0 && base.SubType == RecipientSubType.CmsKeyTransport)
				{
					CAPI.CMSG_KEY_TRANS_RECIPIENT_INFO cmsg_KEY_TRANS_RECIPIENT_INFO = (CAPI.CMSG_KEY_TRANS_RECIPIENT_INFO)base.CmsgRecipientInfo;
					if (cmsg_KEY_TRANS_RECIPIENT_INFO.EncryptedKey.cbData > 0U)
					{
						this.m_encryptedKey = new byte[cmsg_KEY_TRANS_RECIPIENT_INFO.EncryptedKey.cbData];
						Marshal.Copy(cmsg_KEY_TRANS_RECIPIENT_INFO.EncryptedKey.pbData, this.m_encryptedKey, 0, this.m_encryptedKey.Length);
					}
				}
				return this.m_encryptedKey;
			}
		}

		// Token: 0x06000482 RID: 1154 RVA: 0x00016BF0 File Offset: 0x00014DF0
		private void Reset(int version)
		{
			this.m_version = version;
			this.m_recipientIdentifier = null;
			this.m_encryptionAlgorithm = null;
			this.m_encryptedKey = new byte[0];
		}

		// Token: 0x040004D6 RID: 1238
		private int m_version;

		// Token: 0x040004D7 RID: 1239
		private SubjectIdentifier m_recipientIdentifier;

		// Token: 0x040004D8 RID: 1240
		private AlgorithmIdentifier m_encryptionAlgorithm;

		// Token: 0x040004D9 RID: 1241
		private byte[] m_encryptedKey;
	}
}
