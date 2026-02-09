using System;
using System.Globalization;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Xml.Xsl
{
	// Token: 0x020002DD RID: 733
	[Serializable]
	public class XsltCompileException : XsltException
	{
		// Token: 0x06002BDF RID: 11231 RVA: 0x000E878C File Offset: 0x000E698C
		protected XsltCompileException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x06002BE0 RID: 11232 RVA: 0x000E8796 File Offset: 0x000E6996
		[SecurityPermission(SecurityAction.LinkDemand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
		}

		// Token: 0x06002BE1 RID: 11233 RVA: 0x000E87A0 File Offset: 0x000E69A0
		public XsltCompileException()
		{
		}

		// Token: 0x06002BE2 RID: 11234 RVA: 0x000E87A8 File Offset: 0x000E69A8
		public XsltCompileException(string message) : base(message)
		{
		}

		// Token: 0x06002BE3 RID: 11235 RVA: 0x000E87B1 File Offset: 0x000E69B1
		public XsltCompileException(string message, Exception innerException) : base(message, innerException)
		{
		}

		// Token: 0x06002BE4 RID: 11236 RVA: 0x000E87BC File Offset: 0x000E69BC
		public XsltCompileException(Exception inner, string sourceUri, int lineNumber, int linePosition) : base((lineNumber != 0) ? "Xslt_CompileError" : "Xslt_CompileError2", new string[]
		{
			sourceUri,
			lineNumber.ToString(CultureInfo.InvariantCulture),
			linePosition.ToString(CultureInfo.InvariantCulture)
		}, sourceUri, lineNumber, linePosition, inner)
		{
		}
	}
}
