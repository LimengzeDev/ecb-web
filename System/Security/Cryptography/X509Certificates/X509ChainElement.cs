using System;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x0200046C RID: 1132
	public class X509ChainElement
	{
		// Token: 0x06002A25 RID: 10789 RVA: 0x000C0786 File Offset: 0x000BE986
		private X509ChainElement()
		{
		}

		// Token: 0x06002A26 RID: 10790 RVA: 0x000C0790 File Offset: 0x000BE990
		internal unsafe X509ChainElement(IntPtr pChainElement)
		{
			CAPIBase.CERT_CHAIN_ELEMENT cert_CHAIN_ELEMENT = new CAPIBase.CERT_CHAIN_ELEMENT(Marshal.SizeOf(typeof(CAPIBase.CERT_CHAIN_ELEMENT)));
			uint num = (uint)Marshal.ReadInt32(pChainElement);
			if ((ulong)num > (ulong)((long)Marshal.SizeOf(cert_CHAIN_ELEMENT)))
			{
				num = (uint)Marshal.SizeOf(cert_CHAIN_ELEMENT);
			}
			X509Utils.memcpy(pChainElement, new IntPtr((void*)(&cert_CHAIN_ELEMENT)), num);
			this.m_certificate = new X509Certificate2(cert_CHAIN_ELEMENT.pCertContext);
			if (cert_CHAIN_ELEMENT.pwszExtendedErrorInfo == IntPtr.Zero)
			{
				this.m_description = string.Empty;
			}
			else
			{
				this.m_description = Marshal.PtrToStringUni(cert_CHAIN_ELEMENT.pwszExtendedErrorInfo);
			}
			if (cert_CHAIN_ELEMENT.dwErrorStatus == 0U)
			{
				this.m_chainStatus = new X509ChainStatus[0];
				return;
			}
			this.m_chainStatus = X509Chain.GetChainStatusInformation(cert_CHAIN_ELEMENT.dwErrorStatus);
		}

		// Token: 0x17000A34 RID: 2612
		// (get) Token: 0x06002A27 RID: 10791 RVA: 0x000C0852 File Offset: 0x000BEA52
		public X509Certificate2 Certificate
		{
			get
			{
				return this.m_certificate;
			}
		}

		// Token: 0x17000A35 RID: 2613
		// (get) Token: 0x06002A28 RID: 10792 RVA: 0x000C085A File Offset: 0x000BEA5A
		public X509ChainStatus[] ChainElementStatus
		{
			get
			{
				return this.m_chainStatus;
			}
		}

		// Token: 0x17000A36 RID: 2614
		// (get) Token: 0x06002A29 RID: 10793 RVA: 0x000C0862 File Offset: 0x000BEA62
		public string Information
		{
			get
			{
				return this.m_description;
			}
		}

		// Token: 0x040025E4 RID: 9700
		private X509Certificate2 m_certificate;

		// Token: 0x040025E5 RID: 9701
		private X509ChainStatus[] m_chainStatus;

		// Token: 0x040025E6 RID: 9702
		private string m_description;
	}
}
