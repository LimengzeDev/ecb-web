using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x0200002F RID: 47
	public sealed class ArrayOfObjectSerializer42 : XmlSerializer1
	{
		// Token: 0x06000202 RID: 514 RVA: 0x0001595C File Offset: 0x00013B5C
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("MongateCsSpSendSmsNewInHeaders", "http://tempuri.org/");
		}

		// Token: 0x06000203 RID: 515 RVA: 0x0001596E File Offset: 0x00013B6E
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write26_MongateCsSpSendSmsNewInHeaders((object[])objectToSerialize);
		}
	}
}
