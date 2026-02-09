using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x020000EE RID: 238
	public sealed class ArrayOfObjectSerializer233 : XmlSerializer1
	{
		// Token: 0x0600043F RID: 1087 RVA: 0x000178B5 File Offset: 0x00015AB5
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("CheckTeacherResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x06000440 RID: 1088 RVA: 0x000178C7 File Offset: 0x00015AC7
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read121_CheckTeacherResponse();
		}
	}
}
