using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000149 RID: 329
	public sealed class ArrayOfObjectSerializer324 : XmlSerializer1
	{
		// Token: 0x06000550 RID: 1360 RVA: 0x000187A0 File Offset: 0x000169A0
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("CheckIdCard", "http://www.jxteacher.com/");
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x000187B2 File Offset: 0x000169B2
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write167_CheckIdCard((object[])objectToSerialize);
		}
	}
}
