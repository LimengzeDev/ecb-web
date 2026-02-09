using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x02000461 RID: 1121
	public sealed class X500DistinguishedName : AsnEncodedData
	{
		// Token: 0x06002994 RID: 10644 RVA: 0x000BC63F File Offset: 0x000BA83F
		internal X500DistinguishedName(CAPIBase.CRYPTOAPI_BLOB encodedDistinguishedNameBlob) : base(new Oid(), encodedDistinguishedNameBlob)
		{
		}

		// Token: 0x06002995 RID: 10645 RVA: 0x000BC64D File Offset: 0x000BA84D
		public X500DistinguishedName(byte[] encodedDistinguishedName) : base(new Oid(), encodedDistinguishedName)
		{
		}

		// Token: 0x06002996 RID: 10646 RVA: 0x000BC65B File Offset: 0x000BA85B
		public X500DistinguishedName(AsnEncodedData encodedDistinguishedName) : base(encodedDistinguishedName)
		{
		}

		// Token: 0x06002997 RID: 10647 RVA: 0x000BC664 File Offset: 0x000BA864
		public X500DistinguishedName(X500DistinguishedName distinguishedName) : base(distinguishedName)
		{
			this.m_distinguishedName = distinguishedName.Name;
		}

		// Token: 0x06002998 RID: 10648 RVA: 0x000BC679 File Offset: 0x000BA879
		public X500DistinguishedName(string distinguishedName) : this(distinguishedName, X500DistinguishedNameFlags.Reversed)
		{
		}

		// Token: 0x06002999 RID: 10649 RVA: 0x000BC683 File Offset: 0x000BA883
		public X500DistinguishedName(string distinguishedName, X500DistinguishedNameFlags flag) : base(new Oid(), X500DistinguishedName.Encode(distinguishedName, flag))
		{
			this.m_distinguishedName = distinguishedName;
		}

		// Token: 0x17000A13 RID: 2579
		// (get) Token: 0x0600299A RID: 10650 RVA: 0x000BC69E File Offset: 0x000BA89E
		public string Name
		{
			get
			{
				if (this.m_distinguishedName == null)
				{
					this.m_distinguishedName = this.Decode(X500DistinguishedNameFlags.Reversed);
				}
				return this.m_distinguishedName;
			}
		}

		// Token: 0x0600299B RID: 10651 RVA: 0x000BC6BC File Offset: 0x000BA8BC
		public unsafe string Decode(X500DistinguishedNameFlags flag)
		{
			uint dwStrType = 3U | X500DistinguishedName.MapNameToStrFlag(flag);
			byte[] rawData = this.m_rawData;
			fixed (byte* ptr = rawData)
			{
				CAPIBase.CRYPTOAPI_BLOB cryptoapi_BLOB;
				IntPtr pName = new IntPtr((void*)(&cryptoapi_BLOB));
				cryptoapi_BLOB.cbData = (uint)rawData.Length;
				cryptoapi_BLOB.pbData = new IntPtr((void*)ptr);
				uint num = CAPISafe.CertNameToStrW(65537U, pName, dwStrType, SafeLocalAllocHandle.InvalidHandle, 0U);
				if (num == 0U)
				{
					throw new CryptographicException(-2146762476);
				}
				string result;
				using (SafeLocalAllocHandle safeLocalAllocHandle = CAPI.LocalAlloc(64U, new IntPtr((long)((ulong)(2U * num)))))
				{
					if (CAPISafe.CertNameToStrW(65537U, pName, dwStrType, safeLocalAllocHandle, num) == 0U)
					{
						throw new CryptographicException(-2146762476);
					}
					result = Marshal.PtrToStringUni(safeLocalAllocHandle.DangerousGetHandle());
				}
				return result;
			}
		}

		// Token: 0x0600299C RID: 10652 RVA: 0x000BC798 File Offset: 0x000BA998
		public override string Format(bool multiLine)
		{
			if (this.m_rawData == null || this.m_rawData.Length == 0)
			{
				return string.Empty;
			}
			return CAPI.CryptFormatObject(1U, multiLine ? 1U : 0U, new IntPtr(7L), this.m_rawData);
		}

		// Token: 0x0600299D RID: 10653 RVA: 0x000BC7CC File Offset: 0x000BA9CC
		private unsafe static byte[] Encode(string distinguishedName, X500DistinguishedNameFlags flag)
		{
			if (distinguishedName == null)
			{
				throw new ArgumentNullException("distinguishedName");
			}
			uint num = 0U;
			uint dwStrType = 3U | X500DistinguishedName.MapNameToStrFlag(flag);
			if (!CAPISafe.CertStrToNameW(65537U, distinguishedName, dwStrType, IntPtr.Zero, IntPtr.Zero, ref num, IntPtr.Zero))
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
			byte[] array = new byte[num];
			fixed (byte* ptr = array)
			{
				if (!CAPISafe.CertStrToNameW(65537U, distinguishedName, dwStrType, IntPtr.Zero, new IntPtr((void*)ptr), ref num, IntPtr.Zero))
				{
					throw new CryptographicException(Marshal.GetLastWin32Error());
				}
			}
			return array;
		}

		// Token: 0x0600299E RID: 10654 RVA: 0x000BC870 File Offset: 0x000BAA70
		private static uint MapNameToStrFlag(X500DistinguishedNameFlags flag)
		{
			uint num = 29169U;
			if ((flag & (X500DistinguishedNameFlags)(~(X500DistinguishedNameFlags)num)) != X500DistinguishedNameFlags.None)
			{
				throw new ArgumentException(string.Format(CultureInfo.CurrentCulture, SR.GetString("Arg_EnumIllegalVal"), new object[]
				{
					"flag"
				}));
			}
			uint num2 = 0U;
			if (flag != X500DistinguishedNameFlags.None)
			{
				if ((flag & X500DistinguishedNameFlags.Reversed) == X500DistinguishedNameFlags.Reversed)
				{
					num2 |= 33554432U;
				}
				if ((flag & X500DistinguishedNameFlags.UseSemicolons) == X500DistinguishedNameFlags.UseSemicolons)
				{
					num2 |= 1073741824U;
				}
				else if ((flag & X500DistinguishedNameFlags.UseCommas) == X500DistinguishedNameFlags.UseCommas)
				{
					num2 |= 67108864U;
				}
				else if ((flag & X500DistinguishedNameFlags.UseNewLines) == X500DistinguishedNameFlags.UseNewLines)
				{
					num2 |= 134217728U;
				}
				if ((flag & X500DistinguishedNameFlags.DoNotUsePlusSign) == X500DistinguishedNameFlags.DoNotUsePlusSign)
				{
					num2 |= 536870912U;
				}
				if ((flag & X500DistinguishedNameFlags.DoNotUseQuotes) == X500DistinguishedNameFlags.DoNotUseQuotes)
				{
					num2 |= 268435456U;
				}
				if ((flag & X500DistinguishedNameFlags.ForceUTF8Encoding) == X500DistinguishedNameFlags.ForceUTF8Encoding)
				{
					num2 |= 524288U;
				}
				if ((flag & X500DistinguishedNameFlags.UseUTF8Encoding) == X500DistinguishedNameFlags.UseUTF8Encoding)
				{
					num2 |= 262144U;
				}
				else if ((flag & X500DistinguishedNameFlags.UseT61Encoding) == X500DistinguishedNameFlags.UseT61Encoding)
				{
					num2 |= 131072U;
				}
			}
			return num2;
		}

		// Token: 0x0400258D RID: 9613
		private string m_distinguishedName;
	}
}
