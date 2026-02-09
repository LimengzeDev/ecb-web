using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000122 RID: 290
	public sealed class ArrayOfObjectSerializer285 : XmlSerializer1
	{
		// Token: 0x060004DB RID: 1243 RVA: 0x0001813D File Offset: 0x0001633D
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetSchoolCountResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x060004DC RID: 1244 RVA: 0x0001814F File Offset: 0x0001634F
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read147_GetSchoolCountResponse();
		}
	}
}
