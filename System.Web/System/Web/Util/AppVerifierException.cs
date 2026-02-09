using System;
using System.Runtime.Serialization;

namespace System.Web.Util
{
	// Token: 0x020001C3 RID: 451
	internal sealed class AppVerifierException : Exception
	{
		// Token: 0x06001730 RID: 5936 RVA: 0x00048F4E File Offset: 0x0004714E
		public AppVerifierException(AppVerifierErrorCode errorCode, string message) : base(message)
		{
			this._errorCode = errorCode;
		}

		// Token: 0x06001731 RID: 5937 RVA: 0x00048F5E File Offset: 0x0004715E
		private AppVerifierException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x06001732 RID: 5938 RVA: 0x00048F68 File Offset: 0x00047168
		public AppVerifierErrorCode ErrorCode
		{
			get
			{
				return this._errorCode;
			}
		}

		// Token: 0x040016E8 RID: 5864
		private readonly AppVerifierErrorCode _errorCode;
	}
}
