using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000047 RID: 71
	public sealed class ArrayOfObjectSerializer66 : XmlSerializer1
	{
		// Token: 0x0600024A RID: 586 RVA: 0x00015D4C File Offset: 0x00013F4C
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("SMSTestInHeaders", "http://tempuri.org/");
		}

		// Token: 0x0600024B RID: 587 RVA: 0x00015D5E File Offset: 0x00013F5E
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write38_SMSTestInHeaders((object[])objectToSerialize);
		}
	}
}
