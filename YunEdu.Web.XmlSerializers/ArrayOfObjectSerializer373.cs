using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200017A RID: 378
	public sealed class ArrayOfObjectSerializer373 : XmlSerializer1
	{
		// Token: 0x060005E3 RID: 1507 RVA: 0x00018FAD File Offset: 0x000171AD
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetSchoolCountResponse", "http://www.jxteacher.com/");
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x00018FBF File Offset: 0x000171BF
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read191_GetSchoolCountResponse();
		}
	}
}
