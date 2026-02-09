using System;
using System.Runtime.InteropServices;

namespace System.Web.Util
{
	// Token: 0x02000231 RID: 561
	internal class WrappedWorkItemCallback
	{
		// Token: 0x06001A93 RID: 6803 RVA: 0x00053763 File Offset: 0x00051963
		internal WrappedWorkItemCallback(WorkItemCallback callback)
		{
			this._originalCallback = callback;
			this._wrapperCallback = new WorkItemCallback(this.OnCallback);
		}

		// Token: 0x06001A94 RID: 6804 RVA: 0x00053784 File Offset: 0x00051984
		internal void Post()
		{
			this._rootedThis = GCHandle.Alloc(this);
			if (UnsafeNativeMethods.PostThreadPoolWorkItem(this._wrapperCallback) != 1)
			{
				this._rootedThis.Free();
				throw new HttpException(SR.GetString("Cannot_post_workitem"));
			}
		}

		// Token: 0x06001A95 RID: 6805 RVA: 0x000537BB File Offset: 0x000519BB
		private void OnCallback()
		{
			this._rootedThis.Free();
			this._originalCallback();
		}

		// Token: 0x04001844 RID: 6212
		private GCHandle _rootedThis;

		// Token: 0x04001845 RID: 6213
		private WorkItemCallback _originalCallback;

		// Token: 0x04001846 RID: 6214
		private WorkItemCallback _wrapperCallback;
	}
}
