using System;
using System.Xml;
using System.Xml.Serialization;

namespace Microsoft.Xml.Serialization.GeneratedAssembly
{
	// Token: 0x02000150 RID: 336
	public sealed class ArrayOfObjectSerializer331 : XmlSerializer1
	{
		// Token: 0x06000565 RID: 1381 RVA: 0x000188C9 File Offset: 0x00016AC9
		public override bool CanDeserialize(XmlReader xmlReader)
		{
			return xmlReader.IsStartElement("GetStatisticsResponseOutHeaders", "http://www.jxteacher.com/");
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x000188DB File Offset: 0x00016ADB
		protected override object Deserialize(XmlSerializationReader reader)
		{
			return ((XmlSerializationReader1)reader).Read170_Item();
		}
	}
}
