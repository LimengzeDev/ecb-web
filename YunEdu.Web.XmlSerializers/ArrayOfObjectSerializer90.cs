using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200005F RID: 95
	public sealed class ArrayOfObjectSerializer90 : XmlSerializer1
	{
		// Token: 0x06000292 RID: 658 RVA: 0x0001613C File Offset: 0x0001433C
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mtInHeaders", "http://tempuri.org/");
		}

		// Token: 0x06000293 RID: 659 RVA: 0x0001614E File Offset: 0x0001434E
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write50_mtInHeaders((object[])objectToSerialize);
		}
	}
}
