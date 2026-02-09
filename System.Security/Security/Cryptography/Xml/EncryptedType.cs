using System;
using System.Security.Permissions;
using System.Xml;

namespace System.Security.Cryptography.Xml
{
	// Token: 0x0200003C RID: 60
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public abstract class EncryptedType
	{
		// Token: 0x1700004A RID: 74
		// (get) Token: 0x060001A9 RID: 425 RVA: 0x00007E22 File Offset: 0x00006022
		internal bool CacheValid
		{
			get
			{
				return this.m_cachedXml != null;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x060001AA RID: 426 RVA: 0x00007E2D File Offset: 0x0000602D
		// (set) Token: 0x060001AB RID: 427 RVA: 0x00007E35 File Offset: 0x00006035
		public virtual string Id
		{
			get
			{
				return this.m_id;
			}
			set
			{
				this.m_id = value;
				this.m_cachedXml = null;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x060001AC RID: 428 RVA: 0x00007E45 File Offset: 0x00006045
		// (set) Token: 0x060001AD RID: 429 RVA: 0x00007E4D File Offset: 0x0000604D
		public virtual string Type
		{
			get
			{
				return this.m_type;
			}
			set
			{
				this.m_type = value;
				this.m_cachedXml = null;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060001AE RID: 430 RVA: 0x00007E5D File Offset: 0x0000605D
		// (set) Token: 0x060001AF RID: 431 RVA: 0x00007E65 File Offset: 0x00006065
		public virtual string MimeType
		{
			get
			{
				return this.m_mimeType;
			}
			set
			{
				this.m_mimeType = value;
				this.m_cachedXml = null;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060001B0 RID: 432 RVA: 0x00007E75 File Offset: 0x00006075
		// (set) Token: 0x060001B1 RID: 433 RVA: 0x00007E7D File Offset: 0x0000607D
		public virtual string Encoding
		{
			get
			{
				return this.m_encoding;
			}
			set
			{
				this.m_encoding = value;
				this.m_cachedXml = null;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x060001B2 RID: 434 RVA: 0x00007E8D File Offset: 0x0000608D
		// (set) Token: 0x060001B3 RID: 435 RVA: 0x00007EA8 File Offset: 0x000060A8
		public KeyInfo KeyInfo
		{
			get
			{
				if (this.m_keyInfo == null)
				{
					this.m_keyInfo = new KeyInfo();
				}
				return this.m_keyInfo;
			}
			set
			{
				this.m_keyInfo = value;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060001B4 RID: 436 RVA: 0x00007EB1 File Offset: 0x000060B1
		// (set) Token: 0x060001B5 RID: 437 RVA: 0x00007EB9 File Offset: 0x000060B9
		public virtual EncryptionMethod EncryptionMethod
		{
			get
			{
				return this.m_encryptionMethod;
			}
			set
			{
				this.m_encryptionMethod = value;
				this.m_cachedXml = null;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060001B6 RID: 438 RVA: 0x00007EC9 File Offset: 0x000060C9
		public virtual EncryptionPropertyCollection EncryptionProperties
		{
			get
			{
				if (this.m_props == null)
				{
					this.m_props = new EncryptionPropertyCollection();
				}
				return this.m_props;
			}
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x00007EE4 File Offset: 0x000060E4
		public void AddProperty(EncryptionProperty ep)
		{
			this.EncryptionProperties.Add(ep);
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060001B8 RID: 440 RVA: 0x00007EF3 File Offset: 0x000060F3
		// (set) Token: 0x060001B9 RID: 441 RVA: 0x00007F0E File Offset: 0x0000610E
		public virtual CipherData CipherData
		{
			get
			{
				if (this.m_cipherData == null)
				{
					this.m_cipherData = new CipherData();
				}
				return this.m_cipherData;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_cipherData = value;
				this.m_cachedXml = null;
			}
		}

		// Token: 0x060001BA RID: 442
		public abstract void LoadXml(XmlElement value);

		// Token: 0x060001BB RID: 443
		public abstract XmlElement GetXml();

		// Token: 0x040003B6 RID: 950
		private string m_id;

		// Token: 0x040003B7 RID: 951
		private string m_type;

		// Token: 0x040003B8 RID: 952
		private string m_mimeType;

		// Token: 0x040003B9 RID: 953
		private string m_encoding;

		// Token: 0x040003BA RID: 954
		private EncryptionMethod m_encryptionMethod;

		// Token: 0x040003BB RID: 955
		private CipherData m_cipherData;

		// Token: 0x040003BC RID: 956
		private EncryptionPropertyCollection m_props;

		// Token: 0x040003BD RID: 957
		private KeyInfo m_keyInfo;

		// Token: 0x040003BE RID: 958
		internal XmlElement m_cachedXml;
	}
}
