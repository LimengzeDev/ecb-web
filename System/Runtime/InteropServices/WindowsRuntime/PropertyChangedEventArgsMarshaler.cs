using System;
using System.ComponentModel;
using System.Security;
using System.StubHelpers;

namespace System.Runtime.InteropServices.WindowsRuntime
{
	// Token: 0x020003EF RID: 1007
	internal static class PropertyChangedEventArgsMarshaler
	{
		// Token: 0x06002625 RID: 9765 RVA: 0x000B02AD File Offset: 0x000AE4AD
		[SecurityCritical]
		internal static IntPtr ConvertToNative(PropertyChangedEventArgs managedArgs)
		{
			if (managedArgs == null)
			{
				return IntPtr.Zero;
			}
			return EventArgsMarshaler.CreateNativePCEventArgsInstance(managedArgs.PropertyName);
		}

		// Token: 0x06002626 RID: 9766 RVA: 0x000B02C4 File Offset: 0x000AE4C4
		[SecurityCritical]
		internal static PropertyChangedEventArgs ConvertToManaged(IntPtr nativeArgsIP)
		{
			if (nativeArgsIP == IntPtr.Zero)
			{
				return null;
			}
			object obj = InterfaceMarshaler.ConvertToManagedWithoutUnboxing(nativeArgsIP);
			IPropertyChangedEventArgs propertyChangedEventArgs = (IPropertyChangedEventArgs)obj;
			return new PropertyChangedEventArgs(propertyChangedEventArgs.PropertyName);
		}
	}
}
