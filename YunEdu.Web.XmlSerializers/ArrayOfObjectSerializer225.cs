using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000E6 RID: 230
	public sealed class ArrayOfObjectSerializer225 : XmlSerializer1
	{
		// Token: 0x06000427 RID: 1063 RVA: 0x00017765 File Offset: 0x00015965
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetSubjectCountResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x06000428 RID: 1064 RVA: 0x00017777 File Offset: 0x00015977
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read117_GetSubjectCountResponse();
		}
	}
}
