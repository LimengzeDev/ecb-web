using System;
using System.Diagnostics;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;

namespace System.Net
{
	// Token: 0x0200012E RID: 302
	internal struct SecureCredential
	{
		// Token: 0x06000B38 RID: 2872 RVA: 0x0003DA74 File Offset: 0x0003BC74
		public SecureCredential(int version, X509Certificate certificate, SecureCredential.Flags flags, SchProtocols protocols, EncryptionPolicy policy)
		{
			this.rootStore = (this.phMappers = (this.palgSupportedAlgs = (this.certContextArray = IntPtr.Zero)));
			this.cCreds = (this.cMappers = (this.cSupportedAlgs = 0));
			if (policy == EncryptionPolicy.RequireEncryption)
			{
				this.dwMinimumCipherStrength = 0;
				this.dwMaximumCipherStrength = 0;
			}
			else if (policy == EncryptionPolicy.AllowNoEncryption)
			{
				this.dwMinimumCipherStrength = -1;
				this.dwMaximumCipherStrength = 0;
			}
			else
			{
				if (policy != EncryptionPolicy.NoEncryption)
				{
					throw new ArgumentException(SR.GetString("net_invalid_enum", new object[]
					{
						"EncryptionPolicy"
					}), "policy");
				}
				this.dwMinimumCipherStrength = -1;
				this.dwMaximumCipherStrength = -1;
			}
			this.dwSessionLifespan = (this.reserved = 0);
			this.version = version;
			this.dwFlags = flags;
			this.grbitEnabledProtocols = protocols;
			if (certificate != null)
			{
				this.certContextArray = certificate.Handle;
				this.cCreds = 1;
			}
		}

		// Token: 0x06000B39 RID: 2873 RVA: 0x0003DB5D File Offset: 0x0003BD5D
		[Conditional("TRAVE")]
		internal void DebugDump()
		{
		}

		// Token: 0x0400100E RID: 4110
		public const int CurrentVersion = 4;

		// Token: 0x0400100F RID: 4111
		public int version;

		// Token: 0x04001010 RID: 4112
		public int cCreds;

		// Token: 0x04001011 RID: 4113
		public IntPtr certContextArray;

		// Token: 0x04001012 RID: 4114
		private readonly IntPtr rootStore;

		// Token: 0x04001013 RID: 4115
		public int cMappers;

		// Token: 0x04001014 RID: 4116
		private readonly IntPtr phMappers;

		// Token: 0x04001015 RID: 4117
		public int cSupportedAlgs;

		// Token: 0x04001016 RID: 4118
		private readonly IntPtr palgSupportedAlgs;

		// Token: 0x04001017 RID: 4119
		public SchProtocols grbitEnabledProtocols;

		// Token: 0x04001018 RID: 4120
		public int dwMinimumCipherStrength;

		// Token: 0x04001019 RID: 4121
		public int dwMaximumCipherStrength;

		// Token: 0x0400101A RID: 4122
		public int dwSessionLifespan;

		// Token: 0x0400101B RID: 4123
		public SecureCredential.Flags dwFlags;

		// Token: 0x0400101C RID: 4124
		public int reserved;

		// Token: 0x02000709 RID: 1801
		[Flags]
		public enum Flags
		{
			// Token: 0x040030D4 RID: 12500
			Zero = 0,
			// Token: 0x040030D5 RID: 12501
			NoSystemMapper = 2,
			// Token: 0x040030D6 RID: 12502
			NoNameCheck = 4,
			// Token: 0x040030D7 RID: 12503
			ValidateManual = 8,
			// Token: 0x040030D8 RID: 12504
			NoDefaultCred = 16,
			// Token: 0x040030D9 RID: 12505
			ValidateAuto = 32,
			// Token: 0x040030DA RID: 12506
			SendAuxRecord = 2097152,
			// Token: 0x040030DB RID: 12507
			UseStrongCrypto = 4194304
		}
	}
}
