using System;
using System.Collections;

namespace Microsoft.Web.Infrastructure.DynamicValidationHelper
{
	// Token: 0x02000006 RID: 6
	internal sealed class DeferredCountArrayList : ArrayList
	{
		// Token: 0x0600001A RID: 26 RVA: 0x000025F9 File Offset: 0x000007F9
		public DeferredCountArrayList(Func<bool> hasValidationFired, Action disableValidation, Func<int> fillInActualFormContents)
		{
			this._hasValidationFired = hasValidationFired;
			this._disableValidation = disableValidation;
			this._fillInActualFormContents = fillInActualFormContents;
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x0600001B RID: 27 RVA: 0x00002618 File Offset: 0x00000818
		public override int Count
		{
			get
			{
				int result = this._fillInActualFormContents();
				if (this._hasValidationFired())
				{
					return 0;
				}
				this._disableValidation();
				return result;
			}
		}

		// Token: 0x0400000C RID: 12
		private readonly Func<bool> _hasValidationFired;

		// Token: 0x0400000D RID: 13
		private readonly Action _disableValidation;

		// Token: 0x0400000E RID: 14
		private readonly Func<int> _fillInActualFormContents;
	}
}
