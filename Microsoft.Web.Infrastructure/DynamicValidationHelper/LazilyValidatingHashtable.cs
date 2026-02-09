using System;
using System.Collections;
using System.Security;

namespace Microsoft.Web.Infrastructure.DynamicValidationHelper
{
	// Token: 0x0200001A RID: 26
	[SecurityCritical]
	internal sealed class LazilyValidatingHashtable : Hashtable
	{
		// Token: 0x06000088 RID: 136 RVA: 0x00003C58 File Offset: 0x00001E58
		public LazilyValidatingHashtable(Hashtable innerTable, SimpleValidateStringCallback validateCallback) : base(innerTable.Count, StringComparer.OrdinalIgnoreCase)
		{
			foreach (object obj in innerTable)
			{
				DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
				base[dictionaryEntry.Key] = new LazilyEvaluatedNameObjectEntry(dictionaryEntry.Value, validateCallback);
			}
		}

		// Token: 0x1700000B RID: 11
		public override object this[object key]
		{
			[SecuritySafeCritical]
			get
			{
				object obj = base[key];
				LazilyEvaluatedNameObjectEntry lazilyEvaluatedNameObjectEntry = obj as LazilyEvaluatedNameObjectEntry;
				if (lazilyEvaluatedNameObjectEntry == null)
				{
					return obj;
				}
				return lazilyEvaluatedNameObjectEntry.GetValidatedObject();
			}
			[SecuritySafeCritical]
			set
			{
				base[key] = value;
			}
		}
	}
}
