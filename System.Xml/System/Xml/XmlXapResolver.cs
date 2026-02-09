using System;
using System.ComponentModel;

namespace System.Xml
{
	// Token: 0x0200009A RID: 154
	[Obsolete("This API supports the .NET Framework infrastructure and is not intended to be used directly from your code.", true)]
	[EditorBrowsable(EditorBrowsableState.Never)]
	public class XmlXapResolver : XmlResolver
	{
		// Token: 0x06000569 RID: 1385 RVA: 0x0001422D File Offset: 0x0001242D
		[Obsolete("This API supports the .NET Framework infrastructure and is not intended to be used directly from your code.", true)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public XmlXapResolver()
		{
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x00014235 File Offset: 0x00012435
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override object GetEntity(Uri absoluteUri, string role, Type ofObjectToReturn)
		{
			throw new XmlException("Xml_XapResolverCannotOpenUri", absoluteUri.ToString(), null, null);
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x00014249 File Offset: 0x00012449
		[Obsolete("This API supports the .NET Framework infrastructure and is not intended to be used directly from your code.", true)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static void RegisterApplicationResourceStreamResolver(IApplicationResourceStreamResolver appStreamResolver)
		{
		}
	}
}
