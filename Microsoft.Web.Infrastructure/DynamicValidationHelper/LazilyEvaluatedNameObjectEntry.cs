using System;
using System.Collections;
using System.Security;
using System.Text;

namespace Microsoft.Web.Infrastructure.DynamicValidationHelper
{
	// Token: 0x02000005 RID: 5
	[SecurityCritical]
	internal sealed class LazilyEvaluatedNameObjectEntry
	{
		// Token: 0x06000015 RID: 21 RVA: 0x000024F0 File Offset: 0x000006F0
		public LazilyEvaluatedNameObjectEntry(object nameObjectEntry, SimpleValidateStringCallback validateCallback)
		{
			this._nameObjectEntry = nameObjectEntry;
			this._nameObjectEntryWrapper = NameObjectEntryWrapper.Wrap(nameObjectEntry);
			this._validateCallback = validateCallback;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002512 File Offset: 0x00000712
		public object GetValidatedObject()
		{
			if (!this._hasBeenValidated)
			{
				this.ValidateObject();
				this._hasBeenValidated = true;
			}
			return this._nameObjectEntry;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x00002530 File Offset: 0x00000730
		private void ValidateObject()
		{
			string asOneString = LazilyEvaluatedNameObjectEntry.GetAsOneString(this._nameObjectEntryWrapper.Value);
			this._validateCallback(asOneString, this._nameObjectEntryWrapper.Key);
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002568 File Offset: 0x00000768
		private static string GetAsOneString(object value)
		{
			ArrayList arrayList = value as ArrayList;
			if (arrayList != null)
			{
				return LazilyEvaluatedNameObjectEntry.GetAsOneString(arrayList);
			}
			return null;
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002588 File Offset: 0x00000788
		private static string GetAsOneString(ArrayList list)
		{
			int num = (list != null) ? list.Count : 0;
			if (num == 1)
			{
				return (string)list[0];
			}
			if (num > 1)
			{
				StringBuilder stringBuilder = new StringBuilder((string)list[0]);
				for (int i = 1; i < num; i++)
				{
					stringBuilder.Append(',');
					stringBuilder.Append((string)list[i]);
				}
				return stringBuilder.ToString();
			}
			return null;
		}

		// Token: 0x04000008 RID: 8
		private bool _hasBeenValidated;

		// Token: 0x04000009 RID: 9
		private readonly object _nameObjectEntry;

		// Token: 0x0400000A RID: 10
		private readonly NameObjectEntryWrapper _nameObjectEntryWrapper;

		// Token: 0x0400000B RID: 11
		private readonly SimpleValidateStringCallback _validateCallback;
	}
}
