using System;
using System.IO;
using System.Runtime.InteropServices;

namespace System.Security.Cryptography.X509Certificates
{
	// Token: 0x02000464 RID: 1124
	public sealed class PublicKey
	{
		// Token: 0x0600299F RID: 10655 RVA: 0x000BC96E File Offset: 0x000BAB6E
		private PublicKey()
		{
		}

		// Token: 0x060029A0 RID: 10656 RVA: 0x000BC976 File Offset: 0x000BAB76
		public PublicKey(Oid oid, AsnEncodedData parameters, AsnEncodedData keyValue)
		{
			this.m_oid = new Oid(oid);
			this.m_encodedParameters = new AsnEncodedData(parameters);
			this.m_encodedKeyValue = new AsnEncodedData(keyValue);
		}

		// Token: 0x060029A1 RID: 10657 RVA: 0x000BC9A2 File Offset: 0x000BABA2
		internal PublicKey(PublicKey publicKey)
		{
			this.m_oid = new Oid(publicKey.m_oid);
			this.m_encodedParameters = new AsnEncodedData(publicKey.m_encodedParameters);
			this.m_encodedKeyValue = new AsnEncodedData(publicKey.m_encodedKeyValue);
		}

		// Token: 0x17000A14 RID: 2580
		// (get) Token: 0x060029A2 RID: 10658 RVA: 0x000BC9DD File Offset: 0x000BABDD
		internal uint AlgorithmId
		{
			get
			{
				if (this.m_aiPubKey == 0U)
				{
					this.m_aiPubKey = X509Utils.OidToAlgId(this.m_oid.Value);
				}
				return this.m_aiPubKey;
			}
		}

		// Token: 0x17000A15 RID: 2581
		// (get) Token: 0x060029A3 RID: 10659 RVA: 0x000BCA03 File Offset: 0x000BAC03
		private byte[] CspBlobData
		{
			get
			{
				if (this.m_cspBlobData == null)
				{
					PublicKey.DecodePublicKeyObject(this.AlgorithmId, this.m_encodedKeyValue.RawData, this.m_encodedParameters.RawData, out this.m_cspBlobData);
				}
				return this.m_cspBlobData;
			}
		}

		// Token: 0x17000A16 RID: 2582
		// (get) Token: 0x060029A4 RID: 10660 RVA: 0x000BCA3C File Offset: 0x000BAC3C
		public AsymmetricAlgorithm Key
		{
			get
			{
				if (this.m_key == null)
				{
					uint algorithmId = this.AlgorithmId;
					if (algorithmId != 8704U)
					{
						if (algorithmId != 9216U && algorithmId != 41984U)
						{
							throw new NotSupportedException(SR.GetString("NotSupported_KeyAlgorithm"));
						}
						RSACryptoServiceProvider rsacryptoServiceProvider = new RSACryptoServiceProvider();
						rsacryptoServiceProvider.ImportCspBlob(this.CspBlobData);
						this.m_key = rsacryptoServiceProvider;
					}
					else
					{
						DSACryptoServiceProvider dsacryptoServiceProvider = new DSACryptoServiceProvider();
						dsacryptoServiceProvider.ImportCspBlob(this.CspBlobData);
						this.m_key = dsacryptoServiceProvider;
					}
				}
				return this.m_key;
			}
		}

		// Token: 0x17000A17 RID: 2583
		// (get) Token: 0x060029A5 RID: 10661 RVA: 0x000BCABC File Offset: 0x000BACBC
		public Oid Oid
		{
			get
			{
				return new Oid(this.m_oid);
			}
		}

		// Token: 0x17000A18 RID: 2584
		// (get) Token: 0x060029A6 RID: 10662 RVA: 0x000BCAC9 File Offset: 0x000BACC9
		public AsnEncodedData EncodedKeyValue
		{
			get
			{
				return this.m_encodedKeyValue;
			}
		}

		// Token: 0x17000A19 RID: 2585
		// (get) Token: 0x060029A7 RID: 10663 RVA: 0x000BCAD1 File Offset: 0x000BACD1
		public AsnEncodedData EncodedParameters
		{
			get
			{
				return this.m_encodedParameters;
			}
		}

