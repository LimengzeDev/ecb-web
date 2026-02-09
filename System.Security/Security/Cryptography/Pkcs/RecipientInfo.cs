using System;
using System.Security.Permissions;

namespace System.Security.Cryptography.Pkcs
{
	// Token: 0x02000077 RID: 119
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public abstract class RecipientInfo
	{
		// Token: 0x06000471 RID: 1137 RVA: 0x000044A9 File Offset: 0x000026A9
		internal RecipientInfo()
		{
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x000169C4 File Offset: 0x00014BC4
		[SecurityCritical]
		internal RecipientInfo(RecipientInfoType recipientInfoType, RecipientSubType recipientSubType, SafeLocalAllocHandle pCmsgRecipientInfo, object cmsgRecipientInfo, uint index)
		{
			if (recipientInfoType < RecipientInfoType.Unknown || recipientInfoType > RecipientInfoType.KeyAgreement)
			{
				recipientInfoType = RecipientInfoType.Unknown;
			}
			if (recipientSubType < RecipientSubType.Unknown || recipientSubType > RecipientSubType.PublicKeyAgreement)
			{
				recipientSubType = RecipientSubType.Unknown;
			}
			this.m_recipentInfoType = recipientInfoType;
			this.m_recipientSubType = recipientSubType;
			this.m_pCmsgRecipientInfo = pCmsgRecipientInfo;
			this.m_cmsgRecipientInfo = cmsgRecipientInfo;
			this.m_index = index;
		}

		// Token: 0x170000E1 RID: 225
		// (get) Token: 0x06000473 RID: 1139 RVA: 0x00016A12 File Offset: 0x00014C12
		public RecipientInfoType Type
		{
			get
			{
				return this.m_recipentInfoType;
			}
		}

		// Token: 0x170000E2 RID: 226
		// (get) Token: 0x06000474 RID: 1140
		public abstract int Version { get; }

		// Token: 0x170000E3 RID: 227
		// (get) Token: 0x06000475 RID: 1141
		public abstract SubjectIdentifier RecipientIdentifier { get; }

		// Token: 0x170000E4 RID: 228
		// (get) Token: 0x06000476 RID: 1142
		public abstract AlgorithmIdentifier KeyEncryptionAlgorithm { get; }

		// Token: 0x170000E5 RID: 229
		// (get) Token: 0x06000477 RID: 1143
		public abstract byte[] EncryptedKey { get; }

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000478 RID: 1144 RVA: 0x00016A1A File Offset: 0x00014C1A
		internal RecipientSubType SubType
		{
			get
			{
				return this.m_recipientSubType;
			}
		}

		// Token: 0x170000E7 RID: 231
		// (get) Token: 0x06000479 RID: 1145 RVA: 0x00016A22 File Offset: 0x00014C22
		internal SafeLocalAllocHandle pCmsgRecipientInfo
		{
			[SecurityCritical]
			get
			{
				return this.m_pCmsgRecipientInfo;
			}
		}

		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x0600047A RID: 1146 RVA: 0x00016A2A File Offset: 0x00014C2A
		internal object CmsgRecipientInfo
		{
			get
			{
				return this.m_cmsgRecipientInfo;
			}
		}

		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x0600047B RID: 1147 RVA: 0x00016A32 File Offset: 0x00014C32
		internal uint Index
		{
			get
			{
				return this.m_index;
			}
		}

		// Token: 0x040004D1 RID: 1233
		private RecipientInfoType m_recipentInfoType;

		// Token: 0x040004D2 RID: 1234
		private RecipientSubType m_recipientSubType;

		// Token: 0x040004D3 RID: 1235
		[SecurityCritical]
		private SafeLocalAllocHandle m_pCmsgRecipientInfo;

		// Token: 0x040004D4 RID: 1236
		private object m_cmsgRecipientInfo;

		// Token: 0x040004D5 RID: 1237
		private uint m_index;
	}
}
