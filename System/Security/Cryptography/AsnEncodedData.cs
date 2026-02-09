using System;

namespace System.Security.Cryptography
{
	// Token: 0x0200044C RID: 1100
	public class AsnEncodedData
	{
		// Token: 0x060028AF RID: 10415 RVA: 0x000BA5CE File Offset: 0x000B87CE
		internal AsnEncodedData(Oid oid)
		{
			this.m_oid = oid;
		}

		// Token: 0x060028B0 RID: 10416 RVA: 0x000BA5DD File Offset: 0x000B87DD
		internal AsnEncodedData(string oid, CAPIBase.CRYPTOAPI_BLOB encodedBlob) : this(oid, CAPI.BlobToByteArray(encodedBlob))
		{
		}

		// Token: 0x060028B1 RID: 10417 RVA: 0x000BA5EC File Offset: 0x000B87EC
		internal AsnEncodedData(Oid oid, CAPIBase.CRYPTOAPI_BLOB encodedBlob) : this(oid, CAPI.BlobToByteArray(encodedBlob))
		{
		}

		// Token: 0x060028B2 RID: 10418 RVA: 0x000BA5FB File Offset: 0x000B87FB
		protected AsnEncodedData()
		{
		}

		// Token: 0x060028B3 RID: 10419 RVA: 0x000BA603 File Offset: 0x000B8803
		public AsnEncodedData(byte[] rawData)
		{
			this.Reset(null, rawData);
		}

		// Token: 0x060028B4 RID: 10420 RVA: 0x000BA613 File Offset: 0x000B8813
		public AsnEncodedData(string oid, byte[] rawData)
		{
			this.Reset(new Oid(oid), rawData);
		}

		// Token: 0x060028B5 RID: 10421 RVA: 0x000BA628 File Offset: 0x000B8828
		public AsnEncodedData(Oid oid, byte[] rawData)
		{
			this.Reset(oid, rawData);
		}

		// Token: 0x060028B6 RID: 10422 RVA: 0x000BA638 File Offset: 0x000B8838
		public AsnEncodedData(AsnEncodedData asnEncodedData)
		{
			if (asnEncodedData == null)
			{
				throw new ArgumentNullException("asnEncodedData");
			}
			this.Reset(asnEncodedData.m_oid, asnEncodedData.m_rawData);
		}

		// Token: 0x170009FC RID: 2556
		// (get) Token: 0x060028B7 RID: 10423 RVA: 0x000BA660 File Offset: 0x000B8860
		// (set) Token: 0x060028B8 RID: 10424 RVA: 0x000BA668 File Offset: 0x000B8868
		public Oid Oid
		{
			get
			{
				return this.m_oid;
			}
			set
			{
				if (value == null)
				{
					this.m_oid = null;
					return;
				}
				this.m_oid = new Oid(value);
			}
		}

		// Token: 0x170009FD RID: 2557
		// (get) Token: 0x060028B9 RID: 10425 RVA: 0x000BA681 File Offset: 0x000B8881
		// (set) Token: 0x060028BA RID: 10426 RVA: 0x000BA689 File Offset: 0x000B8889
		public byte[] RawData
		{
			get
			{
				return this.m_rawData;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.m_rawData = (byte[])value.Clone();
			}
		}

		// Token: 0x060028BB RID: 10427 RVA: 0x000BA6AA File Offset: 0x000B88AA
		public virtual void CopyFrom(AsnEncodedData asnEncodedData)
		{
			if (asnEncodedData == null)
			{
				throw new ArgumentNullException("asnEncodedData");
			}
			this.Reset(asnEncodedData.m_oid, asnEncodedData.m_rawData);
		}

		// Token: 0x060028BC RID: 10428 RVA: 0x000BA6CC File Offset: 0x000B88CC
		public virtual string Format(bool multiLine)
		{
			if (this.m_rawData == null || this.m_rawData.Length == 0)
			{
				return string.Empty;
			}
			string lpszStructType = string.Empty;
			if (this.m_oid != null && this.m_oid.Value != null)
			{
				lpszStructType = this.m_oid.Value;
			}
			return CAPI.CryptFormatObject(1U, multiLine ? 1U : 0U, lpszStructType, this.m_rawData);
		}

		// Token: 0x060028BD RID: 10429 RVA: 0x000BA72B File Offset: 0x000B892B
		private void Reset(Oid oid, byte[] rawData)
		{
			this.Oid = oid;
			this.RawData = rawData;
		}

		// Token: 0x04002260 RID: 8800
		internal Oid m_oid;

		// Token: 0x04002261 RID: 8801
		internal byte[] m_rawData;
	}
}
