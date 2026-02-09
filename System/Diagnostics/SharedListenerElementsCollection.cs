using System;
using System.Configuration;

namespace System.Diagnostics
{
	// Token: 0x0200049B RID: 1179
	[ConfigurationCollection(typeof(ListenerElement), AddItemName = "add", CollectionType = ConfigurationElementCollectionType.BasicMap)]
	internal class SharedListenerElementsCollection : ListenerElementsCollection
	{
		// Token: 0x17000A8C RID: 2700
		// (get) Token: 0x06002BBD RID: 11197 RVA: 0x000C5BF4 File Offset: 0x000C3DF4
		public override ConfigurationElementCollectionType CollectionType
		{
			get
			{
				return ConfigurationElementCollectionType.BasicMap;
			}
		}

		// Token: 0x06002BBE RID: 11198 RVA: 0x000C5BF7 File Offset: 0x000C3DF7
		protected override ConfigurationElement CreateNewElement()
		{
			return new ListenerElement(false);
		}

		// Token: 0x17000A8D RID: 2701
		// (get) Token: 0x06002BBF RID: 11199 RVA: 0x000C5BFF File Offset: 0x000C3DFF
		protected override string ElementName
		{
			get
			{
				return "add";
			}
		}
	}
}
