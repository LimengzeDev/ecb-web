using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000033 RID: 51
	public sealed class ArrayOfObjectSerializer46 : XmlSerializer1
	{
		// Token: 0x0600020E RID: 526 RVA: 0x00015A04 File Offset: 0x00013C04
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("MongateCsGetSmsExExInHeaders", "http://tempuri.org/");
		}

		// Token: 0x0600020F RID: 527 RVA: 0x00015A16 File Offset: 0x00013C16
		protected override void Serialize(object objectToSerialize, XmlSerializationWriter writer)
		{
			((XmlSerializationWriter1)writer).Write28_MongateCsGetSmsExExInHeaders((object[])objectToSerialize);
		}
	}
}
