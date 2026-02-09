using System;
using System.Runtime.InteropServices;

namespace Microsoft.Office.Core
{
	// Token: 0x02000096 RID: 150
	[Guid("000C030C-0000-0000-C000-000000000046")]
	[CoClass(typeof(CommandBarComboBoxClass))]
	[ComImport]
	public interface CommandBarComboBox : _CommandBarComboBox, _CommandBarComboBoxEvents_Event
	{
	}
}
