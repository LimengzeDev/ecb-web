using System;
using System.Runtime.Serialization;
using System.Xml;

namespace System.Security.Cryptography.Xml
{
	// Token: 0x02000040 RID: 64
	[Serializable]
	internal class CryptoSignedXmlRecursionException : XmlException
	{
		// Token: 0x060001EB RID: 491 RVA: 0x00008486 File Offset: 0x00006686
		public CryptoSignedXmlRecursionException()
		{
		}

		// Token: 0x060001EC RID: 492 RVA: 0x0000848E File Offset: 0x0000668E
		public CryptoSignedXmlRecursionException(string message) : base(message)
		{
		}

		// Token: 0x060001ED RID: 493 RVA: 0x00008497 File Offset: 0x00006697
		public CryptoSignedXmlRecursionException(string message, Exception inner) : base(message, inner)
		{
		}

		// Token: 0x060001EE RID: 494 RVA: 0x00008486 File Offset: 0x00006686
		protected CryptoSignedXmlRecursionException(SerializationInfo info, StreamingContext context)
		{
		}
	}
}
