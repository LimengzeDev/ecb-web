using System;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Security.Cryptography.Pkcs
{
	// Token: 0x02000083 RID: 131
	[HostProtection(SecurityAction.LinkDemand, MayLeakOnAbort = true)]
	public sealed class ContentInfo
	{
		// Token: 0x060004C1 RID: 1217 RVA: 0x00017DD5 File Offset: 0x00015FD5
		private ContentInfo() : this(Oid.FromOidValue("1.2.840.113549.1.7.1", OidGroup.ExtensionOrAttribute), new byte[0])
		{
		}

		// Token: 0x060004C2 RID: 1218 RVA: 0x00017DEE File Offset: 0x00015FEE
		public ContentInfo(byte[] content) : this(Oid.FromOidValue("1.2.840.113549.1.7.1", OidGroup.ExtensionOrAttribute), content)
		{
		}

		// Token: 0x060004C3 RID: 1219 RVA: 0x00017E02 File Offset: 0x00016002
		public ContentInfo(Oid contentType, byte[] content)
		{
			if (contentType == null)
			{
				throw new ArgumentNullException("contentType");
			}
			if (content == null)
			{
				throw new ArgumentNullException("content");
			}
			this.m_contentType = contentType;
			this.m_content = content;
		}

		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060004C4 RID: 1220 RVA: 0x00017E3F File Offset: 0x0001603F
		public Oid ContentType
		{
			get
			{
				return this.m_contentType;
			}
		}

		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060004C5 RID: 1221 RVA: 0x00017E47 File Offset: 0x00016047
		public byte[] Content
		{
			get
			{
				return this.m_content;
			}
		}

		// Token: 0x060004C6 RID: 1222 RVA: 0x00017E50 File Offset: 0x00016050
		[SecuritySafeCritical]
		~ContentInfo()
		{
			if (this.m_gcHandle.IsAllocated)
			{
				this.m_gcHandle.Free();
			}
		}

		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060004C7 RID: 1223 RVA: 0x00017E90 File Offset: 0x00016090
		internal IntPtr pContent
		{
			[SecurityCritical]
			get
			{
				if (IntPtr.Zero == this.m_pContent && this.m_content != null && this.m_content.Length != 0)
				{
					this.m_gcHandle = GCHandle.Alloc(this.m_content, GCHandleType.Pinned);
					this.m_pContent = Marshal.UnsafeAddrOfPinnedArrayElement(this.m_content, 0);
				}
				return this.m_pContent;
			}
		}

		// Token: 0x060004C8 RID: 1224 RVA: 0x00017EEC File Offset: 0x000160EC
		[SecuritySafeCritical]
		public static Oid GetContentType(byte[] encodedMessage)
		{
			if (encodedMessage == null)
			{
				throw new ArgumentNullException("encodedMessage");
			}
			SafeCryptMsgHandle safeCryptMsgHandle = CAPI.CAPISafe.CryptMsgOpenToDecode(65537U, 0U, 0U, IntPtr.Zero, IntPtr.Zero, IntPtr.Zero);
			if (safeCryptMsgHandle == null || safeCryptMsgHandle.IsInvalid)
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
			if (!CAPI.CAPISafe.CryptMsgUpdate(safeCryptMsgHandle, encodedMessage, (uint)encodedMessage.Length, true))
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
			Oid result;
			switch (PkcsUtils.GetMessageType(safeCryptMsgHandle))
			{
			case 1U:
				result = Oid.FromOidValue("1.2.840.113549.1.7.1", OidGroup.ExtensionOrAttribute);
				break;
			case 2U:
				result = Oid.FromOidValue("1.2.840.113549.1.7.2", OidGroup.ExtensionOrAttribute);
				break;
			case 3U:
				result = Oid.FromOidValue("1.2.840.113549.1.7.3", OidGroup.ExtensionOrAttribute);
				break;
			case 4U:
				result = Oid.FromOidValue("1.2.840.113549.1.7.4", OidGroup.ExtensionOrAttribute);
				break;
			case 5U:
				result = Oid.FromOidValue("1.2.840.113549.1.7.5", OidGroup.ExtensionOrAttribute);
				break;
			case 6U:
				result = Oid.FromOidValue("1.2.840.113549.1.7.6", OidGroup.ExtensionOrAttribute);
				break;
			default:
				throw new CryptographicException(-2146889724);
			}
			safeCryptMsgHandle.Dispose();
			return result;
		}

		// Token: 0x04000500 RID: 1280
		private Oid m_contentType;

		// Token: 0x04000501 RID: 1281
		private byte[] m_content;

		// Token: 0x04000502 RID: 1282
		private IntPtr m_pContent = IntPtr.Zero;

		// Token: 0x04000503 RID: 1283
		private GCHandle m_gcHandle;
	}
}
