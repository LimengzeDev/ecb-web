using System;
using System.Collections;
using System.Security;

namespace Microsoft.Web.Infrastructure.DynamicValidationHelper
{
	// Token: 0x02000019 RID: 25
	[SecurityCritical]
	internal sealed class LazilyValidatingArrayList : ArrayList
	{
		// Token: 0x06000085 RID: 133 RVA: 0x00003BE4 File Offset: 0x00001DE4
		public LazilyValidatingArrayList(ArrayList innerList, SimpleValidateStringCallback validateCallback) : base(innerList.Count)
		{
			for (int i = 0; i < innerList.Count; i++)
			{
				this.Add(new LazilyEvaluatedNameObjectEntry(innerList[i], validateCallback));
			}
		}

		// Token: 0x1700000A RID: 10
		public override object this[int index]
		{
			[SecuritySafeCritical]
			get
			{
				object obj = base[index];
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
				base[index] = value;
			}
		}
	}
}
