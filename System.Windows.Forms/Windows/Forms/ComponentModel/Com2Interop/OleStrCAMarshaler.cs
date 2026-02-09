using System;
using System.Runtime.InteropServices;

namespace System.Windows.Forms.ComponentModel.Com2Interop
{
	// Token: 0x020004C6 RID: 1222
	internal class OleStrCAMarshaler : BaseCAMarshaler
	{
		// Token: 0x06005173 RID: 20851 RVA: 0x00152005 File Offset: 0x00150205
		public OleStrCAMarshaler(NativeMethods.CA_STRUCT caAddr) : base(caAddr)
		{
		}

		// Token: 0x1700140C RID: 5132
		// (get) Token: 0x06005174 RID: 20852 RVA: 0x0014CB7F File Offset: 0x0014AD7F
		public override Type ItemType
		{
			get
			{
				return typeof(string);
			}
		}

		// Token: 0x06005175 RID: 20853 RVA: 0x00152037 File Offset: 0x00150237
		protected override Array CreateArray()
		{
			return new string[base.Count];
		}

		// Token: 0x06005176 RID: 20854 RVA: 0x00152044 File Offset: 0x00150244
		protected override object UnmarshalAndFreeOneItem(IntPtr arrayAddr, int itemIndex)
		{
			IntPtr ptr = Marshal.ReadIntPtr(arrayAddr, itemIndex * IntPtr.Size);
			string result = Marshal.PtrToStringUni(ptr);
			Marshal.FreeCoTaskMem(ptr);
			return result;
		}
	}
}
