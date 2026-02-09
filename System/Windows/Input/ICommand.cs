using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Markup;

namespace System.Windows.Input
{
	// Token: 0x020003A1 RID: 929
	[TypeForwardedFrom("PresentationCore, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")]
	[TypeConverter("System.Windows.Input.CommandConverter, PresentationFramework, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35, Custom=null")]
	[ValueSerializer("System.Windows.Input.CommandValueSerializer, PresentationFramework, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35, Custom=null")]
	[__DynamicallyInvokable]
	public interface ICommand
	{
		// Token: 0x14000026 RID: 38
		// (add) Token: 0x06002299 RID: 8857
		// (remove) Token: 0x0600229A RID: 8858
		[__DynamicallyInvokable]
		event EventHandler CanExecuteChanged;

		// Token: 0x0600229B RID: 8859
		[__DynamicallyInvokable]
		bool CanExecute(object parameter);

		// Token: 0x0600229C RID: 8860
		[__DynamicallyInvokable]
		void Execute(object parameter);
	}
}
