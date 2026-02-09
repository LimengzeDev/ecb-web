using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x02000476 RID: 1142
	public sealed class X509BasicConstraintsExtension : X509Extension
	{
		// Token: 0x06002A59 RID: 10841 RVA: 0x000C0F0C File Offset: 0x000BF10C
		public X509BasicConstraintsExtension() : base("2.5.29.19")
		{
			this.m_decoded = true;
		}

		// Token: 0x06002A5A RID: 10842 RVA: 0x000C0F20 File Offset: 0x000BF120
		public X509BasicConstraintsExtension(bool certificateAuthority, bool hasPathLengthConstraint, int pathLengthConstraint, bool critical) : base("2.5.29.19", X509BasicConstraintsExtension.EncodeExtension(certificateAuthority, hasPathLengthConstraint, pathLengthConstraint), critical)
		{
		}

		// Token: 0x06002A5B RID: 10843 RVA: 0x000C0F37 File Offset: 0x000BF137
		public X509BasicConstraintsExtension(AsnEncodedData encodedBasicConstraints, bool critical) : base("2.5.29.19", encodedBasicConstraints.RawData, critical)
		{
		}

		// Token: 0x17000A47 RID: 2631
		// (get) Token: 0x06002A5C RID: 10844 RVA: 0x000C0F4B File Offset: 0x000BF14B
		public bool CertificateAuthority
		{
			get
			{
				if (!this.m_decoded)
				{
					this.DecodeExtension();
				}
				return this.m_isCA;
			}
		}

		// Token: 0x17000A48 RID: 2632
		// (get) Token: 0x06002A5D RID: 10845 RVA: 0x000C0F61 File Offset: 0x000BF161
		public bool HasPathLengthConstraint
		{
			get
			{
				if (!this.m_decoded)
				{
					this.DecodeExtension();
				}
				return this.m_hasPathLenConstraint;
			}
		}

		// Token: 0x17000A49 RID: 2633
		// (get) Token: 0x06002A5E RID: 10846 RVA: 0x000C0F77 File Offset: 0x000BF177
		public int PathLengthConstraint
		{
			get
			{
				if (!this.m_decoded)
				{
					this.DecodeExtension();
				}
				return this.m_pathLenConstraint;
			}
		}

		// Token: 0x06002A5F RID: 10847 RVA: 0x000C0F8D File Offset: 0x000BF18D
		public override void CopyFrom(AsnEncodedData asnEncodedData)
		{
			base.CopyFrom(asnEncodedData);
			this.m_decoded = false;
		}

		// Token: 0x06002A60 RID: 10848 RVA: 0x000C0FA0 File Offset: 0x000BF1A0
		private void DecodeExtension()
		{
			uint num = 0U;
			SafeLocalAllocHandle safeLocalAllocHandle = null;
			if (base.Oid.Value == "2.5.29.10")
			{
				if (!CAPI.DecodeObject(new IntPtr(13L), this.m_rawData, out safeLocalAllocHandle, out num))
				{
					throw new CryptographicException(Marshal.GetLastWin32Error());
				}
				CAPIBase.CERT_BASIC_CONSTRAINTS_INFO cert_BASIC_CONSTRAINTS_INFO = (CAPIBase.CERT_BASIC_CONSTRAINTS_INFO)Marshal.PtrToStructure(safeLocalAllocHandle.DangerousGetHandle(), typeof(CAPIBase.CERT_BASIC_CONSTRAINTS_INFO));
				byte[] array = new byte[1];
				Marshal.Copy(cert_BASIC_CONSTRAINTS_INFO.SubjectType.pbData, array, 0, 1);
				this.m_isCA = ((array[0] & 128) != 0);
				this.m_hasPathLenConstraint = cert_BASIC_CONSTRAINTS_INFO.fPathLenConstraint;
				this.m_pathLenConstraint = (int)cert_BASIC_CONSTRAINTS_INFO.dwPathLenConstraint;
			}
			else
			{
				if (!CAPI.DecodeObject(new IntPtr(15L), this.m_rawData, out safeLocalAllocHandle, out num))
				{
					throw new CryptographicException(Marshal.GetLastWin32Error());
				}
				CAPIBase.CERT_BASIC_CONSTRAINTS2_INFO cert_BASIC_CONSTRAINTS2_INFO = (CAPIBase.CERT_BASIC_CONSTRAINTS2_INFO)Marshal.PtrToStructure(safeLocalAllocHandle.DangerousGetHandle(), typeof(CAPIBase.CERT_BASIC_CONSTRAINTS2_INFO));
				this.m_isCA = (cert_BASIC_CONSTRAINTS2_INFO.fCA != 0);
				this.m_hasPathLenConstraint = (cert_BASIC_CONSTRAINTS2_INFO.fPathLenConstraint != 0);
				this.m_pathLenConstraint = (int)cert_BASIC_CONSTRAINTS2_INFO.dwPathLenConstraint;
			}
			this.m_decoded = true;
			safeLocalAllocHandle.Dispose();
		}

		// Token: 0x06002A61 RID: 10849 RVA: 0x000C10DC File Offset: 0x000BF2DC
		private unsafe static byte[] EncodeExtension(bool certificateAuthority, bool hasPathLengthConstraint, int pathLengthConstraint)
		{
			CAPIBase.CERT_BASIC_CONSTRAINTS2_INFO cert_BASIC_CONSTRAINTS2_INFO = default(CAPIBase.CERT_BASIC_CONSTRAINTS2_INFO);
			cert_BASIC_CONSTRAINTS2_INFO.fCA = (certificateAuthority ? 1 : 0);
			cert_BASIC_CONSTRAINTS2_INFO.fPathLenConstraint = (hasPathLengthConstraint ? 1 : 0);
			if (hasPathLengthConstraint)
			{
				if (pathLengthConstraint < 0)
				{
					throw new ArgumentOutOfRangeException("pathLengthConstraint", SR.GetString("Arg_OutOfRange_NeedNonNegNum"));
				}
				cert_BASIC_CONSTRAINTS2_INFO.dwPathLenConstraint = (uint)pathLengthConstraint;
			}
			byte[] result = null;
			if (!CAPI.EncodeObject("2.5.29.19", new IntPtr((void*)(&cert_BASIC_CONSTRAINTS2_INFO)), out result))
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
			return result;
		}

		// Token: 0x04002617 RID: 9751
		private bool m_isCA;

		// Token: 0x04002618 RID: 9752
		private bool m_hasPathLenConstraint;

		// Token: 0x04002619 RID: 9753
		private int m_pathLenConstraint;

		// Token: 0x0400261A RID: 9754
		private bool m_decoded;
	}
}