		// Token: 0x060029A8 RID: 10664 RVA: 0x000BCADC File Offset: 0x000BACDC
		private static void DecodePublicKeyObject(uint aiPubKey, byte[] encodedKeyValue, byte[] encodedParameters, out byte[] decodedData)
		{
			decodedData = null;
			IntPtr zero = IntPtr.Zero;
			if (aiPubKey <= 9216U)
			{
				if (aiPubKey == 8704U)
				{
					zero = new IntPtr(38L);
					goto IL_6F;
				}
				if (aiPubKey != 9216U)
				{
					goto IL_5F;
				}
			}
			else if (aiPubKey != 41984U)
			{
				if (aiPubKey - 43521U > 1U)
				{
					goto IL_5F;
				}
				throw new NotSupportedException(SR.GetString("NotSupported_KeyAlgorithm"));
			}
			zero = new IntPtr(19L);
			goto IL_6F;
			IL_5F:
			throw new NotSupportedException(SR.GetString("NotSupported_KeyAlgorithm"));
			IL_6F:
			SafeLocalAllocHandle safeLocalAllocHandle = null;
			uint num = 0U;
			if (!CAPI.DecodeObject(zero, encodedKeyValue, out safeLocalAllocHandle, out num))
			{
				throw new CryptographicException(Marshal.GetLastWin32Error());
			}
			if ((int)zero == 19)
			{
				decodedData = new byte[num];
				Marshal.Copy(safeLocalAllocHandle.DangerousGetHandle(), decodedData, 0, decodedData.Length);
			}
			else if ((int)zero == 38)
			{
				SafeLocalAllocHandle safeLocalAllocHandle2 = null;
				uint num2 = 0U;
				if (!CAPI.DecodeObject(new IntPtr(39L), encodedParameters, out safeLocalAllocHandle2, out num2))
				{
					throw new CryptographicException(Marshal.GetLastWin32Error());
				}
				decodedData = PublicKey.ConstructDSSPubKeyCspBlob(safeLocalAllocHandle, safeLocalAllocHandle2);
				safeLocalAllocHandle2.Dispose();
			}
			safeLocalAllocHandle.Dispose();
		}

		// Token: 0x060029A9 RID: 10665 RVA: 0x000BCBE4 File Offset: 0x000BADE4
		private static byte[] ConstructDSSPubKeyCspBlob(SafeLocalAllocHandle decodedKeyValue, SafeLocalAllocHandle decodedParameters)
		{
			CAPIBase.CRYPTOAPI_BLOB cryptoapi_BLOB = (CAPIBase.CRYPTOAPI_BLOB)Marshal.PtrToStructure(decodedKeyValue.DangerousGetHandle(), typeof(CAPIBase.CRYPTOAPI_BLOB));
			CAPIBase.CERT_DSS_PARAMETERS cert_DSS_PARAMETERS = (CAPIBase.CERT_DSS_PARAMETERS)Marshal.PtrToStructure(decodedParameters.DangerousGetHandle(), typeof(CAPIBase.CERT_DSS_PARAMETERS));
			uint cbData = cert_DSS_PARAMETERS.p.cbData;
			if (cbData == 0U)
			{
				throw new CryptographicException(-2146893803);
			}
			uint capacity = 16U + cbData + 20U + cbData + cbData + 24U;
			MemoryStream memoryStream = new MemoryStream((int)capacity);
			BinaryWriter binaryWriter = new BinaryWriter(memoryStream);
			binaryWriter.Write(6);
			binaryWriter.Write(2);
			binaryWriter.Write(0);
			binaryWriter.Write(8704U);
			binaryWriter.Write(827544388U);
			binaryWriter.Write(cbData * 8U);
			byte[] array = new byte[cert_DSS_PARAMETERS.p.cbData];
			Marshal.Copy(cert_DSS_PARAMETERS.p.pbData, array, 0, array.Length);
			binaryWriter.Write(array);
			uint cbData2 = cert_DSS_PARAMETERS.q.cbData;
			if (cbData2 == 0U || cbData2 > 20U)
			{
				throw new CryptographicException(-2146893803);
			}
			byte[] array2 = new byte[cert_DSS_PARAMETERS.q.cbData];
			Marshal.Copy(cert_DSS_PARAMETERS.q.pbData, array2, 0, array2.Length);
			binaryWriter.Write(array2);
			if (20U > cbData2)
			{
				binaryWriter.Write(new byte[20U - cbData2]);
			}
			cbData2 = cert_DSS_PARAMETERS.g.cbData;
			if (cbData2 == 0U || cbData2 > cbData)
			{
				throw new CryptographicException(-2146893803);
			}
			byte[] array3 = new byte[cert_DSS_PARAMETERS.g.cbData];
			Marshal.Copy(cert_DSS_PARAMETERS.g.pbData, array3, 0, array3.Length);
			binaryWriter.Write(array3);
			if (cbData > cbData2)
			{
				binaryWriter.Write(new byte[cbData - cbData2]);
			}
			cbData2 = cryptoapi_BLOB.cbData;
			if (cbData2 == 0U || cbData2 > cbData)
			{
				throw new CryptographicException(-2146893803);
			}
			byte[] array4 = new byte[cryptoapi_BLOB.cbData];
			Marshal.Copy(cryptoapi_BLOB.pbData, array4, 0, array4.Length);
			binaryWriter.Write(array4);
			if (cbData > cbData2)
			{
				binaryWriter.Write(new byte[cbData - cbData2]);
			}
			binaryWriter.Write(uint.MaxValue);
			binaryWriter.Write(new byte[20]);
			return memoryStream.ToArray();
		}

		// Token: 0x0400259A RID: 9626
		private AsnEncodedData m_encodedKeyValue;

		// Token: 0x0400259B RID: 9627
		private AsnEncodedData m_encodedParameters;

		// Token: 0x0400259C RID: 9628
		private Oid m_oid;

		// Token: 0x0400259D RID: 9629
		private uint m_aiPubKey;

		// Token: 0x0400259E RID: 9630
		private byte[] m_cspBlobData;

		// Token: 0x0400259F RID: 9631
		private AsymmetricAlgorithm m_key;
	}
}
