using System;
using System.Runtime.CompilerServices;
using System.Security;
using System.Windows.Input;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020003F5 RID: 1013
	[SecurityCritical]
	internal sealed class ICommandToWinRTAdapter
	{
		// Token: 0x0600263B RID: 9787 RVA: 0x000B05A3 File Offset: 0x000AE7A3
		private ICommandToWinRTAdapter()
		{
		}

		// Token: 0x0600263C RID: 9788 RVA: 0x000B05AC File Offset: 0x000AE7AC
		private EventRegistrationToken add_CanExecuteChanged(EventHandler<object> value)
		{
			ICommand command = JitHelpers.UnsafeCast<ICommand>(this);
			EventRegistrationTokenTable<EventHandler> orCreateValue = ICommandToWinRTAdapter.m_weakTable.GetOrCreateValue(command);
			EventHandler eventHandler = ICommandAdapterHelpers.CreateWrapperHandler(value);
			EventRegistrationToken result = orCreateValue.AddEventHandler(eventHandler);
			command.CanExecuteChanged += eventHandler;
			return result;
		}

		// Token: 0x0600263D RID: 9789 RVA: 0x000B05E4 File Offset: 0x000AE7E4
		private void remove_CanExecuteChanged(EventRegistrationToken token)
		{
			ICommand command = JitHelpers.UnsafeCast<ICommand>(this);
			EventRegistrationTokenTable<EventHandler> orCreateValue = ICommandToWinRTAdapter.m_weakTable.GetOrCreateValue(command);
			EventHandler eventHandler = orCreateValue.ExtractHandler(token);
			if (eventHandler != null)
			{
				command.CanExecuteChanged -= eventHandler;
			}
		}

		// Token: 0x0600263E RID: 9790 RVA: 0x000B0618 File Offset: 0x000AE818
		private bool CanExecute(object parameter)
		{
			ICommand command = JitHelpers.UnsafeCast<ICommand>(this);
			return command.CanExecute(parameter);
		}

		// Token: 0x0600263F RID: 9791 RVA: 0x000B0634 File Offset: 0x000AE834
		private void Execute(object parameter)
		{
			ICommand command = JitHelpers.UnsafeCast<ICommand>(this);
			command.Execute(parameter);
		}

		// Token: 0x0400208F RID: 8335
		private static ConditionalWeakTable<ICommand, EventRegistrationTokenTable<EventHandler>> m_weakTable = new ConditionalWeakTable<ICommand, EventRegistrationTokenTable<EventHandler>>();
	}
}
