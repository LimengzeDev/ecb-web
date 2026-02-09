using System;
using System.Configuration.Internal;

namespace System.Web.Configuration
{
	// Token: 0x02000774 RID: 1908
	internal sealed class WebConfigurationHostFileChange
	{
		// Token: 0x06005BFC RID: 23548 RVA: 0x0013EA33 File Offset: 0x0013CC33
		internal WebConfigurationHostFileChange(StreamChangeCallback callback)
		{
			this._callback = callback;
		}

		// Token: 0x06005BFD RID: 23549 RVA: 0x0013EA42 File Offset: 0x0013CC42
		internal void OnFileChanged(object sender, FileChangeEvent e)
		{
			this._callback(e.FileName);
		}

		// Token: 0x17001AE9 RID: 6889
		// (get) Token: 0x06005BFE RID: 23550 RVA: 0x0013EA55 File Offset: 0x0013CC55
		internal StreamChangeCallback Callback
		{
			get
			{
				return this._callback;
			}
		}

		// Token: 0x04003065 RID: 12389
		private StreamChangeCallback _callback;
	}
}
