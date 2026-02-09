using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000069 RID: 105
	public sealed class ArrayOfObjectSerializer100 : XmlSerializer1
	{
		// Token: 0x060002B0 RID: 688 RVA: 0x000162E0 File Offset: 0x000144E0
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("mdSmsSend_DES", "http://tempuri.org/");
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x000162F2 File Offset: 0x000144F2
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write55_mdSmsSend_DES((object[])objectToSerialize);
		}
	}
}
