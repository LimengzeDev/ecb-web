using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000B2 RID: 178
	public sealed class ArrayOfObjectSerializer173 : XmlSerializer1
	{
		// Token: 0x0600038B RID: 907 RVA: 0x00016EDD File Offset: 0x000150DD
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetCodeResponse", "http://tempuri.org/");
		}

		// Token: 0x0600038C RID: 908 RVA: 0x00016EEF File Offset: 0x000150EF
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read91_GetCodeResponse();
		}
	}
}
