using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000126 RID: 294
	public sealed class ArrayOfObjectSerializer289 : XmlSerializer1
	{
		// Token: 0x060004E7 RID: 1255 RVA: 0x000181E5 File Offset: 0x000163E5
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("CreateSiteUsersResponse", "http://tempuri.org/");
		}

		// Token: 0x060004E8 RID: 1256 RVA: 0x000181F7 File Offset: 0x000163F7
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read149_CreateSiteUsersResponse();
		}
	}
}
