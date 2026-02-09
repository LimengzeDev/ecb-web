using System;
using System.Collections;

namespace System.Net.Security
{
	// Token: 0x02000352 RID: 850
	internal static class SslSessionsCache
	{
		// Token: 0x06001E7E RID: 7806 RVA: 0x0008F614 File Offset: 0x0008D814
		internal static SafeFreeCredentials TryCachedCredential(byte[] thumbPrint, SchProtocols allowedProtocols, EncryptionPolicy encryptionPolicy)
		{
			if (SslSessionsCache.s_CachedCreds.Count == 0)
			{
				return null;
			}
			object key = new SslSessionsCache.SslCredKey(thumbPrint, allowedProtocols, encryptionPolicy);
			SafeCredentialReference safeCredentialReference = SslSessionsCache.s_CachedCreds[key] as SafeCredentialReference;
			if (safeCredentialReference == null || safeCredentialReference.IsClosed || safeCredentialReference._Target.IsInvalid)
			{
				return null;
			}
			return safeCredentialReference._Target;
		}

		// Token: 0x06001E7F RID: 7807 RVA: 0x0008F670 File Offset: 0x0008D870
		internal static void CacheCredential(SafeFreeCredentials creds, byte[] thumbPrint, SchProtocols allowedProtocols, EncryptionPolicy encryptionPolicy)
		{
			if (creds.IsInvalid)
			{
				return;
			}
			object key = new SslSessionsCache.SslCredKey(thumbPrint, allowedProtocols, encryptionPolicy);
			SafeCredentialReference safeCredentialReference = SslSessionsCache.s_CachedCreds[key] as SafeCredentialReference;
			if (safeCredentialReference == null || safeCredentialReference.IsClosed || safeCredentialReference._Target.IsInvalid)
			{
				Hashtable obj = SslSessionsCache.s_CachedCreds;
				lock (obj)
				{
					safeCredentialReference = (SslSessionsCache.s_CachedCreds[key] as SafeCredentialReference);
					if (safeCredentialReference == null || safeCredentialReference.IsClosed)
					{
						safeCredentialReference = SafeCredentialReference.CreateReference(creds);
						if (safeCredentialReference != null)
						{
							SslSessionsCache.s_CachedCreds[key] = safeCredentialReference;
							if (SslSessionsCache.s_CachedCreds.Count % 32 == 0)
							{
								DictionaryEntry[] array = new DictionaryEntry[SslSessionsCache.s_CachedCreds.Count];
								SslSessionsCache.s_CachedCreds.CopyTo(array, 0);
								for (int i = 0; i < array.Length; i++)
								{
									safeCredentialReference = (array[i].Value as SafeCredentialReference);
									if (safeCredentialReference != null)
									{
										creds = safeCredentialReference._Target;
										safeCredentialReference.Close();
										if (!creds.IsClosed && !creds.IsInvalid && (safeCredentialReference = SafeCredentialReference.CreateReference(creds)) != null)
										{
											SslSessionsCache.s_CachedCreds[array[i].Key] = safeCredentialReference;
										}
										else
										{
											SslSessionsCache.s_CachedCreds.Remove(array[i].Key);
										}
									}
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x04001CCB RID: 7371
		private const int c_CheckExpiredModulo = 32;

		// Token: 0x04001CCC RID: 7372
		private static Hashtable s_CachedCreds = new Hashtable(32);

		// Token: 0x020007CB RID: 1995
		private struct SslCredKey
		{
			// Token: 0x06004381 RID: 17281 RVA: 0x0011C2C4 File Offset: 0x0011A4C4
			internal SslCredKey(byte[] thumbPrint, SchProtocols allowedProtocols, EncryptionPolicy encryptionPolicy)
			{
				this._CertThumbPrint = ((thumbPrint == null) ? SslSessionsCache.SslCredKey.s_EmptyArray : thumbPrint);
				this._HashCode = 0;
				if (thumbPrint != null)
				{
					this._HashCode ^= (int)this._CertThumbPrint[0];
					if (1 < this._CertThumbPrint.Length)
					{
						this._HashCode ^= (int)this._CertThumbPrint[1] << 8;
					}
					if (2 < this._CertThumbPrint.Length)
					{
						this._HashCode ^= (int)this._CertThumbPrint[2] << 16;
					}
					if (3 < this._CertThumbPrint.Length)
					{
						this._HashCode ^= (int)this._CertThumbPrint[3] << 24;
					}
				}
				this._HashCode ^= (int)allowedProtocols;
				this._HashCode ^= (int)encryptionPolicy;
				this._AllowedProtocols = allowedProtocols;
				this._EncryptionPolicy = encryptionPolicy;
			}

			// Token: 0x06004382 RID: 17282 RVA: 0x0011C393 File Offset: 0x0011A593
			public override int GetHashCode()
			{
				return this._HashCode;
			}

			// Token: 0x06004383 RID: 17283 RVA: 0x0011C39B File Offset: 0x0011A59B
			public static bool operator ==(SslSessionsCache.SslCredKey sslCredKey1, SslSessionsCache.SslCredKey sslCredKey2)
			{
				return sslCredKey1 == sslCredKey2 || (sslCredKey1 != null && sslCredKey2 != null && sslCredKey1.Equals(sslCredKey2));
			}

			// Token: 0x06004384 RID: 17284 RVA: 0x0011C3D2 File Offset: 0x0011A5D2
			public static bool operator !=(SslSessionsCache.SslCredKey sslCredKey1, SslSessionsCache.SslCredKey sslCredKey2)
			{
				return sslCredKey1 != sslCredKey2 && (sslCredKey1 == null || sslCredKey2 == null || !sslCredKey1.Equals(sslCredKey2));
			}

			// Token: 0x06004385 RID: 17285 RVA: 0x0011C40C File Offset: 0x0011A60C
			public override bool Equals(object y)
			{
				SslSessionsCache.SslCredKey sslCredKey = (SslSessionsCache.SslCredKey)y;
				if (this._CertThumbPrint.Length != sslCredKey._CertThumbPrint.Length)
				{
					return false;
				}
				if (this._HashCode != sslCredKey._HashCode)
				{
					return false;
				}
				if (this._EncryptionPolicy != sslCredKey._EncryptionPolicy)
				{
					return false;
				}
				if (this._AllowedProtocols != sslCredKey._AllowedProtocols)
				{
					return false;
				}
				for (int i = 0; i < this._CertThumbPrint.Length; i++)
				{
					if (this._CertThumbPrint[i] != sslCredKey._CertThumbPrint[i])
					{
						return false;
					}
				}
				return true;
			}

			// Token: 0x0400345F RID: 13407
			private static readonly byte[] s_EmptyArray = new byte[0];

			// Token: 0x04003460 RID: 13408
			private byte[] _CertThumbPrint;

			// Token: 0x04003461 RID: 13409
			private SchProtocols _AllowedProtocols;

			// Token: 0x04003462 RID: 13410
			private EncryptionPolicy _EncryptionPolicy;

			// Token: 0x04003463 RID: 13411
			private int _HashCode;
		}
	}
}
