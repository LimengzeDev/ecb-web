using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Microsoft.SqlServer.Server
{
	// Token: 0x0200007C RID: 124
	internal class SmiDefaultFieldsProperty : SmiMetaDataProperty
	{
		// Token: 0x060005A6 RID: 1446 RVA: 0x00049784 File Offset: 0x00048B84
		internal SmiDefaultFieldsProperty(IList<bool> defaultFields)
		{
			this._defaults = new List<bool>(defaultFields).AsReadOnly();
		}

		// Token: 0x170000BC RID: 188
		internal bool this[int ordinal]
		{
			get
			{
				return this._defaults.Count > ordinal && this._defaults[ordinal];
			}
		}

		// Token: 0x060005A8 RID: 1448 RVA: 0x000497D4 File Offset: 0x00048BD4
		[Conditional("DEBUG")]
		internal void CheckCount(int countToMatch)
		{
		}

		// Token: 0x060005A9 RID: 1449 RVA: 0x000497E4 File Offset: 0x00048BE4
		internal override string TraceString()
		{
			string text = "DefaultFields(";
			bool flag = false;
			for (int i = 0; i < this._defaults.Count; i++)
			{
				if (flag)
				{
					text += ",";
				}
				else
				{
					flag = true;
				}
				if (this._defaults[i])
				{
					text += i;
				}
			}
			return text + ")";
		}

		// Token: 0x0400025F RID: 607
		private IList<bool> _defaults;
	}
}
