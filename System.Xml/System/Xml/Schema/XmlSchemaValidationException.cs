using System;
using System.Runtime.Serialization;
using System.Security.Permissions;

namespace System.Xml.Schema
{
	// Token: 0x020002B7 RID: 695
	[Serializable]
	public class XmlSchemaValidationException : XmlSchemaException
	{
		// Token: 0x06002826 RID: 10278 RVA: 0x000D2833 File Offset: 0x000D0A33
		protected XmlSchemaValidationException(SerializationInfo info, StreamingContext context) : base(info, context)
		{
		}

		// Token: 0x06002827 RID: 10279 RVA: 0x000D283D File Offset: 0x000D0A3D
		[SecurityPermission(SecurityAction.LinkDemand, SerializationFormatter = true)]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			base.GetObjectData(info, context);
		}

		// Token: 0x06002828 RID: 10280 RVA: 0x000D2847 File Offset: 0x000D0A47
		public XmlSchemaValidationException() : base(null)
		{
		}

		// Token: 0x06002829 RID: 10281 RVA: 0x000D2850 File Offset: 0x000D0A50
		public XmlSchemaValidationException(string message) : base(message, null, 0, 0)
		{
		}

		// Token: 0x0600282A RID: 10282 RVA: 0x000D285C File Offset: 0x000D0A5C
		public XmlSchemaValidationException(string message, Exception innerException) : base(message, innerException, 0, 0)
		{
		}

		// Token: 0x0600282B RID: 10283 RVA: 0x000D2868 File Offset: 0x000D0A68
		public XmlSchemaValidationException(string message, Exception innerException, int lineNumber, int linePosition) : base(message, innerException, lineNumber, linePosition)
		{
		}

		// Token: 0x0600282C RID: 10284 RVA: 0x000D2875 File Offset: 0x000D0A75
		internal XmlSchemaValidationException(string res, string[] args) : base(res, args, null, null, 0, 0, null)
		{
		}

		// Token: 0x0600282D RID: 10285 RVA: 0x000D2884 File Offset: 0x000D0A84
		internal XmlSchemaValidationException(string res, string arg) : base(res, new string[]
		{
			arg
		}, null, null, 0, 0, null)
		{
		}

		// Token: 0x0600282E RID: 10286 RVA: 0x000D289C File Offset: 0x000D0A9C
		internal XmlSchemaValidationException(string res, string arg, string sourceUri, int lineNumber, int linePosition) : base(res, new string[]
		{
			arg
		}, null, sourceUri, lineNumber, linePosition, null)
		{
		}

		// Token: 0x0600282F RID: 10287 RVA: 0x000D28B6 File Offset: 0x000D0AB6
		internal XmlSchemaValidationException(string res, string sourceUri, int lineNumber, int linePosition) : base(res, null, null, sourceUri, lineNumber, linePosition, null)
		{
		}

		// Token: 0x06002830 RID: 10288 RVA: 0x000D28C6 File Offset: 0x000D0AC6
		internal XmlSchemaValidationException(string res, string[] args, string sourceUri, int lineNumber, int linePosition) : base(res, args, null, sourceUri, lineNumber, linePosition, null)
		{
		}

		// Token: 0x06002831 RID: 10289 RVA: 0x000D28D7 File Offset: 0x000D0AD7
		internal XmlSchemaValidationException(string res, string[] args, Exception innerException, string sourceUri, int lineNumber, int linePosition) : base(res, args, innerException, sourceUri, lineNumber, linePosition, null)
		{
		}

		// Token: 0x06002832 RID: 10290 RVA: 0x000D28E9 File Offset: 0x000D0AE9
		internal XmlSchemaValidationException(string res, string[] args, object sourceNode) : base(res, args, null, null, 0, 0, null)
		{
			this.sourceNodeObject = sourceNode;
		}

		// Token: 0x06002833 RID: 10291 RVA: 0x000D28FF File Offset: 0x000D0AFF
		internal XmlSchemaValidationException(string res, string[] args, string sourceUri, object sourceNode) : base(res, args, null, sourceUri, 0, 0, null)
		{
			this.sourceNodeObject = sourceNode;
		}

		// Token: 0x06002834 RID: 10292 RVA: 0x000D2916 File Offset: 0x000D0B16
		internal XmlSchemaValidationException(string res, string[] args, string sourceUri, int lineNumber, int linePosition, XmlSchemaObject source, object sourceNode) : base(res, args, null, sourceUri, lineNumber, linePosition, source)
		{
			this.sourceNodeObject = sourceNode;
		}

		// Token: 0x17000950 RID: 2384
		// (get) Token: 0x06002835 RID: 10293 RVA: 0x000D2930 File Offset: 0x000D0B30
		public object SourceObject
		{
			get
			{
				return this.sourceNodeObject;
			}
		}

		// Token: 0x06002836 RID: 10294 RVA: 0x000D2938 File Offset: 0x000D0B38
		protected internal void SetSourceObject(object sourceObject)
		{
			this.sourceNodeObject = sourceObject;
		}

		// Token: 0x0400116B RID: 4459
		private object sourceNodeObject;
	}
}
