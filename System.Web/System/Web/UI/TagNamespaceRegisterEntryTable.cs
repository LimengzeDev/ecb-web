using System;
using System.Collections;

namespace System.Web.UI
{
	// Token: 0x02000244 RID: 580
	internal class TagNamespaceRegisterEntryTable : Hashtable
	{
		// Token: 0x06001AF0 RID: 6896 RVA: 0x0005471D File Offset: 0x0005291D
		public TagNamespaceRegisterEntryTable() : base(StringComparer.OrdinalIgnoreCase)
		{
		}

		// Token: 0x06001AF1 RID: 6897 RVA: 0x0005472C File Offset: 0x0005292C
		public override object Clone()
		{
			TagNamespaceRegisterEntryTable tagNamespaceRegisterEntryTable = new TagNamespaceRegisterEntryTable();
			foreach (object obj in this)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				tagNamespaceRegisterEntryTable[dictionaryEntry.Key] = ((ArrayList)dictionaryEntry.Value).Clone();
			}
			return tagNamespaceRegisterEntryTable;
		}
	}
}
