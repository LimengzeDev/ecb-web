using System;
using System.Runtime.CompilerServices;
using System.Security;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020003F4 RID: 1012
	[SecurityCritical]
	internal sealed class ICommandToManagedAdapter
	{
		// Token: 0x06002635 RID: 9781 RVA: 0x000B04C2 File Offset: 0x000AE6C2
		private ICommandToManagedAdapter()
		{
		}

		// Token: 0x14000034 RID: 52
		// (add) Token: 0x06002636 RID: 9782 RVA: 0x000B04CC File Offset: 0x000AE6CC
		// (remove) Token: 0x06002637 RID: 9783 RVA: 0x000B051C File Offset: 0x000AE71C
		private event EventHandler CanExecuteChanged
		{
			add
			{
				ICommand_WinRT @object = JitHelpers.UnsafeCast<ICommand_WinRT>(this);
				Func<EventHandler<object>, EventRegistrationToken> addMethod = new Func<EventHandler<object>, EventRegistrationToken>(@object.add_CanExecuteChanged);
				Action<EventRegistrationToken> removeMethod = new Action<EventRegistrationToken>(@object.remove_CanExecuteChanged);
				EventHandler<object> value2 = ICommandToManagedAdapter.m_weakTable.GetValue(value, new ConditionalWeakTable<EventHandler, EventHandler<object>>.CreateValueCallback(ICommandAdapterHelpers.CreateWrapperHandler));
				WindowsRuntimeMarshal.AddEventHandler<EventHandler<object>>(addMethod, removeMethod, value2);
			}
			remove
			{
				ICommand_WinRT @object = JitHelpers.UnsafeCast<ICommand_WinRT>(this);
				Action<EventRegistrationToken> removeMethod = new Action<EventRegistrationToken>(@object.remove_CanExecuteChanged);
				EventHandler<object> valueFromEquivalentKey = ICommandAdapterHelpers.GetValueFromEquivalentKey(ICommandToManagedAdapter.m_weakTable, value, new ConditionalWeakTable<EventHandler, EventHandler<object>>.CreateValueCallback(ICommandAdapterHelpers.CreateWrapperHandler));
				WindowsRuntimeMarshal.RemoveEventHandler<EventHandler<object>>(removeMethod, valueFromEquivalentKey);
			}
		}

		// Token: 0x06002638 RID: 9784 RVA: 0x000B0560 File Offset: 0x000AE760
		private bool CanExecute(object parameter)
		{
			ICommand_WinRT command_WinRT = JitHelpers.UnsafeCast<ICommand_WinRT>(this);
			return command_WinRT.CanExecute(parameter);
		}

		// Token: 0x06002639 RID: 9785 RVA: 0x000B057C File Offset: 0x000AE77C
		private void Execute(object parameter)
		{
			ICommand_WinRT command_WinRT = JitHelpers.UnsafeCast<ICommand_WinRT>(this);
			command_WinRT.Execute(parameter);
		}

		// Token: 0x0400208E RID: 8334
		private static ConditionalWeakTable<EventHandler, EventHandler<object>> m_weakTable = new ConditionalWeakTable<EventHandler, EventHandler<object>>();
	}
}
