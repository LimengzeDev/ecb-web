using System;
using System.IO;
using System.Text;

namespace System.Net.Mime
{
	// Token: 0x02000244 RID: 580
	internal class EncodedStreamFactory
	{
		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x060015F8 RID: 5624 RVA: 0x0007186A File Offset: 0x0006FA6A
		internal static int DefaultMaxLineLength
		{
			get
			{
				return 70;
			}
		}

		// Token: 0x060015F9 RID: 5625 RVA: 0x0007186E File Offset: 0x0006FA6E
		internal IEncodableStream GetEncoder(TransferEncoding encoding, Stream stream)
		{
			if (encoding == TransferEncoding.Base64)
			{
				return new Base64Stream(stream, new Base64WriteStateInfo());
			}
			if (encoding == TransferEncoding.QuotedPrintable)
			{
				return new QuotedPrintableStream(stream, true);
			}
			if (encoding == TransferEncoding.SevenBit || encoding == TransferEncoding.EightBit)
			{
				return new EightBitStream(stream);
			}
			throw new NotSupportedException("Encoding Stream");
		}

		// Token: 0x060015FA RID: 5626 RVA: 0x000718A4 File Offset: 0x0006FAA4
		internal IEncodableStream GetEncoderForHeader(Encoding encoding, bool useBase64Encoding, int headerTextLength)
		{
			byte[] header = this.CreateHeader(encoding, useBase64Encoding);
			byte[] footer = this.CreateFooter();
			WriteStateInfoBase writeStateInfoBase;
			if (useBase64Encoding)
			{
				writeStateInfoBase = new Base64WriteStateInfo(1024, header, footer, EncodedStreamFactory.DefaultMaxLineLength, headerTextLength);
				return new Base64Stream((Base64WriteStateInfo)writeStateInfoBase);
			}
			writeStateInfoBase = new WriteStateInfoBase(1024, header, footer, EncodedStreamFactory.DefaultMaxLineLength, headerTextLength);
			return new QEncodedStream(writeStateInfoBase);
		}

		// Token: 0x060015FB RID: 5627 RVA: 0x000718FC File Offset: 0x0006FAFC
		protected byte[] CreateHeader(Encoding encoding, bool useBase64Encoding)
		{
			string s = string.Format("=?{0}?{1}?", encoding.HeaderName, useBase64Encoding ? "B" : "Q");
			return Encoding.ASCII.GetBytes(s);
		}

		// Token: 0x060015FC RID: 5628 RVA: 0x00071934 File Offset: 0x0006FB34
		protected byte[] CreateFooter()
		{
			return new byte[]
			{
				63,
				61
			};
		}

		// Token: 0x040016F0 RID: 5872
		private const int defaultMaxLineLength = 70;

		// Token: 0x040016F1 RID: 5873
		private const int initialBufferSize = 1024;
	}
}
