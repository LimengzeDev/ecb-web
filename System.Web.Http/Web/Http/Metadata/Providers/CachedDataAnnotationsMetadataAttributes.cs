using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Security;

namespace System.Web.Http.Metadata.Providers
{
	// Token: 0x020000A7 RID: 167
	public class CachedDataAnnotationsMetadataAttributes
	{
		// Token: 0x060003C0 RID: 960 RVA: 0x0000F5E1 File Offset: 0x0000D7E1
		public CachedDataAnnotationsMetadataAttributes(IEnumerable<Attribute> attributes)
		{
			this.CacheAttributes(attributes);
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060003C1 RID: 961 RVA: 0x0000F5F0 File Offset: 0x0000D7F0
		// (set) Token: 0x060003C2 RID: 962 RVA: 0x0000F5F8 File Offset: 0x0000D7F8
		public DisplayAttribute Display { [SecuritySafeCritical] get; [SecuritySafeCritical] protected set; }

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060003C3 RID: 963 RVA: 0x0000F601 File Offset: 0x0000D801
		// (set) Token: 0x060003C4 RID: 964 RVA: 0x0000F609 File Offset: 0x0000D809
		public DisplayFormatAttribute DisplayFormat { [SecuritySafeCritical] get; [SecuritySafeCritical] protected set; }

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060003C5 RID: 965 RVA: 0x0000F612 File Offset: 0x0000D812
		// (set) Token: 0x060003C6 RID: 966 RVA: 0x0000F61A File Offset: 0x0000D81A
		public EditableAttribute Editable { [SecuritySafeCritical] get; [SecuritySafeCritical] protected set; }

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060003C7 RID: 967 RVA: 0x0000F623 File Offset: 0x0000D823
		// (set) Token: 0x060003C8 RID: 968 RVA: 0x0000F62B File Offset: 0x0000D82B
		public ReadOnlyAttribute ReadOnly { get; protected set; }

		// Token: 0x060003C9 RID: 969 RVA: 0x0000F634 File Offset: 0x0000D834
		[SecuritySafeCritical]
		private void CacheAttributes(IEnumerable<Attribute> attributes)
		{
			this.Display = attributes.OfType<DisplayAttribute>().FirstOrDefault<DisplayAttribute>();
			this.DisplayFormat = attributes.OfType<DisplayFormatAttribute>().FirstOrDefault<DisplayFormatAttribute>();
			this.Editable = attributes.OfType<EditableAttribute>().FirstOrDefault<EditableAttribute>();
			this.ReadOnly = attributes.OfType<ReadOnlyAttribute>().FirstOrDefault<ReadOnlyAttribute>();
		}
	}
}
