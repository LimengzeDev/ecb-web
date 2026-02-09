using System;

namespace System.Web.Util
{
	// Token: 0x020001E8 RID: 488
	internal class CalliEventHandlerDelegateProxy
	{
		// Token: 0x06001801 RID: 6145 RVA: 0x0004B7D2 File Offset: 0x000499D2
		internal CalliEventHandlerDelegateProxy(object target, IntPtr functionPointer, bool argless)
		{
			this._argless = argless;
			this._target = target;
			this._functionPointer = functionPointer;
		}

		// Token: 0x06001802 RID: 6146 RVA: 0x0004B7F0 File Offset: 0x000499F0
		internal void Callback(object sender, EventArgs e)
		{
			if (this._argless)
			{
				CalliEventHandlerDelegateProxy.ParameterlessDelegate parameterlessDelegate = FastDelegateCreator<CalliEventHandlerDelegateProxy.ParameterlessDelegate>.BindTo(this._target, this._functionPointer);
				parameterlessDelegate();
				return;
			}
			CalliEventHandlerDelegateProxy.ParameterfulDelegate parameterfulDelegate = FastDelegateCreator<CalliEventHandlerDelegateProxy.ParameterfulDelegate>.BindTo(this._target, this._functionPointer);
			parameterfulDelegate(sender, e);
		}

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x06001803 RID: 6147 RVA: 0x0004B838 File Offset: 0x00049A38
		internal EventHandler Handler
		{
			get
			{
				return new EventHandler(this.Callback);
			}
		}

		// Token: 0x04001765 RID: 5989
		private IntPtr _functionPointer;

		// Token: 0x04001766 RID: 5990
		private object _target;

		// Token: 0x04001767 RID: 5991
		private bool _argless;

		// Token: 0x02000947 RID: 2375
		// (Invoke) Token: 0x06006982 RID: 27010
		private delegate void ParameterlessDelegate();

		// Token: 0x02000948 RID: 2376
		// (Invoke) Token: 0x06006986 RID: 27014
		private delegate void ParameterfulDelegate(object sender, EventArgs e);
	}
}
