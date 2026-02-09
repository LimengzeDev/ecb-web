using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000049 RID: 73
	public sealed class ArrayOfObjectSerializer68 : XmlSerializer1
	{
		// Token: 0x06000250 RID: 592 RVA: 0x00015DA0 File Offset: 0x00013FA0
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("TestCode", "http://tempuri.org/");
		}

		// Token: 0x06000251 RID: 593 RVA: 0x00015DB2 File Offset: 0x00013FB2
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write39_TestCode((object[])objectToSerialize);
		}
	}
}
