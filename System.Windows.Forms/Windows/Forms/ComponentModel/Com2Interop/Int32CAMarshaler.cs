using System;
using System.Runtime.InteropServices;

namespace System.Windows.Forms.ComponentModel.Com2Interop
{
	// Token: 0x020004C5 RID: 1221
	internal class Int32CAMarshaler : BaseCAMarshaler
	{
		// Token: 0x0600516F RID: 20847 RVA: 0x00152005 File Offset: 0x00150205
		public Int32CAMarshaler(NativeMethods.CA_STRUCT caStruct) : base(caStruct)
		{
		}

		// Token: 0x1700140B RID: 5131
		// (get) Token: 0x06005170 RID: 20848 RVA: 0x0015200E File Offset: 0x0015020E
		public override Type ItemType
		{
			get
			{
				return typeof(int);
			}
		}

		// Token: 0x06005171 RID: 20849 RVA: 0x0015201A File Offset: 0x0015021A
		protected override Array CreateArray()
		{
			return new int[base.Count];
		}

		// Token: 0x06005172 RID: 20850 RVA: 0x00152027 File Offset: 0x00150227
		protected override object UnmarshalAndFreeOneItem(IntPtr arrayAddr, int itemIndex)
		{
			return Marshal.ReadInt32(arrayAddr, itemIndex * 4);
		}
	}
}
