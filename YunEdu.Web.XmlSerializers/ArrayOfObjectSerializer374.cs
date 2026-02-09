using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200017B RID: 379
	public sealed class ArrayOfObjectSerializer374 : XmlSerializer1
	{
		// Token: 0x060005E6 RID: 1510 RVA: 0x00018FD4 File Offset: 0x000171D4
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetSchoolCountInHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x00018FE6 File Offset: 0x000171E6
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write192_GetSchoolCountInHeaders((object[])objectToSerialize);
		}
	}
}
