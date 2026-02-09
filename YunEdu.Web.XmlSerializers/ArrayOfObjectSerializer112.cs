using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000075 RID: 117
	public sealed class ArrayOfObjectSerializer112 : XmlSerializer1
	{
		// Token: 0x060002D4 RID: 724 RVA: 0x000164D8 File Offset: 0x000146D8
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mo", "http://tempuri.org/");
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x000164EA File Offset: 0x000146EA
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write61_mo((object[])objectToSerialize);
		}
	}
}
