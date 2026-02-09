using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace System.Web.Hosting
{
	// Token: 0x02000792 RID: 1938
	internal sealed class CustomRuntimeManager : ICustomRuntimeManager
	{
		// Token: 0x06005C91 RID: 23697 RVA: 0x0014035C File Offset: 0x0013E55C
		private List<IProcessSuspendListener> GetAllSuspendListeners()
		{
			List<IProcessSuspendListener> list = new List<IProcessSuspendListener>();
			foreach (CustomRuntimeManager.CustomRuntimeRegistration customRuntimeRegistration in this._activeRegistrations.Keys)
			{
				IProcessSuspendListener processSuspendListener = customRuntimeRegistration.CustomRuntime as IProcessSuspendListener;
				if (processSuspendListener != null)
				{
					list.Add(processSuspendListener);
				}
			}
			return list;
		}

		// Token: 0x06005C92 RID: 23698 RVA: 0x001403C4 File Offset: 0x0013E5C4
		public ICustomRuntimeRegistrationToken Register(ICustomRuntime customRuntime)
		{
			CustomRuntimeManager.CustomRuntimeRegistration customRuntimeRegistration = new CustomRuntimeManager.CustomRuntimeRegistration(this, customRuntime);
			this._activeRegistrations[customRuntimeRegistration] = null;
			return customRuntimeRegistration;
		}

		// Token: 0x06005C93 RID: 23699 RVA: 0x001403E8 File Offset: 0x0013E5E8
		public Action SuspendAllCustomRuntimes()
		{
			List<IProcessSuspendListener> allSuspendListeners = this.GetAllSuspendListeners();
			if (allSuspendListeners == null || allSuspendListeners.Count == 0)
			{
				return null;
			}
			List<IProcessResumeCallback> callbacks = new List<IProcessResumeCallback>(allSuspendListeners.Count);
			foreach (IProcessSuspendListener processSuspendListener in allSuspendListeners)
			{
				IProcessResumeCallback processResumeCallback = null;
				try
				{
					processResumeCallback = processSuspendListener.Suspend();
				}
				catch (AppDomainUnloadedException)
				{
				}
				if (processResumeCallback != null)
				{
					callbacks.Add(processResumeCallback);
				}
			}
			return delegate()
			{
				foreach (IProcessResumeCallback processResumeCallback2 in callbacks)
				{
					try
					{
						processResumeCallback2.Resume();
					}
					catch (AppDomainUnloadedException)
					{
					}
				}
			};
		}

		// Token: 0x040030C3 RID: 12483
		private readonly ConcurrentDictionary<CustomRuntimeManager.CustomRuntimeRegistration, object> _activeRegistrations = new ConcurrentDictionary<CustomRuntimeManager.CustomRuntimeRegistration, object>();

		// Token: 0x02000A52 RID: 2642
		private sealed class CustomRuntimeRegistration : ICustomRuntimeRegistrationToken
		{
			// Token: 0x06006EBF RID: 28351 RVA: 0x0018AA42 File Offset: 0x00188C42
			public CustomRuntimeRegistration(CustomRuntimeManager customRuntimeManager, ICustomRuntime customRuntime)
			{
				this._customRuntimeManager = customRuntimeManager;
				this.CustomRuntime = customRuntime;
			}

			// Token: 0x17001E3C RID: 7740
			// (get) Token: 0x06006EC0 RID: 28352 RVA: 0x0018AA58 File Offset: 0x00188C58
			// (set) Token: 0x06006EC1 RID: 28353 RVA: 0x0018AA60 File Offset: 0x00188C60
			public ICustomRuntime CustomRuntime { get; private set; }

			// Token: 0x06006EC2 RID: 28354 RVA: 0x0018AA6C File Offset: 0x00188C6C
			public void Unregister()
			{
				object obj;
				bool flag = this._customRuntimeManager._activeRegistrations.TryRemove(this, out obj);
			}

			// Token: 0x04003B68 RID: 15208
			private readonly CustomRuntimeManager _customRuntimeManager;
		}
	}
}
