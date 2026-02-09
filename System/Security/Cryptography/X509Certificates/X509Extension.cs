using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x02000473 RID: 1139
	public class X509Extension : AsnEncodedData
	{
		// Token: 0x06002A49 RID: 10825 RVA: 0x000C0C18 File Offset: 0x000BEE18
		internal X509Extension(string oid) : base(new Oid(oid, OidGroup.ExtensionOrAttribute, false))
		{
		}

		// Token: 0x06002A4A RID: 10826 RVA: 0x000C0C28 File Offset: 0x000BEE28
		internal X509Extension(IntPtr pExtension)
		{
			CAPIBase.CERT_EXTENSION cert_EXTENSION = (CAPIBase.CERT_EXTENSION)Marshal.PtrToStructure(pExtension, typeof(CAPIBase.CERT_EXTENSION));
			this.m_critical = cert_EXTENSION.fCritical;
			string pszObjId = cert_EXTENSION.pszObjId;
			this.m_oid = new Oid(pszObjId, OidGroup.ExtensionOrAttribute, false);
			byte[] array = new byte[cert_EXTENSION.Value.cbData];
			if (cert_EXTENSION.Value.pbData != IntPtr.Zero)
			{
				Marshal.Copy(cert_EXTENSION.Value.pbData, array, 0, array.Length);
			}
			this.m_rawData = array;
		}

		// Token: 0x06002A4B RID: 10827 RVA: 0x000C0CB6 File Offset: 0x000BEEB6
		protected X509Extension()
		{
		}

		// Token: 0x06002A4C RID: 10828 RVA: 0x000C0CBE File Offset: 0x000BEEBE
		public X509Extension(string oid, byte[] rawData, bool critical) : this(new Oid(oid, OidGroup.ExtensionOrAttribute, true), rawData, critical)
		{
		}

		// Token: 0x06002A4D RID: 10829 RVA: 0x000C0CD0 File Offset: 0x000BEED0
		public X509Extension(AsnEncodedData encodedExtension, bool critical) : this(encodedExtension.Oid, encodedExtension.RawData, critical)
		{
		}

		// Token: 0x06002A4E RID: 10830 RVA: 0x000C0CE8 File Offset: 0x000BEEE8
		public X509Extension(Oid oid, byte[] rawData, bool critical) : base(oid, rawData)
		{
			if (base.Oid == null || base.Oid.Value == null)
			{
				throw new ArgumentNullException("oid");
			}
			if (base.Oid.Value.Length == 0)
			{
				throw new ArgumentException(SR.GetString("Arg_EmptyOrNullString"), "oid.Value");
			}
			this.m_critical = critical;
		}

		// Token: 0x17000A45 RID: 2629
		// (get) Token: 0x06002A4F RID: 10831 RVA: 0x000C0D4B File Offset: 0x000BEF4B
		// (set) Token: 0x06002A50 RID: 10832 RVA: 0x000C0D53 File Offset: 0x000BEF53
		public bool Critical
		{
			get
			{
				return this.m_critical;
			}
			set
			{
				this.m_critical = value;
			}
		}

		// Token: 0x06002A51 RID: 10833 RVA: 0x000C0D5C File Offset: 0x000BEF5C
		public override void CopyFrom(AsnEncodedData asnEncodedData)
		{
			if (asnEncodedData == null)
			{
				throw new ArgumentNullException("asnEncodedData");
			}
			X509Extension x509Extension = asnEncodedData as X509Extension;
			if (x509Extension == null)
			{
				throw new ArgumentException(SR.GetString("Cryptography_X509_ExtensionMismatch"));
			}
			base.CopyFrom(asnEncodedData);
			this.m_critical = x509Extension.Critical;
		}

		// Token: 0x04002609 RID: 9737
		private bool m_critical;
	}
}
