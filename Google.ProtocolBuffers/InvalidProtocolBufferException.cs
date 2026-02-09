using System;
using System.IO;

namespace Google.ProtocolBuffers
{
	// Token: 0x020000A4 RID: 164
	public sealed class InvalidProtocolBufferException : IOException
	{
		// Token: 0x06000B77 RID: 2935 RVA: 0x0001B92B File Offset: 0x00019B2B
		internal InvalidProtocolBufferException(string message) : base(message)
		{
		}

		// Token: 0x06000B78 RID: 2936 RVA: 0x0001B934 File Offset: 0x00019B34
		public static InvalidProtocolBufferException TruncatedMessage()
		{
			return new InvalidProtocolBufferException("While parsing a protocol message, the input ended unexpectedly in the middle of a field.  This could mean either than the input has been truncated or that an embedded message misreported its own length.");
		}

		// Token: 0x06000B79 RID: 2937 RVA: 0x0001B940 File Offset: 0x00019B40
		internal static InvalidProtocolBufferException NegativeSize()
		{
			return new InvalidProtocolBufferException("CodedInputStream encountered an embedded string or message which claimed to have negative size.");
		}

		// Token: 0x06000B7A RID: 2938 RVA: 0x0001B94C File Offset: 0x00019B4C
		public static InvalidProtocolBufferException MalformedVarint()
		{
			return new InvalidProtocolBufferException("CodedInputStream encountered a malformed varint.");
		}

		// Token: 0x06000B7B RID: 2939 RVA: 0x0001B958 File Offset: 0x00019B58
		public static InvalidProtocolBufferException InvalidTag()
		{
			return new InvalidProtocolBufferException("Protocol message contained an invalid tag (zero).");
		}

		// Token: 0x06000B7C RID: 2940 RVA: 0x0001B964 File Offset: 0x00019B64
		internal static InvalidProtocolBufferException InvalidEndTag()
		{
			return new InvalidProtocolBufferException("Protocol message end-group tag did not match expected tag.");
		}

		// Token: 0x06000B7D RID: 2941 RVA: 0x0001B970 File Offset: 0x00019B70
		internal static InvalidProtocolBufferException InvalidWireType()
		{
			return new InvalidProtocolBufferException("Protocol message tag had invalid wire type.");
		}

		// Token: 0x06000B7E RID: 2942 RVA: 0x0001B97C File Offset: 0x00019B7C
		internal static InvalidProtocolBufferException RecursionLimitExceeded()
		{
			return new InvalidProtocolBufferException("Protocol message had too many levels of nesting.  May be malicious.  Use CodedInputStream.SetRecursionLimit() to increase the depth limit.");
		}

		// Token: 0x06000B7F RID: 2943 RVA: 0x0001B988 File Offset: 0x00019B88
		internal static InvalidProtocolBufferException SizeLimitExceeded()
		{
			return new InvalidProtocolBufferException("Protocol message was too large.  May be malicious.  Use CodedInputStream.SetSizeLimit() to increase the size limit.");
		}

		// Token: 0x06000B80 RID: 2944 RVA: 0x0001B994 File Offset: 0x00019B94
		internal static InvalidProtocolBufferException InvalidMessageStreamTag()
		{
			return new InvalidProtocolBufferException("Stream of protocol messages had invalid tag. Expected tag is length-delimited field 1.");
		}
	}
}
