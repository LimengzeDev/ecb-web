using System;
using System.Security;

namespace Microsoft.Web.Infrastructure.DynamicValidationHelper
{
	// Token: 0x02000016 RID: 22
	[SecurityCritical]
	internal sealed class NameObjectEntryWrapper
	{
		// Token: 0x06000077 RID: 119 RVA: 0x00003B82 File Offset: 0x00001D82
		private NameObjectEntryWrapper(object nameObjectEntry)
		{
			this._nameObjectEntry = nameObjectEntry;
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000078 RID: 120 RVA: 0x00003B91 File Offset: 0x00001D91
		public string Key
		{
			get
			{
				return NameObjectEntryWrapper._reflectionUtil.GetNameObjectEntryKey(this._nameObjectEntry);
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000079 RID: 121 RVA: 0x00003BA3 File Offset: 0x00001DA3
		// (set) Token: 0x0600007A RID: 122 RVA: 0x00003BB5 File Offset: 0x00001DB5
		public object Value
		{
			get
			{
				return NameObjectEntryWrapper._reflectionUtil.GetNameObjectEntryValue(this._nameObjectEntry);
			}
			set
			{
				NameObjectEntryWrapper._reflectionUtil.SetNameObjectEntryValue(this._nameObjectEntry, value);
			}
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00003BC8 File Offset: 0x00001DC8
		public static NameObjectEntryWrapper Wrap(object nameObjectEntry)
		{
			if (nameObjectEntry == null)
			{
				return null;
			}
			return new NameObjectEntryWrapper(nameObjectEntry);
		}

		// Token: 0x04000042 RID: 66
		private static readonly GranularValidationReflectionUtil _reflectionUtil = GranularValidationReflectionUtil.Instance;

		// Token: 0x04000043 RID: 67
		private readonly object _nameObjectEntry;
	}
}
